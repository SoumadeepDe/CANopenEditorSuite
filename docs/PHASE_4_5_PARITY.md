# Phase 4.5 · GUI1 parity and XDD correction

**Desktop review candidate. Acceptance remains open.** [118 grouped capabilities](parity/MATRIX.md) · 30 complete · 48 partial · 37 missing · 3 intentionally excluded. These are source-based workflow assessments with selected functional checks. GUI1 itself has not been run on Windows here. [Form and handler inventory](parity/GUI1_TRACE.md) · [Screenshots](parity/screenshots) · [Desktop checklist](phase-4.5/DESKTOP.md)

**312 passing per configuration**, 275 library and integration tests plus 37 GUI tests, zero skipped or failed. 21 more cases than the previous 291. The two additional runs of TimingEditor against a separate device do not inflate that count.

**Delegation** · 3,434 input and 8,496 output tokens, 480.891 inference seconds. Five of six assignments contributed after corrections, or 83.3%. Estimated local implementation share about 7% by weighted task credit, low confidence. Savings cannot be identified from the available cloud counters. [Method and history](parity/EFFICIENCY.md) · [Attempt log](parity/delegation.jsonl)

## Launch and transfer

From the checkout on development/architecture-analysis, HEAD 1af2e07 plus existing and new uncommitted work. The previous Phase45 publish remains separate. Per the owner's direction the transfer archive remains in bin. No external send was performed.

```sh
cd ~/software-projects/CANopenEditorSuite/EDSEditorGUI2/bin/Phase45-Parity
sha256sum -c SHA256SUMS
./linux-x64/EDSEditorGUI2
# Or supply a local path
./linux-x64/EDSEditorGUI2 ../../../Tests/minimal_project.xdd
```

Transfer CANopenEditorSuite-4.5-parity-linux-x64.tar.gz and SHA256SUMS together. On the laptop verify the hash in a fresh directory, extract with tar -xzf CANopenEditorSuite-4.5-parity-linux-x64.tar.gz and launch ./linux-x64/EDSEditorGUI2. The .NET runtime is bundled. A compatible Linux x64 desktop with native graphics and font libraries is still required. The sibling framework-dependent/EDSEditorGUI2 uses installed .NET 8.

## Why timing was missing

