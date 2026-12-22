using CommunityToolkit.Mvvm.ComponentModel;
using libEDSsharp;
using System;
using System.Globalization;
using System.Linq;

namespace EDSEditorGUI2.ViewModels;

public partial class PdoEditorViewModel
{
    [ObservableProperty] private string inhibit = "0";
    [ObservableProperty] private string timer = "0";
    [ObservableProperty] private string startValue = "0";
    [ObservableProperty] private bool hasInhibit;
    [ObservableProperty] private bool hasTimer = true;
    [ObservableProperty] private bool hasStart;
    [ObservableProperty] private string timingError = "";
    private (string Inhibit, string Timer, string Start) initialTiming;
    private (string Inhibit, string Timer, string Start) Timing => (Inhibit, Timer, StartValue);

    private bool Relative => Cob.StartsWith("$NODEID+", StringComparison.Ordinal);
    private uint? Identifier => PdoAudit.TryWord(Relative ? Cob[8..] : Cob, out uint id) ? id : null;
    public bool CanToggle => Identifier.HasValue;
    public bool Inactive
    {
        get => Identifier is uint id && (id & 0x80000000u) != 0;
        set
        {
            if (Identifier is not uint id || value == Inactive) return;
            uint updated = value ? id | 0x80000000u : id & 0x7FFFFFFFu;
            Cob = (Relative ? "$NODEID+" : "") + $"0x{updated:X8}";
        }
    }

    partial void OnCobChanged(string value)
    {
        OnPropertyChanged(nameof(CanToggle));
        OnPropertyChanged(nameof(Inactive));
    }

    private void ReadTiming(ushort? index)
    {
        TimingError = "";
        bool Available(byte sub, string type) => index == null ||
            (document.Children(index.Value).Contains((ushort)sub) &&
             document.Describe(index.Value, sub) is var field && !field.Disabled && field.Type == type);
        string Read(byte sub, bool present)
        {
            if (!present || index == null) return "0";
            string value = document.MemberValue(index.Value, sub);
            return PdoAudit.TryWord(value, out var n) ? n.ToString(CultureInfo.InvariantCulture) : value;
        }
        HasInhibit = first == 0x1800 && Available(3, "UINT");
        HasTimer = Available(5, "UINT");
        HasStart = first == 0x1800 && Available(6, "USINT");
        Inhibit = Read(3, HasInhibit);
        Timer = Read(5, HasTimer);
        StartValue = Read(6, HasStart);
        initialTiming = Timing;
    }

    private ushort? TimingValue(string text, string original, string label, int max = 65535)
    {
        // Omit untouched values, including vendor formatting and optional absent members.
        if (text == original) return null;
        if (ushort.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value <= max)
            return value;
        TimingError = $"{label} requires a decimal integer from 0 to {max}.";
        throw new ArgumentException(TimingError);
    }
}
