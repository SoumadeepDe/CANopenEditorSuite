using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using libEDSsharp;
using System;
using System.IO;
using System.Linq;

namespace EDSEditorGUI2.Views;

public sealed class ProjectRow(XddDocument document, ushort index) : ObservableObject
{
    public ushort Index => index;
    public string Address => $"0x{index:X4}";
    public override string ToString() => Address + "  " + Name;
    public string Name => document.Name(index);
    public string Value => document.Value(index);
    public void Refresh()
    {
        OnPropertyChanged(nameof(Value));
        OnPropertyChanged(nameof(Name));
    }
}

public partial class ProjectWindow : Window
{
    private readonly XddDocument document;
    private ProjectRow[] rows;
    private ProjectRow? current;
    private bool discard;
    private bool Pending => current != null && (DefaultValue.Text ?? "") != (current.Value ?? "");

    public ProjectWindow(XddDocument document)
    {
        this.document = document;
        InitializeComponent();
        Product.Text = document.Product;
        Notice.Text = "XDD 1.1 · Use Dictionary for objects, profiles and PDOs. "
            + string.Join(" ", document.Diagnostics);
        rows = document.Indices.Select(i => new ProjectRow(document, i)).ToArray();
        Entries.ItemsSource = rows;
        Entries.SelectedItem = rows.FirstOrDefault(r => document.CanEdit(r.Index)) ?? rows.FirstOrDefault();
        Closing += (_, e) =>
        {
            if (!discard && (Pending || document.Dirty))
            {
                e.Cancel = true;
                Confirm.IsVisible = true;
            }
        };
        Refresh();
    }

    private void Refresh()
    {
        Title = (Pending || document.Dirty ? "* " : "") + Path.GetFileName(document.Filename);
        UndoButton.IsEnabled = Pending || document.CanUndo;
        RedoButton.IsEnabled = !Pending && document.CanRedo;
        ApplyButton.IsEnabled = Pending;
        DefaultValue.IsReadOnly = current == null || !document.CanEdit(current.Index);
        Hint.Text = DefaultValue.IsReadOnly ? "Read-only entry" : "Use decimal without leading zeros or 0x hexadecimal. Apply or save to accept.";
    }

    private void SelectEntry(object? sender, SelectionChangedEventArgs e)
    {
        if (Entries.SelectedItem is not ProjectRow row || current == row) return;
        if (!CommitField())
        {
            Entries.SelectedItem = current;
            return;
        }
        current = row;
        Heading.Text = row.Address + "  " + row.Name;
        Revert();
    }

    private void ValueChanged(object? sender, TextChangedEventArgs e) => Refresh();

    private bool CommitField()
    {
        if (!Pending || current == null) return true;
        try
        {
            document.Edit(current.Index, DefaultValue.Text ?? "");
            current.Refresh();
            Refresh();
            Status.Text = "";
            return true;
        }
        catch (ArgumentException ex)
        {
            Status.Text = ex.Message;
            return false;
        }
    }

    private void Apply(object? sender, RoutedEventArgs e) => CommitField();
    private void Revert(object? sender = null, RoutedEventArgs? e = null)
    {
        DefaultValue.Text = current?.Value;
        Status.Text = "";
        Refresh();
    }

    private void Undo(object? sender, RoutedEventArgs e)
    {
        if (Pending) Revert();
        else if (document.CanUndo) Reload(document.Undo());
    }

    private void Redo(object? sender, RoutedEventArgs e)
    {
        if (!Pending && document.CanRedo) Reload(document.Redo());
    }

    private void Reload(ushort index)
    {
        // Keep row identity and selection for scalar undo. Rebuild on structural changes.
        if (rows.Select(r => r.Index).SequenceEqual(document.Indices))
        {
            var selected = rows.FirstOrDefault(r => r.Index == index);
            if (selected != null)
            {
                selected.Refresh();
                Heading.Text = selected.Address + "  " + selected.Name;
                DefaultValue.Text = current?.Value;
                Entries.SelectedItem = selected;
                Entries.ScrollIntoView(selected);
                Revert();
                return;
            }
        }
        current = null;
        rows = document.Indices.Select(i => new ProjectRow(document, i)).ToArray();
        Entries.ItemsSource = rows;
        Entries.SelectedItem = rows.FirstOrDefault(r => r.Index == index) ?? rows.FirstOrDefault();
        if (Entries.SelectedItem is ProjectRow row) Entries.ScrollIntoView(row);
        else Heading.Text = "";
        Revert();
    }

    private async void EditDictionary(object? sender, RoutedEventArgs e)
    {
        if (!CommitField()) return;
        var editor = new DictionaryWindow(document, current?.Index ?? 0x2000);
        editor.Changed += Reload;
        await editor.ShowDialog(this);
    }

    public bool SaveTo(string? path)
    {
        if (path == null || !CommitField()) return false;
        try
        {
            document.Save(path);
            Refresh();
            Status.Text = "Saved " + path;
            Confirm.IsVisible = false;
            return true;
        }
        catch (Exception ex)
        {
            Status.Text = ex.Message;
            return false;
        }
    }

    private void Save(object? sender, RoutedEventArgs e) => SaveTo(document.Filename);
    private async void SaveAs(object? sender, RoutedEventArgs e)
    {
        try
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save XDD 1.1 device", DefaultExtension = "xdd",
                SuggestedFileName = Path.GetFileName(document.Filename), ShowOverwritePrompt = true
            });
            if (file != null) SaveTo(file.TryGetLocalPath() ?? throw new IOException("Choose a local file."));
        }
        catch (Exception ex) { Status.Text = ex.Message; }
    }

    private void SaveClose(object? sender, RoutedEventArgs e)
    {
        if (SaveTo(document.Filename)) Close();
    }

    private void CancelClose(object? sender, RoutedEventArgs e) => Confirm.IsVisible = false;
    private void Discard(object? sender, RoutedEventArgs e)
    {
        discard = true;
        Close();
    }
}
