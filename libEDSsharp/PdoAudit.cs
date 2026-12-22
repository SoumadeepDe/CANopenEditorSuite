using System;
using System.Collections.Generic;
using System.Globalization;

namespace libEDSsharp
{
    /// <summary>Classic PDO active-slot decoding shared by inspection and command validation.</summary>
    public static class PdoAudit
    {
        /// <summary>Accept decimal or explicitly hexadecimal mapping values.</summary>
        public static bool TryWord(string text, out uint word)
        {
            word = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            text = text.Trim();
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return uint.TryParse(text.Substring(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out word);
            return uint.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out word);
        }

        /// <summary>Check a proposed sequence before the PDO exists.</summary>
        public static List<string> Check(EDSsharp device, ushort mappingIndex, IEnumerable<uint> activeWords, out int bits)
        {
            bits = 0;
            var errors = new List<string>();
            if (device == null) { errors.Add("device is null"); return errors; }
            if (!IsClassic(mappingIndex)) { errors.Add($"0x{mappingIndex:X4}: not a classic PDO index"); return errors; }
            string dir = mappingIndex < 0x1800 ? "RPDO" : "TPDO";
            int slot = 0;
            foreach (uint w in activeWords)
            {
                if (++slot > 255) { errors.Add($"{dir} 0x{mappingIndex:X4}: too many slots"); break; }
                ushort idx = (ushort)(w >> 16);
                ushort sub = (ushort)((w >> 8) & 0xFF);
                int sz = (int)(w & 0xFF);
                if (sz == 0)
                { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: size 0 for 0x{idx:X4},0x{sub:X2}"); continue; }
                bits += sz;
                if (bits > 64 && bits - sz <= 64)
                    errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: aggregate {bits} > 64 bits");
                if (device.dummy_ods.TryGetValue(idx, out var dummy))
                {
                    if (sub != 0 || dummy.Sizeofdatatype() != sz)
                        errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: invalid dummy width or subindex");
                    continue;
                }
                if (!device.ods.TryGetValue(idx, out ODentry od))
                { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: missing OD 0x{idx:X4},0x{sub:X2}"); continue; }
                if (od.prop.CO_disabled)
                { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: disabled 0x{idx:X4},0x{sub:X2}"); continue; }
                ODentry target;
                if (od.objecttype == ObjectType.VAR)
                {
                    if (sub != 0) { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: VAR sub must be 0, got 0x{sub:X2}"); continue; }
                    target = od;
                }
                else
                {
                    if (!od.subobjects.TryGetValue(sub, out target))
                    { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: sub 0x{sub:X2} not in 0x{idx:X4}"); continue; }
                    if (target.prop.CO_disabled)
                    { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: child disabled 0x{idx:X4},0x{sub:X2}"); continue; }
                }
                var access = target.accesstype;
                if (access == EDSsharp.AccessType.UNKNOWN && od.objecttype == ObjectType.ARRAY)
                    access = od.accesstype;
                if (access == EDSsharp.AccessType.UNKNOWN ||
                    (dir == "RPDO" && (access == EDSsharp.AccessType.ro || access == EDSsharp.AccessType.@const)) ||
                    (dir == "TPDO" && access == EDSsharp.AccessType.wo))
                { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: incompatible access at 0x{idx:X4},0x{sub:X2}"); continue; }
                AccessPDO ap = target.AccessPDO();
                if (ap == AccessPDO.no)
                { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: not mappable 0x{idx:X4},0x{sub:X2}"); continue; }
                if (dir == "RPDO" && ap == AccessPDO.t)
                { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: TPDO-only 0x{idx:X4},0x{sub:X2}"); continue; }
                if (dir == "TPDO" && ap == AccessPDO.r)
                { errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: RPDO-only 0x{idx:X4},0x{sub:X2}"); continue; }
                int expected = target.Sizeofdatatype();
                if (expected != sz)
                    errors.Add($"{dir} 0x{mappingIndex:X4},{slot}: size {sz} != {expected} for 0x{idx:X4},0x{sub:X2}");
            }
            return errors;
        }

        /// <summary>Validate stored active entries without interpreting spare slots.</summary>
        public static List<string> Inspect(EDSsharp device, ushort mappingIndex, out int bits)
        {
            return Decode(device, mappingIndex, out bits, out _);
        }

        internal static List<string> Decode(EDSsharp device, ushort mappingIndex, out int bits, out List<uint> words)
        {
            words = new List<uint>();
            bits = 0;
            var errors = new List<string>();
            string address = $"0x{mappingIndex:X4}";
            if (!IsClassic(mappingIndex) || !device.ods.TryGetValue(mappingIndex, out var mapping))
                return new List<string> { address + ": missing PDO mapping record" };
            if (mapping.prop.CO_disabled) return errors;
            if (!mapping.subobjects.TryGetValue(0, out var counter) ||
                !TryWord(counter.defaultvalue, out uint count) || count > 255)
                return new List<string> { address + ":00 invalid active count (0–255)" };
            for (ushort key = 1; key <= count; key++)
            {
                if (!mapping.subobjects.TryGetValue(key, out var slot) || slot.prop.CO_disabled ||
                    !TryWord(slot.defaultvalue, out uint word))
                {
                    errors.Add($"{address}:{key:X2} missing, disabled or invalid active word");
                    word = 0;
                }
                words.Add(word);
            }
            errors.AddRange(Check(device, mappingIndex, words, out bits));
            return errors;
        }

        internal static bool IsClassic(ushort idx) =>
            (idx >= 0x1600 && idx <= 0x17FF) || (idx >= 0x1A00 && idx <= 0x1BFF);
    }
}
