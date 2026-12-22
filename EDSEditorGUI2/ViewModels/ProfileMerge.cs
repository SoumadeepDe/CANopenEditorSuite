using System.Globalization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EDSEditorGUI2.ViewModels
{
    internal static class ProfileMerge
    {
        public static void Preview(IEnumerable<ODIndexMergeStatus> rows, ObjectDictionary device, List<int> offsets)
        {
            var items = rows.ToArray();
            var used = Occupied(device);
            var columns = items.Select(_ => new List<ODIndexMergeOffsetStatus>()).ToArray();
            foreach (var offset in offsets)
            for (int i = 0; i < items.Length; i++)
            {
                long index = (long)items[i].OriginalIndex + offset;
                bool invalid = index < 1 || index > ushort.MaxValue;
                columns[i].Add(new ODIndexMergeOffsetStatus(invalid ? 0 : (int)index,
                    invalid || !used.Add((int)index)));
            }
            for (int i = 0; i < items.Length; i++) items[i].Offsets = columns[i];
        }

        private static HashSet<int> Occupied(ObjectDictionary device) =>
            device.Keys.Select(k => int.Parse(k.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? k[2..] : k,
                NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToHashSet();

        public static int Apply(IEnumerable<ODIndexMergeStatus> rows, ObjectDictionary device)
        {
            var used = Occupied(device);
            var additions = new Dictionary<string, OdObject>();
            foreach (var row in rows.Where(r => r.Insert))
            foreach (var offset in row.Offsets)
            {
                int index = offset.Index;
                if (offset.Collision || index < 1 || index > ushort.MaxValue || !used.Add(index)) continue;
                additions.Add(index.ToString("X4"), DeepCopy(row.Object));
            }
            foreach (var item in additions) device.Add(item.Key, item.Value);
            return additions.Count;
        }

        private static OdObject DeepCopy(OdObject source)
        {
            var copy = new OdObject
            {
                Disabled = source.Disabled,
                Name = source.Name,
                Alias = source.Alias,
                Description = source.Description,
                ObjectType = source.ObjectType,
                CountLabel = source.CountLabel,
                StorageGroup = source.StorageGroup,
                FlagsPDO = source.FlagsPDO,
                SubObjects = new ObservableCollection<KeyValuePair<string, OdSubObject>>()
            };

            foreach (var kvp in source.SubObjects)
            {
                copy.SubObjects.Add(new KeyValuePair<string, OdSubObject>(kvp.Key, DeepCopySub(kvp.Value)));
            }

            return copy;
        }

        private static OdSubObject DeepCopySub(OdSubObject source)
        {
            return new OdSubObject
            {
                Name = source.Name,
                Alias = source.Alias,
                DataType = source.DataType,
                Sdo = source.Sdo,
                Pdo = source.Pdo,
                Srdo = source.Srdo,
                DefaultValue = source.DefaultValue,
                ActualValue = source.ActualValue,
                LowLimit = source.LowLimit,
                HighLimit = source.HighLimit,
                StringLengthMin = source.StringLengthMin
            };
        }
    }
}
