using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using EDSEditorGUI2.ViewModels;
using System;
using System.Linq;

namespace EDSEditorGUI2.Views;

public partial class PdoEditor : UserControl, IWorkspace
{
    private const string Format = "application/x-canopen-editor-mapping";
    private readonly WorkbenchWindow? owner;
    private PdoEditorViewModel Model => (PdoEditorViewModel)DataContext!;
    private Point? start;
    private object? dragged;
    private bool loading, success;
    private PairInfo? current;
    public bool Pending => Model.Pending;

    public PdoEditor()
    {
        InitializeComponent();
        foreach (var control in new Control[] { Eligible, Mapped })
        {
            control.AddHandler(PointerPressedEvent, (_, e) =>
            {
                start = e.GetCurrentPoint(control).Properties.IsLeftButtonPressed ? e.GetPosition(control) : null;
                dragged = (e.Source as Control)?.DataContext;
            }, RoutingStrategies.Tunnel);
            control.AddHandler(PointerMovedEvent, BeginDrag, RoutingStrategies.Tunnel);
        }
        Mapped.AddHandler(DragDrop.DragOverEvent, (_, e) =>
        {
            e.DragEffects = e.Data.Get(Format) switch
            {
                MappingChoice => DragDropEffects.Copy, SignalInfo => DragDropEffects.Move, _ => DragDropEffects.None
            };
            e.Handled = true;
        });
        Mapped.AddHandler(DragDrop.DropEvent, (_, e) =>
        {
            if ((e.Source as Visual)?.FindAncestorOfType<DataGridRow>()?.DataContext is SignalInfo target)
                Drop(e.Data.Get(Format), Array.IndexOf(Model.Signals, target));
            else Drop(e.Data.Get(Format), Model.Signals.Length);
            e.Handled = true;
        });
        Eligible.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) { Model.AppendCommand.Execute(null); e.Handled = true; }
        };
        Mapped.AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Delete) Model.RemoveCommand.Execute(null);
            else if (e.KeyModifiers == KeyModifiers.Alt && e.Key == Key.Up) Model.MoveUpCommand.Execute(null);
            else if (e.KeyModifiers == KeyModifiers.Alt && e.Key == Key.Down) Model.MoveDownCommand.Execute(null);
            else return;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
    }

    public PdoEditor(WorkbenchWindow owner, bool tx) : this()
    {
        this.owner = owner;
        DataContext = new PdoEditorViewModel(owner.Document!, tx, Report, index =>
        {
            success = true;
            owner.Applied($"Applied PDO 0x{index:X4}");
            SelectPair(index);
        });
        MappingPanels.ColumnDefinitions[0].MinWidth = 292;
        MappingPanels.ColumnDefinitions[2].MinWidth = 205;
        SizeChanged += (_, _) =>
        {
            MappingPanels.ColumnDefinitions[2].Width = new GridLength(Bounds.Width < 850 ? 235 : 320);
            Mapped.MaxHeight = Eligible.MaxHeight = Math.Clamp(Bounds.Height - 458, 160, 294);
        };
        Model.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Model.Signals)) DrawPayload();
            if (!loading) owner.DraftChanged();
            UpdateButtons();
        };
        Pairs.SelectionChanged += (_, _) =>
        {
            if (loading || Pairs.SelectedItem is not PairInfo pair || current == pair) return;
            if (Pending)
            {
                Pairs.SelectedItem = current;
                Feedback.Text = "Apply or reset the draft before selecting another pair.";
                return;
            }
            current = pair;
            ResetDraft();
        };
        Reload(0);
    }

    private void UpdateButtons()
    {
        int position = Model.SelectedSignal;
        Up.IsEnabled = position > 0;
        Down.IsEnabled = position >= 0 && position + 1 < Model.Signals.Length;
        Remove.IsEnabled = position >= 0;
        AddWord.IsEnabled = Model.Selected != null;
    }

    private void Report(string message)
    {
        if (message.StartsWith("Applied") || message.StartsWith("Draft") || message.Contains("eligible entries"))
        {
            Feedback.Text = "";
            owner!.Session.Result = message;
        }
        else Feedback.Text = message;
    }

    public void Reload(ushort index)
    {
        Model.RefreshChoicesCommand.Execute(null);
        SelectPair(index);
    }

    private void SelectPair(ushort index)
    {
        loading = true;
        var pairs = Model.Pairs();
        Pairs.ItemsSource = pairs;
        current = pairs.FirstOrDefault(p => p.Index == index) ?? pairs.FirstOrDefault();
        Pairs.SelectedItem = current;
        Pairs.IsVisible = NewPair.IsVisible = pairs.Length > 0;
        NoPairs.IsVisible = pairs.Length == 0;
        ResetDraft();
    }

    public void ResetDraft()
    {
        loading = true;
        Feedback.Text = "";
        Model.Start(current?.Index);
        UpdateButtons();
        DrawPayload();
        loading = false;
        owner?.DraftChanged();
    }

    public bool Commit()
    {
        success = false;
        (Model.Existing ? Model.UpdateCommand : Model.CreateCommand).Execute(null);
        return success;
    }

    private void NewPdo(object? sender, RoutedEventArgs e)
    {
        if (Pending) { Feedback.Text = "Apply or reset your draft first."; return; }
        current = null;
        Pairs.SelectedItem = null;
        ResetDraft();
    }
    private void Reset(object? sender, RoutedEventArgs e) => ResetDraft();

    private void DrawPayload()
    {
        Payload.Children.Clear();
        Payload.ColumnDefinitions.Clear();
        // Exactly 64 equal tracks keep the byte ruler independent of label widths.
        for (int bit = 0; bit < 64; bit++) Payload.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        int n = 0;
        foreach (var signal in Model.Signals)
        {
            if (signal.Offset >= 64 || signal.Bits < 1) continue;
            var block = new Border { ClipToBounds = true, Margin = new Thickness(0, 0, 1, 0) };
            block.Bind(Border.BackgroundProperty, block.GetResourceObservable(new[] { "Accent", "Signal", "SignalAlt" }[n++ % 3]));
            var label = new TextBlock
            {
                Text = signal.Name, TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center,
                Margin = new Thickness(3, 0)
            };
            label.Bind(TextBlock.ForegroundProperty, label.GetResourceObservable("OnAccent"));
            if (signal.Bits >= 6) block.Child = label;
            AutomationProperties.SetName(block, signal.Label);
            ToolTip.SetTip(block, signal.Label);
            Grid.SetColumn(block, signal.Offset);
            Grid.SetColumnSpan(block, Math.Min(signal.Bits, 64 - signal.Offset));
            Payload.Children.Add(block);
        }
        for (int i = 8; i < 64; i += 8)
        {
            var tick = new Border { Width = 1, HorizontalAlignment = HorizontalAlignment.Left, Opacity = .8, Height = 7, VerticalAlignment = VerticalAlignment.Top, IsHitTestVisible = false };
            tick.Bind(Border.BackgroundProperty, tick.GetResourceObservable("Line"));
            Grid.SetColumn(tick, i);
            Payload.Children.Add(tick);
        }
    }

    public void Drop(object? item, int position)
    {
        if (item is MappingChoice choice && Model.Choices.Contains(choice))
        {
            Model.Selected = choice;
            int count = Model.Signals.Length;
            Model.AppendCommand.Execute(null);
            if (Model.Signals.Length == count + 1) Model.Reorder(count, position);
        }
        if (item is SignalInfo signal)
            Model.Reorder(Array.IndexOf(Model.Signals, signal), Math.Min(position, Model.Signals.Length - 1));
    }

    private async void BeginDrag(object? sender, PointerEventArgs e)
    {
        if (sender is not Control source || start is not Point point || dragged is not (MappingChoice or SignalInfo) ||
            !e.GetCurrentPoint(source).Properties.IsLeftButtonPressed || ((Vector)(e.GetPosition(source) - point)).Length < 6) return;
        start = null;
        var data = new DataObject();
        data.Set(Format, dragged);
        await DragDrop.DoDragDrop(e, data, dragged is SignalInfo ? DragDropEffects.Move : DragDropEffects.Copy);
    }
}
