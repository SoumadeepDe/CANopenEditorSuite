# Phase 4.5 · Professional desktop workstation

18 December 2026 · Desktop review candidate on `development/architecture-analysis`, based on `1af2e07` and the existing uncommitted Phase 3 and 4 implementation. No commit, push, merge or Phase 5 work. Desktop acceptance remains with Soumadeep De.

## Start the Linux x64 build

From a graphical Linux session run the following in a terminal. Keep the executable alongside its files and Profiles directory.

```sh
cd ~/software-projects/CANopenEditorSuite
./EDSEditorGUI2/bin/Phase45/self-contained/EDSEditorGUI2
```

The self-contained folder includes .NET 8.0.34, its license and notices. The smaller framework-dependent build uses an existing .NET 8 installation. For the local SDK layout run

```sh
cd ~/software-projects/CANopenEditorSuite
DOTNET_ROOT="$HOME/.dotnet" ./EDSEditorGUI2/bin/Phase45/framework-dependent/EDSEditorGUI2
```

These are local review folders in ignored build output. They require a Linux desktop, X11 or XWayland and the native Avalonia prerequisites. They contain the existing bundled profiles. No system packages or server settings were changed. The directory sizes are about 104 MiB and 34 MiB respectively.

## Startup and scope

Both Debug and Release outputs were present at entry. The original Release assembly contained the GUI2 device tabs and the ProjectWindow and DictionaryWindow resources. Program starts App. App previously created MainWindow, where New used an in-memory protobuf network. Opening an XDD launched ProjectWindow, then Ctrl+D launched the separate dictionary editor. This explains why both visual generations were present. The previous desktop machine's exact binary was unavailable for hash comparison.

Normal startup now opens WorkbenchWindow. New embeds the repository's minimal device as an unsaved ten-object XDD 1.1 starter. Open goes straight to the object dictionary. The optional `--legacy-network` launch argument preserves access to the original nonpersistent network workflow. Legacy WinForms and CLI entry points were left alone in this phase.

- File, Edit, Device, Tools, View and Help expose implemented commands. The toolbar, status bar and diagnostics share document state. Use F7 for classic PDO mapping checks and F8 for output. Generation uses the saved XDD snapshot and an output folder without existing OD.h or OD.c files.
- Device Information edits product and vendor names, LSS slave and master, boot-up master and supported rates. IDs are displayed as supplied. Unsupported rates and unrelated source metadata remain in XML. A missing or ambiguous source section can prevent editing.
- Ctrl+D opens the dictionary. Ctrl+F finds names or hex addresses. Choose an index range and click a header to sort parents. Space or double-click expands members. Ctrl+C copies the selected row. The inspector handles scalar defaults, manufacturer objects, contiguous members, move and confirmed delete. Undo first resets a pending draft. Use Apply or Reset before switching sections.
- TPDO and RPDO show existing pairs, status, communication parameters, active signals, bit offsets and unused capacity. Append, Enter or drop a target. Select a signal and use Move up, Move down, Alt+arrows or Delete. Advanced words and spare slots remain available. Apply validates with the existing backend. Unsupported mappings cannot be committed.
- Profiles uses XPD or XDD 1.1 sources. Search and select objects, enter decimal offsets, preview and explicitly confirm. A conflict blocks the transaction and reports the first conflicting address. Changing inputs invalidates the plan. Disabled copies retain their state.
- Modules remains visibly unavailable. No GUI conversion, general import/export, extended CAN identifiers, FD, timing editor or new firmware format was introduced. The [Phase 4 editing limits](PHASE_4_RESULTS.md) still apply. Validate covers active classic PDO mapping and pair presence. It is not a complete CANopen conformance check.

## Visual evidence

All PNGs are in `/home/soumadeep/software-projects/CANopenEditorSuite/docs/phase-4.5/screenshots/`. The [design record](phase-4.5/DESIGN.md) includes pre-implementation observations and layout drawings. The [desktop checklist](phase-4.5/DESKTOP.md) covers remaining physical checks.

