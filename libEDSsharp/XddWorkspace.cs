using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace libEDSsharp
{
    public sealed partial class XddDocument
    {
        /// <summary>Build an untitled session from an embedded starter device without writing a file.</summary>
        public static XddDocument FromTemplate(Stream stream)
        {
            var tree = XDocument.Load(stream, LoadOptions.PreserveWhitespace);
            foreach (var body in tree.Descendants("ProfileBody"))
            {
                body.SetAttributeValue("fileName", "Untitled.xdd");
                foreach (var key in new[] { "fileCreationDate", "fileCreationTime", "fileModificationDate", "fileModificationTime" })
                    body.SetAttributeValue(key, null);
            }
            tree.Descendants(Schema + "productName").Single().Value = "New device";
            lock (WarningGate)
            {
                var previous = Warnings.warning_list;
                Warnings.warning_list = new List<string>();
                try { return new XddDocument("Untitled.xdd", tree); }
                finally { Warnings.warning_list = previous; }
            }
        }

        /// <summary>Read display values without sharing writable OD entries.</summary>
        public (string Name, string Type, string Access, string Mapping, string Value, bool Disabled, string Description)
            Describe(ushort index, ushort? member = null)
        {
            var parent = model.ods[index];
            var entry = member.HasValue ? parent.subobjects[member.Value] : parent;
            var type = entry.datatype;
            if (member > 0 && parent.objecttype == ObjectType.ARRAY && type == DataType.UNKNOWN)
                type = parent.datatype;
            return (entry.parameter_name, Supported(type) ? (type == DataType.UNSIGNED8 ? "USINT" :
                type == DataType.UNSIGNED16 ? "UINT" : "UDINT") : type.ToString(),
                entry.accesstype.ToString(), entry.PDOtype.ToString(), entry.defaultvalue,
                parent.prop.CO_disabled || entry.prop.CO_disabled, entry.Description);
        }

        /// <summary>Identity and communication settings for the device form.</summary>
        public (string Vendor, string VendorId, string ProductId, bool Slave, bool Master, bool Boot, string[] Rates)
            DeviceSettings()
        {
            var identity = xml.Descendants(Schema + "DeviceIdentity").FirstOrDefault();
            return (model.di.VendorName, (string)identity?.Element(Schema + "vendorID"),
                (string)identity?.Element(Schema + "productID"), model.di.LSS_Supported, model.di.LSS_Master,
                model.di.SimpleBootUpMaster, xml.Descendants("baudRate").Elements("supportedBaudRate")
                    .Attributes("value").Select(a => a.Value).ToArray());
        }

        /// <summary>Read node guarding settings and communication granularity.</summary>
        public (bool Master, bool Slave, ushort Nodes, byte Granularity) GuardSettings =>
            (model.di.NG_Master, model.di.NG_Slave, model.di.NrOfNG_MonitoredNodes, model.di.Granularity);

        public (string Version, string Creator, string Modifier) FileDetails =>
            (model.fi.FileVersion ?? "", model.fi.CreatedBy ?? "", model.fi.ModifiedBy ?? "");

        /// <summary>Change supported values in place on a private tree and retain unrelated attributes.</summary>
        public void UpdateDevice(string product, string vendor, bool slave, bool master, bool boot, string[] rates,
            string productId = null, string vendorId = null, bool? guardMaster = null, bool? guardSlave = null,
            ushort? monitored = null, byte? granularity = null,
            string version = null, string creator = null, string modifier = null)
        {
            if (string.IsNullOrWhiteSpace(product)) throw new ArgumentException("Enter a product name.");
            var before = DeviceSettings();
            var tree = new XDocument(xml);
            XElement Required(XName name) => tree.Descendants(name).SingleOrDefault()
                ?? throw new InvalidOperationException($"Missing {name.LocalName} section in the source XDD.");
            void Identity(string name, string value)
            {
                var element = Required(Schema + "DeviceIdentity").Elements(Schema + name).SingleOrDefault();
                if (element == null || element.HasElements)
                    throw new InvalidOperationException($"Cannot safely edit {name} in this file.");
                element.Value = value;
            }
            void Identifier(string name, string value, string old)
            {
                if (value == null || value == (old ?? "")) return;
                if (!PdoAudit.TryWord(value, out _)) throw new ArgumentException("Use a 32-bit decimal or 0x hexadecimal identifier.");
                Identity(name, value);
            }
            void Metadata(string key, string value, string old, bool shared)
            {
                if (value == null || value == old) return;
                var bodies = tree.Descendants("ProfileBody").ToArray();
                var body = bodies.Single(x => x.Element(Schema + "DeviceIdentity") != null);
                if (shared)
                    foreach (var other in bodies.Where(x => x != body && (string)x.Attribute(key) == old))
                        other.SetAttributeValue(key, value);
                body.SetAttributeValue(key, value);
            }
            Metadata("fileVersion", version, FileDetails.Version, true);
            Metadata("fileCreator", creator, FileDetails.Creator, true);
            Metadata("fileModifiedBy", modifier, FileDetails.Modifier, false);
            Identifier("productID", productId, before.ProductId);
            Identifier("vendorID", vendorId, before.VendorId);
            var guard = GuardSettings;
            void Feature(string key, object value) => Required("CANopenGeneralFeatures").SetAttributeValue(key, value);
            if (guardMaster.HasValue && guardMaster != guard.Master) Feature("ngMaster", guardMaster);
            if (guardSlave.HasValue && guardSlave != guard.Slave) Feature("ngSlave", guardSlave);
            if (monitored.HasValue && monitored != guard.Nodes)
            {
                if (monitored > 127) throw new ArgumentException("Use 0–127 monitored nodes.");
                Feature("NrOfNG_MonitoredNodes", monitored);
            }
            if (granularity.HasValue && granularity != guard.Granularity) Feature("granularity", granularity);
            if (product != Product) Identity("productName", product);
            if (vendor != before.Vendor) Identity("vendorName", vendor);
            if (slave != before.Slave) Required("CANopenGeneralFeatures").SetAttributeValue("layerSettingServiceSlave", slave);
            if (master != before.Master) Required("CANopenMasterFeatures").SetAttributeValue("layerSettingServiceMaster", master);
            if (boot != before.Boot) Required("CANopenMasterFeatures").SetAttributeValue("bootUpMaster", boot);
            foreach (string value in before.Rates.Except(rates))
            {
                var node = Required("baudRate").Elements("supportedBaudRate").Single(x => (string)x.Attribute("value") == value);
                if (node.HasElements || node.Attributes().Count() > 1)
                    throw new InvalidOperationException("This rate contains extra metadata and cannot be removed.");
                node.Remove();
            }
            foreach (string value in rates.Except(before.Rates))
                Required("baudRate").Add(new XElement("supportedBaudRate", new XAttribute("value", value)));
            Publish(0, tree, device =>
            {
                var info = device.di;
                if ((device.fi.FileVersion ?? "") != (version ?? FileDetails.Version) ||
                    (device.fi.CreatedBy ?? "") != (creator ?? FileDetails.Creator) ||
                    (device.fi.ModifiedBy ?? "") != (modifier ?? FileDetails.Modifier) ||
                    info.ProductName != product || info.VendorName != vendor || info.LSS_Supported != slave ||
                    info.LSS_Master != master || info.SimpleBootUpMaster != boot ||
                    info.NG_Master != (guardMaster ?? guard.Master) || info.NG_Slave != (guardSlave ?? guard.Slave) ||
                    info.NrOfNG_MonitoredNodes != (monitored ?? guard.Nodes) || info.Granularity != (granularity ?? guard.Granularity))
                    throw new InvalidOperationException("Could not verify device settings.");
            });
        }

        /// <summary>Check the loaded device's PDO pairs and active mappings without changing it.</summary>
        public IEnumerable<string> MappingIssues()
        {
            foreach (ushort key in Indices.Where(IsPdo))
            {
                if (model.ods[key].prop.CO_disabled) continue;
                bool mapping = PdoAudit.IsClassic(key);
                ushort other = (ushort)(key + (mapping ? -512 : 512));
                if (!model.ods.TryGetValue(other, out var partner) || partner.prop.CO_disabled)
                    yield return $"0x{key:X4} needs an enabled partner at 0x{other:X4}.";
                if (mapping)
                    foreach (var issue in InspectPdo(key, out _)) yield return issue;
            }
        }
    }
}
