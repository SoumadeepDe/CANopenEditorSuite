# CANopenEditorSuite architecture assessment

> This section records the Phase 1 baseline. See [Phase 2 results](PHASE_2_RESULTS.md) for the updated build, CLI and test status.

Phase 1 · 17 December 2026 · `development/architecture-analysis` at `f82f9d0`

**Modernize EDSEditorGUI2 incrementally.** Keep Avalonia, the desktop shell, useful controls and headless tests. Replace its independent editing model with a shared document service backed by libEDSsharp. Keep WinForms available as the Windows compatibility editor until Linux can reliably save, reopen and generate equivalent firmware artifacts.

The first release target assumed here is offline device engineering on Linux x64, with Windows compatibility and macOS validation to follow. Live bus access, device commissioning over hardware and protocol certification are outside this assessment. The evidence is repository source, fixture inspection and [isolated C# probes](DELEGATION_LOG.md). Full builds, GUI behavior and firmware compilation remain unverified.

## What runs where

[EDSEditor.sln](../EDSEditor.sln) includes both desktops, the library, CLI and two xUnit projects. [EDSEditor.Windows.sln](../EDSEditor.Windows.sln) omits GUI2 and GUITests. Neither includes the separate WinForms regression harness.

| Component | Dependencies and responsibility | Engineering consequence |
| --- | --- | --- |
| [EDSEditorGUI](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSEditorGUI/EDSEditorGUI.csproj) | WinForms, net481 and net8.0-windows, optional net48. SourceGrid variants and Microsoft.mshtml interop | Preserve established workflows on Windows. Windows targeting during build does not provide Linux desktop support. |
| [EDSEditorGUI2](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSEditorGUI2/EDSEditorGUI2.csproj) | net8.0, Avalonia 11.1.5, CommunityToolkit.Mvvm 8.3.2, DialogHost, AutoMapper 16.2.0 | [Platform detection](../EDSEditorGUI2/Program.cs#L13) and compiled bindings offer a starting point. Profile assets still come from the WinForms tree. |
| [libEDSsharp](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/libEDSsharp.csproj) | net481 and net8.0, optional net48. Protobuf and Tools 3.27.2, AutoMapper 16.2.0, debug logging, CodeDom on net8 | Shared device types, parsers, validation, conversions, reports and C generators. Build depends on Git and host-specific protoc. |
| [EDSSharp](../EDSSharp/EDSSharp.csproj) | Console host with framework selection similar to the library | Converts one device per invocation. Suitable for Linux automation once failure signaling and process tests are fixed. |

## Existing data paths

### Windows editor

[Form1](../EDSEditorGUI/Form1.cs#L281) chooses loaders by extension and attaches dirty events to device tabs. [DeviceView](../EDSEditorGUI/DeviceView.cs#L27) shares an `EDSsharp` instance among device information, dictionary, modules and two direction-specific PDO views. Controls request refreshes through callbacks. [DeviceODView](../EDSEditorGUI/DeviceODView.cs#L819) handles dictionary mutations. [DevicePDOView2](../EDSEditorGUI/DevicePDOView2.cs#L715) changes mappings through the helper and rebuilds records.

Project save, interchange export, network save and code generation have separate paths in [Form1](../EDSEditorGUI/Form1.cs#L514). The distinctions matter. For example, saving a full project can preserve disabled objects that a stripped export intentionally discards. The existing editor is a behavioral reference with [known failure cases](TECHNICAL_DEBT.md), so parity tests must also check expected semantics.

### Avalonia editor

[App](../EDSEditorGUI2/App.axaml.cs#L17) constructs the main view model. [New](../EDSEditorGUI2/ViewModels/MainWindowViewModel.cs#L13) builds a protobuf device and maps it into an observable network. [Profile insertion](../EDSEditorGUI2/Views/MainWindow.axaml.cs#L109) takes a longer path.

```text
XPD / XDD / XDC → XddLoader → EDSsharp → MappingEDS.MapToProtobuffer
  → ProtobufferViewModelMapper.MapFromProtobuffer → Device
  → merge preview → selected device's string-keyed ObjectDictionary
```

The final dictionary holds [separately mutable objects](../EDSEditorGUI2/ViewModels/OdObject.cs#L10). The [reverse device mapper](../EDSEditorGUI2/Mapper/ProtobufferViewModelMapper.cs#L76) configures no device map. The [File menu](../EDSEditorGUI2/Views/MainWindow.axaml#L23) only wires New directly. Profile handlers are added dynamically. No general save path was found. Even completing that mapper would leave preservation risks. For example, the [protobuf schema](../libEDSsharp/proto/CanOpen.proto#L19) carries order code while [GUI2 DeviceInfo](../EDSEditorGUI2/ViewModels/DeviceInfo.cs) omits it.

### Device model and persistence

- [EDSsharp](../libEDSsharp/eds.cs#L1701) holds file and device metadata, commissioning data, filenames, the original XDD template, dirty events and a sorted numeric object dictionary. [ODentry](../libEDSsharp/eds.cs#L934) holds access, type, values, custom properties and numeric subobjects. VAR stores a scalar. ARRAY and RECORD contain child entries. [AddSubEntry and RemoveSubEntry](../libEDSsharp/eds.cs#L1322) manage counts and optional renumbering. Subindices are firmware addresses. A change must account for existing references.
- [CanOpenEDS](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/CanOpenEDS.cs#L834) parses sections and entries. [Savefile](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/CanOpenEDS.cs#L1099) updates counts and metadata and writes EDS or DCF. [XddLoader](../libEDSsharp/XddLoader.cs#L17) chooses 1.0 or 1.1 by expanded root name, checks network containers, prohibits DTDs and disables the resolver. XDD 1.1 [conversion](../libEDSsharp/CanOpenXDD_1_1.cs#L697) uses the stored template and changes modification time for dirty devices.
- There are two protobuf routes. [File I/O](../libEDSsharp/CanOpenXDD_1_1.cs#L224) converts through XDD while [MappingEDS](../libEDSsharp/CanOpenEDSMapping.cs#L193) maps directly. File conversion formats indices as [hex strings](../libEDSsharp/CanOpenXDD_1_1.cs#L1731). Direct mapping tests look up [decimal strings](../Tests/EDSMappingTests.cs#L155). Treat these as separate contracts until equivalent fixtures prove otherwise.
- The [CLI](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSSharp/Program.cs#L15) accepts EDS or XDD. [Filetypes](../libEDSsharp/Filetypes.cs#L18) discovers `IFileExporter` implementations by reflection. The [selector](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSSharp/Program.cs#L139) takes a unique extension match first, otherwise searches all descriptions with spaces removed. WinForms has its own dispatch and [exporter factory](../libEDSsharp/ExporterFactory.cs). See the [format matrix](FEATURE_MATRIX.md).

### PDO representation

[PDOHelper](../libEDSsharp/PDOHelper.cs#L259) scans RPDO communication records at 0x1400–15FF and TPDO at 0x1800–19FF. The mapping record is at index + 0x200. A mapping word such as `0x20000110` selects index 0x2000, subindex 1 and 16 bits. Subindex zero of the mapping record gives the active count. Allocated slots can extend beyond it.

[Rebuild](../libEDSsharp/PDOHelper.cs#L411) checks index collisions, replaces managed records, accounts for V4 differences and [preserves template metadata](../libEDSsharp/PDOHelper.cs#L585). [VerifyPDOMapping](../libEDSsharp/eds.cs#L1903) checks existence and direction for mapped application objects. [VerifyCompoundSubIndexZero](../libEDSsharp/eds.cs#L1877) checks count types and access with writable-count exceptions. Neither supplies a complete transaction boundary. Editor insertion, imported data and generation currently apply different checks.

### CANopenNode V4 generation

1. WinForms [selects the exporter](../EDSEditorGUI/Form1.cs#L219) and checks compound counts. The CLI selects [CanOpenNodeV4](../libEDSsharp/CanOpenNodeExporter_V4.cs#L54) via `--type CanOpenNodeV4` for a C/header pair.
2. [Prepare](../libEDSsharp/CanOpenNodeExporter_V4.cs#L94) checks mappings, skips disabled objects, groups storage, and builds definitions, lists and count labels. VAR, ARRAY and RECORD use separate preparation paths. [Data conversion](../libEDSsharp/CanOpenNodeExporter_V4.cs#L755) and [attributes](../libEDSsharp/CanOpenNodeExporter_V4.cs#L1086) determine C representation and access flags.
3. [Export_h](../libEDSsharp/CanOpenNodeExporter_V4.cs#L413) emits declarations and macros. [Export_c](../libEDSsharp/CanOpenNodeExporter_V4.cs#L590) includes the stack interface and generated header and emits storage, object descriptors, the entry list and OD pointer. The filename stem participates in C identifiers. Warnings can coexist with generated files. Compilation and a semantic comparison are essential.

## Decision and proposed boundaries

| Option | Reusable investment | Main cost and risk |
| --- | --- | --- |
| Incremental GUI2 modernization **(recommended)** | Avalonia startup, views, selection, profile preview, headless tests and C# integration | Replace duplicate mutation logic and implement missing workflows. Some views may need substantial redesign. |
| Replacement desktop on the same backend | Full freedom to reconsider layout, binding and interaction patterns | Rebuild startup, controls, keyboard handling, dialogs, tests and packaging. Still requires the same document, validation and export work. No demonstrated toolkit blocker yet. |

Proposed dependency direction, with all names below describing future responsibilities.

```text
Avalonia views → thin view models ─┐
CLI arguments → command adapter ───┼→ application services → libEDSsharp
WinForms → gradual adoption ───────┘          ↓
                                    file and export adapters
```

- **One document per device.** A session owns the loaded model, source format, original metadata, revision and saved revision. A workspace holds sessions and network membership. Views present numeric-addressed projections and edit buffers. Keep protobuf at interchange boundaries. Preserve unseen fields by applying targeted changes to the model.
- **One mutation path.** Commands plan dictionary edits, profile merges and PDO changes against a revision. Validate references and collisions on an isolated candidate, then publish the entire change or retain the prior state. Keep undo information. Treat renumbering as an explicit operation with a reference impact preview.
- **One diagnostic contract.** Return severity, stable code, device, index/subindex and actionable text. Serialize calls touching [global warnings](../libEDSsharp/Warnings.cs#L42) until warnings are operation-local. Keep file pickers, dialogs and exit-code translation in their hosts.
- **Distinct save and export contracts.** Stage writes on the destination filesystem using the intended basename. Reopen and compare supported fields before replacing a project. Only successful project saves advance the saved revision. Generate a pair in a staging directory, verify both, and publish with recovery for interrupted replacements. Never imply that two independent renames are one atomic operation.

Reconsider a new GUI only if the [Linux implementation trial](DEVELOPMENT_ROADMAP.md) demonstrates an unresolved Avalonia limitation in editing, accessibility, performance or deployment. Keep the services portable either way. Preserve [GPL-3.0 terms](../License-GPLv3.txt), existing notices and applicable later-version permissions in source headers. Review dependency and asset provenance before distribution.

## Phase 4 implementation · 18 December 2026

The [device window](../EDSEditorGUI2/Views/ProjectWindow.axaml.cs) owns one [XddDocument](../libEDSsharp/XddDocument.cs). Ctrl+D opens a modal [dictionary window](../EDSEditorGUI2/Views/DictionaryWindow.axaml) with object, profile, RPDO and TPDO views. Object and PDO view models keep draft inputs outside the document. Only successful commands refresh the owner. The older New workspace uses [ProfileMerge](../EDSEditorGUI2/ViewModels/ProfileMerge.cs) for independent deep copies and remains separate from device persistence.

- [Dictionary commands](../libEDSsharp/XddDictionary.cs) operate on a private copy of the preserved XML, including parameter references and array or record declarations. Publication checks unique IDs, reprojects through XddLoader and checks the requested changes. Simple defaults retain the Phase 3 attribute fast path. A shared undo and redo history retains scalar deltas or structural trees. Saving establishes a new comparison point. Undoing through a save can therefore make the document dirty again.
- [Profile insertion](../libEDSsharp/XddProfiles.cs) shares destination planning between preview and apply. Each selected object brings its parameters and local declaration with remapped IDs. Occupied addresses and external definitions block the transaction. The source stays unchanged. Device-level profile metadata is outside an object insertion.
- [PdoAudit](../libEDSsharp/PdoAudit.cs) validates active words for shared verification, legacy scanning and [PDO commands](../libEDSsharp/XddPdo.cs). The latter generate new V4 communication and mapping templates on an isolated device. Updates patch defaults on the selected pair only. Inactive words remain unless explicitly cleared. Address changes reject existing mapping references, including spares.
- The session assumes one UI owner. Structural work and file operations run synchronously. Structural history retains XML in memory and reprojects on replay. Measure this separately from ordinary field latency before expanding to large batch editing. The shared legacy warning collector and exception-based status messages remain migration work.

See [Phase 4 results](PHASE_4_RESULTS.md) for constraints, verification and outstanding desktop checks.

## Phase 4.5 · Primary desktop path

[App](../EDSEditorGUI2/App.axaml.cs) creates [WorkbenchWindow](../EDSEditorGUI2/Views/WorkbenchWindow.axaml) for normal desktop launches. The older New network and modal device windows described above are reachable through the compatibility argument `--legacy-network`. The CLI and Windows solution have no dependency on the workstation.

- [WorkbenchViewModel](../EDSEditorGUI2/ViewModels/WorkbenchViewModel.cs) owns a single XDD session, title and save state, diagnostics and generation readiness. The shell owns native pickers, shortcuts, focus, the replacement prompt and page construction. File reads, saves and V4 generation run with editing suspended and resume on the dispatcher. Generation requires a saved snapshot and protects existing outputs.
- Pages implement the small IWorkspace draft contract. Switching sections requires Apply or Reset. Undo first abandons an outstanding draft. Otherwise history belongs to the shared document. A profile preview never counts as consent to insert. Changing inputs invalidates confirmation.
- [DictionaryRows](../EDSEditorGUI2/ViewModels/DictionaryRows.cs) projects parent and member keys into a virtualized grid. Group order stays independent of address order in the source. The original dictionary view model handles structural commands. The inexpensive attribute path handles scalar edits. [PdoSignals](../EDSEditorGUI2/ViewModels/PdoSignals.cs) decodes draft words for both directions. The payload graphic, table, raw words and active count derive from the same word sequence.
- [XddWorkspace](../libEDSsharp/XddWorkspace.cs) exposes detached presentation values and applies limited identity and capability changes through the existing private-tree publication and undo path. It exposes no mutable model to the view. New embeds the existing minimal device fixture. It has no destination until Save As. Existing unsupported metadata stays in the source XML. See [Phase 4.5 results](PHASE_4_5_RESULTS.md).

## Phase 4.5 parity correction

[Audit and verification](PHASE_4_5_PARITY.md) supersede the original workstation limits for communication timing, device and CANopenNode metadata and explicit derived outputs. A single .xdd argument, toolbar drop and Open enter the same guarded WorkbenchWindow session. PdoEditorViewModel and PdoTiming own the draft. XddDocument.ConfigurePdo checks type, allocation, bounds and mapping consistency before publishing a verified XML tree. XddWorkspace and XddParity update selected XML attributes and properties, preserving unrelated extensions. DictionaryPage coordinates an explicit CANopenNode edit mode. ExportCopy dispatches the existing single-device writer descriptors through DeviceOperations on a saved source and reports diagnostics. Output never becomes the project implicitly. Legacy windows and the CLI remain separate consumers. No local AI dependency enters the product.
