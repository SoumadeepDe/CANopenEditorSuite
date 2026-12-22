using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using EDSEditorGUI2.ViewModels;
using libEDSsharp;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace EDSEditorGUI2.Views;

public interface IWorkspace
{
    bool Pending { get; }
    bool Commit();
    void ResetDraft();
    void Reload(ushort index);
}

public partial class WorkbenchWindow : Window
{
    public WorkbenchViewModel Session { get; } = new();
    public XddDocument? Document => Session.Document;
    private IWorkspace? Page => Workspace.Content as IWorkspace;
    private int section = -1;
    private bool closing, busy;
    private bool? explorerVisible;
    private bool Unsaved => Page?.Pending == true || Session.Unsaved;
    private Action? continuation;
    private double explorerWidth = 196;

    public WorkbenchWindow()
    {
        InitializeComponent();
        DataContext = Session;
        foreach (var writer in Filetypes.GetExporters().Where(w =>
            !w.Flags.HasFlag(ExporterDescriptor.ExporterFlags.MultipleNodeSupport)).OrderBy(w => w.Description))
        {
            var item = new MenuItem { Header = writer.Description + "…" };
            item.Click += (_, _) => Export(writer);
            ExportMenu.Items.Add(item);
        }
        DragDrop.SetAllowDrop(Toolbar, true);
        Toolbar.AddHandler(DragDrop.DropEvent, (_, e) =>
        {
            var files = e.Data.GetFiles()?.ToArray();
            if (files?.Length == 1 && files[0].TryGetLocalPath() is string path &&
                Path.GetExtension(path).Equals(".xdd", StringComparison.OrdinalIgnoreCase))
                OpenPath(path);
            else Output("Drop one local XDD 1.1 device on the toolbar.");
            e.Handled = true;
        });
        Session.PropertyChanged += (_, _) => Title = (Session.Unsaved ? "* " : "") +
            (Document == null ? "" : Session.Filename + "  —  ") + "CANopen Editor";
        AddHandler(KeyDownEvent, Shortcut, RoutingStrategies.Tunnel);
        Closing += (_, e) =>
        {
            if (closing) return;
            if (busy || Unsaved)
            {
                e.Cancel = true;
                if (!busy) BeforeReplace(() => { closing = true; Close(); });
            }
        };
        SizeChanged += (_, _) => ArrangePanels();
        Opened += (_, _) =>
        {
            if (Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime
                && Screens.ScreenFromWindow(this) is { } screen)
            {
                var area = screen.WorkingArea.Size.ToSize(screen.Scaling);
                Width = Math.Min(Width, area.Width);
                Height = Math.Min(Height, area.Height - 40);
            }
            OpenButton.Focus();
        };
        ArrangePanels();
    }

    private void ArrangePanels()
    {
        var left = Layout.ColumnDefinitions[0];
        if (left.ActualWidth >= 180) explorerWidth = left.ActualWidth;
        bool show = Document != null && Bounds.Width >= 830 && (explorerVisible ?? Bounds.Width >= 1260);
        Navigation.IsVisible = Divider.IsVisible = show;
        ExplorerMenu.IsEnabled = Document != null && Bounds.Width >= 830;
        left.MinWidth = show ? 184 : 0;
        left.MaxWidth = show ? Math.Min(340, Bounds.Width - 620) : 0;
        left.Width = new GridLength(show ? explorerWidth : 0);
        Layout.ColumnDefinitions[1].Width = new GridLength(show ? 3 : 0);
        Diagnostics.MaxHeight = Math.Max(72, Bounds.Height * .25);
    }

    private void Shortcut(object? sender, KeyEventArgs e)
    {
        if (busy) { e.Handled = true; return; }
        if (Confirm.IsVisible)
        {
            if (e.Key == Key.Escape) { Cancel(null, e); e.Handled = true; }
            return;
        }
        Action<object?, RoutedEventArgs>? action = (e.KeyModifiers, e.Key) switch
        {
            (KeyModifiers.Control, Key.N) => New,
            (KeyModifiers.Control, Key.O) => Open,
            (KeyModifiers.Control, Key.E) when Session.CanGenerate => (_, _) => ExportMenu.Open(),
            (KeyModifiers.Control, Key.P) when Session.CanGenerate => (_, _) =>
                Export(Filetypes.GetExporters().Single(w => w.Description == "Documentation HTML")),
            (KeyModifiers.Control, Key.S) => Save,
            (KeyModifiers.Control | KeyModifiers.Shift, Key.S) => SaveAs,
            (KeyModifiers.Control, Key.W) => CloseDevice,
            (KeyModifiers.Control, Key.Z) => Undo,
            (KeyModifiers.Control, Key.Y) => Redo,
            (KeyModifiers.Control, Key.B) => ToggleExplorer,
            (KeyModifiers.Control, Key.F) => FindObject,
            (KeyModifiers.Control, Key.D) => (_, _) => Go(1),
            (KeyModifiers.None, Key.F7) => Validate,
            (KeyModifiers.None, Key.F8) => ToggleLog,
            _ => null
        };
        if (action == null) return;
        e.Handled = true;
        action(this, e);
    }

