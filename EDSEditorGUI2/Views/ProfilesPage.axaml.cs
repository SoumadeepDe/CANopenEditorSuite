using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using libEDSsharp;
using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace EDSEditorGUI2.Views;

public partial class ProfilesPage : UserControl, IWorkspace
{
    private readonly WorkbenchWindow owner;
    private XddDocument? profile;
    private (ushort[] Selection, int[] Offsets)? plan;
    private record Source(string Path)
    {
        public override string ToString() => System.IO.Path.GetFileName(Path);
    }

    public ProfilesPage(WorkbenchWindow owner)
    {
        this.owner = owner;
        InitializeComponent();
        Choices.SelectionChanged += (_, _) => ResetDraft();
        Offsets.TextChanged += (_, _) => ResetDraft();
        Search.TextChanged += (_, _) => Filter();
        try
        {
            string[] dirs = [Path.Combine(AppContext.BaseDirectory, "Profiles"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), ".edseditor", "profiles")];
            Library.ItemsSource = dirs.Where(Directory.Exists).SelectMany(d => Directory.GetFiles(d))
                .Where(f => Path.GetExtension(f).ToLowerInvariant() is ".xpd" or ".xdd")
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase).Select(f => new Source(f)).ToArray();
            Library.SelectionChanged += (_, _) => LoadProfile(null, new RoutedEventArgs());
            Library.SelectedIndex = 0;
        }
        catch (Exception ex) { Error.Text = ex.Message; }
    }

    private void LoadProfile(object? sender, RoutedEventArgs e)
    {
        if (Library.SelectedItem is Source source) OpenProfile(source.Path);
    }

    private async void Browse(object? sender, RoutedEventArgs e)
    {
        try
        {
            var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Choose XPD or XDD 1.1 profile",
                FileTypeFilter = [new FilePickerFileType("Device profile") { Patterns = ["*.xpd", "*.xdd"] }]
            });
            if (files.Count > 0) OpenProfile(files[0].TryGetLocalPath() ?? throw new IOException("Choose a local file."));
        }
        catch (Exception ex) { Error.Text = ex.Message; }
    }

    public void OpenProfile(string path)
    {
        try
        {
            profile = XddDocument.Open(path);
            ProfileTitle.Text = Path.GetFileName(path);
            Search.Text = "";
            Filter();
            owner.Session.Report("Loaded " + ProfileTitle.Text, profile.Diagnostics);
        }
        catch (Exception ex)
        {
            profile = null;
            ProfileTitle.Text = "Unable to load profile";
            Filter();
            Error.Text = ex.Message;
        }
    }

    private void SelectAllVisible(object? sender, RoutedEventArgs e) => Choices.SelectAll();
    private void ClearSelection(object? sender, RoutedEventArgs e) => Choices.UnselectAll();

    private void Filter()
    {
        ResetDraft();
        Choices.ItemsSource = profile?.Indices.Select(i => new ProjectRow(profile, i))
            .Where(r => r.ToString().Contains(Search.Text?.Trim() ?? "", StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    public bool Pending => false;
    public bool Commit() => true;
    public void Reload(ushort index) => ResetDraft();
    public void ResetDraft()
    {
        plan = null;
        Error.Text = Plan.Text = Summary.Text = "";
        Insert.IsEnabled = false;
    }

    private void Preview(object? sender, RoutedEventArgs e)
    {
        ResetDraft();
        try
        {
            if (profile == null) throw new InvalidOperationException("Load a profile first.");
            var selection = Choices.SelectedItems!.Cast<ProjectRow>().Select(r => r.Index).ToArray();
            var offsets = (Offsets.Text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int n)
                    ? n : throw new ArgumentException($"Invalid offset '{s}'. Use decimal integers.")).ToArray();
            var preview = owner.Document!.PlanProfile(profile, selection, offsets);
            Summary.Text = $"Objects to add  {preview.Count} · source → destination";
            Plan.Text = string.Join(Environment.NewLine, preview.Select(p =>
                $"0x{p.Value:X4}  →  0x{p.Key:X4}     {profile.Name(p.Value)}" +
                (profile.Describe(p.Value).Disabled ? "  (disabled)" : "")));
            plan = (selection, offsets);
            Insert.IsEnabled = true;
        }
        catch (Exception ex) { Error.Text = ex.Message; }
    }

    private void InsertProfile(object? sender, RoutedEventArgs e)
    {
        if (profile == null || plan is not { } preview) return;
        try
        {
            owner.Document!.ApplyProfile(profile, preview.Selection, preview.Offsets);
            owner.Applied("Inserted " + ProfileTitle.Text + " · " + Summary.Text);
            ResetDraft();
            Summary.Text = "Insertion complete. Use Undo to reverse it.";
        }
        catch (Exception ex) { ResetDraft(); Error.Text = ex.Message; }
    }
}