| Evidence | Capture method |
|---|---|
| [Before New](phase-4.5/screenshots/before/new.png), [old dictionary](phase-4.5/screenshots/before/tab1.png), [old mapping](phase-4.5/screenshots/before/tab2.png) | Compiled original Avalonia views on Skia before UI changes |
| [Empty](phase-4.5/screenshots/framework-dependent-empty.png), [device](phase-4.5/screenshots/framework-dependent-device.png), [search](phase-4.5/screenshots/framework-dependent-search.png) | Framework-dependent Release on Xvfb at 1280×720 |
| [Dictionary](phase-4.5/screenshots/self-contained-dictionary.png), [search](phase-4.5/screenshots/self-contained-search.png) | Self-contained Release on Xvfb at 1920×1080 |
| [125%](phase-4.5/screenshots/dpi125-dictionary.png), [150%](phase-4.5/screenshots/dpi150-dictionary.png), [200%](phase-4.5/screenshots/dpi200-dictionary.png) | Private X11 display, Avalonia global scale factor, respective client sizes 1366×768, 1920×1080 and 2560×1440 |
| [Populated device](phase-4.5/screenshots/device.png), [dictionary 1280×720](phase-4.5/screenshots/dictionary-1280.png), [properties 1920×1080](phase-4.5/screenshots/properties-1920-dark.png) | Real WorkbenchWindow rendered offscreen by Avalonia Headless with Skia and Inter |
| [TPDO](phase-4.5/screenshots/tpdo.png), [RPDO](phase-4.5/screenshots/rpdo-dark.png), [profile confirmation](phase-4.5/screenshots/profiles-dark.png), [invalid input](phase-4.5/screenshots/validation.png), [diagnostics](phase-4.5/screenshots/diagnostics-dark.png) | Same offscreen application using a generated, saved and reopened AX-24 fixture with 24 objects and three PDO pairs |

No attached display was available. An Ubuntu Xvfb package was downloaded and extracted under a temporary directory without installation. A private authenticated X server ran with TCP disabled. X11 input clicked New, used Ctrl+D and Ctrl+F and typed 1017. The capture harness checked client dimensions. The first high-DPI probe raced initial window sizing. Waiting for startup and checking actual dimensions fixed the capture. Files containing `-x125`, `-x150` and `-x200` are additional scaled Skia render targets, distinct from the native X11 captures.

Inspection revealed truncated address digits, narrow headers, a black dark-theme header strip, an overlapping diagnostics heading, stale preview frames, crowded mapping actions and insufficient dictionary space at 125%. Iterations adjusted minimum column widths, text trimming and tooltips, header styling, diagnostics rows, render synchronization, mapping heights and explorer collapse. Very small logical viewports require scrolling. Long names and defaults use ellipses with tooltips. There is no claim of physical HiDPI, native picker, full mouse drag-and-drop, screen reader, compositor, Windows, macOS, bus or firmware qualification.

## Regression results

| Configuration | Backend and CLI | GUI | Total | Failures | Skips |
|---|---:|---:|---:|---:|---:|
| Debug | 258 | 33 | 291 | 0 | 0 |
| Release | 258 | 33 | 291 | 0 | 0 |

The original 281 tests remain. Ten additional cases cover navigation, empty and invalid states, shortcuts and focus, metadata preservation, profile collisions and stale previews, both PDO directions, draft protection, undo/redo, save failure, V4 output protection, themes, resizing, rendering and a second performance trial. Backend tests still compare saved-device V4 output with the CLI. The two routes share the exporter. C compilation and hardware validation were outside the trial.

Full TRX reports, build logs and separate benchmark runs are in `EDSEditorGUI2/bin/Phase45/verification/`. The first combined runner stopped after Debug and was repeated to completion. Existing warnings include nullability and AVLN3001 on views constructed with owner or document arguments. These views are created directly and exercised by rendering tests. No new package references were added.


## 5,000-object performance

Ubuntu 24.04.5 x64, Intel Xeon W-2265, .NET SDK 8.0.428, runtime 8.0.34, Avalonia 11.1.5, Headless Skia with Inter, scale 1. The [two trials](../GUITests/ProjectWindowTests.cs) build the same synthetic device and time 100 select, scroll, default edit and Apply cycles. The 95th sorted sample is p95. Workbench uses a 1280×720 window and additionally captures one rendered frame per interaction. The timing before capture excludes that step. RSS covers the complete test process.

