# Technical debt and failure analysis

> This section records the Phase 1 baseline. See [Phase 2 results](PHASE_2_RESULTS.md) for the updated build, CLI and test status.

Phase 1 · `f82f9d0`. Priorities reflect impact on a Linux release. P0 blocks dependable builds, preservation of user data or reliable output. P1 is required before shipping the affected feature. P2 is follow-up work. **Observed** identifies local checks or probes. **Source** identifies a concrete code path. **Risk** describes a consequence that still needs a runtime test.

## P0 · Build, data and output integrity

### D01 · Build depends on tags and host tools

**Observed.** This checkout has zero tags and `git describe --tags --long --dirty` failed with “No names found”. The library's [initial MSBuild target](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/libEDSsharp.csproj#L25) executes that exact command without a fallback. This is a likely build blocker even after providing an SDK. The [WinForms prebuild](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSEditorGUI/EDSEditorGUI.csproj#L113) tolerates failure independently.

**Risk.** [Protobuf generation](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/libEDSsharp.csproj#L62) hardcodes x64 tools per OS, writes into the source tree and declares an unrelated `blazor_components.dll` output. Multiple target builds can write the same file. `BuildNet8=true` still leaves net481 in the library restore graph.

**Close when** tagged, untagged and archive builds have traceable versions, generation produces declared files under per-target intermediate directories, and clean plus incremental Linux builds leave the checkout unchanged. Retain the Windows restore graph until tested separately.

### D02 · Project save can lose the dirty indicator

**Source.** With no existing 1.1 path, [Save](../EDSEditorGUI/Form1.cs#L543) calls Save As. Cancel returns without writing, then the caller clears Dirty. [Stripped export](../EDSEditorGUI/Form1.cs#L614) can also reach the dirty reset. [EDS writing](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/CanOpenEDS.cs#L1099) updates model fields before opening the destination. [XDD writing](../libEDSsharp/CanOpenXDD_1_1.cs#L192) streams to the chosen path.

**Close when** Save returns saved, cancelled or failed explicitly. Test a new dirty document, cancellation, read-only destination, partial write and a successful export followed by close. Prior bytes and unsaved edits must survive failures. Only a successful project save of the current revision can clear dirty state.

### D03 · GUI2 can couple edits across addresses

**Source.** [Merge commit](../EDSEditorGUI2/Views/MainWindow.axaml.cs#L224) assigns the same mutable `insertObj.Object` to every accepted offset. The [dictionary setter](../EDSEditorGUI2/ViewModels/ObjectDictionary.cs#L159) stores references. [Existing tests](../GUITests/ProfileImportTests.cs#L183) expect the same initial name at 0x1002 and 0x1004 but never edit one afterward. The existing-key branch also checks a [single offset](../EDSEditorGUI2/ViewModels/MainWindowViewModel.cs#L146) instead of applying each preview result.

**Close when** preview and apply consume the same numeric plan, replacements require an explicit collision choice, addresses stay in range, and independent deep copies include children. Extend the two-address test by editing a nested field at only one address, then saving and reopening. Test an existing original index with only a nonzero offset selected.

### D04 · PDO inspection and reconstruction can disagree

**Source.** [Slot construction](../libEDSsharp/PDOHelper.cs#L272) uses a count check before indexing communication subentry 1. A sparse record with only 0 and 2 passes that check. [Mapping decoding](../libEDSsharp/PDOHelper.cs#L335) skips strings shorter than ten characters, including decimal `536870928` for `0x20000010`. A failed lookup of a subindex-zero target can return from the entire directional scan. Other exceptions are swallowed. The helper marks records managed before completing the decode, then [removes managed records](../libEDSsharp/PDOHelper.cs#L425) during rebuild. An incomplete scan can therefore affect unrelated data.

**Source.** [Verification](../libEDSsharp/eds.cs#L1916) iterates a byte counter against dictionary count. With keys 0 and 2 it tries 1 and misses 2. With 256 entries the counter can wrap in unchecked builds. It checks mapping permission without summing widths. [Insertion](../libEDSsharp/PDOHelper.cs#L220) silently returns above 64 bits. Active entries, spare allocated slots and invalid words need distinct handling.

**Close when** one bounded decoder reports diagnostics with addresses, validates active counts, lengths, directions and aggregate width, and preserves untouched slots. Test 63/64/65 bits, missing targets followed by valid slots, sparse keys, disabled records, nonzero inactive words and 256 entries with a timeout. A rejected operation must leave the original device unchanged.

### D05 · Conversion can appear successful despite failure

**Observed with test doubles.** [CLI Main](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSSharp/Program.cs#L15) returns void. Most errors print messages and return normally. A simulated missing EDS produced an error and left the host exit code at zero. The catch labels even export failures as invalid EDS. [Export](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSSharp/Program.cs#L112) clears import warnings before printing export warnings. [EDS parsing](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/CanOpenEDS.cs#L857) catches entry-level failures and continues after console output.

**Close when** the real executable returns documented nonzero codes for invalid arguments, rejected inputs, invalid models and I/O failures. Capture both streams, retain import diagnostics and verify that failed conversion publishes no artifacts. Distinguish known, recoverable omissions such as absent FileInfo from lost OD entries.

### D06 · Generated firmware can be incomplete or inconsistent

**Source.** [V4 preparation](../libEDSsharp/CanOpenNodeExporter_V4.cs#L108) reports PDO errors as warnings. [Short records](../libEDSsharp/CanOpenNodeExporter_V4.cs#L350) can be omitted after a warning. [Generation](../libEDSsharp/CanOpenNodeExporter_V4.cs#L71) uses the filename stem in symbols and writes the header before the source. A second-file failure could mix generations. CLI and WinForms apply different preflight checks.

**Close when** both hosts block invalid active PDOs, missing required entries and invalid C identifiers before publishing. Report skipped objects explicitly. Test an invalid stem, malformed compound count, storage groups, strings and missing defaults, plus injected second-file failure. Compile matching pairs against pinned headers and verify counts, access flags and data pointers. Recover the previous pair after an interrupted publish.

## P1 · Required before the affected workflow ships

| ID | Evidence and consequence | Acceptance test |
| --- | --- | --- |
| D07 · GUI2 persistence | [No reverse device map](../EDSEditorGUI2/Mapper/ProtobufferViewModelMapper.cs#L76), [unwired file commands](../EDSEditorGUI2/Views/MainWindow.axaml#L25), [Delete reopens New](../EDSEditorGUI2/Views/ODIndexRangeView.axaml.cs#L80), [PDO buttons lack actions](../EDSEditorGUI2/Views/DevicePDOView.axaml#L34). | Expose only supported commands. Round-trip real files through sessions, preserve hidden metadata, then test deletion and both PDO directions. |
| D08 · Exporter selection | **Observed in isolation.** [CanOpenNode = 3](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/libEDSsharp/IFileExporter.cs#L21) overlaps both independent flags in the [any-bit filter](../libEDSsharp/Filetypes.cs#L27). The CLI calls the unfiltered registry, so this defect affects filtered callers. Separately, [fallback selection](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSSharp/Program.cs#L139) allows unrelated output types. [One CLI test](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/Tests/CLITest.cs#L60) even requests single-device XDD for an NXDD filename and checks only file count. | Give each flag a separate bit after checking API compatibility. Define any/all semantics, use stable format IDs, reject contradictory explicit types and parse each resulting root. Preserve documented extensionless C stems. |
| D09 · Diagnostics and concurrency | [Static list and mask](../libEDSsharp/Warnings.cs#L42) span all devices. Background conversion could mix or clear warnings. [XDD conversion](../libEDSsharp/CanOpenXDD_1_1.cs#L697) reuses mutable templates. | Run simultaneous exports with distinct warnings. Verify isolation and unchanged source revisions, timestamps and templates. Serialize legacy calls until isolated. |
| D10 · Linux regression gap | [CLI tests](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/Tests/CLITest.cs#L22) and [XDD tests](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/Tests/XddLoaderTests.cs#L79) launch EDSSharp.exe. [Build CI](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/.github/workflows/dotnet.yml#L16) uses Windows. [Release packaging](../.github/workflows/release.yml#L32) includes WinForms and CLI. [Makefile](../Makefile) builds the old editor. | Resolve the correct apphost or invoke the CLI DLL via dotnet. Run portable tests on Linux and Windows, the Windows harness separately, and launch a Linux package outside the checkout. |
| D11 · Diverging format policies | [XDC options](../libEDSsharp/CanOpenXDD_1_1.cs#L60) differ from [WinForms](../EDSEditorGUI/Form1.cs#L631). [Network PDO report](../libEDSsharp/NetworkPDOreport.cs#L36) declares .md and writes HTML. | Document existing variants, give lossy exports explicit options and compare host outputs by content, including disabled entries, commissioning data and report media type. |

## P2 · Maintainability and distribution

- **D12 · Shared assets and platform behavior.** [GUI2](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSEditorGUI2/EDSEditorGUI2.csproj#L17) and [GUITests](../GUITests/GUITests.csproj#L24) copy Windows-tree profiles. [Discovery](../EDSEditorGUI2/Views/MainWindow.axaml.cs#L38) enumerates the installed directory before adding even the manual picker. Test missing assets, paths with spaces, case sensitivity and a clean home directory. Package shared profiles independently.
- **D13 · Dependency inventory.** Record resolved transitive versions and redistribution terms for both desktops, protobuf tools, fonts, profiles and bundled [interop assembly](https://github.com/SoumadeepDe/CANopenEditorSuite/blob/f82f9d0f9b59c7a189f566c6e0abeba6090c2949/EDSEditorGUI/EDSEditorGUI.csproj#L46). Check license headers and source distribution against [project policy](../AGENTS.md). No external vulnerability or license audit was performed.
