using CommunityToolkit.Mvvm.ComponentModel;
using libEDSsharp;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace EDSEditorGUI2.ViewModels;

public partial class WorkbenchViewModel : ObservableObject
{
    public XddDocument? Document { get; private set; }
    public bool Untitled { get; private set; }
    [ObservableProperty] private string filename = "No document";
    [ObservableProperty] private string state = "";
    [ObservableProperty] private string result = "Ready";
    [ObservableProperty] private string validation = "";
    [ObservableProperty] private string log = "";
    [ObservableProperty] private bool hasDocument;
    [ObservableProperty] private bool canUndo;
    [ObservableProperty] private bool canRedo;
    [ObservableProperty] private bool canGenerate;
    [ObservableProperty] private bool pending;
    public bool Unsaved => Pending || Document?.Dirty == true || Untitled;
    public bool ReadOnly { get; private set; }

    public void Attach(XddDocument? document, bool untitled)
    {
        Document = document;
        Untitled = untitled;
        HasDocument = document != null;
        Log = "";
        Validation = HasDocument ? "Unchecked" : "";
        SavedState();
        Report(document == null ? "Ready" : untitled ? "Created starter device" : "Opened " + Filename,
            document?.Diagnostics ?? []);
    }

    public void SavedState()
    {
        Filename = Document == null ? "No document" : Path.GetFileName(Document.Filename);
        ReadOnly = !Untitled && Document != null && File.Exists(Document.Filename) &&
            (File.GetAttributes(Document.Filename) & (FileAttributes.ReadOnly | FileAttributes.ReparsePoint)) != 0;
        Refresh(false);
    }

    public void Refresh(bool draft)
    {
        Pending = draft;
        CanUndo = draft || Document?.CanUndo == true;
        CanRedo = !draft && Document?.CanRedo == true;
        CanGenerate = HasDocument && !Unsaved;
        State = !HasDocument ? "" : (draft ? "Draft" : Untitled ? "Unsaved" : Document!.Dirty ? "Modified" : "Saved")
            + (ReadOnly ? " · Read-only source" : "");
    }

    public async Task SaveAsync(string path)
    {
        var device = Document!;
        await Task.Run(() => device.Save(path));
        Untitled = false;
        SavedState();
        Report("Saved " + path);
    }

    public void Report(string summary, params string[] details)
    {
        Result = summary;
        Log = string.Join(Environment.NewLine, details.Prepend(summary).Append(Log)).TrimEnd();
    }

    public void Validate()
    {
        var issues = Document!.MappingIssues().Concat(Document.CompoundIssues()).ToArray();
        Validation = issues.Length == 0 ? "Checks passed" : $"{issues.Length} issues";
        Report(Validation + "  ·  Checked PDO pairs, active mappings and compound counts",
            issues.Concat(Document.Diagnostics).ToArray());
    }

    public async Task GenerateAsync(string folder)
    {
        if (!CanGenerate) throw new InvalidOperationException("Save the device before generating code.");
        if (File.Exists(Path.Combine(folder, "OD.h")) || File.Exists(Path.Combine(folder, "OD.c")))
            throw new IOException("OD.h or OD.c already exists. Choose a different folder to protect existing code.");
        var device = Document!;
        var warnings = await Task.Run(() => device.GenerateV4Preview(folder));
        Report("Generated CANopenNode V4 · OD.h and OD.c in " + folder, warnings);
    }
}
