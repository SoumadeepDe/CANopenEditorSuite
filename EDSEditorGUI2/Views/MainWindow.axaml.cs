using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using DialogHostAvalonia;
using EDSEditorGUI2.Mapper;
using EDSEditorGUI2.ViewModels;
using libEDSsharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace EDSEditorGUI2.Views;

public partial class MainWindow : Window
{
    readonly FilePickerFileType xpd = new("CANopen XPD 1.1")
    {
        Patterns = ["*.xpd"]
    };
    readonly FilePickerFileType xdd = new("CANopen XDD 1.0/1.1")
    {
        Patterns = ["*.xdd"]
    };
    readonly FilePickerFileType xdc = new("CANopen XDC 1.1")
    {
        Patterns = ["*.xdc"]
    };

    public MainWindow()
    {
        InitializeComponent();
        LoadProfileList();
    }
    private void Quit(object? sender, RoutedEventArgs e) => Close();

    private async void OpenProject(object? sender, RoutedEventArgs e)
    {
        OpenError.Text = "";
        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open XDD 1.1 device",
                FileTypeFilter = [new FilePickerFileType("XDD device") { Patterns = ["*.xdd", "*.XDD"] }]
            });
            if (files.Count == 0) return;
            var path = files[0].TryGetLocalPath() ?? throw new IOException("Choose a local file.");
            await new ProjectWindow(XddDocument.Open(path)).ShowDialog(this);
        }
        catch (Exception ex) { OpenError.Text = ex.Message; }
    }

    private void LoadProfileList()
    {
        // load default profiles from the install directory
        // load user profiles from the My Documents\.edseditor\profiles\ folder
        // Personal is my documents in windows and ~ in mono

        try
        {
            List<string> profilelist = [.. Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Profiles"))];
            string homepath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), ".edseditor");
            homepath = Path.Combine(homepath, "profiles");

            if (Directory.Exists(homepath))
            {
                profilelist.AddRange(Directory.GetFiles(homepath));
            }

            List<MenuItem> newMenuItems = [];

            newMenuItems.Add(new MenuItem { Header = "Open Profile File...", Tag = "opendialog" });
            foreach (string file in profilelist)
            {
                string ext = Path.GetExtension(file).ToLower();
                if (ext == ".xpd" || ext == ".xdd")
                {
                    newMenuItems.Add(new MenuItem { Header = Path.GetFileName(file), Tag = file });
                }
            }

            foreach (var i in newMenuItems)
            {
                i.Click += OnProfileMenuClick;
                profileMenu.Items.Add(i);
            }

        }
        catch (Exception e)
        {
            Debug.WriteLine($"Loading profiles has failed for the following reason : {e}");
        }
    }
    /// <summary>
    /// Combines different filepicker entrie into one
    /// </summary>
    /// <param name="name">the name of the new filepicker</param>
    /// <param name="types">list of filepicker</param>
    /// <returns>a combination of all filepicker types</returns>
    private static FilePickerFileType CombineFilePickerType(string name, List<FilePickerFileType> types)
    {
        List<string> patterns = [];

        foreach (var t in types)
        {
            if (t.Patterns is not null)
            {
                foreach (var p in t.Patterns)
                {
                    patterns.Add(p);
                }
            }
        }

        return new FilePickerFileType(name) { Patterns = patterns };
    }

    /// <summary>
    /// Eventhandler for any of the profile submenues
    /// </summary>
    /// <param name="sender">event trigger object</param>
    /// <param name="args">event arguments</param>
    /// <exception cref="Exception">On logical errors that sould not happend</exception>
    private async void OnProfileMenuClick(object? sender, RoutedEventArgs args)
    {
        var s = (MenuItem)sender!;
        string filePath;

        if (s.Tag is string fileSource)
        {
            if (fileSource == "opendialog")
            {
                // Get top level from the current control. Alternatively, you can use Window reference instead.
                var topLevel = TopLevel.GetTopLevel(this) ?? throw new Exception("Internal GUI error");

                // Start async operation to open the dialog.
                var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Open Text File",
                    AllowMultiple = false,
                    FileTypeFilter = [CombineFilePickerType("All supported files", [xpd, xdd, xdc]), xpd, xdd, xdc]
                });

                if (files.Count >= 1)
                {
                    filePath = files[0].Path.ToString();
                }
                else
                {
                    return;
                }
            }
            else
            {
                filePath = fileSource;
            }
            try
            {
                var eds = XddLoader.Load(filePath);
                // The legacy projection stores VAR data directly on ODentry.
                // Supply subindex 00 on this disposable profile copy for GUI2.
                foreach (var obj in eds.ods.Values)
                    if (obj.objecttype == ObjectType.VAR && obj.subobjects.Count == 0)
                        obj.addsubobject(0, obj.Clone());
                var proto = MappingEDS.MapToProtobuffer(eds);
                var viewModel = ProtobufferViewModelMapper.MapFromProtobuffer(proto);

                if (DataContext is MainWindowViewModel dc && dc.SelectedDevice != null)
                {
                    dc.InitMergeStatus(viewModel, [0]);
                    await DialogHost.Show(Resources["InsertObjectsDialog"]!, "RootDialogHost", OnDialogClosing);
                }
            }
            catch (Exception ex) { OpenError.Text = ex.Message; }
        }
    }
    /// <summary>
    /// Event handler for the offset textbox in the profile import dialog
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public void OnOffsetTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (DataContext is MainWindowViewModel dc && null != InsertObjects_Offsets.Text)
        {
            // look for "words" containing numbers
            string pattern = @"\b\d+\b";
            List<int> offsets = [];
            bool valid = !InsertObjects_Offsets.Text.Contains('-');

            foreach (Match match in Regex.Matches(InsertObjects_Offsets.Text, pattern,
                                    RegexOptions.None,
                                    TimeSpan.FromSeconds(1)))
            {
                valid &= int.TryParse(match.Value, out int result);
                offsets.Add(result);
            }

            dc.UpdateMergeStatus(offsets);
            InsertObjects_Insert.IsEnabled = valid && offsets.Count > 0;
            if (!valid)
                foreach (var row in dc.MergeStatus)
                    foreach (var cell in row.Offsets) cell.Collision = true;

            int columnsNeeded = 2 + offsets.Count;
            while (grid.Columns.Count != columnsNeeded)
            {
                // need to add or remove columns
                if (grid.Columns.Count > columnsNeeded)
                {
                    grid.Columns.RemoveAt(grid.Columns.Count - 1);
                }
                else
                {
                    int offset = offsets[grid.Columns.Count - 2];
                    int index = grid.Columns.Count - 2;
                    var cellTemplate = new FuncDataTemplate<ODIndexMergeStatus>((item, scope) =>
                    {
                        var textBlock = new TextBlock
                        {
                            [!TextBlock.TextProperty] = new Binding($"Offsets[{index}].Index") { StringFormat = @"0x{0:x}" },
                            [!TextBlock.ForegroundProperty] = new Binding($"Offsets[{index}].Collision") { Converter = new Converter.BrushConverter() },
                        };
                        return textBlock;
                    });
                    DataGridTemplateColumn colOffset = new()
                    {
                        CellTemplate = cellTemplate,
                        Header = $"Offset {offset}",
                        IsReadOnly = true,
                    };
                    grid.Columns.Add(colOffset);
                }
            }
            // Update column headers
            for (var i = 0; i < offsets.Count; i++)
            {
                int offset = offsets[i];
                if (grid.Columns[2 + i].Header.ToString() != $"Offset {offset}")
                {
                    grid.Columns[2 + i].Header = $"Offset {offset}";
                    grid.Columns[2 + i].Width = DataGridLength.Auto;
                }
            }
        }
    }
    /// <summary>
    /// Called when insert objects dialog is closed
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnDialogClosing(object? sender, DialogClosingEventArgs e)
    {
        if (DataContext is MainWindowViewModel dc)
        {
            if (e.Parameter is not null && (string)e.Parameter == "insert" && dc.SelectedDevice != null)
            {
                if (InsertObjects_Insert.IsEnabled)
                    ProfileMerge.Apply(dc.MergeStatus, dc.SelectedDevice.Objects);
            }
            dc.MergeStatus.Clear();
            InsertObjects_Offsets.Text = "0";
        }
    }
}