using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
using libEDSsharp;
using Xunit;

namespace Tests
{
    public sealed class XddDocumentTests : IDisposable
    {
        private readonly string folder = Path.Combine(Path.GetTempPath(), "XDD Δ " + Guid.NewGuid().ToString("N"));
        private readonly string path;

        public XddDocumentTests()
        {
            Directory.CreateDirectory(folder);
            path = Path.Combine(folder, "input.xdd");
            File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "minimal_project.xdd"), path);
        }

        public void Dispose() => Directory.Delete(folder, true);

        [Fact]
        public void EditSaveUndoReopen()
        {
            var doc = XddDocument.Open(path);
            Assert.True(doc.CanEdit(0x1017));
            foreach (string value in new[] { "010", "65536", "-1", "0x10000", "0x", "" })
                Assert.Throws<ArgumentException>(() => doc.Edit(0x1017, value));
            doc.Edit(0x1017, "0xFFFF");
            doc.Undo();
            Assert.False(doc.Dirty);
            doc.Edit(0x1017, "42");
            Assert.True(doc.Dirty);
            doc.Save(path);
            Assert.False(doc.Dirty);
            Assert.Equal("42", XddDocument.Open(path).Value(0x1017));
            doc.Undo();
            Assert.True(doc.Dirty);
            Assert.Equal("0", doc.Value(0x1017));
            string copy = Path.Combine(folder, "saved copy.xdd");
            doc.Save(copy);
            Assert.Equal("0", XddDocument.Open(copy).Value(0x1017));
            Assert.Equal("42", XddDocument.Open(path).Value(0x1017));
        }

        [Fact]
        public void FailedSaveRetainsOriginalAndPendingEdit()
        {
            var old = File.ReadAllBytes(path);
            var doc = XddDocument.Open(path);
            doc.Edit(0x1017, "30");
            Assert.Throws<OperationCanceledException>(() => doc.Save(path, new CancellationToken(true)));
            File.SetAttributes(path, FileAttributes.ReadOnly);
            try { Assert.Throws<IOException>(() => doc.Save(path)); }
            finally { File.SetAttributes(path, FileAttributes.Normal); }
            Assert.Equal(old, File.ReadAllBytes(path));
            File.AppendAllText(path, "\n");
            Assert.Throws<IOException>(() => doc.Save(path));
            Assert.Single(Directory.GetFiles(folder));
            Assert.True(doc.Dirty);
            doc.Undo();
            Assert.False(doc.Dirty);
        }

        [Fact]
        public void PreservesEnrichedXmlAndGeneratesEquivalentV4()
        {
            EnrichedXddFixture.Create(path);
            var expected = XDocument.Load(path); // Include namespace declarations added by serialization.
            var doc = XddDocument.Open(path);
            Assert.Contains(doc.Diagnostics, d => d.Contains("namespace"));
            doc.Edit(0x1017, "55");
            doc.Save(path);
            var parameter = expected.Descendants().Single(e => (string)e.Attribute("uniqueID") == "UID_OBJ_1017");
            parameter.Element(parameter.Name.Namespace + "defaultValue").SetAttributeValue("value", "55");
            Assert.True(XNode.DeepEquals(expected, XDocument.Load(path)));
            var reopened = DeviceOperations.OpenXdd(path);
            Assert.Equal("A-42", reopened.di.OrderCode);
            Assert.True(reopened.ods[0x1005].prop.CO_disabled);
            Assert.Equal(0x12345678u, reopened.ods[0x1017].ObjFlags);
            Assert.Equal("55", reopened.ods[0x1017].defaultvalue);
            Assert.True(reopened.ods.ContainsKey(0x1A00));
            var cli = Directory.CreateDirectory(Path.Combine(folder, "cli")).FullName;
            var result = CliRunner.Run(cli, "--infile", path, "--outfile", "OD.h", "--type", "CanOpenNodeV4");
            Assert.True(result.ExitCode == 0, result.Error);
            XddDocument.Open(path).GenerateV4Preview(folder);
            foreach (var file in new[] { "OD.c", "OD.h" })
                Assert.Equal(File.ReadAllText(Path.Combine(cli, file)), File.ReadAllText(Path.Combine(folder, file)));
        }
    }
}
