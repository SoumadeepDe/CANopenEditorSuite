# Phase 2 engineering report

17 December 2026 · `development/architecture-analysis` · changes relative to `f82f9d0`

**Linux verification passed.** The portable library, CLI and Avalonia editor compile on Ubuntu 24.04 x64. Both test suites pass under .NET SDK 8.0.428. The native Windows control run and hosted CI remain unverified. Phase 3 has not started.

[Reproduce the build](LINUX_BUILD.md) · [Fixture manifest](../Tests/FIXTURES.md) · [Worker review](DELEGATION_LOG.md) · [Roadmap](DEVELOPMENT_ROADMAP.md)

## Evidence

| Run | Library and CLI | GUI2 headless | Scope |
| --- | --- | --- | --- |
| Original source, Debug | 187 passed, 7 failed | 13 passed | Temporary baseline with two build prerequisites worked around |
| Phase 2, clean Debug | 227 passed, 0 failed | 13 passed, 0 failed | 240 total, 0 skipped |
| Phase 2, clean Release | 227 passed, 0 failed | 13 passed, 0 failed | 240 total, 0 skipped |

The original checkout had no tags. The original Git describe command failed there, and an unmodified source archive reproduced MSB3073 with exit 128. In a temporary baseline copy the version command was replaced with a constant. The original protoc path then failed with exit 127 when the custom NuGet cache path lacked a final separator. Supplying the separator allowed the original tests to run. All seven failures attempted to launch EDSSharp.exe on Linux.

The final clean test used a fresh local clone with the working changes copied in, a path containing spaces, and a custom package cache without a trailing separator. SHA-256 comparison of the tracked input files before and after the portable builds found no changes. No generated CanOpen.cs appeared under libEDSsharp/proto. [Build checks](../build/check-linux-build.sh) passed for archive, untagged, tagged and incremental cases in both configurations.

The Windows solution cross-compiled on Linux with `EnableWindowsTargeting=true` for BuildNet481 and BuildNet8. Debug was checked during implementation and Release on the final source copy. Both targets completed with zero errors. The Windows runtime and control harness need a native runner. The [workflow](../.github/workflows/dotnet.yml) adds the harness on net481 and Linux Debug and Release jobs with test reports. No remote workflow was triggered.

## Changes and regression coverage

| Area | Change | Evidence |
| --- | --- | --- |
| D01 · Build | Version fallback, quoted NuGet paths, declared per-framework generated C# output and stale source exclusion. Retained Windows restore graphs. | [Library target](../libEDSsharp/libEDSsharp.csproj), [Linux checks](../build/check-linux-build.sh) |
| D05 · CLI status | Distinct usage, input and output statuses. Preserve import warnings. Fail on rejected entries and missing declared mandatory addresses while retaining tolerant library loading. | [CLI](../EDSSharp/Program.cs), [EDS loader](../libEDSsharp/CanOpenEDS.cs), [failure cases](../Tests/CLITest.cs) |
| D05 · Failed writes | Stage outputs beside the destination and roll back a first file if publishing the second fails. Retain a backup if recovery itself fails. | [Existing pair, absent header and blocked destination cases](../Tests/CLITest.cs) |
| D08 · Exporters | Independent flag bits, explicit type constrained by extension, case-insensitive matching and extensionless C stems. The HTML descriptor now invokes the HTML writer and escapes device text. | [Descriptor flags](../libEDSsharp/IFileExporter.cs), [HTML](../libEDSsharp/DocumentationGenHtml.cs), [content and selection tests](../Tests/CLITest.cs) |
| D10 · Test portability | Per-case working folders, concurrent stdout/stderr capture, timeout, dotnet CLI DLL on net8 and the Windows executable on .NET Framework. | [Runner](../Tests/CliRunner.cs), [schema imports](../Tests/XddLoaderTests.cs), [fixtures](../Tests/FIXTURES.md) |
| Dependencies | Moved both existing AutoMapper references from 16.2.0 to 16.3.0 after NuGet reported two NU1903 warnings. The two package LICENSE.md files compared identically. | [Constructor advisory](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh), [depth advisory](https://github.com/advisories/GHSA-gpwp-5797-mjff), [mapping tests](../Tests/EDSMappingTests.cs) |

All 16 registered exporters were smoke-tested with [minimal_project.xdd](../Tests/minimal_project.xdd). The initial smoke test exposed the HTML-to-Markdown misrouting despite a successful process status. The added regression checks actual content. For legacy and V4 generation, a line comparison of OD.c and OD.h against baseline output for that fixture found only the expected generator-version comment differences. A separate XDD → EDS → XDD conversion completed. These checks do not establish fidelity for every file or stack.

## Remaining limits and decision

- Existing warnings include XML documentation issues, lowercase generated schema types, a nullable GUI2 dictionary lookup and a WinForms resource warning. The update cleared the two observed direct AutoMapper advisory warnings. No comprehensive dependency or redistribution review was performed. Preserve GPL notices and review the existing AutoMapper licensing options before distribution.
- The CLI rejects contradictory type and extension combinations that older builds could accept. External clients compiled against the old numeric CanOpenNode flag value must rebuild. Legacy and V4 exporter implementations and file schemas were retained.
- Input checks cover structural failures and selected missing entries. Full model and PDO validation, handling concurrent writers, crash recovery, firmware compilation and broader format parity remain later work. The network PDO report still emits HTML under its legacy .md descriptor.
- Verify hosted jobs on the next authorized push. Before making GUI2 the production editor, prove the Phase 3 workflow on a real Linux desktop with the existing fixtures, preserve unedited fields and dirty state, then compare V4 output with the CLI. Continue to support the Windows editor while those checks are pending.
