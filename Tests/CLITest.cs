using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using libEDSsharp;
using Xunit;
using static libEDSsharp.ExporterDescriptor.ExporterFlags;

namespace Tests
{
    public sealed class CliTest : IDisposable
    {
        private readonly string folder = Path.Combine(Path.GetTempPath(), "EDS CLI " + Guid.NewGuid().ToString("N"));
        private readonly string input = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "minimal_project.xdd");

        public CliTest() => Directory.CreateDirectory(folder);
        public void Dispose() => Directory.Delete(folder, true);

        private CliRunner ConvertFile(string file, string type = null)
        {
            string[] args = { "--infile", input, "--outfile", file };
            return CliRunner.Run(folder, type == null ? args : args.Concat(new[] { "--type", type }).ToArray());
        }

        private void AssertFailure(CliRunner result, int expected, string diagnostic)
        {
            Assert.Equal(expected, result.ExitCode);
            Assert.Contains(diagnostic, result.Error);
            Assert.DoesNotContain("Successful conversion", result.Output);
            Assert.Empty(Directory.GetDirectories(folder, ".edssharp-*"));
        }

        [Theory]
        [InlineData("CanOpenNode", "OD", "CO_SDO.h")]
        [InlineData("CanOpenNodeV4", "OD", "301/CO_ODinterface.h")]
        [InlineData("CanOpenNodeV4", "OD.h", "301/CO_ODinterface.h")]
        [InlineData("CanOpenNode", "OD.c", "CO_SDO.h")]
        public void CodeGenerationWritesBothFiles(string type, string output, string stackHeader)
        {
            var result = ConvertFile(output, type);
            Assert.True(result.ExitCode == 0, result.Error);
            Assert.Contains(stackHeader, File.ReadAllText(Path.Combine(folder, "OD.c")));
            Assert.Contains("1017", File.ReadAllText(Path.Combine(folder, "OD.h")));
            Assert.Equal(2, Directory.GetFileSystemEntries(folder).Length);
        }

        [Fact]
        public void UniqueExtensionPreservesDeviceAndAddress()
        {
            var result = ConvertFile("device name.EDS");
            Assert.True(result.ExitCode == 0, result.Error);
            Assert.Contains("Successful conversion", result.Output);
            var device = new EDSsharp();
            device.Loadfile(Path.Combine(folder, "device name.EDS"));
            Assert.Equal("minimal_test", device.di.ProductName);
            Assert.Equal("0", device.ods[0x1017].defaultvalue);
        }

        [Theory]
        [InlineData("device.xdd", "CanOpenXDDv1.1", "ISO15745ProfileContainer")]
        [InlineData("device.nxdd", "CanOpenNetworkXDDv1.1", "CanOpenProject_1_1")]
        public void ExplicitTypeSelectsCorrectContainer(string file, string type, string root)
        {
            var result = ConvertFile(file, type);
            Assert.True(result.ExitCode == 0, result.Error);
            Assert.Equal(root, XDocument.Load(Path.Combine(folder, file)).Root.Name.LocalName);
        }

        [Theory]
        [InlineData("unknown.xyz", null)]
        [InlineData("device.xdd", null)]
        [InlineData("OD", null)]
        [InlineData("OD.c", null)]
        [InlineData("device.eds", "Unknown")]
        [InlineData("device.eds", "CanOpenNodeV4")]
        [InlineData("device.nxdd", "CanOpenXDDv1.1")]
        [InlineData("device.xyz", "CanOpenXDDv1.1")]
        public void RejectsAmbiguousUnknownAndConflictingOutputs(string output, string type)
        {
            AssertFailure(ConvertFile(output, type), 2, "output format");
            Assert.Empty(Directory.GetFileSystemEntries(folder));
        }

        [Theory]
        [InlineData("--infile", "missing.eds")]
        [InlineData("--outfile", "bad.eds")]
        [InlineData("--infile", "input.dcf", "--outfile", "bad.eds")]
        [InlineData("--infile", "--outfile", "bad.eds")]
        [InlineData("--infile", "a.eds", "--outfile", "bad.eds", "--type")]
        [InlineData("--infile", "a.eds", "--outfile", "bad.eds", "--unknown", "x")]
        [InlineData("--infile", "a.eds", "--outfile", "bad.eds", "--infile", "b.eds")]
        public void InvalidArgumentsDoNotWrite(params string[] args)
        {
            AssertFailure(CliRunner.Run(folder, args), 2, "Usage:");
            Assert.Empty(Directory.GetFileSystemEntries(folder));
        }

        [Theory]
        [InlineData("missing.eds", null)]
        [InlineData("missing-object.eds", "[DeviceInfo]\n[MandatoryObjects]\nSupportedObjects=1\n1=0x1001")]
        [InlineData("invalid.xdd", "<broken>")]
        [InlineData("invalid.eds", "[DeviceInfo]")]
        [InlineData("bad-entry.eds", "[DeviceInfo]\n[MandatoryObjects]\nSupportedObjects=0\n[2000]\nParameterName=Missing type")]
        public void BadInputDoesNotOverwriteOutput(string file, string content)
        {
            if (content != null)
                File.WriteAllText(Path.Combine(folder, file), content);
            string destination = Path.Combine(folder, "output.eds");
            File.WriteAllText(destination, "previous version");
            AssertFailure(CliRunner.Run(folder, "--infile", file, "--outfile", destination), 3, "Input error");
            Assert.Equal("previous version", File.ReadAllText(destination));
        }

