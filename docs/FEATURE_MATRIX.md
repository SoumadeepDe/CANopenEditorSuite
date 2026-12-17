# Feature matrix

> This section records the Phase 1 baseline. See [Phase 2 results](PHASE_2_RESULTS.md) for the updated build, CLI and test status.

Phase 1 · baseline `f82f9d0`. **Wired** means a source path exists. **Partial** means only part of the workflow exists. **Stub** indicates visible controls without a complete action. **—** means no corresponding path was found in the reviewed host. These are implementation observations, not test pass results. Phase numbers refer to the [roadmap](DEVELOPMENT_ROADMAP.md).

## Editor workflows

| Workflow | WinForms | Avalonia GUI2 | Backend or CLI | Target | Evidence |
| --- | --- | --- | --- | --- | --- |
| New device and device selection | Wired, tabs | Wired, list | CLI processes one device | 3 | [Form1](../EDSEditorGUI/Form1.cs#L669), [New](../EDSEditorGUI2/ViewModels/MainWindowViewModel.cs#L13), [list](../EDSEditorGUI2/Views/MainWindow.axaml#L46) |
| Open, save, Save As, dirty close | Wired with cancellation risk | Stub for file actions | Library readers/writers | 3 | [Save](../EDSEditorGUI/Form1.cs#L543), [menu](../EDSEditorGUI2/Views/MainWindow.axaml#L23) |
| Device metadata | Wired | Partial, product, vendor, LSS and baud rates | Model has richer metadata | 3 | [Windows](../EDSEditorGUI/DeviceInfoView.cs), [GUI2](../EDSEditorGUI2/Views/DeviceInfoView.axaml#L11) |
| Browse and edit OD fields | Wired | Partial, name, limits, default and storage bound. Actual value and denotation unbound | Numeric dictionary and access properties | 3–4 | [Windows](../EDSEditorGUI/DeviceODView.cs#L184), [GUI2](../EDSEditorGUI2/Views/DeviceODView.axaml#L75) |
| Add/delete index | Wired | Partial, Delete opens New Index dialog | Mutable OD | 4 | [Windows](../EDSEditorGUI/DeviceODView.cs#L819), [GUI2](../EDSEditorGUI2/Views/ODIndexRangeView.axaml.cs#L64) |
| Add/remove subentries | Wired | Partial, independent view model edits | Backend supports optional renumbering | 4 | [Windows](../EDSEditorGUI/DeviceODView.cs#L874), [GUI2](../EDSEditorGUI2/Views/DeviceODView.axaml.cs#L84), [model](../libEDSsharp/eds.cs#L1399) |
| Profile insertion, offsets and conflicts | Wired | Partial, preview and merge with aliasing risk | XDD loader and mapping | 4 | [Windows](../EDSEditorGUI/Form1.cs#L119), [GUI2](../EDSEditorGUI2/Views/MainWindow.axaml.cs#L224) |
| TPDO/RPDO mapping and communication fields | Wired, drag/drop, widths and slot changes | Stub, shared view for both directions, 64-bit ruler and zoom | PDOHelper and verification | 4 | [Windows](../EDSEditorGUI/DevicePDOView2.cs#L715), [tabs](../EDSEditorGUI2/Views/DeviceView.axaml#L17), [zoom](../EDSEditorGUI2/Views/DevicePDOView.axaml.cs#L18), [controls](../EDSEditorGUI2/Views/DevicePDOView.axaml#L28) |
| Warnings and invalid mappings | Warning dialogs | No equivalent end-to-end flow found | Global list and console output | 2–4 | [dialog](../EDSEditorGUI/Form1.cs#L219), [warning collector](../libEDSsharp/Warnings.cs#L42) |
| Modules | Partial, displays module data and extensions | Placeholder text | Module structures present | 6, scope review | [Windows](../EDSEditorGUI/ModuleInfo.cs#L39), [GUI2](../EDSEditorGUI2/Views/DeviceView.axaml#L24), [model](../libEDSsharp/eds.cs#L1679) |
| Network files and reports | Wired | Stub, in-memory list only | Network loader, writers and report | 6 | [Windows](../EDSEditorGUI/Form1.cs#L844), [network loader](../libEDSsharp/XddLoader.cs#L46) |

## Formats and generator access

I = import, O = output. Profile insertion merges selected objects into a device. It does not open a complete project. The CLI column describes one input device throughout, including when it emits a network container.

| Format or output | WinForms | GUI2 | CLI | Library evidence |
| --- | --- | --- | --- | --- |
| EDS | I/O | — | I/O | [sections](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/CanOpenEDS.cs#L834), [writers](../libEDSsharp/eds.cs#L1797) |
| DCF | I/O | — | O | [commissioning file](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/CanOpenEDS.cs#L1099) |
| XDD 1.0 | I/O via legacy export | Profile | I/O | [legacy descriptors](../libEDSsharp/CanOpenXDD.cs#L40) |
| XDD 1.1 full / stripped | I/O, separate export | Profile | I/O | [descriptors](../libEDSsharp/CanOpenXDD_1_1.cs#L50) |
| XDC 1.1 | I/O | Profile picker | O | [writer switches](../libEDSsharp/CanOpenXDD_1_1.cs#L60) |
| XPD | I/O and insert | Profile | — | [Windows Save As](../EDSEditorGUI/Form1.cs#L561), [GUI2 picker](../EDSEditorGUI2/Views/MainWindow.axaml.cs#L119) |
| NXDD 1.0 and 1.1 / NXDC 1.1 | I/O | — | O, single node | [1.0](../libEDSsharp/CanOpenXDD.cs#L48), [1.1](../libEDSsharp/CanOpenXDD_1_1.cs#L65) |
| Protobuf JSON / BINPB | I/O, marked experimental | Internal protobuf use only | O | [file conversion](../libEDSsharp/CanOpenXDD_1_1.cs#L224), [Windows](../EDSEditorGUI/Form1.cs#L521) |
| CANopenNode V4 and legacy C + H | O | Stub | O | [V4](../libEDSsharp/CanOpenNodeExporter_V4.cs#L54), [legacy](../libEDSsharp/CanOpenNodeExporter.cs#L68) |
| Device HTML / Markdown | Preview and Markdown export | — | O | [HTML](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/DocumentationGenHtml.cs#L38), [Markdown](../libEDSsharp/DocumentationGenMarkup.cs#L39), [preview](../EDSEditorGUI/Form1.cs#L1012) |
| Network PDO report | HTML preview | — | O, HTML content under a Markdown descriptor | [writer](../libEDSsharp/NetworkPDOreport.cs#L36), [preview](../EDSEditorGUI/Form1.cs#L949) |

**Format differences worth testing**

- [Windows import](../EDSEditorGUI/Form1.cs#L284) accepts more than the [CLI input switch](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSSharp/Program.cs#L50). An exporter registration says nothing about import availability.
- Of 16 literal descriptor registrations, the ambiguous extensions are `.xdd` (three variants), `.nxdd`, `.md`, `.h` and `.c` (two each). For example, use `--type CanOpenNodeV4` with `--outfile OD.h` to request both files. The current selector accepts unrelated types in the fallback path.
- [GUI XDC Save As](../EDSEditorGUI/Form1.cs#L631) normally sets commissioning on and stripping off. The [CLI XDC descriptor](../libEDSsharp/CanOpenXDD_1_1.cs#L60) turns both on. [Stripping](../libEDSsharp/CanOpenXDD_1_1.cs#L790) skips disabled objects. Compare outputs by explicit options before promising equivalence.

## Test inventory

Source count by method attribute, before expanding theory data. No pass rate is implied.

| Suite | Present evidence | Missing assurance |
| --- | --- | --- |
| [Tests](../Tests/Tests.csproj) | 66 Fact and 26 Theory declarations. [Parser](../Tests/EDSParserTests.cs), [schema routing and malformed XML](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/Tests/XddLoaderTests.cs), [mapping](../Tests/EDSMappingTests.cs), [PDO](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/Tests/PDOHelperTests.cs), [compound counts](../Tests/CompoundSubIndexTests.cs), [legacy](../Tests/ExporterTests.cs), [V4 strings](../Tests/ExporterTestsV4.cs), [CLI](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/Tests/CLITest.cs) | Portable CLI launch, reliable failure status and field-by-field comparison across hosts |
| [Issue regressions](../Tests/IssueRegressionTests.cs#L105) within Tests | #259 metadata and disabled PDO retention, #233 numeric defaults, #225 flags, #224 collision handling and [order code](../Tests/UpstreamInteropRegressionTests.cs#L11) | Run against both frameworks. These are regression scenarios, not a list of currently failing bugs. |
| [GUITests](../GUITests/GUITests.csproj) | 7 AvaloniaFact, 4 Fact and 1 Theory declarations. [Profile interactions](../GUITests/ProfileImportTests.cs), [subentries](../GUITests/ViewModels_OdObjects.cs), [forward mapper smoke check](../GUITests/MappingTests.cs) | Save/reopen, correct independent offset copies, actual desktop file pickers, keyboard use and PDO editing |
| [EditorRegressionTests](../EditorRegressionTests/EditorRegressionTests.cs#L50) | Standalone .NET Framework harness for actual Windows controls, pending edits, sparse PDOs, metadata, storage, close and XDD loading | Separate [PowerShell run](../EditorRegressionTests/run-tests.ps1) needed. Windows results cannot establish Linux behavior. |
| [Generated C checks](../Tests/compile-generated-regressions.ps1#L14) | Visual Studio/CMake object compilation against separately supplied stack headers | Linux compiler coverage, linked integration and hardware behavior remain separate checks. |

The four [bundled profiles](../EDSEditorGUI/Profiles) and [minimal XDD](../Tests/minimal_project.xdd) all parsed as XML with the 1.1 root namespace. They provide 55, 29, 158 and 4 CANopenObject elements in DS301, DS301 old, DS401 and DSP302-NMTMaster respectively, plus 10 in the minimal XDD. Add representative EDS, DCF, network and vendor-extension fixtures with redistribution rights. XML parsing alone establishes neither schema validity nor lossless import.
