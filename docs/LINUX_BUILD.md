# Linux build and test guide

The portable build covers libEDSsharp, the EDSSharp CLI, EDSEditorGUI2 and their two xUnit suites. The existing Makefile targets the legacy Windows editor. Use [build/linux.sh](../build/linux.sh) for Linux development.

## Environment

Verified on Ubuntu 24.04 x86-64 with Bash, Git, standard GNU utilities and the Microsoft .NET 8 SDK 8.0.428. The working SDK includes the runtime. The [SDK policy](../build/global.json) applies from the build directory and allows later patches in the same feature band. The first build needs access to NuGet. The script uses dotnet on PATH or falls back to `~/.dotnet/dotnet`.

For a new Linux x64 machine with no SDK, the following optional user-local setup uses Microsoft's SDK archive and the SHA-512 value from the [8.0 release metadata](https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/8.0/releases.json). It requires curl, tar and sha512sum. Use an empty install directory. No shell profile changes are required.

```bash
(
  set -eu
  archive=$(mktemp)
  trap 'rm -f "$archive"' EXIT
  curl --fail --location --retry 2 --output "$archive" \
    https://dotnetcli.blob.core.windows.net/dotnet/Sdk/8.0.428/dotnet-sdk-8.0.428-linux-x64.tar.gz
  echo "33212bb99a2bf003973d41106c7e8fe94208a12958ff601d4a476be379403c85a7dc9183a6ec64dfb44ded7102965be09f35add1758e68e9251bae7891d7b7bf  $archive" | sha512sum --check
  mkdir -p "$HOME/.dotnet"
  tar --keep-old-files -xzf "$archive" -C "$HOME/.dotnet"
)
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$DOTNET_ROOT:$PATH"
dotnet --info
```

No separate Mono, Visual Studio, system protoc or CAN hardware was required on the reference host. Headless Avalonia tests ran without a desktop session. A graphical display is required for interactive desktop use. Treat other architectures and distributions as unverified.

## Build from the repository root

```bash
./build/linux.sh Debug
./build/check-linux-build.sh Debug
./build/linux.sh Release
./build/check-linux-build.sh Release
```

The first script builds [Tests](../Tests/Tests.csproj) and [GUITests](../GUITests/GUITests.csproj) with `BuildNet8=true`, then runs their tests on net8.0. Project references build the library, CLI and GUI2. TRX reports are written to `Tests/bin/<configuration>/results/` and `GUITests/bin/<configuration>/results/`. The optional second script needs a Git checkout. It checks version metadata in temporary archive, untagged and tagged fixtures, then verifies incremental builds reuse the generated C# file. In an extracted source archive, run only the first script.

For a targeted rebuild or a single test group, run from the SDK policy directory.

```bash
cd build
dotnet build ../libEDSsharp/libEDSsharp.csproj -f net8.0 -c Release -p:BuildNet8=true
dotnet build ../EDSSharp/EDSSharp.csproj -f net8.0 -c Release -p:BuildNet8=true
dotnet build ../EDSEditorGUI2/EDSEditorGUI2.csproj -f net8.0 -c Release -p:BuildNet8=true
dotnet test ../Tests/Tests.csproj -f net8.0 -c Release -p:BuildNet8=true --filter FullyQualifiedName~CliTest
cd ..
```

The library retains both restore graphs for Windows compatibility. Its [build target](../libEDSsharp/libEDSsharp.csproj) resolves the pinned Google.Protobuf.Tools package, quotes paths and generates `obj/<configuration>/<framework>/CanOpen.cs`. Override `-p:ProtocPath=/absolute/path/to/protoc` for a compatible host executable. Old ignored `proto/*.cs` files are excluded. Tagged builds embed the Git description, untagged builds use an abbreviated revision, and source archives default to `1.0.0-archive`. Packagers may supply `-p:InformationalVersion=...`.

## Run the CLI

```bash
cli=EDSSharp/bin/Release/net8.0/EDSSharp.dll
output=$(mktemp -d)
dotnet "$cli" --help
dotnet "$cli" --infile Tests/minimal_project.xdd --outfile "$output/device.eds"
dotnet "$cli" --infile Tests/minimal_project.xdd --outfile "$output/OD.h" --type CanOpenNodeV4
ls -l "$output"
```

The output directory must already exist. Use the type names reported by `--help`. A unique extension may select the exporter automatically. For ambiguous extensions such as `.xdd`, `.nxdd`, `.md`, `.c` and `.h`, specify a matching type. An extensionless stem is accepted for explicit CANopenNode generators. Both generators write lowercase `.c` and `.h` files. An unrelated type and extension are rejected even when one of them is unambiguous.

| Exit | Meaning | Examples |
| --- | --- | --- |
| 0 | Success or help | Completed conversion, possibly with recoverable warnings |
| 2 | Usage or format selection | Duplicate option, missing value, unsupported input extension, ambiguous or conflicting output |
| 3 | Input failure | Missing file, malformed XDD, invalid EDS entry, missing declared mandatory object |
| 4 | Output failure | Missing destination directory, exporter exception, failed publication |

Use the exit status for automation. The CLI sends its diagnostics to stderr and success/help to stdout. Some legacy library routines also print progress to stdout. A missing EDS FileInfo section uses defaults and produces a warning. Strict EDS entry parsing is specific to the CLI. The existing one-argument library API retains tolerant parsing.

Output is staged beside the destination with its final basename. If publishing a generated source file fails, the CLI attempts to restore the old header or remove the newly created one. Recovery after a power loss, concurrent writers, semantic validation of all device data and compilation against stack headers require additional checks. The network report still uses its legacy `.md` registration for HTML content.

## Continuous integration

[The workflow](../.github/workflows/dotnet.yml) runs Linux Debug and Release jobs, collects TRX files and checks tracked inputs after the build. Windows retains both framework targets and runs the [WinForms control harness](../EditorRegressionTests/run-tests.ps1) for net481. Linux cross-compilation cannot establish Windows runtime behavior. See [Phase 2 results](PHASE_2_RESULTS.md) and the [fixture manifest](../Tests/FIXTURES.md).
