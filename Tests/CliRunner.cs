using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Tests
{
    internal sealed class CliRunner
    {
        public int ExitCode { get; private set; }
        public string Output { get; private set; }
        public string Error { get; private set; }

        public static CliRunner Run(string directory, params string[] args)
        {
            var start = new ProcessStartInfo
            {
                WorkingDirectory = directory,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            string cli = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EDSSharp");
#if NETFRAMEWORK
            start.FileName = cli + ".exe";
            start.Arguments = string.Join(" ", args.Select(arg => "\"" + arg + "\""));
#else
            start.FileName = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
            start.ArgumentList.Add(cli + ".dll");
            foreach (string arg in args)
                start.ArgumentList.Add(arg);
#endif
            using (var process = Process.Start(start))
            {
                var output = process.StandardOutput.ReadToEndAsync();
                var error = process.StandardError.ReadToEndAsync();
                if (!process.WaitForExit(30000))
                {
                    process.Kill();
                    process.WaitForExit();
                    throw new TimeoutException("EDSSharp conversion exceeded 30 seconds.");
                }
                return new CliRunner
                {
                    ExitCode = process.ExitCode,
                    Output = output.GetAwaiter().GetResult(),
                    Error = error.GetAwaiter().GetResult()
                };
            }
        }
    }
}
