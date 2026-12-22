using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using libEDSsharp;
using System;
using System.Globalization;
using System.Linq;

namespace EDSEditorGUI2.ViewModels;

public sealed record MappingChoice(uint Word, string Label)
{
    public override string ToString() => Label;
}

public partial class PdoEditorViewModel : ObservableObject
{
    private readonly XddDocument document;
    private readonly ushort first;
    private ushort? loaded;
    private readonly Action<string> report;
    private readonly Action<ushort> changed;
    [ObservableProperty] private string address;
    [ObservableProperty] private string cob;
    [ObservableProperty] private string transmission = "254";
    [ObservableProperty] private string words = "";
    [ObservableProperty] private string allocation = "";
    [ObservableProperty] private bool clearUnused;
    public string Range => $"Communication index {first:X4}–{first + 511:X4} (hex)";

    public PdoEditorViewModel(XddDocument document, bool tx, Action<string> report, Action<ushort> changed)
    {
        this.document = document;
        this.report = report;
        this.changed = changed;
        first = (ushort)(tx ? 0x1800 : 0x1400);
        address = first.ToString("X4");
        ReadTiming(null);
        cob = tx ? "$NODEID+0xC0000180" : "$NODEID+0x80000200";
    }

    [ObservableProperty] private MappingChoice[] choices = [];
    [ObservableProperty] private MappingChoice? selected;

    [RelayCommand]
    private void RefreshChoices()
    {
        try
        {
            Choices = document.MappingChoices((ushort)(first + 0x200))
                .Select(pair => new MappingChoice(pair.Key, pair.Value)).ToArray();
            Selected = Choices.FirstOrDefault();
            report($"{Choices.Length} eligible entries. Select one to append or drag it onto the mapping.");
        }
        catch (Exception ex) { report(ex.Message); }
    }

    [RelayCommand]
    private void Append()
    {
        if (Selected == null) { report("Refresh and select an eligible entry first."); return; }
        try
        {
            uint[] proposed = Parse(Words).Append(Selected.Word).ToArray();
            int bits = proposed.Sum(word => (int)(word & 255));
            if (bits > 64) throw new ArgumentException($"Mapping requires {bits} bits. Remove a word to fit 64.");
            Words = string.Join(" ", proposed.Select(w => $"0x{w:X8}"));
            report($"Draft uses {bits}/64 bits. Create or update the pair to apply.");
        }
        catch (Exception ex) { report(ex.Message); }
    }

    private ushort Index()
    {
        if (!ushort.TryParse(Address, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var index) ||
            index < first || index >= first + 512)
            throw new ArgumentException(Range);
        return index;
    }

    public static uint[] Parse(string words) => words.Split(new[] { ' ', ',', '\t', '\n', '\r' },
        StringSplitOptions.RemoveEmptyEntries).Select(s => PdoAudit.TryWord(s, out uint word)
            ? word : throw new ArgumentException($"Invalid word '{s}'. Use decimal or 0x hexadecimal.")).ToArray();

    [RelayCommand]
    private void Load()
    {
        try
        {
            ushort comm = Index();
            ushort map = (ushort)(comm + 0x200);
            loaded = null;
            var issues = document.InspectPdo(map, out int bits);
            if (!document.Indices.Contains(comm) || !document.Indices.Contains(map))
                throw new ArgumentException("Missing pair. Use Create on a free address.");
            var slots = document.Children(map).Where(k => k != 0).ToArray();
            if (!PdoAudit.TryWord(document.MemberValue(map, 0), out var count) || count > 255)
                throw new ArgumentException("Invalid active count at subindex 00.");
            string Read(ushort i) => document.MemberValue(map, checked((byte)i));
            var active = string.Join(" ", slots.Where(i => i <= count).Select(Read));
            var spare = string.Join(" ", slots.Where(i => i > count).Select(i => $"{i:X2}={Read(i)}"));
            var id = document.MemberValue(comm, 1);
            string type = document.MemberValue(comm, 2);
            Cob = id;
            Transmission = PdoAudit.TryWord(type, out var numeric) ? numeric.ToString() : type;
            Words = active;
            ClearUnused = false;
            ReadTiming(comm);
            loaded = comm;
            Allocation = $"0x{map:X4} · {bits}/64 bits · {count}/{slots.Length} active · {64 - bits} bits free\nSpare slots  {spare}";
            report(string.Join(Environment.NewLine, issues));
        }
        catch (Exception ex) { Allocation = ""; report(ex.Message); }
    }

    [RelayCommand]
    private void Create() => Apply(true);

    [RelayCommand]
    private void Update() => Apply(false);

    private void Apply(bool create)
    {
        try
        {
            ushort comm = Index();
            if (!create && loaded != comm)
                throw new InvalidOperationException("Load this pair before updating its mapping.");
            if (!byte.TryParse(Transmission, NumberStyles.None, CultureInfo.InvariantCulture, out byte type))
                throw new ArgumentException("Transmission must be a decimal byte.");
            TimingError = "";
            document.ConfigurePdo(comm, Cob, type, Parse(Words), create, ClearUnused,
                TimingValue(Inhibit, initialTiming.Inhibit, "Inhibit time"),
                TimingValue(Timer, initialTiming.Timer, "Event timer"),
                (byte?)TimingValue(StartValue, initialTiming.Start, "SYNC start", 240));
            changed(comm);
            Load();
            Remember();
            report($"Applied PDO 0x{comm:X4}.");
        }
        catch (Exception ex) { report(ex.Message); }
    }
}