    private void SetTheme(object? sender, RoutedEventArgs e) =>
        RequestedThemeVariant = (((MenuItem)sender!).Tag as string) switch
        {
            "Dark" => ThemeVariant.Dark, "Light" => ThemeVariant.Light, _ => ThemeVariant.Default
        };

    private void ToggleExplorer(object? sender, RoutedEventArgs e)
    {
        explorerVisible = !Navigation.IsVisible;
        ArrangePanels();
    }

    private void ToggleLog(object? sender, RoutedEventArgs e) => Diagnostics.IsVisible = !Diagnostics.IsVisible;
    public void Output(string message)
    {
        Session.Report(message);
        Diagnostics.IsVisible = true;
        OutputScroll.ScrollToHome();
    }

    private void Help(object? sender, RoutedEventArgs e) => Output(
        "Ctrl+N  New    Ctrl+O  Open    Ctrl+S  Save    Ctrl+Shift+S  Save As    Ctrl+W  Close\n" +
        "Ctrl+D  Dictionary    Ctrl+F  Find    Ctrl+Z  Undo or revert draft    Ctrl+Y  Redo    F7  Check mappings    F8  Diagnostics\n" +
        "Use Device to switch workspaces on narrow windows. Apply pending edits before switching.");
    private void About(object? sender, RoutedEventArgs e) =>
        Output("CANopen Editor Suite  ·  XDD 1.1 workstation  ·  libEDSsharp  ·  GPL-3.0  ·  CANopenNode V4");
    private void Navigate(object? sender, RoutedEventArgs e) => Go(int.Parse((string)((MenuItem)sender!).Tag!));
    public void Go(int index)
    {
        if (Document != null) Explorer.SelectedIndex = index;
    }

    private void FindObject(object? sender, RoutedEventArgs e)
    {
        Go(1);
        if (Page is DictionaryPage dictionary) dictionary.FocusSearch();
    }

    private void SelectWorkspace(object? sender, SelectionChangedEventArgs e)
    {
        int next = Explorer.SelectedIndex;
        if (Document == null || next == section || next < 0) return;
        if (Page?.Pending == true)
        {
            Explorer.SelectedIndex = section;
            Output("Apply or reset the current draft before switching workspaces.");
            return;
        }
        section = next;
        Workspace.Content = next switch
        {
            0 => new DevicePage(this),
            1 => new DictionaryPage(this),
            2 or 3 => new PdoEditor(this, next == 2),
            _ => new ProfilesPage(this)
        };
    }

    public void DraftChanged() => Session.Refresh(Page?.Pending == true);
    public void Applied(string message)
    {
        Session.Refresh(false);
        Session.Validation = "Unchecked";
        Session.Report(message);
    }

    private void Undo(object? sender, RoutedEventArgs e)
    {
        if (Page?.Pending == true) { Page.ResetDraft(); DraftChanged(); return; }
        if (Document?.CanUndo == true) { Page?.Reload(Document.Undo()); Applied("Undone"); }
    }

    private void Redo(object? sender, RoutedEventArgs e)
    {
        if (Session.CanRedo) { Page?.Reload(Document!.Redo()); Applied("Redone"); }
    }

    public void Attach(XddDocument? device, bool untitled = false)
    {
        Workspace.Content = null;
        section = -1;
        Explorer.SelectedIndex = -1;
        Session.Attach(device, untitled);
        Diagnostics.IsVisible = device?.Diagnostics.Length > 0;
        ArrangePanels();
        Go(untitled ? 0 : 1);
    }

    private void BeforeReplace(Action proceed)
    {
        if (!Unsaved) { proceed(); return; }
        continuation = proceed;
        SaveError.Text = "";
        Confirm.IsVisible = true;
        foreach (var child in Shell.Children)
            if (child != Confirm) child.IsEnabled = false;
        CancelButton.Focus();
    }

    private void Cancel(object? sender, RoutedEventArgs e)
    {
        continuation = null;
        Confirm.IsVisible = false;
        foreach (var child in Shell.Children) child.IsEnabled = true;
    }