| Full suite | Open and show ms | Interaction p95 ms | With frame p95 ms | RSS MiB |
|---|---:|---:|---:|---:|
| Phase 4 Release reference | 382.3 | 27.69 | — | 212 |
| Original window Debug | 374.1 | 14.01 | — | 261 |
| Original window Release | 383.5 | 17.84 | — | 254 |
| Workbench Debug | 657.0 | 15.84 | 21.95 | 249 |
| Workbench Release | 629.7 | 33.26 | 34.90 | 252 |

Release workbench opening took 247.4 ms longer than the Phase 4 reference. Timing checkpoints measured 337.7 ms parsing, 7.4 ms constructing the window, 39.4 ms attaching the document and 245.2 ms showing the window and draining UI work. Initial presentation is a significant cost even with row virtualization. The new grid displays eight columns and a bound inspector. This test does not isolate the cost of individual controls. Structural commands still copy and reparse XML. Interaction comfortably met the 100 ms target. RSS was 40 MiB over the historical full-suite reference, with the old window in the same larger test host also above that reference.

Three isolated Release processes per window, before the final count-label and timing-instrumentation changes, gave the following results. Each process ran just one benchmark. No local assistant was active during these runs.

| Trial | Open and show ms | Interaction p95 ms | With frame p95 ms | RSS MiB |
|---|---:|---:|---:|---:|
| Original 1 | 1179.0 | 34.60 | — | 177 |
| Original 2 | 1172.4 | 35.06 | — | 176 |
| Original 3 | 1207.9 | 33.70 | — | 177 |
| Workbench 1 | 1561.7 | 37.13 | 38.74 | 202 |
| Workbench 2 | 1626.6 | 44.95 | 48.01 | 206 |
| Workbench 3 | 1604.6 | 40.96 | 45.03 | 210 |

Isolated median opening increased by 425.6 ms and RSS by 29 MiB. These trials include cold initialization in the test host. The workbench also captures frames. Timings do not include desktop compositor latency. Physical scrolling, very large imports and long undo histories remain review items.

## Reproduce

```sh
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$DOTNET_ROOT:$PATH"
export CANOPEN_SCREENSHOTS="$PWD/docs/phase-4.5/screenshots"
./build/linux.sh Debug
./build/linux.sh Release
for name in MeasureLargeDictionary MeasureWorkbenchDictionary
do
  dotnet test GUITests/GUITests.csproj --no-build -f net8.0 -p:BuildNet8=true -c Release \
    --filter "FullyQualifiedName~$name" --logger "console;verbosity=detailed"
done
dotnet publish EDSEditorGUI2/EDSEditorGUI2.csproj -c Release -f net8.0 -p:BuildNet8=true \
  -r linux-x64 --self-contained true -o EDSEditorGUI2/bin/Phase45/self-contained
dotnet publish EDSEditorGUI2/EDSEditorGUI2.csproj -c Release -f net8.0 -p:BuildNet8=true \
  -r linux-x64 --self-contained false -o EDSEditorGUI2/bin/Phase45/framework-dependent
```

The screenshot environment variable enables the offscreen suite. Native captures came from the separately launched published binaries. A fresh publish requires the .NET runtime packs. Include the repository license and applicable third-party notices when preparing local review copies.

## Change inventory

- EDSEditorGUI2 startup and project resources, Workbench.axaml, WorkbenchWindow, DevicePage, DictionaryPage, ProfilesPage, PdoEditor, WorkbenchViewModel, DictionaryRows, PdoSignals and PdoEditorViewModel.
- libEDSsharp/XddWorkspace.cs adds detached read access and uses existing transactions. No Phase 4.5 changes to CLI, WinForms or the V4 exporter.
- GUITests/TestAppBuilder.cs, ProjectWindowTests.cs and WorkbenchTests.cs cover the new paths.
- [Architecture](ARCHITECTURE.md), [roadmap](DEVELOPMENT_ROADMAP.md), [delegation log](DELEGATION_LOG.md), this report and [design, checklist and evidence](phase-4.5/).

Git includes pre-existing Phase 3 and 4 changes. Outputs are uncommitted. The measured local assistant work comprised 3,437 input and 8,510 output tokens over 407.769 inference seconds, with one additional interrupted request without counters.
