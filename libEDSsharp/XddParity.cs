using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace libEDSsharp
{
    public sealed partial class XddDocument
    {
        /// <summary>Change the CANopenNode flag without replacing other parameter properties.</summary>
        public void SetDisabled(ushort index, bool disabled)
        {
            Manufacturer(index);
            if (model.ods[index].prop.CO_disabled == disabled) return;
            GuardMappings(index, null);
            var tree = new XDocument(xml);
            var parameter = Resolve(ObjectAt(tree, index));
            SetProperty(parameter, "CO_disabled", disabled ? "true" : "false");
            Publish(index, tree, device =>
            {
                if (device.ods[index].prop.CO_disabled != disabled) throw new InvalidOperationException("Enable state did not round-trip.");
            });
        }

        private static void SetProperty(XElement parameter, string name, string value)
        {
            var prop = parameter.Elements(Schema + "property").SingleOrDefault(x => (string)x.Attribute("name") == name);
            if (prop == null)
                parameter.Add(new XElement(Schema + "property", new XAttribute("name", name), new XAttribute("value", value)));
            else prop.SetAttributeValue("value", value);
        }

        public (string Count, string Storage, bool Flags, AccessSRDO Access) NodeProperties(ushort index, ushort? sub)
        {
            var root = model.ods[index];
            var field = sub.HasValue ? root.subobjects[sub.Value] : root;
            return (root.prop.CO_countLabel, root.prop.CO_storageGroup, root.prop.CO_flagsPDO, field.prop.CO_accessSRDO);
        }

        public void UpdateNodeProperties(ushort index, ushort? sub, string count, string storage, bool flags, AccessSRDO access)
        {
            Manufacturer(index);
            var root = model.ods[index];
            if (root.prop.CO_disabled || sub == 0 || (sub.HasValue && (root.objecttype != ObjectType.RECORD ||
                !root.subobjects.TryGetValue(sub.Value, out var member) || member.prop.CO_disabled)))
                throw new ArgumentException("Select an enabled object or a record data member.");
            var old = NodeProperties(index, sub);
            if (old == (count, storage, flags, access)) return;
            bool bad(string text) => text == null || !System.Text.RegularExpressions.Regex.IsMatch(text, @"^[A-Za-z_][A-Za-z0-9_]*\z");
            if ((count != old.Count && count != "" && bad(count)) || (storage != old.Storage && bad(storage)))
                throw new ArgumentException("Use a C identifier for storage and an optional identifier for count.");
            if (sub.HasValue && (count != old.Count || storage != old.Storage || flags != old.Flags))
                throw new ArgumentException("Edit object properties on the parent.");
            if (!Enum.IsDefined(typeof(AccessSRDO), access) || (access != old.Access && !sub.HasValue && root.objecttype != ObjectType.VAR))
                throw new ArgumentException("Set SRDO access on a variable or record member.");
            var tree = new XDocument(xml);
            var obj = ObjectAt(tree, index);
            var parameter = Resolve(sub.HasValue ? Child(obj, sub.Value) : obj);
            if (count != old.Count) SetProperty(parameter, "CO_countLabel", count);
            if (storage != old.Storage) SetProperty(parameter, "CO_storageGroup", storage);
            if (flags != old.Flags) SetProperty(parameter, "CO_flagsPDO", flags ? "true" : "false");
            if (access != old.Access) SetProperty(parameter, "CO_accessSRDO", access.ToString());
            Publish(index, tree, device =>
            {
                var entry = device.ods[index];
                var field = sub.HasValue ? entry.subobjects[sub.Value] : entry;
                if ((entry.prop.CO_countLabel, entry.prop.CO_storageGroup, entry.prop.CO_flagsPDO, field.prop.CO_accessSRDO)
                    != (count, storage, flags, access))
                    throw new InvalidOperationException("CANopenNode properties did not round-trip.");
            });
        }

        /// <summary>Validate the count members on a disposable projection.</summary>
        public string[] CompoundIssues()
        {
            return Parse(new XDocument(xml)).model.VerifyCompoundSubIndexZero().ToArray();
        }

        /// <summary>Export a derived copy through an installed single-device writer. Never change the project destination.</summary>
        public string[] ExportCopy(string destination, string format)
        {
            var exporter = Filetypes.GetExporters().Single(x => x.Description == format &&
                !x.Flags.HasFlag(ExporterDescriptor.ExporterFlags.MultipleNodeSupport));
            string path = Path.GetFullPath(destination);
            if (!exporter.Filetypes.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("Expected " + exporter.Filetypes.First());
            if (original == null || Dirty || !File.ReadAllBytes(Filename).SequenceEqual(original))
                throw new InvalidOperationException("Save or reopen the current device first.");
            if (File.Exists(path) || exporter.Flags.HasFlag(ExporterDescriptor.ExporterFlags.CanOpenNode) &&
                (File.Exists(Path.ChangeExtension(path, ".h")) || File.Exists(Path.ChangeExtension(path, ".c"))))
                throw new IOException("Choose a new filename to protect existing output.");
            lock (WarningGate)
            {
                var previous = Warnings.warning_list;
                Warnings.warning_list = new System.Collections.Generic.List<string>();
                try
                {
                    DeviceOperations.Export(path, exporter, DeviceOperations.OpenXdd(Filename));
                    return Warnings.warning_list.ToArray();
                }
                finally { Warnings.warning_list = previous; }
            }
        }
    }
}
