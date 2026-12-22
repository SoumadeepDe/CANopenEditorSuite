using CommunityToolkit.Mvvm.ComponentModel;
using libEDSsharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EDSEditorGUI2.ViewModels;

public sealed class DictionaryRow : ObservableObject
{
    public ushort Index { get; }
    public ushort? Sub { get; }
    public string Address => Sub.HasValue ? "" : (Compound ? (Expanded ? "− " : "+ ") : "   ") + $"0x{Index:X4}";
    public string Member => Sub?.ToString("X2") ?? "";
    public string Name { get; }
    public string Kind { get; }
    public string Type { get; }
    public string Access { get; }
    public string Mapping { get; }
    public string Value { get; private set; }
    public bool Disabled { get; }
    public bool Expanded { get; set; }
    public bool Compound => Children.Length > 0;
    public DictionaryRow[] Children { get; } = [];
    public int Range => Index switch { >= 0x1000 and < 0x2000 => 1, >= 0x2000 and < 0x6000 => 2, >= 0x6000 and < 0xA000 => 3, _ => 4 };
    public string Key => $"0x{Index:X4}" + (Sub == null ? "" : $":{Member}");
    public string CopyText => string.Join("\t", Key, Name, Kind, Type, Access, Value, Mapping);

    public DictionaryRow(XddDocument document, ushort index, ushort? sub = null)
    {
        Index = index;
        Sub = sub;
        var info = document.Describe(index, sub);
        Disabled = info.Disabled;
        Name = info.Name + (Disabled ? " (disabled)" : "");
        Kind = sub.HasValue ? "Member" : document.Kind(index).ToString();
        if (!sub.HasValue && Kind != "VAR")
            Children = document.Children(index).Select(n => new DictionaryRow(document, index, n)).ToArray();
        Type = Compound || info.Type == "UNKNOWN" ? "—" : info.Type;
        Access = Compound || info.Access == "UNKNOWN" ? "—" : info.Access;
        Mapping = Compound ? "—" : info.Mapping;
        Value = Compound ? "" : info.Value ?? "";
    }

    public void SetValue(string value)
    {
        Value = value;
        OnPropertyChanged(nameof(Value));
    }
}

public sealed class DictionaryRows(XddDocument document)
{
    public static string[] Ranges { get; } = ["All objects", "Communication", "Manufacturer", "Device profile", "Other"];
    public DictionaryRow[] Parents { get; } = document.Indices.Select(i => new DictionaryRow(document, i)).ToArray();
    public string Sort { get; set; } = "Index";
    public bool Reverse { get; set; }
    public DictionaryRow[] Filter(string query, int range)
    {
        IEnumerable<DictionaryRow> parents = Parents;
        if (range > 0) parents = parents.Where(r => r.Range == range);
        if (Sort != "Index")
            parents = parents.OrderBy(r => Sort switch
            {
                "Name" => r.Name, "Object" => r.Kind, "Type" => r.Type, "SDO" => r.Access,
                "Default" => r.Value, _ => r.Mapping
            }, StringComparer.OrdinalIgnoreCase);
        if (Reverse) parents = parents.Reverse();
        bool Match(DictionaryRow row) => row.Key.Contains(query, StringComparison.OrdinalIgnoreCase)
            || row.Name.Contains(query, StringComparison.OrdinalIgnoreCase);
        var visible = new List<DictionaryRow>();
        foreach (var row in parents)
        {
            bool search = query.Length > 0;
            if (search && !Match(row) && !row.Children.Any(Match)) continue;
            visible.Add(row);
            if (row.Expanded || search) visible.AddRange(row.Children);
        }
        return visible.ToArray();
    }
}
