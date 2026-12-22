using Avalonia.Interactivity;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using EDSEditorGUI2.Views;
using libEDSsharp;
using System.Diagnostics;
using System.Xml.Linq;
using Xunit.Abstractions;

namespace GUITests;

public sealed class ProjectWindowTests(ITestOutputHelper output) : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("XDD Ω ").FullName;
    private string Input => Path.Combine(AppContext.BaseDirectory, "minimal_project.xdd");
    public void Dispose() => Directory.Delete(folder, true);

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void KeyboardEditCancelSaveAndClose(bool enriched)
    {
        string input = Path.Combine(folder, "copy.xdd");
        File.Copy(Input, input);
        if (enriched) Tests.EnrichedXddFixture.Create(input);
        var expected = XDocument.Load(input);
        var doc = XddDocument.Open(input);
        var window = new ProjectWindow(doc);
        window.Show();
        var list = window.FindControl<ListBox>("Entries")!;
        var field = window.FindControl<TextBox>("DefaultValue")!;
        list.SelectedItem = list.Items.Cast<ProjectRow>().Single(r => r.Index == 0x1017);
        Assert.Equal("Default value", AutomationProperties.GetName(field));
        Assert.Equal("Object dictionary", AutomationProperties.GetName(list));
        field.Focus();
        field.SelectAll();
        window.KeyTextInput("75");
        list.Focus();
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("75", field.Text);
        Assert.False(window.SaveTo(null));
        window.Close();
        Assert.True(window.IsVisible);
        Assert.True(window.FindControl<StackPanel>("Confirm")!.IsVisible);
        string saved = Path.Combine(folder, "test ü.xdd");
        Assert.True(window.SaveTo(saved));
        window.Close();
        Assert.False(window.IsVisible);
        Assert.Equal("75", XddDocument.Open(saved).Value(0x1017));
        var parameter = expected.Descendants().Single(e => (string?)e.Attribute("uniqueID") == "UID_OBJ_1017");
        parameter.Element(parameter.Name.Namespace + "defaultValue")!.SetAttributeValue("value", "75");
        Assert.True(XNode.DeepEquals(expected, XDocument.Load(saved)));
    }

    [AvaloniaFact]
    public void InvalidInputBlocksNavigationAndUndoRestoresSavedValue()
    {
        var doc = XddDocument.Open(Input);
        var window = new ProjectWindow(doc);
        window.Show();
        var list = window.FindControl<ListBox>("Entries")!;
        var field = window.FindControl<TextBox>("DefaultValue")!;
        var row = list.Items.Cast<ProjectRow>().Single(r => r.Index == 0x1017);
        list.SelectedItem = row;
        field.Text = "010";
        list.SelectedIndex = 0;
        Dispatcher.UIThread.RunJobs();
        Assert.Same(row, list.SelectedItem);
        Assert.Equal("010", field.Text);
        Assert.False(window.SaveTo(Path.Combine(folder, "invalid.xdd")));
        Assert.Empty(Directory.GetFiles(folder));
        field.Text = "60";
        list.SelectedIndex = 0;
        Assert.True(doc.Dirty);
        list.Focus();
        window.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control);
        window.KeyReleaseQwerty(PhysicalKey.Z, RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();
        Assert.False(doc.Dirty);
        Assert.Same(row, list.SelectedItem);
        Assert.Equal("0", field.Text);
        window.Close();
    }

    private string LargeDevice()
    {
        var source = XDocument.Load(Input);
        var parameter = source.Descendants().Single(x => (string?)x.Attribute("uniqueID") == "UID_OBJ_1017");
        var entry = source.Descendants().Single(x => (string?)x.Attribute("index") == "1017");
        int count = source.Descendants().Count(x => x.Name.LocalName == "CANopenObject");
        for (int i = 0; i < 5000 - count; i++)
        {
            string index = (0x2000 + i).ToString("X4");
            var p = new XElement(parameter);
            p.SetAttributeValue("uniqueID", "UID_OBJ_" + index);
            parameter.Parent!.Add(p);
            var e = new XElement(entry);
            e.SetAttributeValue("index", index);
            e.SetAttributeValue("uniqueIDRef", "UID_OBJ_" + index);
            entry.Parent!.Add(e);
        }
        string path = Path.Combine(folder, "large.xdd");
        source.Save(path);
        return path;
    }

    [AvaloniaFact]
    public void MeasureLargeDictionary()
    {
        string path = LargeDevice();
        var watch = Stopwatch.StartNew();
        var doc = XddDocument.Open(path);
        var window = new ProjectWindow(doc);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        double startup = watch.Elapsed.TotalMilliseconds;
        var list = window.FindControl<ListBox>("Entries")!;
        Assert.Equal(5000, list.ItemCount);
        var field = window.FindControl<TextBox>("DefaultValue")!;
        var times = new List<double>();
        for (int i = 0; i < 100; i++)
        {
            watch.Restart();
            list.SelectedIndex = 10 + i * 49;
            list.ScrollIntoView(list.SelectedIndex);
            field.Text = (i + 1).ToString();
            window.FindControl<Button>("ApplyButton")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            times.Add(watch.Elapsed.TotalMilliseconds);
            Assert.Equal(field.Text, doc.Value(((ProjectRow)list.SelectedItem!).Index));
        }
        times.Sort();
        output.WriteLine($"Open/show {startup:F1} ms, selection+scroll+edit p95 {times[94]:F2} ms, RSS {Environment.WorkingSet / 1048576} MiB, scale {window.RenderScaling}");
        while (doc.CanUndo) doc.Undo();
        field.Text = doc.Value(((ProjectRow)list.SelectedItem!).Index);
        window.Close();
    }

    [AvaloniaFact]
    public void MeasureWorkbenchDictionary()
    {
        string path = LargeDevice();
        var watch = Stopwatch.StartNew();
        var doc = XddDocument.Open(path);
        double parse = watch.Elapsed.TotalMilliseconds;
        var window = new WorkbenchWindow { Width = 1280, Height = 720 };
        double shell = watch.Elapsed.TotalMilliseconds;
        window.Attach(doc);
        double attach = watch.Elapsed.TotalMilliseconds;
        window.Show();
        Dispatcher.UIThread.RunJobs();
        double startup = watch.Elapsed.TotalMilliseconds;
        var page = (DictionaryPage)window.FindControl<ContentControl>("Workspace")!.Content!;
        var grid = page.FindControl<DataGrid>("DictionaryGrid")!;
        var entries = grid.ItemsSource.Cast<EDSEditorGUI2.ViewModels.DictionaryRow>().ToArray();
        Assert.Equal(5000, entries.Length);
        var field = page.FindControl<TextBox>("DefaultValue")!;
        var apply = page.FindControl<Button>("ApplyButton")!;
        var times = new List<double>();
        var frames = new List<double>();
        for (int i = 0; i < 100; i++)
        {
            watch.Restart();
            var row = entries[10 + i * 49];
            grid.SelectedItem = row;
            grid.ScrollIntoView(row, null);
            field.Text = (i + 1).ToString();
            apply.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            times.Add(watch.Elapsed.TotalMilliseconds);
            Assert.Equal((i + 1).ToString(), doc.Value(row.Index));
            using var frame = window.CaptureRenderedFrame();
            frames.Add(watch.Elapsed.TotalMilliseconds);
            Assert.NotNull(frame);
        }
        times.Sort();
        frames.Sort();
        output.WriteLine($"Parse {parse:F1} ms, shell {shell - parse:F1} ms, attach {attach - shell:F1} ms, show {startup - attach:F1} ms");
        output.WriteLine($"Workbench open/show {startup:F1} ms, selection+scroll+edit p95 {times[94]:F2} ms, with frame {frames[94]:F2} ms, RSS {Environment.WorkingSet / 1048576} MiB, scale {window.RenderScaling}");
        window.Attach(null);
        window.Close();
    }
}
