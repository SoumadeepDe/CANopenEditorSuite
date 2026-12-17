using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using libEDSsharp;

namespace EDSSharp
{
    internal class Program
    {
        private enum ExitCode { Success = 0, Usage = 2, Input = 3, Output = 4 }

        private static int Main(string[] args)
        {
            if (args.Length == 1 && (args[0] == "--help" || args[0] == "-h"))
            {
                PrintHelpText(Console.Out);
                return (int)ExitCode.Success;
            }

            var options = new Dictionary<string, string>();
            for (int i = 0; i < args.Length; i += 2)
            {
                string option = args[i];
                if (option != "--infile" && option != "--outfile" && option != "--type")
                    return UsageError("Unknown option: " + option);
                if (options.ContainsKey(option))
                    return UsageError("Duplicate option: " + option);
                if (i + 1 >= args.Length || string.IsNullOrWhiteSpace(args[i + 1]) ||
                    args[i + 1].StartsWith("--", StringComparison.Ordinal))
                    return UsageError("Missing value for " + option);
                options.Add(option, args[i + 1]);
            }

            if (!options.TryGetValue("--infile", out string input) ||
                !options.TryGetValue("--outfile", out string output))
                return UsageError("Both --infile and --outfile are required.");
            options.TryGetValue("--type", out string type);

            ExporterDescriptor exporter;
            string extension;
            try
            {
                extension = Path.GetExtension(input).ToLowerInvariant();
                if (extension != ".eds" && extension != ".xdd")
                    return UsageError("Unsupported input extension: " + extension);

                exporter = FindMatchingExporter(output, type);
                if (exporter == null)
                    return UsageError("Unknown, ambiguous or incompatible output format. Check --outfile and --type.");
            }
            catch (ArgumentException ex)
            {
                return UsageError(ex.Message);
            }

            Warnings.warning_list.Clear();
            var failure = ExitCode.Input;
            try
            {
                EDSsharp device;
                if (extension == ".xdd")
                {
                    device = XddLoader.Load(input);
                    device.projectFilename = input;
                }
                else
                {
                    device = new EDSsharp();
                    device.Loadfile(input, strict: true);
                    foreach (int address in device.md.objectlist.Values)
                    {
                        // SupportedObjects reads hexadecimal addresses through signed Int16.
                        ushort index = unchecked((ushort)address);
                        if (!device.ods.ContainsKey(index))
                            throw new InvalidDataException($"Missing mandatory OD entry 0x{index:X4}.");
                    }
                }

                failure = ExitCode.Output;
                Export(Path.GetFullPath(output), exporter, device);
            }
            catch (Exception ex)
            {
                string path = failure == ExitCode.Input ? input : output;
                Console.Error.WriteLine($"{failure} error ({path}): {ex.Message}");
                return (int)failure;
            }
            finally
            {
                foreach (string warning in Warnings.warning_list)
                    Console.Error.WriteLine("WARNING: " + warning);
            }

            Console.WriteLine("Successful conversion");
            return (int)ExitCode.Success;
        }

        private static string TypeName(ExporterDescriptor exporter) => exporter.Description.Replace(" ", "");

        private static ExporterDescriptor FindMatchingExporter(string output, string type)
        {
            string extension = Path.GetExtension(output);
            var candidates = Filetypes.GetExporters().Where(exporter =>
                exporter.Filetypes.Contains(extension, StringComparer.OrdinalIgnoreCase) ||
                (extension.Length == 0 && exporter.Flags.HasFlag(ExporterDescriptor.ExporterFlags.CanOpenNode)));

            if (type != null)
                candidates = candidates.Where(e => TypeName(e).Equals(type, StringComparison.OrdinalIgnoreCase));

            var matches = candidates.Take(2).ToArray();
            return matches.Length == 1 ? matches[0] : null;
        }

        private static void Export(string path, ExporterDescriptor exporter, EDSsharp device)
        {
            string directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException(directory);
            device.fi.exportFolder = directory;
            string name = Path.GetFileName(path);
            string stem = Path.GetFileNameWithoutExtension(name);
            if (string.IsNullOrEmpty(stem) || name == "." || name == "..")
                throw new ArgumentException("Expected an output filename.");

            // Preserve the basename embedded in XDD and C while isolating failed writes.
            string stage = Path.Combine(directory, ".edssharp-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(stage);
            bool complete = false;
            try
            {
                exporter.Func(Path.Combine(stage, name), new List<EDSsharp> { device });
                if (exporter.Flags.HasFlag(ExporterDescriptor.ExporterFlags.CanOpenNode))
                {
                    string header = stem + ".h";
                    string backup = Path.Combine(stage, header + ".bak");
                    PublishFile(stage, directory, header, backup);
                    try
                    {
                        PublishFile(stage, directory, stem + ".c");
                    }
                    catch
                    {
                        string target = Path.Combine(directory, header);
                        if (File.Exists(backup))
                            File.Replace(backup, target, null);
                        else
                            File.Delete(target);
                        throw;
                    }
                }
                else
                {
                    PublishFile(stage, directory, name);
                }
                complete = true;
            }
            finally
            {
                try
                {
                    // Do not delete the user's last good copy if rollback itself failed.
                    if (!complete && File.Exists(Path.Combine(stage, stem + ".h.bak")))
                        Console.Error.WriteLine("Header backup retained in " + stage);
                    else
                        Directory.Delete(stage, true);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Console.Error.WriteLine($"WARNING: Could not remove {stage}: {ex.Message}");
                }
            }
        }

        private static void PublishFile(string stage, string directory, string file, string backup = null)
        {
            string target = Path.Combine(directory, file);
            string source = Path.Combine(stage, file);
            if (File.Exists(target))
                File.Replace(source, target, backup);
            else
                File.Move(source, target);
        }

        private static int UsageError(string message)
        {
            Console.Error.WriteLine(message);
            PrintHelpText(Console.Error);
            return (int)ExitCode.Usage;
        }

        private static void PrintHelpText(TextWriter writer)
        {
            writer.WriteLine("Usage: EDSSharp --infile INPUT --outfile OUTPUT [--type EXPORTER]");
            writer.WriteLine("Input must be .xdd or .eds. Specify --type for ambiguous extensions or a C output stem.");
            writer.WriteLine("Example: EDSSharp --infile project.xdd --outfile OD.h --type CanOpenNodeV4");
            foreach (var exporter in Filetypes.GetExporters().OrderBy(TypeName, StringComparer.Ordinal))
                writer.WriteLine($"  {TypeName(exporter)} [{string.Join(",", exporter.Filetypes)}]");
        }
    }
}
