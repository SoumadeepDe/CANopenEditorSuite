using System;
using System.Collections.Generic;
using System.IO;

namespace libEDSsharp
{
    /// <summary>Shared device operations for the CLI and editor.</summary>
    public static class DeviceOperations
    {
        /// <summary>Load an XDD device and initialize its project path.</summary>
        public static EDSsharp OpenXdd(string path)
        {
            var device = XddLoader.Load(path);
            device.projectFilename = path;
            return device;
        }

        /// <summary>Stage output beside the destination and publish the resulting file or CANopenNode pair.</summary>
        public static void Export(string output, ExporterDescriptor exporter, EDSsharp device)
        {
            string path = Path.GetFullPath(output);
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
                        Warnings.AddWarning("Header backup retained in " + stage);
                    else
                        Directory.Delete(stage, true);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Warnings.AddWarning($"Could not remove {stage}: {ex.Message}");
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
    }
}
