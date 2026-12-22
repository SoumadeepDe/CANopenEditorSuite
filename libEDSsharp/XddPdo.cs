using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace libEDSsharp
{
    public sealed partial class XddDocument
    {
        private static bool IsPdo(ushort index) => index >= 0x1400 && index < 0x1C00;

        /// <summary>Read an actual subindex default without exposing the editing model.</summary>
        public string MemberValue(ushort index, byte member) => model.ods[index].subobjects[member].defaultvalue;

        /// <summary>Validate the stored mapping and report the total active width.</summary>
        public List<string> InspectPdo(ushort mapping, out int bits) => PdoAudit.Inspect(model, mapping, out bits);

        /// <summary>List individual eligible words for one direction. The complete sequence is checked on apply.</summary>
        public IEnumerable<KeyValuePair<uint, string>> MappingChoices(ushort mapping)
        {
            if (!PdoAudit.IsClassic(mapping)) throw new ArgumentException("Invalid mapping index.");
            foreach (var pair in model.ods.Where(p => !p.Value.prop.CO_disabled && p.Key >= 0x1000 && !IsPdo(p.Key)))
            {
                var parent = pair.Value;
                IEnumerable<KeyValuePair<ushort, ODentry>> entries = parent.subobjects;
                if (parent.objecttype == ObjectType.VAR)
                    entries = new[] { new KeyValuePair<ushort, ODentry>(0, parent) };
                foreach (var member in entries)
                {
                    var field = member.Value;
                    if (field.prop.CO_disabled || field.AccessPDO() == AccessPDO.no || member.Key > 255) continue;
                    int width = field.Sizeofdatatype();
                    if (width < 1 || width > 64) continue;
                    uint word = ((uint)pair.Key << 16) | ((uint)member.Key << 8) | (uint)width;
                    if (PdoAudit.Check(model, mapping, new[] { word }, out _).Count == 0)
                        yield return new KeyValuePair<uint, string>(word,
                            $"{pair.Key:X4}:{member.Key:X2}   {field.parameter_name}   ·   {width} bits");
                }
            }
        }

        /// <summary>Create or update a classic PDO pair. Addresses are communication indices.</summary>
        public void ConfigurePdo(ushort communication, string cobId, byte transmission, IEnumerable<uint> active,
            bool create = false, bool clearUnused = false,
            ushort? inhibit = null, ushort? timer = null, byte? start = null)
        {
            if (!IsPdo(communication) || PdoAudit.IsClassic(communication))
                throw new ArgumentException("Use RPDO 1400–15FF or TPDO 1800–19FF.");
            ushort mapping = (ushort)(communication + 0x200);
            bool tx = communication >= 0x1800;
            if (!tx && (inhibit.HasValue || start.HasValue))
                throw new ArgumentException("Inhibit time and SYNC start are TPDO parameters.");
            if (start > 240) throw new ArgumentException("SYNC start must be 0–240.");
            if (transmission > 240 && transmission < 254)
                throw new ArgumentException("Use transmission type 0–240, 254 or 255.");
            const string formula = "$NODEID+";
            bool relative = cobId.StartsWith(formula, StringComparison.Ordinal);
            string literal = relative ? cobId.Substring(formula.Length) : cobId;
            if (!PdoAudit.TryWord(literal, out uint cob) || (cob & (tx ? 0x3FFFF800u : 0x7FFFF800u)) != 0 ||
                (cob & 2047) == 0 || (relative && (cob & 2047) + 127 > 2047))
                throw new ArgumentException("Use an 11-bit nonzero COB-ID, optional $NODEID+, disable bit 31 and TPDO bit 30 only.");
            foreach (var pair in model.ods.Where(p => IsPdo(p.Key) && !PdoAudit.IsClassic(p.Key) &&
                p.Key != communication && !p.Value.prop.CO_disabled))
            {
                if (!pair.Value.subobjects.TryGetValue(1, out var other)) continue;
                string value = other.defaultvalue ?? "";
                bool sameBase = value.StartsWith(formula, StringComparison.Ordinal);
                if (sameBase == relative && PdoAudit.TryWord(sameBase ? value.Substring(formula.Length) : value, out uint id) &&
                    ((id | cob) & 0x80000000) == 0 && (id & 2047) == (cob & 2047))
                    throw new ArgumentException($"COB-ID in use at 0x{pair.Key:X4}.");
            }
            var words = active.Take(256).ToArray();
            var errors = PdoAudit.Check(model, mapping, words, out _);
            if (errors.Count != 0) throw new ArgumentException(string.Join(Environment.NewLine, errors));
            if (words.Any(w => (w >> 16) < 0x1000 || IsPdo((ushort)(w >> 16))))
                throw new ArgumentException("Use a device variable or member outside the PDO records.");
            var tree = new XDocument(xml);
            if (create)
            {
                if (model.ods.ContainsKey(communication) || model.ods.ContainsKey(mapping))
                    throw new ArgumentException("PDO addresses already occupied. Load the pair to edit.");
                var templates = NewPdo(communication);
                CopyObject(templates, tree, communication, communication);
                CopyObject(templates, tree, mapping, mapping);
            }
            else if (!model.ods.TryGetValue(communication, out var config) || config.prop.CO_disabled ||
                !model.ods.TryGetValue(mapping, out var mapEntry) || mapEntry.prop.CO_disabled ||
                config.objecttype != ObjectType.RECORD || mapEntry.objecttype != ObjectType.RECORD)
                throw new ArgumentException("Load an enabled PDO record pair or create a new pair.");

            if (!create)
            {
                CheckPdoField(communication, 1, DataType.UNSIGNED32, cob);
                CheckPdoField(communication, 2, DataType.UNSIGNED8, transmission);
                CheckPdoField(mapping, 0, DataType.UNSIGNED8, (uint)words.Length);
                for (ushort i = 1; i <= words.Length; i++)
                    CheckPdoField(mapping, i, DataType.UNSIGNED32, words[i - 1]);
                if (clearUnused)
                    foreach (var spare in model.ods[mapping].subobjects.Keys.Where(k => k > words.Length))
                        CheckPdoField(mapping, spare, DataType.UNSIGNED32, 0);
            }

            var comm = ObjectAt(tree, communication);
            var map = ObjectAt(tree, mapping);
            // Optional communication members are sparse. Never synthesize missing members on update.
            void Timing(ushort sub, uint? value, DataType dataType)
            {
                if (!value.HasValue) return;
                if (!create) CheckPdoField(communication, sub, dataType, value.Value);
                SetDefault(Child(comm, sub), value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
            Timing(3, inhibit, DataType.UNSIGNED16);
            Timing(5, timer, DataType.UNSIGNED16);
            Timing(6, start, DataType.UNSIGNED8);
            string normalized = (relative ? formula : "") + $"0x{cob:X8}";
            // Keep unchanged vendor spellings and parameter nodes intact on timing-only edits.
            bool Same(ushort index, ushort sub, uint value) => !create &&
                PdoAudit.TryWord(model.ods[index].subobjects[sub].defaultvalue, out uint old) && old == value;
            if (!create)
            {
                string old = model.ods[communication].subobjects[1].defaultvalue ?? "";
                if (old.StartsWith(formula, StringComparison.Ordinal) == relative &&
                    PdoAudit.TryWord(relative ? old.Substring(formula.Length) : old, out uint oldCob) && oldCob == cob)
                    normalized = old;
                else SetDefault(Child(comm, 1), normalized);
            }
            else SetDefault(Child(comm, 1), normalized);
            if (!Same(communication, 2, transmission)) SetDefault(Child(comm, 2), transmission.ToString());
            if (!Same(mapping, 0, (uint)words.Length)) SetDefault(Child(map, 0), words.Length.ToString());
            for (ushort i = 1; i <= words.Length; i++)
            {
                if (!map.Elements("CANopenSubObject").Any(x => Address(x) == i))
                    throw new ArgumentException($"0x{mapping:X4}:{i:X2} is not allocated. Reduce active words.");
                if (!Same(mapping, i, words[i - 1])) SetDefault(Child(map, i), $"0x{words[i - 1]:X8}");
            }
            if (clearUnused)
                foreach (var spare in map.Elements("CANopenSubObject").Where(x => Address(x) > words.Length))
                    SetDefault(spare, "0x00000000");
            Publish(communication, tree, device =>
            {
                var issues = PdoAudit.Decode(device, mapping, out _, out var actual);
                bool Matches(ushort sub, uint? value) => !value.HasValue ||
                    (PdoAudit.TryWord(device.ods[communication].subobjects[sub].defaultvalue, out uint n) && n == value);
                if (!Matches(3, inhibit) || !Matches(5, timer) || !Matches(6, start) ||
                    issues.Count != 0 || !actual.SequenceEqual(words) ||
                    device.ods[communication].subobjects[1].defaultvalue != normalized)
                    throw new InvalidOperationException("PDO verification failed. " + string.Join(" ", issues));
            });
        }

        private void CheckPdoField(ushort index, ushort sub, DataType type, uint value)
        {
            if (!model.ods[index].subobjects.TryGetValue(sub, out var field) || field.prop.CO_disabled ||
                field.datatype != type || !Valid(field, $"0x{value:X}"))
                throw new ArgumentException($"Check allocation, type and limits at 0x{index:X4}:{sub:X2}.");
        }

        private static XDocument NewPdo(ushort index)
        {
            // Build the canonical V4 records on an isolated device. Never run a
            // whole-dictionary rebuild against the user's working document.
            var device = new EDSsharp();
            var helper = new PDOHelper(device);
            helper.addPDOslot(index);
            helper.buildmappingsfromlists(true);
            var tree = new XDocument();
            using (var writer = tree.CreateWriter())
                new XmlSerializer(typeof(CanOpenXSD_1_1.ISO15745ProfileContainer)).Serialize(writer,
                    new CanOpenXDD_1_1().Convert(device, "template.xdd", false, false));
            return tree;
        }
    }
}