        [Fact]
        public void HelpIsSuccessfulWithoutConversion()
        {
            var result = CliRunner.Run(folder, "--help");
            Assert.Equal(0, result.ExitCode);
            Assert.Contains("CanOpenNodeV4", result.Output);
            Assert.Empty(result.Error);
            Assert.Empty(Directory.GetFileSystemEntries(folder));
        }

        [Fact]
        public void TolerantLoaderStillReadsOtherObjectsAfterBadEntry()
        {
            string path = Path.Combine(folder, "partial.eds");
            File.WriteAllText(path, "[DeviceInfo]\n[MandatoryObjects]\nSupportedObjects=0\n[2000]\nParameterName=Bad\n[2001]\nParameterName=Good\nDataType=0x7\nAccessType=rw");
            var device = new EDSsharp();
            device.Loadfile(path);
            Assert.False(device.ods.ContainsKey(0x2000));
            Assert.Equal("Good", device.ods[0x2001].parameter_name);
        }

        [Fact]
        public void ExistingPairIsReplacedWithoutLeavingBackups()
        {
            File.WriteAllText(Path.Combine(folder, "OD.h"), "old header");
            File.WriteAllText(Path.Combine(folder, "OD.c"), "old source");
            var result = ConvertFile("OD", "CanOpenNodeV4");
            Assert.True(result.ExitCode == 0, result.Error);
            Assert.Contains("301/CO_ODinterface.h", File.ReadAllText(Path.Combine(folder, "OD.c")));
            Assert.Contains("1017", File.ReadAllText(Path.Combine(folder, "OD.h")));
            Assert.Equal(2, Directory.GetFileSystemEntries(folder).Length);
        }

        [Fact]
        public void MissingMetadataIsRecoverableAndReported()
        {
            File.WriteAllText(Path.Combine(folder, "input.eds"),
                "[DeviceInfo]\n[MandatoryObjects]\nSupportedObjects=0\n[2000]\nParameterName=Value\nDataType=0x7\nAccessType=rw\nDefaultValue=42\n");
            var result = CliRunner.Run(folder, "--infile", "input.eds", "--outfile", "output.eds");
            Assert.True(result.ExitCode == 0, result.Error);
            Assert.Contains("no [FileInfo]", result.Error);
            Assert.Contains("DefaultValue=42", File.ReadAllText(Path.Combine(folder, "output.eds")));
        }

        [Fact]
        public void MissingDestinationIsAnOutputError()
        {
            AssertFailure(ConvertFile(Path.Combine("missing", "out.eds")), 4, "Output error");
            Assert.Empty(Directory.GetFileSystemEntries(folder));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void FailedSecondWriteRestoresPriorHeader(bool existing)
        {
            string header = Path.Combine(folder, "OD.h");
            if (existing)
                File.WriteAllText(header, "preserve me");
            Directory.CreateDirectory(Path.Combine(folder, "OD.c"));
            AssertFailure(ConvertFile("OD", "CanOpenNodeV4"), 4, "Output error");
            if (existing)
                Assert.Equal("preserve me", File.ReadAllText(header));
            else
                Assert.False(File.Exists(header));
        }

        [Fact]
        public void HtmlAndMarkdownUseDistinctWriters()
        {
            string source = Path.Combine(folder, "special.xdd");
            File.WriteAllText(source, File.ReadAllText(input).Replace("minimal_test", "Pump &amp; &lt;motor&gt;"));
            var html = CliRunner.Run(folder, "--infile", source, "--outfile", "report.html");
            Assert.True(html.ExitCode == 0, html.Error);
            string content = File.ReadAllText(Path.Combine(folder, "report.html"));
            Assert.StartsWith("<!DOCTYPE html>", content);
            Assert.Contains("Pump &amp; &lt;motor&gt;", content);
            Assert.DoesNotContain("<motor>", content);
            var markdown = ConvertFile("report.md", "DocumentationMarkup");
            Assert.True(markdown.ExitCode == 0, markdown.Error);
            Assert.StartsWith("CANopen device documentation", File.ReadAllText(Path.Combine(folder, "report.md")));
        }

        [Fact]
        public void ExporterCategoriesHaveIndependentBits()
        {
            var code = Filetypes.GetExporters(CanOpenNode);
            Assert.Equal(2, code.Length);
            Assert.All(code, e => Assert.Contains(".c", e.Filetypes));
            foreach (var filter in new[] { Documentation, MultipleNodeSupport })
            {
                var matches = Filetypes.GetExporters(filter);
                Assert.Contains(matches, e => e.Description == "Network PDO Report");
                Assert.DoesNotContain(matches, e => e.Filetypes.Contains(".c"));
            }
        }
    }
}
