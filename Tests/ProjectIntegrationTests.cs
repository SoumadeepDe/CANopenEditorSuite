using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using libEDSsharp;
using Xunit;

namespace Tests
{
    public sealed class ProjectIntegrationTests : IDisposable
    {
        private readonly string folder = Path.Combine(Path.GetTempPath(), "OD Δ " + Guid.NewGuid().ToString("N"));
        private readonly string path;
        private readonly XddDocument doc;

        public ProjectIntegrationTests()
        {
            Directory.CreateDirectory(folder);
            path = Path.Combine(folder, "source.xdd");
            File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "minimal_project.xdd"), path);
            doc = XddDocument.Open(path);
        }

        public void Dispose() => Directory.Delete(folder, true);

        private static FieldSpec Field(string value = "25") => new FieldSpec
        {
            Name = "Drive", Type = "UINT", Value = value, Access = "readWrite", Mapping = "optional",
            Low = "0", High = "100", Description = "Speed Ω"
        };

        [Fact]
        public void ProfileCopiesAreIndependentAndPreserveExtensions()
        {
            doc.Create(0x2000, ObjectType.RECORD, Field());
            string profilePath = Path.Combine(folder, "profile.xdd");
            doc.Save(profilePath);
            var source = XDocument.Load(profilePath);
            XName vendor = XName.Get("vendor", "urn:od-test");
            source.Descendants("CANopenObject").Single(x => (string)x.Attribute("index") == "2000")
                .Elements("CANopenSubObject").Last().SetAttributeValue(vendor, "retained");
            source.Save(profilePath);
            var profile = XddDocument.Open(profilePath);
            var target = XddDocument.Open(path);
            target.ApplyProfile(profile, new ushort[] { 0x2000 }, new[] { 0, 2 });
            target.Undo();
            Assert.False(target.Dirty);
            target.Redo();
            Assert.Throws<ArgumentException>(() => target.ApplyProfile(profile, new ushort[] { 0x2000 }, new[] { 1, 2 }));
            Assert.DoesNotContain((ushort)0x2001, target.Indices);
            Assert.Throws<ArgumentException>(() => target.ApplyProfile(profile, new ushort[] { 0x2000 }, new[] { int.MaxValue }));
            target.Update(0x2002, 1, Field("80"));
            target.Save(path);
            var check = XddDocument.Open(path);
            Assert.Equal("25", check.ReadField(0x2000, 1).Value);
            Assert.Equal("80", check.ReadField(0x2002, 1).Value);
            Assert.Equal("25", profile.ReadField(0x2000, 1).Value);
            Assert.Equal(2, XDocument.Load(path).Descendants().Attributes(vendor).Count());
        }

        [Theory]
        [InlineData(0x1400, "0x200")]
        [InlineData(0x1800, "$NODEID+0x180")]
        public void PdoProtectionReopenAndV4(int address, string cob)
        {
            ushort comm = (ushort)address;
            ushort map = (ushort)(comm + 0x200);
            doc.Create(0x2000, ObjectType.VAR, Field());
            doc.Create(0x2001, ObjectType.RECORD, Field());
            var words = new uint[] { 0x20000010, 0x20010110 };
            doc.ConfigurePdo(comm, cob, 254, words, true);
            Assert.Empty(doc.InspectPdo(map, out int bits));
            Assert.Equal(32, bits);
            Assert.Throws<InvalidOperationException>(() => doc.Delete(0x2000));
            Assert.Throws<InvalidOperationException>(() => doc.Move(0x2001, 0x2100));
            Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(comm, cob, 254, words, true));
            Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(comm, cob, 250, words));
            Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(comm, "0x800", 254, words));
            Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(comm, cob, 254, new uint[] { 0x20000020 }));
            Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(comm, cob, 254, new uint[] { 0x22220010 }));
            doc.Save(path);
            doc.ConfigurePdo(comm, cob, 255, words.Take(1));
            Assert.Equal("0x20010110", doc.MemberValue(map, 2));
            doc.Undo();
            Assert.False(doc.Dirty);
            doc.Redo();
            doc.Save(path);
            var reopened = XddDocument.Open(path);
            Assert.Equal("1", reopened.MemberValue(map, 0));
            Assert.Equal("255", reopened.MemberValue(comm, 2));
            Assert.Equal("0x20010110", reopened.MemberValue(map, 2));
            var cli = Directory.CreateDirectory(Path.Combine(folder, "cli")).FullName;
            var result = CliRunner.Run(cli, "--infile", path, "--outfile", "OD.h", "--type", "CanOpenNodeV4");
            Assert.True(result.ExitCode == 0, result.Error);
            reopened.GenerateV4Preview(folder);
            foreach (string file in new[] { "OD.h", "OD.c" })
                Assert.Equal(File.ReadAllText(Path.Combine(cli, file)), File.ReadAllText(Path.Combine(folder, file)));
            reopened.ConfigurePdo(comm, cob, 255, Array.Empty<uint>(), clearUnused: true);
            reopened.Delete(0x2000);
            Assert.DoesNotContain((ushort)0x2000, reopened.Indices);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void PortableScalarSurvivesLegacyConversion(bool dcf)
        {
            doc.Create(0x2000, ObjectType.VAR, Field());
            doc.Save(path);
            var device = DeviceOperations.OpenXdd(path);
            var file = Path.Combine(folder, dcf ? "copy.dcf" : "copy.eds");
            device.Savefile(file, dcf ? InfoSection.Filetype.File_DCF : InfoSection.Filetype.File_EDS);
            var loaded = new EDSsharp();
            loaded.Loadfile(file);
            Assert.Equal(DataType.UNSIGNED16, loaded.ods[0x2000].datatype);
            Assert.Equal("25", loaded.ods[0x2000].defaultvalue);
            Assert.Equal("100", loaded.ods[0x2000].HighLimit);
        }

        [Fact]
        public void RejectsOccupiedAddressesAndInvalidCommunicationWithoutMutation()
        {
            doc.Create(0x2000, ObjectType.VAR, Field());
            doc.ConfigurePdo(0x1800, "0x180", 254, new uint[] { 0x20000010 }, true);
            doc.Save(path);
            Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(0x1801, "0x180", 254, Array.Empty<uint>(), true));
            Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(0x1400, "0x40000200", 254, Array.Empty<uint>(), true));
            Assert.Throws<ArgumentException>(() => doc.ConfigurePdo(0x1600, "0x200", 254, Array.Empty<uint>(), true));
            var change = Field();
            change.Type = "UDINT";
            Assert.Throws<InvalidOperationException>(() => doc.Update(0x2000, 0, change));
            Assert.False(doc.Dirty);
        }

        [Fact]
        public void DecoderSkipsDamagedPairsAndRetainsInactiveWords()
        {
            var device = DeviceOperations.OpenXdd(path);
            device.ods.Add(0x2000, new ODentry("Speed", 0x2000, DataType.UNSIGNED16, "0",
                EDSsharp.AccessType.rw, PDOMappingType.optional));
            var helper = new PDOHelper(device);
            foreach (ushort index in new ushort[] { 0x1800, 0x1801, 0x1802 })
                helper.addPDOslot(index);
            helper.buildmappingsfromlists(true);
            device.ods[0x1800].subobjects.Remove(1);
            var broken = device.ods[0x1A01];
            broken.subobjects[0].defaultvalue = "1";
            broken.subobjects[1].defaultvalue = "0x23000010";
            var slots = device.ods[0x1A02].subobjects;
            slots[0].defaultvalue = "0x01";
            slots[1].defaultvalue = "536870928";
            slots[2].defaultvalue = "0x22000010";
            helper.build_PDOlists();
            Assert.Single(helper.pdoslots);
            Assert.Single(helper.pdoslots[0].Mapping);
            helper.buildmappingsfromlists(true);
            Assert.Same(broken, device.ods[0x1A01]);
            Assert.False(device.ods[0x1800].subobjects.ContainsKey(1));
            Assert.Equal("0x22000010", device.ods[0x1A02].subobjects[2].defaultvalue);
        }
    }
}
