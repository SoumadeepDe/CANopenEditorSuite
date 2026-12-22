using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using EDSEditorGUI2.ViewModels;
using libEDSsharp;
using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace EDSEditorGUI2.Views;

public partial class DictionaryWindow : Window
{
    private readonly XddDocument document;
    private readonly DictionaryEditorViewModel editor;
    private XddDocument? profile;
    private readonly string profiles = Path.Combine(AppContext.BaseDirectory, "Profiles");
    private (ushort[] Selection, int[] Offsets)? plan;
    public event Action<ushort>? Changed;

    public DictionaryWindow(XddDocument document, ushort index)
    {
        this.document = document;
        InitializeComponent();
        Choices.SelectionChanged += (_, _) => ResetPreview();
        Offsets.TextChanged += (_, _) => ResetPreview();
        DataContext = editor = new DictionaryEditorViewModel(document) { Address = index.ToString("X4") };
        editor.Changed += Notify;
        Receive.Content = Pane(false);
        Transmit.Content = Pane(true);
        if (Directory.Exists(profiles))
        {
            Bundled.ItemsSource = Directory.GetFiles(profiles, "*.xpd").Select(Path.GetFileName).OrderBy(s => s).ToArray();
            Bundled.SelectedIndex = 0;
        }
        if (index >= 0x2000 && index <= 0x5FFF && document.Indices.Contains(index)) editor.LoadCommand.Execute(null);
    }

    private PdoEditor Pane(bool tx) => new()
    {
        DataContext = new PdoEditorViewModel(document, tx, message => editor.Status = message, Notify)
    };

    private void Notify(ushort address)
    {
        ResetPreview();
        Changed?.Invoke(address);
    }

    private void Done(object? sender, RoutedEventArgs e) => Close();

    private void LoadBundled(object? sender, RoutedEventArgs e)
    {
        if (Bundled.SelectedItem is string file) OpenProfile(Path.Combine(profiles, file));
    }

    private async void Browse(object? sender, RoutedEventArgs e)
    {
        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Choose XDD 1.1 profile",
                FileTypeFilter = [new FilePickerFileType("Device profile") { Patterns = ["*.xpd", "*.xdd"] }]
            });
            if (files.Count > 0) OpenProfile(files[0].TryGetLocalPath() ?? throw new IOException("Choose a local file."));
        }
        catch (Exception ex) { editor.Status = ex.Message; }
    }

    public void OpenProfile(string path)
    {
        ResetPreview();
        Choices.ItemsSource = null;
        profile = null;
        ProfileName.Text = "";
        try
        {
            profile = XddDocument.Open(path);
            ProfileName.Text = Path.GetFileName(path);
            Choices.ItemsSource = profile.Indices.Select(i => new ProjectRow(profile, i)).ToArray();
            editor.Status = string.Join(" ", profile.Diagnostics);
        }
        catch (Exception ex) { editor.Status = ex.Message; }
    }


    private void ResetPreview()
    {
        plan = null;
        if (Insert != null) Insert.IsEnabled = false;
    }

    private void Preview(object? sender, RoutedEventArgs e)
    {
        ResetPreview();
        try
        {
            if (profile == null) throw new InvalidOperationException("Load a profile first.");
            var selection = Choices.SelectedItems!.Cast<ProjectRow>().Select(r => r.Index).ToArray();
            var offsets = (Offsets.Text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.Parse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture)).ToArray();
            var preview = document.PlanProfile(profile, selection, offsets);
            editor.Status = string.Join("   ", preview.Select(p => $"{p.Value:X4} → {p.Key:X4}"));
            plan = (selection, offsets);
            Insert.IsEnabled = true;
        }
        catch (Exception ex) { editor.Status = ex.Message; }
    }

    private void InsertProfile(object? sender, RoutedEventArgs e)
    {
        if (profile == null || plan is not { } preview) return;
        try
        {
            document.ApplyProfile(profile, preview.Selection, preview.Offsets);
            Notify((ushort)(preview.Selection[0] + preview.Offsets[0]));
            editor.Status = "Profile applied. Use Undo in the device window to reverse the insertion.";
        }
        catch (Exception ex) { editor.Status = ex.Message; }
    }
}