    private void Discard(object? sender, RoutedEventArgs e)
    {
        var next = continuation;
        Cancel(sender, e);
        next?.Invoke();
    }

    private async void SaveContinue(object? sender, RoutedEventArgs e)
    {
        if (await SaveFile(false)) Discard(sender, e);
    }

    private void Quit(object? sender, RoutedEventArgs e) => Close();
    private void CloseDevice(object? sender, RoutedEventArgs e) => BeforeReplace(() => Attach(null));

    private void New(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var stream = typeof(App).Assembly.GetManifestResourceStream("Starter.xdd")!;
            var device = XddDocument.FromTemplate(stream);
            BeforeReplace(() => Attach(device, true));
        }
        catch (Exception ex) { Output(ex.Message); }
    }

    private async Task<bool> Run(string activity, Func<Task> operation)
    {
        if (busy) return false;
        busy = true;
        Shell.IsEnabled = false;
        Session.Result = activity;
        try
        {
            await operation();
            return true;
        }
        catch (Exception ex)
        {
            Output(ex.Message);
            SaveError.Text = ex.Message;
            return false;
        }
        finally { busy = false; Shell.IsEnabled = true; }
    }

    private async void Open(object? sender, RoutedEventArgs e)
    {
        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open XDD 1.1 device",
                FileTypeFilter = [new FilePickerFileType("XDD 1.1 device") { Patterns = ["*.xdd", "*.XDD"] }]
            });
            if (files.Count == 0) return;
            string path = files[0].TryGetLocalPath() ?? throw new IOException("Choose a local file.");
            OpenPath(path);
        }
        catch (Exception ex) { Output(ex.Message); }
    }

    internal void OpenPath(string path) => BeforeReplace(async () =>
        await Run("Opening " + path, async () => Attach(await Task.Run(() => XddDocument.Open(path)))));

    private async void Export(ExporterDescriptor writer)
    {
        if (!Session.CanGenerate || Document == null) return;
        try
        {
            string ext = writer.Filetypes[0];
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = $"Export {writer.Description} copy · unsupported metadata may be omitted",
                SuggestedFileName = Path.GetFileNameWithoutExtension(Session.Filename) + "-export" + ext,
                DefaultExtension = ext.TrimStart('.'),
                FileTypeChoices = [new FilePickerFileType(writer.Description) { Patterns = ["*" + ext] }]
            });
            if (file == null) return;
            var path = file.TryGetLocalPath() ?? throw new IOException("Choose a local file.");
            var device = Document;
            await Run("Exporting " + writer.Description, async () =>
            {
                var warnings = await Task.Run(() => device.ExportCopy(path, writer.Description));
                Session.Report("Exported " + path, warnings);
                Diagnostics.IsVisible = true;
            });
        }
        catch (Exception ex) { Output(ex.Message); }
    }

    private async void Save(object? sender, RoutedEventArgs e) => await SaveFile(false);
    private async void SaveAs(object? sender, RoutedEventArgs e) => await SaveFile(true);
    private async Task<bool> SaveFile(bool choose)
    {
        if (Document == null) return false;
        try
        {
            string path = Document.Filename;
            if (choose || Session.Untitled || Session.ReadOnly)
            {
                var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = "Save XDD 1.1 device", DefaultExtension = "xdd",
                    SuggestedFileName = Session.Filename, ShowOverwritePrompt = true
                });
                if (file == null) return false;
                path = file.TryGetLocalPath() ?? throw new IOException("Choose a local file.");
            }
            if (Page?.Pending == true && !Page.Commit()) { Cancel(null, new()); return false; }
            return await Run("Saving " + path, () => Session.SaveAsync(path));
        }
        catch (Exception ex) { Output(ex.Message); SaveError.Text = ex.Message; return false; }
    }

    private void Validate(object? sender, RoutedEventArgs e)
    {
        if (Document == null) return;
        if (Page?.Pending == true && !Page.Commit()) return;
        Session.Validate();
        Diagnostics.IsVisible = true;
        OutputScroll.ScrollToHome();
    }

    private async void Generate(object? sender, RoutedEventArgs e)
    {
        if (!Session.CanGenerate) return;
        try
        {
            var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
                { Title = "Generate OD.h and OD.c in a new or empty directory" });
            if (folders.Count == 0) return;
            string path = folders[0].TryGetLocalPath() ?? throw new IOException("Choose a local folder.");
            await Run("Generating CANopenNode V4…", () => Session.GenerateAsync(path));
            Diagnostics.IsVisible = true;
        }
        catch (Exception ex) { Output(ex.Message); }
    }
}
