using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using libEDSsharp;
using Xunit;

namespace Tests
{
    public sealed class ParityTests : IDisposable
    {
        readonly string folder = Directory.CreateTempSubdirectory("Parity ").FullName;
        readonly XddDocument doc = XddDocument.Open(Path.Combine(AppContext.BaseDirectory, "minimal_project.xdd"));
        string path => Path.Combine(folder, "saved.xdd");
        public void Dispose() => Directory.Delete(folder, true);

        [Fact]
        public void TimingPersistsThroughUnrelatedChangesAndV4()
        {
            doc.ConfigurePdo(0x1800, "0x180", 1, new uint[0], true, inhibit: 1234, timer: 5678, start: 123);
            doc.ConfigurePdo(0x1400, "0x200", 254, new uint[0], true, timer: 4321);
            doc.Save(path);
            var before = XDocument.Load(path);
            var loaded = XddDocument.Open(path);
            loaded.ConfigurePdo(0x1800, "0x181", 2, new uint[0]);
            loaded.Edit(0x1017, "50");
            loaded.Save(path);
            loaded = XddDocument.Open(path);
            Assert.Equal("1234", loaded.MemberValue(0x1800, 3));
            Assert.Equal("5678", loaded.MemberValue(0x1800, 5));
            Assert.Equal("123", loaded.MemberValue(0x1800, 6));
            Assert.Equal("4321", loaded.MemberValue(0x1400, 5));
            var after = XDocument.Load(path);
            foreach (var parameter in before.Descendants().Where(x => x.Name.LocalName == "parameter" &&
                x.Descendants().Any(v => new[] {"1234","5678","123","4321"}.Contains((string)v.Attribute("value")))))
                Assert.True(XNode.DeepEquals(parameter, after.Descendants().Single(x =>
                    (string)x.Attribute("uniqueID") == (string)parameter.Attribute("uniqueID"))));
            loaded.GenerateV4Preview(folder);
            var c = File.ReadAllText(Path.Combine(folder, "OD.c"));
            foreach (string value in new[] {"04D2", "162E", "7B", "10E1"})
                Assert.Contains("0X" + value, c.ToUpperInvariant());
        }

        [Fact]
        public void StorageAndAccessAreIndependentOnClone()
        {
            doc.Create(0x2000, ObjectType.VAR, new FieldSpec { Name = "Cfg", Access = "readWrite" });
            doc.ApplyProfile(doc, new ushort[] { 0x2000 }, new[] { 1 });
            var old = doc.NodeProperties(0x2001, null);
            doc.UpdateNodeProperties(0x2000, null, "CFG", "EEPROM", true, AccessSRDO.trx);
            Assert.Throws<ArgumentException>(() => doc.UpdateNodeProperties(0x2000, null, "", "", false, AccessSRDO.rx));
            doc.Create(0x2002, ObjectType.RECORD, new FieldSpec { Name = "Record", Access = "readWrite" });
            var root = doc.NodeProperties(0x2002, null);
            doc.UpdateNodeProperties(0x2002, 1, root.Count, root.Storage, root.Flags, AccessSRDO.rx);
            doc.Save(path);
            var loaded = XddDocument.Open(path);
            Assert.Equal(old, loaded.NodeProperties(0x2001, null));
            Assert.Equal(("CFG", "EEPROM", true, AccessSRDO.trx), loaded.NodeProperties(0x2000, null));
            Assert.Equal(AccessSRDO.rx, loaded.NodeProperties(0x2002, 1).Access);
            doc.Undo();
            Assert.Equal(AccessSRDO.no, doc.NodeProperties(0x2002, 1).Access);
        }

        [Fact]
        public void CloneDisableAndGuard()
        {
            doc.Create(0x2000, ObjectType.VAR, new FieldSpec { Name="Sensor", Access="readWrite", Mapping="optional" });
            doc.ApplyProfile(doc, new ushort[]{0x2000}, new[]{1});
            doc.SetDisabled(0x2001, true);
            doc.Save(path);
            Assert.True(XddDocument.Open(path).Describe(0x2001).Disabled);
            doc.Undo();
            Assert.False(doc.Describe(0x2001).Disabled);
            doc.ConfigurePdo(0x1800, "0x180", 254, new uint[]{0x20000008}, true);
            Assert.Throws<InvalidOperationException>(() => doc.SetDisabled(0x2000, true));
        }

