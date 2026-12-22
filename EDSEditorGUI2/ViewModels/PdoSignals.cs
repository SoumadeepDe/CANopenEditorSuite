using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using libEDSsharp;
using System;
using System.Linq;

namespace EDSEditorGUI2.ViewModels;

public sealed record SignalInfo(ushort Index, byte Sub, string Name, string Type, int Bits, int Offset)
{
    public string Address => $"0x{Index:X4}";
    public string Member => Sub.ToString("X2");
    public string Label => $"{Address}:{Member}  {Name} · {Bits} bits at offset {Offset}";
}

public sealed record PairInfo(ushort Index, string Cob, string State, string Count, string Used)
{
    public string Communication => $"0x{Index:X4}";
    public string Mapping => $"0x{Index + 512:X4}";
}

public partial class PdoEditorViewModel
{
    [ObservableProperty] private SignalInfo[] signals = [];
    [ObservableProperty] private int selectedSignal = -1;
    [ObservableProperty] private string usage = "0 / 64 bits used  ·  64 free";
    [ObservableProperty] private bool existing;
    private (string, string, string, string, bool) Snapshot => (Address, Cob, Transmission, Words, ClearUnused);
    private (string, string, string, string, bool) baseline;
    public bool Pending => Snapshot != baseline || Timing != initialTiming;
    public string Title => first == 0x1800 ? "Transmit PDOs" : "Receive PDOs";

    public PairInfo[] Pairs() => document.Indices.Where(i => i >= first && i < first + 512)
        .Select(i =>
        {
            ushort map = (ushort)(i + 512);
            try
            {
                string cobId = document.MemberValue(i, 1) ?? "";
                var id = cobId.StartsWith("$NODEID+", StringComparison.Ordinal) ? cobId[8..] : cobId;
                var errors = document.InspectPdo(map, out int bits);
                string state = document.Describe(i).Disabled || document.Describe(map).Disabled ? "Disabled" :
                    !PdoAudit.TryWord(id, out var value) || errors.Count > 0 ? "Check" :
                    (value & 0x80000000) == 0 ? "Active" : "Inactive";
                return new PairInfo(i, cobId, state, document.MemberValue(map, 0), $"{bits} / 64");
            }
            catch (System.Collections.Generic.KeyNotFoundException) { return new PairInfo(i, "—", "Incomplete", "—", "—"); }
        }).ToArray();

    private void Remember()
    {
        Existing = loaded != null;
        baseline = Snapshot;
    }

    public void Start(ushort? index)
    {
        loaded = null;
        Words = Allocation = "";
        ClearUnused = false;
        Transmission = "254";
        Cob = first == 0x1800 ? "$NODEID+0xC0000180" : "$NODEID+0x80000200";
        var taken = document.Indices.ToHashSet();
        Address = (index ?? Enumerable.Range(first, 512).Select(i => (ushort)i)
            .FirstOrDefault(i => !taken.Contains(i) && !taken.Contains((ushort)(i + 512)))).ToString("X4");
        ReadTiming(null);
        if (index.HasValue) Load();
        Remember();
    }

    partial void OnWordsChanged(string value)
    {
        try
        {
            int offset = 0;
            Signals = Parse(value).Select(w =>
            {
                ushort idx = (ushort)(w >> 16);
                byte sub = (byte)(w >> 8);
                int bits = (int)(w & 255);
                string name = "Missing target", type = "—";
                try
                {
                    var f = document.Describe(idx, document.Kind(idx) == ObjectType.VAR ? null : sub);
                    name = f.Name;
                    type = f.Type;
                }
                catch (System.Collections.Generic.KeyNotFoundException) { }
                var signal = new SignalInfo(idx, sub, name, type, bits, offset);
                offset += bits;
                return signal;
            }).ToArray();
            Usage = offset > 64 ? $"{offset} bits · exceeds capacity by {offset - 64}" :
                $"{offset} / 64 bits used  ·  {64 - offset} free";
        }
        catch (ArgumentException ex) { Signals = []; Usage = ex.Message; }
        SelectedSignal = -1;
    }

    public void Reorder(int from, int to)
    {
        if (from < 0 || from >= Signals.Length || to < 0 || to >= Signals.Length) return;
        var active = Parse(Words).ToList();
        var word = active[from];
        active.RemoveAt(from);
        active.Insert(to, word);
        Replace(active.ToArray(), to);
    }

    private void Replace(uint[] active, int next)
    {
        Words = string.Join(" ", active.Select(w => $"0x{w:X8}"));
        SelectedSignal = Math.Min(next, active.Length - 1);
    }

    [RelayCommand] private void MoveUp() => Reorder(SelectedSignal, SelectedSignal - 1);
    [RelayCommand] private void MoveDown() => Reorder(SelectedSignal, SelectedSignal + 1);
    [RelayCommand] private void Remove()
    {
        if (SelectedSignal < 0 || SelectedSignal >= Signals.Length) return;
        Replace(Parse(Words).Where((_, i) => i != SelectedSignal).ToArray(), SelectedSignal);
    }
}
