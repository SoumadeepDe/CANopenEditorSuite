using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Linq;

namespace EDSEditorGUI2.Views;

public partial class DevicePage : UserControl, IWorkspace
{
    private readonly WorkbenchWindow owner;
    private readonly string[] labels = ["10", "20", "50", "125", "250", "500", "800", "1000", "Auto"];
    private string[] SelectedRates => Rates.Children.Cast<CheckBox>().Where(c => c.IsChecked == true)
        .Select(c => (string)c.Tag!).Concat(retained).ToArray();
    private string[] retained = [];
    private bool loading;
    public bool Pending { get; private set; }

    public DevicePage(WorkbenchWindow owner)
    {
        this.owner = owner;
        InitializeComponent();
        foreach (string label in labels)
            Rates.Children.Add(new CheckBox { Content = label, MinWidth = 92,
                Tag = label == "Auto" ? "auto-baudRate" : label + " Kbps" });
        ResetDraft();
        foreach (var box in Rates.Children.Cast<CheckBox>().Concat([Slave, Master, Boot, GuardMaster, GuardSlave]))
            box.IsCheckedChanged += (_, _) => Changed();
        foreach (var input in new[] { Product, Vendor, ProductId, VendorId, Nodes, Granularity, FileVersion, Creator, Modifier })
            input.TextChanged += (_, _) => Changed();
    }

    private void Changed()
    {
        if (loading || owner.Document == null || !IsLoaded) return;
        var settings = owner.Document.DeviceSettings();
        var guard = owner.Document.GuardSettings;
        Pending = owner.Document.FileDetails != (FileVersion.Text, Creator.Text, Modifier.Text) ||
            GuardMaster.IsChecked != guard.Master || GuardSlave.IsChecked != guard.Slave ||
            Nodes.Text != guard.Nodes.ToString() || Granularity.Text != guard.Granularity.ToString() ||
            ProductId.Text != (settings.ProductId ?? "") || VendorId.Text != (settings.VendorId ?? "") ||
            Product.Text != owner.Document.Product || Vendor.Text != settings.Vendor ||
            Slave.IsChecked != settings.Slave || Master.IsChecked != settings.Master ||
            Boot.IsChecked != settings.Boot || !SelectedRates.Order().SequenceEqual(settings.Rates.Order());
        Apply.IsEnabled = Pending;
        owner.DraftChanged();
    }

    public void Reload(ushort index) => ResetDraft();
    public void ResetDraft()
    {
        loading = true;
        var doc = owner.Document!;
        var info = doc.DeviceSettings();
        (FileVersion.Text, Creator.Text, Modifier.Text) = doc.FileDetails;
        Product.Text = doc.Product;
        Vendor.Text = info.Vendor;
        ProductId.Text = info.ProductId ?? "";
        VendorId.Text = info.VendorId ?? "";
        var guard = doc.GuardSettings;
        GuardMaster.IsChecked = guard.Master;
        GuardSlave.IsChecked = guard.Slave;
        Nodes.Text = guard.Nodes.ToString();
        Granularity.Text = guard.Granularity.ToString();
        Slave.IsChecked = info.Slave;
        Master.IsChecked = info.Master;
        Boot.IsChecked = info.Boot;
        retained = info.Rates.Except(Rates.Children.Cast<CheckBox>().Select(b => (string)b.Tag!)).ToArray();
        foreach (CheckBox box in Rates.Children) box.IsChecked = info.Rates.Contains((string)box.Tag!);
        var indices = doc.Indices.ToHashSet();
        int Pairs(int start) => indices.Count(i => i >= start && i < start + 512 && indices.Contains((ushort)(i + 512)));
        Summary.Text = $"XDD 1.1   /   Objects  {indices.Count:N0}   /   TPDO  {Pairs(0x1800)}   /   RPDO  {Pairs(0x1400)}";
        Error.Text = "";
        Pending = Apply.IsEnabled = loading = false;
    }

    public bool Commit()
    {
        try
        {
            if (!ushort.TryParse(Nodes.Text, out var nodes) || !byte.TryParse(Granularity.Text, out var granularity))
                throw new ArgumentException("Enter monitored nodes (0–127) and granularity (0–255) as integers.");
            owner.Document!.UpdateDevice(Product.Text ?? "", Vendor.Text ?? "", Slave.IsChecked == true,
                Master.IsChecked == true, Boot.IsChecked == true, SelectedRates, ProductId.Text,
                VendorId.Text, GuardMaster.IsChecked, GuardSlave.IsChecked, nodes, granularity,
                FileVersion.Text ?? "", Creator.Text ?? "", Modifier.Text ?? "");
            ResetDraft();
            owner.Applied("Updated device information");
            return true;
        }
        catch (Exception ex) { Error.Text = ex.Message; Error.BringIntoView(); return false; }
    }
    private void Reset(object? sender, RoutedEventArgs e) { ResetDraft(); owner.DraftChanged(); }
    private void ApplyDevice(object? sender, RoutedEventArgs e) => Commit();
}
