using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using EDSEditorGUI2.ViewModels;
using EDSEditorGUI2.Views;
using libEDSsharp;

namespace GUITests;

public sealed class WorkbenchTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("Workbench Ω ").FullName;
    private static string Input => Path.Combine(AppContext.BaseDirectory, "minimal_project.xdd");
    private readonly WorkbenchWindow window = new() { Width = 1280, Height = 720 };
    private Control Page => (Control)window.FindControl<ContentControl>("Workspace")!.Content!;
    private T Get<T>(string name) where T : Control => window.FindControl<T>(name) ?? Page.FindControl<T>(name)!;
    private static void Drain() => Dispatcher.UIThread.RunJobs();

    public void Dispose()
    {
        window.Attach(null);
        window.Close();
        Directory.Delete(folder, true);
    }

    private void Click(string name)
    {
        var button = Get<Button>(name);
        Assert.True(button.IsEffectivelyEnabled, name);
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Drain();
    }

    private void KeyStroke(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.Control)
    {
        window.KeyPressQwerty(key, modifiers);
        window.KeyReleaseQwerty(key, modifiers);
        Drain();
    }

    private void Capture(string name, double scale = 1)
    {
        Drain();
        using var first = window.CaptureRenderedFrame();
        Drain();
        using var frame = window.CaptureRenderedFrame();
        Assert.NotNull(frame);
        string? directory = Environment.GetEnvironmentVariable("CANOPEN_SCREENSHOTS");
        if (string.IsNullOrEmpty(directory)) return;
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, name + ".png");
        if (scale == 1) frame.Save(path);
        else
        {
            using var target = new RenderTargetBitmap(PixelSize.FromSize(window.ClientSize, scale),
                new Vector(96 * scale, 96 * scale));
            target.Render(window);
            target.Save(path);
        }
    }

    private XddDocument Device()
    {
        var doc = XddDocument.Open(Input);
        doc.UpdateDevice("AX-24 servo drive", "Northline Motion", true, false, false,
            ["125 Kbps", "250 Kbps", "500 Kbps", "1000 Kbps"]);
        string[] names = ["Shaft speed", "Motor current", "Status flags", "Temperature", "Target position", "Control word", "Operating mode", "Travel limits"];
        string[] types = ["UINT", "UINT", "USINT", "USINT", "UDINT", "UINT", "USINT", "UINT"];
        for (int i = 0; i < names.Length; i++)
            doc.Create((ushort)(0x2000 + i), i == 7 ? ObjectType.RECORD : ObjectType.VAR,
                new FieldSpec { Name = names[i], Type = types[i], Mapping = "optional", Access = "readWrite",
                    Value = i == 0 ? "1200" : "0", Description = i == 0 ? "Encoder speed in revolutions per minute" : "" });
        doc.ConfigurePdo(0x1800, "$NODEID+0x180", 254, [0x20000010, 0x20010010, 0x20020008, 0x20030008], true);
        doc.ConfigurePdo(0x1801, "0x80000280", 255, [0x20040020], true);
        doc.ConfigurePdo(0x1400, "0x200", 1, [0x20040020, 0x20050010, 0x20060008], true);
        doc.Save(Path.Combine(folder, "AX-24.xdd"));
        return XddDocument.Open(doc.Filename);
    }

    [AvaloniaFact]
    public void NodeInspector()
    {
        var doc = Device();
        window.Show();
        window.Attach(doc);
        window.Go(1);
        Drain();
        var grid = Get<DataGrid>("DictionaryGrid");
        grid.SelectedItem = grid.ItemsSource.Cast<DictionaryRow>().Single(r => r.Index == 0x2000);
        Drain();
        Click("EditNode");
        Get<TextBox>("Storage").Text = "EEPROM";
        Get<TextBox>("CountLabel").Text = "SENSOR";
        Get<CheckBox>("PdoFlags").IsChecked = true;
        Get<ComboBox>("Srdo").SelectedItem = AccessSRDO.tx;
        Drain();
        Capture("node-properties");
        Click("ApplyButton");
        Assert.Equal(("SENSOR", "EEPROM", true, AccessSRDO.tx), doc.NodeProperties(0x2000, null));
        doc.Save(doc.Filename);
        Assert.Equal(doc.NodeProperties(0x2000, null), XddDocument.Open(doc.Filename).NodeProperties(0x2000, null));
        Assert.Equal("1200", doc.Value(0x2000));
    }

    [AvaloniaFact]
    public void RenderPopulatedWorkspaces()
    {
        window.RequestedThemeVariant = ThemeVariant.Light;
        window.Show();
        Capture("empty-1280");
        window.Attach(Device());
        Drain();
        window.Go(0);
        Capture("device");
        window.Go(1);
        Drain();
        var grid = Get<DataGrid>("DictionaryGrid");
        grid.SelectedItem = grid.ItemsSource.Cast<DictionaryRow>().Single(r => r.Index == 0x2000);
        grid.ScrollIntoView(grid.SelectedItem, null);
        Capture("dictionary-1280");
        Get<TextBox>("DefaultValue").Text = "70000";
        Drain();
        Click("ApplyButton");
        Capture("validation");
        Assert.NotEmpty(Get<TextBlock>("Error").Text!);
        KeyStroke(PhysicalKey.Z);
        window.Go(2);
        Capture("tpdo");
        window.RequestedThemeVariant = ThemeVariant.Dark;
        window.Go(3);
        Capture("rpdo-dark");
        window.Go(4);
        Drain();
        var list = Get<ListBox>("Choices");
        Click("SelectVisible");
        Assert.Equal(list.Items.Count, list.SelectedItems!.Count);
        Click("ClearChoices");
        Assert.Empty(list.SelectedItems);
        list.SelectedItem = list.Items.Cast<ProjectRow>().Single(r => r.Index == 0x1002);
        Get<TextBox>("Offsets").Text = "4352 4368";
        Drain();
        Click("PreviewButton");
        Capture("profiles-dark");
        Assert.True(Get<Button>("Insert").IsEnabled, Get<TextBlock>("Error").Text);
        window.Width = 1920;
        window.Height = 1080;
        window.Go(1);
        Drain();
        grid = Get<DataGrid>("DictionaryGrid");
        grid.SelectedItem = grid.ItemsSource.Cast<DictionaryRow>().Single(r => r.Index == 0x2000);
        Capture("properties-1920-dark");
        Click("ValidateButton");
        Capture("diagnostics-dark");
        KeyStroke(PhysicalKey.F8, RawInputModifiers.None);
        window.RequestedThemeVariant = ThemeVariant.Light;
        foreach (var (width, height, scale) in new[] { (1366,768,1d), (1024,576,1.25), (1280,720,1.5), (1280,720,2d), (640,360,2d) })
        {
            window.Width = width;
            window.Height = height;
            Capture($"dictionary-{width}-x{scale * 100}", scale);
        }
    }

    [AvaloniaFact]
    public void NewNavigationAndKeyboardFocus()
    {
        window.Show();
        Drain();
        Assert.Null(window.Document);
        Assert.False(Get<Button>("SaveButton").IsEnabled);
        Click("NewButton");
        Assert.NotNull(window.Document);
        Assert.IsType<DevicePage>(Page);
        KeyStroke(PhysicalKey.D);
        Assert.IsType<DictionaryPage>(Page);
        KeyStroke(PhysicalKey.F);
        Assert.True(Get<TextBox>("Search").IsFocused);
        Get<TextBox>("Search").Text = "not-present";
        Drain();
        Assert.Empty(Get<DataGrid>("DictionaryGrid").ItemsSource.Cast<DictionaryRow>());
        Assert.False(Get<StackPanel>("Fields").IsVisible);
        window.Close();
        Assert.True(window.IsVisible);
        Assert.True(Get<Border>("Confirm").IsVisible);
        KeyStroke(PhysicalKey.Escape, RawInputModifiers.None);
        Assert.False(Get<Border>("Confirm").IsVisible);
    }

    [AvaloniaFact]
    public async Task DraftProtectionHistoryAndGeneration()
    {
        window.Show();
        Click("NewButton");
        Get<TextBox>("Product").Text = "AX-24";
        Get<TextBox>("Vendor").Text = "Northline";
        Get<CheckBox>("Slave").IsChecked = true;
        Drain();
        Assert.True(window.Session.Pending);
        window.Go(1);
        Assert.IsType<DevicePage>(Page);
        Click("Apply");
        Assert.Equal("AX-24", window.Document!.Product);
        window.Go(1);
        Drain();
        Click("AddObject");
        Get<TextBox>("FieldName").Text = "Sensor";
        Drain();
        Click("ApplyButton");
        Assert.Equal("Sensor", window.Document.Name(0x2000));
        Assert.Equal("Sensor", Get<TextBox>("FieldName").Text);
        Get<TextBox>("DefaultValue").Text = "30";
        Drain();
        Click("ApplyButton");
        Assert.Equal("30", window.Document.Value(0x2000));
        KeyStroke(PhysicalKey.Z);
        Assert.Equal("0", window.Document.Value(0x2000));
        KeyStroke(PhysicalKey.Y);
        Assert.Equal("30", window.Document.Value(0x2000));
        Assert.False(window.Session.CanGenerate);
        string path = Path.Combine(folder, "saved.xdd");
        await window.Session.SaveAsync(path);
        var loaded = XddDocument.Open(path);
        Assert.Equal("Northline", loaded.DeviceSettings().Vendor);
        Assert.True(loaded.DeviceSettings().Slave);
        Assert.Equal("30", loaded.Value(0x2000));
        await window.Session.GenerateAsync(folder);
        Assert.True(File.Exists(Path.Combine(folder, "OD.c")));
        Assert.True(File.Exists(Path.Combine(folder, "OD.h")));
        await Assert.ThrowsAsync<IOException>(() => window.Session.GenerateAsync(folder));
        File.AppendAllText(path, " ");
        await Assert.ThrowsAsync<IOException>(() => window.Session.SaveAsync(path));
    }

    [AvaloniaTheory]
    [InlineData(2)]
    [InlineData(3)]
    public void SignalOrderingAndCapacity(int direction)
    {
        window.Show();
        window.Attach(Device());
        window.Go(direction);
        Drain();
        var pane = Assert.IsType<PdoEditor>(Page);
        var vm = (PdoEditorViewModel)pane.DataContext!;
        var first = vm.Signals[0];
        var second = vm.Signals[1];
        pane.Drop(first, 1);
        Assert.Equal(first.Index, vm.Signals[1].Index);
        Assert.Equal(second.Bits, vm.Signals[1].Offset);
        pane.Drop(vm.Choices.Single(c => c.Word == 0x20040020), 0);
        Assert.Contains("64", Get<TextBlock>("Feedback").Text);
        var table = Get<DataGrid>("Mapped");
        table.SelectedIndex = 1;
        table.Focus();
        KeyStroke(PhysicalKey.ArrowUp, RawInputModifiers.Alt);
        Assert.Equal(first.Index, vm.Signals[0].Index);
        table.SelectedIndex = 0;
        KeyStroke(PhysicalKey.Delete, RawInputModifiers.None);
        Assert.Equal(second.Index, vm.Signals[0].Index);
        pane.Drop(vm.Choices.Single(c => c.Word == 0x20060008), 0);
        Assert.Equal(0x2006, vm.Signals[0].Index);
        Assert.True(pane.Commit(), Get<TextBlock>("Feedback").Text);
        Assert.True(window.Document!.Dirty);
        Assert.False(pane.Pending);
        KeyStroke(PhysicalKey.Z);
        Assert.False(window.Document.Dirty);
        Assert.Equal(first.Index, vm.Signals[0].Index);
    }

    [AvaloniaFact]
    public void ProfileCollisionAndStaleConfirmation()
    {
        window.Show();
        window.Attach(XddDocument.Open(Input));
        window.Go(4);
        Drain();
        var list = Get<ListBox>("Choices");
        Click("SelectVisible");
        Assert.Equal(list.Items.Count, list.SelectedItems!.Count);
        Click("ClearChoices");
        Assert.Empty(list.SelectedItems);
        list.SelectedItem = list.Items.Cast<ProjectRow>().Single(r => r.Index == 0x1002);
        var offsets = Get<TextBox>("Offsets");
        offsets.Text = "1";
        Drain();
        Click("PreviewButton");
        Assert.Contains("1003", Get<TextBlock>("Error").Text);
        Assert.False(Get<Button>("Insert").IsEnabled);
        offsets.Text = "4096";
        Drain();
        Click("PreviewButton");
        Assert.True(Get<Button>("Insert").IsEnabled);
        offsets.Text = "4100";
        Drain();
        Assert.False(Get<Button>("Insert").IsEnabled);
        Click("PreviewButton");
        Click("Insert");
        Assert.Contains((ushort)0x2006, window.Document!.Indices);
        Click("UndoButton");
        Assert.False(window.Document.Dirty);
    }

    [AvaloniaFact]
    public void ThemeResourcesAndGroupedSearch()
    {
        window.Show();
        window.Attach(Device());
        Drain();
        foreach (var theme in new[] { ThemeVariant.Light, ThemeVariant.Dark, ThemeVariant.Default })
        {
            window.RequestedThemeVariant = theme;
            Drain();
            foreach (var name in new[] { "Surface", "Ink", "Accent", "Line", "Danger", "Muted", "Tint" })
                Assert.True(window.TryFindResource(name, window.ActualThemeVariant, out var value) && value is Avalonia.Media.IBrush, name);
        }
        var rows = new DictionaryRows(window.Document!) { Sort = "Name", Reverse = true };
        var group = rows.Filter("2007:01", 2);
        Assert.Equal(new ushort?[] { null, 0, 1 }, group.Select(r => r.Sub));
        Get<TextBox>("Search").Text = "2007:01";
        Drain();
        Get<DataGrid>("DictionaryGrid").SelectedIndex = 1;
        Assert.False(Get<WrapPanel>("Actions").IsVisible);
        Assert.False(Get<DockPanel>("DeletePanel").IsVisible);
    }

    [AvaloniaFact]
    public void MetadataSurvivesUndoAndPreservesExtensions()
    {
        var path = Path.Combine(folder, "retained.xdd");
        var xml = System.Xml.Linq.XDocument.Load(Input);
        xml.Descendants("baudRate").Single().Add(new System.Xml.Linq.XElement("supportedBaudRate",
            new System.Xml.Linq.XAttribute("value", "100 Kbps")));
        xml.Descendants("CANopenMasterFeatures").Single().SetAttributeValue("vendorFlag", "retained");
        xml.Save(path);
        var doc = XddDocument.Open(path);
        window.Show();
        window.Attach(doc);
        window.Go(0);
        Drain();
        Get<TextBox>("Product").Text = "";
        Drain();
        Click("Apply");
        Assert.False(doc.Dirty);
        Assert.Contains("product", Get<TextBlock>("Error").Text);
        Get<TextBox>("Product").Text = "Bench";
        Get<CheckBox>("Master").IsChecked = true;
        Get<CheckBox>("Boot").IsChecked = true;
        Drain();
        Click("Apply");
        Assert.Equal("Bench", doc.Product);
        Assert.True(doc.DeviceSettings().Boot);
        Assert.True(doc.DeviceSettings().Master);
        KeyStroke(PhysicalKey.Z);
        Assert.False(doc.Dirty);
        KeyStroke(PhysicalKey.Y);
        doc.Save(path);
        Assert.Contains("100 Kbps", XddDocument.Open(path).DeviceSettings().Rates);
        Assert.Contains("vendorFlag=\"retained\"", File.ReadAllText(path));
    }

    [AvaloniaFact]
    public void ReplacingAnInvalidDraftCanBeCancelled()
    {
        var doc = Device();
        window.Show();
        window.Attach(doc);
        Drain();
        Get<DataGrid>("DictionaryGrid").SelectedItem = Get<DataGrid>("DictionaryGrid")
            .ItemsSource.Cast<DictionaryRow>().Single(r => r.Index == 0x2000);
        Get<TextBox>("DefaultValue").Text = "010";
        Drain();
        KeyStroke(PhysicalKey.N);
        Assert.True(Get<Border>("Confirm").IsVisible);
        Assert.False(Get<Button>("NewButton").IsEffectivelyEnabled);
        KeyStroke(PhysicalKey.Escape, RawInputModifiers.None);
        KeyStroke(PhysicalKey.S);
        Assert.Same(doc, window.Document);
        Assert.False(doc.Dirty);
        Assert.Equal("010", Get<TextBox>("DefaultValue").Text);
        Assert.True(Get<TextBlock>("Error").IsVisible);
        KeyStroke(PhysicalKey.Z);
        Assert.Equal("1200", Get<TextBox>("DefaultValue").Text);
    }

    [AvaloniaTheory]
    [InlineData(2)]
    [InlineData(3)]
    public void TimingEditor(int direction)
    {
        var input = Environment.GetEnvironmentVariable("CANOPEN_DEVICE_TEST") ??
            Path.Combine(AppContext.BaseDirectory, "Profiles", "DS301_profile.xpd");
        var doc = XddDocument.Open(input);
        var source = File.ReadAllBytes(input);
        window.Show();
        window.Attach(doc);
        window.Go(direction);
        Drain();
        var pane = Assert.IsType<PdoEditor>(Page);
        var vm = (PdoEditorViewModel)pane.DataContext!;
        ushort index = direction == 2 ? (ushort)0x1800 : (ushort)0x1400;
        Assert.Equal(direction == 2, vm.HasInhibit);
        Assert.Equal(direction == 2, vm.HasStart);
        Assert.True(vm.HasTimer);
        var cob = vm.Cob;
        var flag = Get<CheckBox>("InactiveFlag");
        bool inactive = vm.Inactive;
        flag.IsChecked = !inactive;
        Drain();
        Assert.NotEqual(inactive, vm.Inactive);
        Assert.Equal(cob.StartsWith("$NODEID+"), vm.Cob.StartsWith("$NODEID+"));
        vm.Cob = cob;
        Drain();
        Assert.Equal(inactive, flag.IsChecked);
        Get<TextBox>("TimerInput").Text = "65536";
        Drain();
        Assert.False(pane.Commit());
        Assert.False(doc.Dirty);
        Assert.Contains("65535", Get<TextBlock>("Feedback").Text);
        Capture($"invalid-timing-{direction}");
        Get<TextBox>("TimerInput").Text = "5678";
        if (direction == 2)
        {
            Get<TextBox>("InhibitInput").Text = "1234";
            Get<TextBox>("StartValueInput").Text = "123";
        }
        Drain();
        Assert.True(pane.Pending);
        Assert.True(pane.Commit(), Get<TextBlock>("Feedback").Text);
        Assert.Equal("5678", doc.MemberValue(index, 5));
        Assert.False(pane.Pending);
        var copy = Path.Combine(folder,"roundtrip.xdd");
        doc.Save(copy);
        var reopened = XddDocument.Open(copy);
        Assert.Equal("5678", reopened.MemberValue(index, 5));
        if (direction == 2)
        {
            Assert.Equal("1234", reopened.MemberValue(index, 3));
            Assert.Equal("123", reopened.MemberValue(index, 6));
        }
        var communication = reopened.Children(index).Select(sub => reopened.MemberValue(index, (byte)sub)).ToArray();
        reopened.Edit(0x1017, "51");
        reopened.Save(copy);
        reopened = XddDocument.Open(copy);
        Assert.Equal(communication, reopened.Children(index).Select(sub => reopened.MemberValue(index, (byte)sub)));
        window.Attach(reopened);
        window.Go(direction);
        Drain();
        Assert.Equal("5678", Get<TextBox>("TimerInput").Text);
        window.RequestedThemeVariant = direction == 2 ? ThemeVariant.Light : ThemeVariant.Dark;
        Capture($"existing-{direction}");
        reopened.GenerateV4Preview(folder);
        string code = File.ReadAllText(Path.Combine(folder, "OD.c")).ToUpperInvariant();
        Assert.Contains("0X162E", code);
        if (direction == 2)
        {
            Assert.Contains("0X04D2", code);
            Assert.Contains("0X7B", code);
        }
        Assert.Equal(source, File.ReadAllBytes(input));
    }

    [AvaloniaFact]
    public void OlderReceiveRecordHasNoTimer()
    {
        var doc = XddDocument.Open(Path.Combine(AppContext.BaseDirectory,"Profiles","DS301_profile_old.xpd"));
        window.Show();
        window.Attach(doc);
        window.Go(3);
        Drain();
        Assert.False(((PdoEditorViewModel)Page.DataContext!).HasTimer);
    }
}