        [Fact]
        public void CapabilitiesAndIds()
        {
            doc.UpdateDevice("Drive", "Vendor", false, false, false, new string[0],"123","456",true,true,127,8,"2","Creator","Modifier");
            doc.Save(path);
            var loaded = XddDocument.Open(path);
            Assert.Equal(("2","Creator","Modifier"), loaded.FileDetails);
            Assert.Equal("123", loaded.DeviceSettings().ProductId);
            Assert.Equal("456", loaded.DeviceSettings().VendorId);
            Assert.Equal((true,true,(ushort)127,(byte)8), loaded.GuardSettings);
            Assert.Throws<ArgumentException>(() => doc.UpdateDevice("Drive","Vendor",false,false,false,new string[0],monitored:128));
            Assert.False(doc.Dirty);
            Assert.Empty(doc.CompoundIssues());
        }

        [Theory]
        [InlineData("Documentation Markup",".md")]
        [InlineData("Documentation HTML",".html")]
        [InlineData("CanOpen XDD v1.1 stripped",".xdd")]
        [InlineData("CanOpen XDD v1.0",".xdd")]
        [InlineData("CanOpen XDC v1.1",".xdc")]
        [InlineData("CanOpenNode Protobuf (json)",".json")]
        [InlineData("CanOpenNode Protobuf (binary)",".binpb")]
        [InlineData("Electronic Data Sheet",".eds")]
        [InlineData("Device Configuration File",".dcf")]
        [InlineData("CanOpenNode",".h")]
        [InlineData("CanOpenNodeV4",".h")]
        public void CopyOnly(string format,string ext)
        {
            doc.Save(path);
            var dest = Path.Combine(folder,"Copy"+ext);
            doc.ExportCopy(dest,format);
            Assert.True(new System.IO.FileInfo(dest).Length > 0);
            Assert.Throws<IOException>(()=>doc.ExportCopy(dest,format));
            Assert.False(doc.Dirty);
            Assert.Equal(path,doc.Filename);
        }
        [Theory]
        [InlineData(true)]   // TPDO: 03 inhibit, 05 timer, 06 SYNC start
        [InlineData(false)]  // RPDO: 05 timer only
        public void ConfigurePdo_Boundaries_UndoRedo_Persistence(bool isTpdo)
        {
            ushort comm = isTpdo ? (ushort)0x1800 : (ushort)0x1400;
            const string cobId = "0x2A0";
            const byte transmission = 0x01;
            var active = new uint[0];

            // --- Boundary values ---
            ushort? inhibit = isTpdo ? (ushort?)65535 : null;   // max allowed
            ushort? timer   = (ushort?)65535;                  // max
            byte? start     = isTpdo ? (byte?)240 : null;      // SYNC start ≤ 240

            doc.ConfigurePdo(comm, cobId, transmission, active,
                create: true, clearUnused: true,
                inhibit: inhibit, timer: timer, start: start);

            Assert.Equal("65535", doc.MemberValue(comm, 5));
            doc.Save(path);
            var reopened = XddDocument.Open(path);
            Assert.Equal("65535", reopened.MemberValue(comm, 5));
            if (isTpdo)
            {
                Assert.Equal("65535", reopened.MemberValue(comm, 3));
                Assert.Equal("240", reopened.MemberValue(comm, 6));
                Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(comm, cobId, transmission, active, start: 241));
            }
            else Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(comm, cobId, transmission, active, inhibit: 1));
            doc.ConfigurePdo(comm, cobId, transmission, active, timer: 0);
            doc.Undo();
            Assert.Equal("65535", doc.MemberValue(comm, 5));
            doc.Redo();
            Assert.Equal("0", doc.MemberValue(comm, 5));
        }
    }
}
