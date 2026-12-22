using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using EDSEditorGUI2.ViewModels;
using EDSEditorGUI2.Views;
using libEDSsharp;

namespace GUITests;

public sealed class DictionaryWindowTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("Dictionary Δ ").FullName;
    private readonly XddDocument doc = XddDocument.Open(Path.Combine(AppContext.BaseDirectory, "minimal_project.xdd"));
    public void Dispose() => Directory.Delete(folder, true);

    private static void Press(Window window, Button button)
    {
        Dispatcher.UIThread.RunJobs();
        Assert.True(button.IsEnabled);
        button.Focus();
        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void DeviceWindowReflectsStructuralUndoAndRedo()
    {
        var owner = new ProjectWindow(doc);
        owner.Show();
        Press(owner, owner.FindControl<Button>("DictionaryButton")!);
        var window = Assert.Single(owner.OwnedWindows.OfType<DictionaryWindow>());
        var vm = (DictionaryEditorViewModel)window.DataContext!;
        vm.Address = "2000";
        vm.Field.Name = "Output";
        vm.CreateCommand.Execute(null);
        Assert.True(doc.Dirty, vm.Status);
        window.Close();
        var list = owner.FindControl<ListBox>("Entries")!;
        Assert.Equal((ushort)0x2000, ((ProjectRow)list.SelectedItem!).Index);
        Press(owner, owner.FindControl<Button>("UndoButton")!);
        Assert.False(doc.Dirty);
        Assert.DoesNotContain((ushort)0x2000, doc.Indices);
        Press(owner, owner.FindControl<Button>("RedoButton")!);
        Assert.True(doc.Dirty);
        Assert.Equal((ushort)0x2000, ((ProjectRow)list.SelectedItem!).Index);
        Assert.True(owner.SaveTo(Path.Combine(folder, "redo.xdd")));
        owner.Close();
    }

    [AvaloniaFact]
    public void ObjectCommandsRejectOverflowAndRequireConfirmation()
    {
        var window = new DictionaryWindow(doc, 0x200A);
        window.Show();
        var editor = (DictionaryEditorViewModel)window.DataContext!;
        window.FindControl<TextBox>("FieldName")!.Text = "Setpoint";
        Press(window, window.FindControl<Button>("CreateObject")!);
        Assert.True(doc.Dirty, editor.Status);
        Assert.Equal("Setpoint", doc.Name(0x200A));
        editor.Member = "100";
        editor.DeleteAddress = "200A";
        editor.DeleteCommand.Execute(null);
        Assert.Contains((ushort)0x200A, doc.Indices);
        editor.Member = "00";
        editor.DeleteAddress = "200B";
        editor.DeleteCommand.Execute(null);
        Assert.Contains((ushort)0x200A, doc.Indices);
        editor.DeleteAddress = "200A";
        editor.DeleteCommand.Execute(null);
        Assert.DoesNotContain((ushort)0x200A, doc.Indices);
        doc.Undo();
        doc.Save(Path.Combine(folder, "copy.xdd"));
        Assert.Equal("Setpoint", XddDocument.Open(doc.Filename).Name(0x200A));
        window.Close();
    }

    [AvaloniaFact]
    public void ProfilePreviewAppliesOnlySelectedOffsets()
    {
        var window = new DictionaryWindow(doc, 0x2000);
        window.Show();
        window.FindControl<TabControl>("Sections")!.SelectedIndex = 1;
        window.OpenProfile(Path.Combine(AppContext.BaseDirectory, "Profiles", "DS301_profile.xpd"));
        var list = window.FindControl<ListBox>("Choices")!;
        var editor = (DictionaryEditorViewModel)window.DataContext!;
        Assert.True(list.ItemCount > 0, editor.Status);
        list.SelectedItem = list.Items.Cast<ProjectRow>().Single(r => r.Index == 0x1002);
        window.FindControl<TextBox>("Offsets")!.Text = "4096 4098";
        Press(window, window.FindControl<Button>("PreviewProfile")!);
        Assert.Contains("2002", editor.Status);
        Press(window, window.FindControl<Button>("Insert")!);
        Assert.True(doc.Indices.Contains((ushort)0x2002), editor.Status);
        Assert.Contains((ushort)0x2004, doc.Indices);
        doc.Save(Path.Combine(folder, "profile.xdd"));
        var loaded = DeviceOperations.OpenXdd(doc.Filename);
        Assert.True(loaded.ods[0x2002].prop.CO_disabled);
        doc.Undo();
        Assert.DoesNotContain((ushort)0x2004, doc.Indices);
        window.Close();
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void PdoViewsRejectMissingTargetAndOverCapacity(bool tx)
    {
        doc.Create(0x2000, ObjectType.VAR, new FieldSpec { Name = "Speed", Type = "UDINT", Access = "readWrite", Mapping = "optional" });
        var window = new DictionaryWindow(doc, 0x2000);
        window.Show();
        window.FindControl<TabControl>("Sections")!.SelectedIndex = tx ? 3 : 2;
        Dispatcher.UIThread.RunJobs();
        var pane = (PdoEditor)window.FindControl<TabItem>(tx ? "Transmit" : "Receive")!.Content!;
        var vm = (PdoEditorViewModel)pane.DataContext!;
        var editor = (DictionaryEditorViewModel)window.DataContext!;
        vm.Words = "0x22000020";
        Press(window, pane.FindControl<Button>("CreatePair")!);
        Assert.Contains("2200", editor.Status);
        vm.Words = "";
        Press(window, pane.FindControl<Button>("Targets")!);
        vm.Selected = vm.Choices.Single(c => c.Word == 0x20000020);
        Press(window, pane.FindControl<Button>("AddWord")!);
        Press(window, pane.FindControl<Button>("AddWord")!);
        Assert.Equal("0x20000020 0x20000020", vm.Words);
        Press(window, pane.FindControl<Button>("CreatePair")!);
        Assert.Contains("64/64", vm.Allocation);
        vm.Words += " 0x20000020";
        Press(window, pane.FindControl<Button>("UpdatePair")!);
        Assert.Contains("64", editor.Status);
        Assert.Equal("2", doc.MemberValue((ushort)(tx ? 0x1A00 : 0x1600), 0));
        window.Close();
    }
}
