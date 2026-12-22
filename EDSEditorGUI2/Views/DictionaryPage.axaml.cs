using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using EDSEditorGUI2.ViewModels;
using libEDSsharp;
using System;
using System.Linq;
using System.Windows.Input;

namespace EDSEditorGUI2.Views;

public partial class DictionaryPage : UserControl, IWorkspace
{
    private readonly WorkbenchWindow owner;
    private readonly XddDocument document;
    private readonly DictionaryEditorViewModel editor;
    private DictionaryRows rows;
    private DictionaryRow? current;
    private bool loading, creating, appending, applied;
    private FieldSpec original = new();
    public bool Pending => NodePanel.IsVisible || creating || appending || (Actions.IsVisible &&
        (OtherEdits || original.Value != editor.Field.Value));
    private bool OtherEdits => original.Name != editor.Field.Name || original.Type != editor.Field.Type ||
        original.Mapping != editor.Field.Mapping || original.Description != editor.Field.Description ||
        original.Access != editor.Field.Access || original.Low != editor.Field.Low || original.High != editor.Field.High;

    public DictionaryPage(WorkbenchWindow owner)
    {
        this.owner = owner;
        document = owner.Document!;
        rows = new(document);
        InitializeComponent();
        Panels.ColumnDefinitions[0].MinWidth = 300;
        Panels.ColumnDefinitions[2].MinWidth = 275;
        DataContext = editor = new(document);
        Srdo.ItemsSource = Enum.GetValues<AccessSRDO>();
        Range.ItemsSource = DictionaryRows.Ranges;
        Range.SelectedIndex = 0;
        editor.Changed += index =>
        {
            applied = true;
            owner.Applied(editor.Status);
            Reload(index);
        };
        Search.TextChanged += (_, _) => Filter(current);
        Range.SelectionChanged += (_, _) => Filter();
        DictionaryGrid.SelectionChanged += (_, _) =>
        {
            if (loading || DictionaryGrid.SelectedItem is not DictionaryRow row || row == current) return;
            if (Pending)
            {
                DictionaryGrid.SelectedItem = current;
                Fail("Apply or reset your draft before changing selection.");
                return;
            }
            current = row;
            ResetDraft();
        };
        DictionaryGrid.Sorting += (_, e) =>
        {
            e.Handled = true;
            if (Pending) return;
            var key = e.Column.Header!.ToString()!;
            rows.Reverse = key == rows.Sort && !rows.Reverse;
            rows.Sort = key;
            Filter(current);
        };
        DictionaryGrid.DoubleTapped += (_, e) => Expand(this, e);
        DictionaryGrid.AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.C && e.KeyModifiers == KeyModifiers.Control) Copy(this, e);
            else if (e.Key == Key.Space) Expand(this, e);
            else return;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
        Inspector.AddHandler(TextBox.TextChangedEvent, (_, _) => Changed());
        Inspector.AddHandler(ComboBox.SelectionChangedEvent, (_, _) => Changed());
        Filter();
    }

    private void Changed()
    {
        if (loading) return;
        EditNode.IsEnabled = ToggleObject.IsEnabled = Operations.IsEnabled = AppendMember.IsEnabled = !Pending;
        Search.IsEnabled = Range.IsEnabled = AddObject.IsEnabled = !Pending;
        owner.DraftChanged();
    }

    public void FocusSearch() => Dispatcher.UIThread.Post(() => { Search.Focus(); Search.SelectAll(); });

    private void Filter(DictionaryRow? preferred = null)
    {
        if (loading || Pending) return;
        loading = true;
        var matches = rows.Filter(Search.Text?.Trim() ?? "", Range.SelectedIndex);
        DictionaryGrid.ItemsSource = matches;
        current = preferred != null && matches.Contains(preferred) ? preferred : matches.FirstOrDefault();
        DictionaryGrid.SelectedItem = current;
        if (current != null) DictionaryGrid.ScrollIntoView(current, null);
        Count.Text = $"Rows  {matches.Length:N0}   /   Objects  {rows.Parents.Length:N0}   ·   {rows.Sort} {(rows.Reverse ? "↓" : "↑")}";
        loading = false;
        ResetDraft();
    }

    public void Reload(ushort index)
    {
        loading = true;
        rows = new(document) { Sort = rows.Sort, Reverse = rows.Reverse };
        var parent = rows.Parents.FirstOrDefault(r => r.Index == index);
        var child = parent?.Children.FirstOrDefault(c => c.Member == editor.Member && c.Sub > 0);
        if (parent != null) parent.Expanded = child != null;
        Range.SelectedIndex = 0;
        if (!string.IsNullOrEmpty(Search.Text)) Search.Text = "";
        creating = appending = loading = false;
        Actions.IsVisible = false;
        Filter(child ?? parent);
    }

    public void ResetDraft()
    {
        loading = true;
        EditNode.IsVisible = NodePanel.IsVisible = false;
        creating = appending = false;
        Inspector.ScrollToHome();
        editor.Destination = editor.DeleteAddress = Error.Text = "";
        ToggleObject.IsVisible = NewFields.IsVisible = Operations.IsVisible = AppendMember.IsVisible = false;
        Fields.IsVisible = Limits.IsVisible = Mapping.IsVisible = Defaults.IsVisible = Actions.IsVisible = false;
        Heading.Text = "No selection";
        Hint.Text = "Select an object or adjust the filter.";
        ToggleMembers.IsVisible = ExpandItem.IsEnabled = current?.Compound == true;
        if (current is { } row)
        {
            var i = row.Index;
            var sub = row.Sub ?? 0;
            var info = document.Describe(i, row.Sub);
            var parent = rows.Parents.First(r => r.Index == i);
            ToggleObject.IsVisible = row.Range == 2 && row.Sub == null;
            ToggleObject.Content = row.Disabled ? "Enable object" : "Disable object";
            bool manufacturer = row.Range == 2 && !row.Disabled;
            Heading.Text = row.Key + "   " + row.Name;
            Hint.Text = DictionaryRows.Ranges[row.Range] + "   /   " + row.Kind;
            ToggleMembers.Content = row.Expanded ? "Hide members" : "Show members";
            editor.Address = i.ToString("X4");
            editor.Member = sub.ToString("X2");
            editor.Kind = document.Kind(i).ToString();
            EditNode.IsVisible = manufacturer && (row.Sub == null || (sub > 0 && editor.Kind == "RECORD"));
            MovePanel.IsVisible = !row.Sub.HasValue;
            DeletePanel.IsVisible = !row.Sub.HasValue || (sub > 1 && parent.Children.Last().Sub == sub);
            Operations.IsVisible = manufacturer && (MovePanel.IsVisible || DeletePanel.IsVisible);
            AppendMember.IsVisible = manufacturer && row.Compound && row.Children.Last().Sub < 254 &&
                (editor.Kind == "RECORD" || editor.Kind == "ARRAY" &&
                    row.Children.Any(c => c.Sub == 1 && editor.Types.Contains(c.Type)));
            if (!row.Compound && row.Sub != 0 && sub <= 255 && !row.Disabled &&
                editor.Types.Contains(row.Type))
            {
                try
                {
                    original = document.ReadField(i, (byte)sub);
                    editor.Field = document.ReadField(i, (byte)sub);
                    bool full = manufacturer && editor.Accesses.Contains(original.Access) && editor.Mappings.Contains(original.Mapping);
                    Fields.IsVisible = Limits.IsVisible = Mapping.IsVisible = full;
                    FieldType.IsEnabled = editor.Kind != "ARRAY";
                    Defaults.IsVisible = Actions.IsVisible = full || document.CanEdit(i);
                }
                catch (ArgumentException) { /* Unsupported array type inherited from parent. */ }
            }
            if (!Fields.IsVisible)
                Hint.Text += row.Compound ? $"   /   {row.Children.Length} members\nDouble-click to expand." :
                    $"\n{row.Type}   ·   SDO {row.Access}   ·   PDO {row.Mapping}\n" +
                    (Defaults.IsVisible ? "" : $"Read-only   ·   {row.Value}\n") + info.Description;
            ApplyButton.Content = "Apply";
        }
        loading = false;
        Changed();
    }

    private void Reset(object? sender, RoutedEventArgs e) { ResetDraft(); Filter(current); }
    private void Add(object? sender, RoutedEventArgs e) => Begin(false);
    private void Append(object? sender, RoutedEventArgs e) => Begin(true);
    private void Begin(bool member)
    {
        if (Pending) { Fail("Apply or reset the current draft first."); return; }
        loading = true;
        Inspector.ScrollToHome();
        EditNode.IsVisible = ToggleObject.IsVisible = false;
        creating = !member;
        appending = member;
        editor.Field = new FieldSpec();
        if (member)
        {
            editor.Member = (current!.Children.Last().Sub + 1)?.ToString("X2") ?? "";
            if (editor.Kind == "ARRAY") editor.Field = new FieldSpec { Type = current.Children.First(c => c.Sub == 1).Type };
        }
        else
        {
            var occupied = document.Indices.ToHashSet();
            editor.Address = Enumerable.Range(0x2000, 0x4000).FirstOrDefault(i => !occupied.Contains((ushort)i)).ToString("X4");
            editor.Kind = "VAR";
        }
        FieldType.IsEnabled = !member || editor.Kind != "ARRAY";
        Error.Text = "";
        NewFields.IsVisible = !member;
        Fields.IsVisible = Defaults.IsVisible = Limits.IsVisible = Mapping.IsVisible = Actions.IsVisible = true;
        Operations.IsVisible = AppendMember.IsVisible = false;
        Heading.Text = member ? $"Append 0x{editor.Address}:{editor.Member}" : "New object";
        Hint.Text = member ? "Add a contiguous data member." : "Use 2000–5FFF. For arrays and records, define the first member here.";
        ApplyButton.Content = member ? "Append" : "Create object";
        loading = false;
        Changed();
        FieldName.Focus();
    }

    private bool Fail(string message)
    {
        Error.Text = message;
        Dispatcher.UIThread.Post(() => Error.BringIntoView());
        return false;
    }

    private bool Execute(ICommand command)
    {
        applied = false;
        command.Execute(null);
        return applied || Fail(editor.Status);
    }

    private void ShowNode(object? sender, RoutedEventArgs e)
    {
        if (current == null || Pending) return;
        var values = document.NodeProperties(current.Index, current.Sub);
        CountLabel.Text = values.Count;
        Storage.Text = values.Storage;
        PdoFlags.IsChecked = values.Flags;
        Srdo.SelectedItem = values.Access;
        RootProperties.IsVisible = current.Sub == null;
        AccessPanel.IsVisible = current.Sub != null || editor.Kind == "VAR";
        EditNode.IsVisible = Fields.IsVisible = Defaults.IsVisible = Mapping.IsVisible = Limits.IsVisible =
            ToggleObject.IsVisible = Operations.IsVisible = AppendMember.IsVisible = false;
        NodePanel.IsVisible = Actions.IsVisible = true;
        Changed();
    }

    public bool Commit()
    {
        if (creating) return Execute(editor.CreateCommand);
        if (appending) return Execute(editor.AppendCommand);
        if (current == null || !Pending) return true;
        if (NodePanel.IsVisible)
        {
            try
            {
                document.UpdateNodeProperties(current.Index, current.Sub, CountLabel.Text ?? "", Storage.Text ?? "",
                    PdoFlags.IsChecked == true, (AccessSRDO)Srdo.SelectedItem!);
                owner.Applied("Updated CANopenNode properties at " + current.Key);
                ResetDraft();
                return true;
            }
            catch (Exception ex) { return Fail(ex.Message); }
        }
        if (!OtherEdits && document.CanEdit(current.Index))
        {
            try
            {
                document.Edit(current.Index, editor.Field.Value);
                original.Value = editor.Field.Value;
                current.SetValue(original.Value);
                Error.Text = "";
                owner.Applied("Updated " + current.Key);
                Changed();
                return true;
            }
            catch (ArgumentException ex) { return Fail(ex.Message + " Check the range and omit decimal leading zeros."); }
        }
        return Execute(editor.UpdateCommand);
    }

    private void Apply(object? sender, RoutedEventArgs e) => Commit();
    private void ToggleEnabled(object? sender, RoutedEventArgs e)
    {
        if (current == null || Pending) return;
        try
        {
            document.SetDisabled(current.Index, !current.Disabled);
            owner.Applied("Changed enabled state at " + current.Key);
            Reload(current.Index);
        }
        catch (Exception ex) { Fail(ex.Message); }
    }

    private void CloneObject(object? sender, RoutedEventArgs e)
    {
        if (current == null || Pending) return;
        if (!ushort.TryParse(editor.Destination, System.Globalization.NumberStyles.HexNumber, null, out var dest)
            || dest < 0x2000 || dest > 0x5FFF)
        {
            Fail("Enter a destination from 2000 to 5FFF in hex.");
            return;
        }
        try
        {
            document.ApplyProfile(document, [current.Index], [dest - current.Index]);
            owner.Applied($"Cloned {current.Key} to 0x{dest:X4}");
            Reload(dest);
        }
        catch (Exception ex) { Fail(ex.Message); }
    }

    private void Move(object? sender, RoutedEventArgs e) => Execute(editor.MoveCommand);
    private void Delete(object? sender, RoutedEventArgs e) => Execute(editor.DeleteCommand);
    private void Expand(object? sender, RoutedEventArgs e)
    {
        if (current?.Compound != true || Pending) return;
        current.Expanded = !current.Expanded;
        Filter(current);
    }

    private async void Copy(object? sender, RoutedEventArgs e)
    {
        if (current == null || owner.Clipboard == null) return;
        try { await owner.Clipboard.SetTextAsync(current.CopyText); }
        catch (Exception ex) { owner.Output(ex.Message); }
    }
}