[GUI1 DevicePDOView2](../EDSEditorGUI/DevicePDOView2.cs#L284) enables inhibit and SYNC for TX and the timer for both directions. It displays slot values at line 389 and [writes through PDOHelper](../EDSEditorGUI/DevicePDOView2.cs#L834) when saving. [Older GUI2](../EDSEditorGUI2/Views/DevicePDOView.axaml#L53) showed blue text boxes without bindings or a connected Save command. The Phase 4 command and [original redesign scope](PHASE_4_5_RESULTS.md) omitted timing editing. The workbench never exposed a working GUI2 timing command. The omission was a migration gap. The prior XML edits targeted COB-ID, transmission and mapping defaults, leaving timing nodes present. The historical desktop executable was not replayed against all user files.

[ConfigurePdo](../libEDSsharp/XddPdo.cs) now handles optional typed timing defaults, checks existing allocation, limits and disabled state, and verifies projection before publishing. Existing records retain absent members, reserved 04, untouched values, original equivalent spellings and spare slots unless clearing was requested. New pairs use the existing isolated V4 helper. [Timing draft](../EDSEditorGUI2/ViewModels/PdoTiming.cs) participates in Apply changes, reset, pending navigation, undo and redo. Unallocated or incompatible optional fields stay hidden. A valid enabled pair and supported active mappings are still required. Inactive toggles COB-ID bit 31 independently of the node expression. No FD or extended identifiers.

| Member | Direction | Units | Accepted numeric domain |
|---|---|---|---|
| 01 COB-ID | Both | Classic CAN ID | Nonzero 11-bit, supported flags and optional $NODEID+ |
| 02 Transmission | Both | Mode | 0–240, 254, 255 |
| 03 Inhibit | TPDO | 100 µs ticks | 0–65535 |
| 05 Event timer | TPDO and allocated RPDO | ms | 0–65535 |
| 06 SYNC start | TPDO | Counter | 0–240 |

## Functional evidence

- Existing [minimal_project.xdd](../Tests/minimal_project.xdd) lacks PDO pairs. [ParityTests](../Tests/ParityTests.cs) create pairs, edit unrelated fields, check XML node equality, save and reopen, validate maximums, invalid direction, undo and redo, and inspect generated V4 constants. Eleven copy-only writer smoke cases check nonempty output, refusal of existing paths and unchanged project association.
- [WorkbenchTests](../GUITests/WorkbenchTests.cs) run TimingEditor in both directions on the existing DS301_profile.xpd, an XDD 1.1 profile. DS301_profile_old.xpd verifies absent RPDO 05. A second invocation used the existing [CANopenDemo demoDevice.xdd](https://github.com/CANopenNode/CANopenDemo/blob/master/demo/demoDevice.xdd), SHA-256 34fd2c801c0a1fc4eefae6a1faa30341755ab2023a9602d4cb6c571cc89e292c. The source remained byte-identical. No private laptop files were available.
- On separate temporary copies, reject 65536, set 5678 ms on each direction, TX inhibit 1234 ticks and SYNC 123, save, reopen, change 1017, save and compare all selected communication defaults. Check OD.c for 0x162E, 0x04D2 and 0x7B as applicable. These are literal presence checks alongside indexed XDD assertions. They do not certify firmware operation or code placement in every vendor device. [TX](parity/screenshots/demo/existing-2.png) · [RX](parity/screenshots/demo/existing-3.png) · [Rejected value](parity/screenshots/demo/invalid-timing-2.png).
- Device settings add IDs, guarding, granularity, version, creator, modifier and pair totals. The file version and creator propagate to matching profile attributes, preserving divergent values. The inspector adds protected disable, clone, storage, count label, TPDO flags and SRDO metadata on supported entries. Profiles gained visible selection and clear. F7 includes compound counts. File offers saved-device copy exports, Ctrl+E and HTML output via Ctrl+P. Dropping a single local XDD on the toolbar and launching with an XDD reuse the document guard.
- The default WorkbenchWindow is separate from --legacy-network. Device, dictionary, PDO and profile pages are the primary application. Changed code includes EDSEditorGUI2/App.axaml.cs, Views/{WorkbenchWindow,DevicePage,DictionaryPage,ProfilesPage,PdoEditor}, ViewModels/{WorkbenchViewModel,PdoEditorViewModel,PdoSignals,PdoTiming}, libEDSsharp/{XddPdo,XddWorkspace,XddParity}, Tests/ParityTests.cs and GUITests/WorkbenchTests.cs. Documentation includes architecture, roadmap, desktop checks, delegation and parity records. The verification directory records full working-tree status including prior work.

## Reproduction

```sh
cd ~/software-projects/CANopenEditorSuite
export PATH="$HOME/.dotnet:$PATH" DOTNET_ROOT="$HOME/.dotnet"
./build/linux.sh Debug
./build/linux.sh Release
CANOPEN_DEVICE_TEST=/path/to/demoDevice.xdd dotnet test GUITests/GUITests.csproj --no-restore -p:BuildNet8=true -f net8.0 --filter FullyQualifiedName~TimingEditor
```

## Remaining scope

The [matrix](parity/MATRIX.md) records differences, impacts and decisions. No multi-device or network session, general preserving EDS/DCF/XDC/protobuf import, module browser, full commissioning editor, full type and address editing, PDO pair deletion or movement, report preview/printing, warning mask or persistent MRU. Derived outputs can omit unsupported metadata. Use the source XDD as the authoritative project and review outputs before firmware use. This work does not qualify new interchange formats. Existing generated-schema, nullable and Avalonia constructor warnings remain. No physical desktop, Windows GUI1 runtime, native compositor drag or hardware verification. No Phase 5, commit, merge, push or main modification.

## 5,000-entry performance and display evidence

Ubuntu 24.04.5 x64, Xeon W-2265, .NET SDK 8.0.428, Avalonia Headless Skia, scale 1, [ProjectWindowTests](../GUITests/ProjectWindowTests.cs#L142). Times in ms, process RSS in MiB. These measure application work including a rendered-frame sample. They exclude physical input and compositor latency.

| Run | Open/show | Interaction p95 | Including frame p95 | RSS |
|---|---:|---:|---:|---:|
| Phase 4 Release comparison window | 382.3 | 27.69 | — | 212 |
| Current Release comparison window | 351.4 | 11.88 | — | 257 |
| Phase 4.5 Release workbench | 629.7 | 33.26 | 34.90 | 252 |
| Current Release workbench | 668.4 | 22.42 | 26.03 | 261 |
| Current Debug workbench | 683.4 | 26.07 | 28.78 | 259 |

Workbench opening was 38.7 ms slower (6.1%) and RSS 9 MiB higher. Interaction was 10.84 ms faster and below 100 ms. Parsing took 275.6 ms, shell 13.1, attach 45.0 and showing 334.7. Previous label-layout runs on this host ranged from 621.9 to 771.3 ms, with 278.7 to 358.3 ms spent showing the window. A single full-suite sample does not establish a persistent slowdown. The original comparison window also showed higher process memory than Phase 4. Shared-process test order and frame allocations limit attribution. Retain the separate baselines.

The [screenshots](parity/screenshots) include offscreen light and dark Skia tests and private Xvfb/X11 captures of the self-contained binary with the public device. The standard series is 1280×720, self-contained 1920×1080 and dpi200 2560×1440 at 200%. Each native series covers file menu, device, dictionary, both PDOs and profiles. The device form initially clipped the guarding slave label. An explicit single-line presenter corrected it. The 720px PDO workspace scrolls to reach lower editing actions. Long dictionary values may elide inside columns. Inspect [native TPDO](parity/screenshots/standard-tpdo.png), [native RPDO](parity/screenshots/self-contained-rpdo.png), [CANopenNode properties](parity/screenshots/node-properties.png), [profiles](parity/screenshots/profiles-dark.png), [empty shell](parity/screenshots/empty-1280.png) and [diagnostics](parity/screenshots/diagnostics-dark.png). The full test logs, TRX, native harness and Git snapshot are under EDSEditorGUI2/bin/Phase45-Parity/verification. The harness references temporary paths on this host.
