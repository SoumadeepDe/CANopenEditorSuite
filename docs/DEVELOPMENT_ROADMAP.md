# Development roadmap

**Approved architecture** · Modernize GUI2 on a shared C# application layer. Preserve libEDSsharp and the Windows editor through migration. Release Linux x64 first. The first milestone a user can evaluate is editing a real XDD, saving it safely, reopening it and producing a matching CANopenNode V4 pair. A functioning menu alone does not meet that milestone.

Phases 1 through 4 were authorized. Phase 5 awaits review and explicit approval. Follow [AGENTS.md](../AGENTS.md) and [CONTRIBUTING.md](../CONTRIBUTING.md), including issue discussion for major changes, GPL-3.0 preservation and explicit approval for commits, pushes and system dependency installations.

## Phase 1 · Assessment completed at f82f9d0

- [Architecture](ARCHITECTURE.md) traces the two editors, conversion paths and generation.
- [Feature matrix](FEATURE_MATRIX.md) establishes the source baseline and test inventory.
- [Technical debt](TECHNICAL_DEBT.md) assigns reproducible closure criteria to D01–D13.
- [Delegation log](DELEGATION_LOG.md) records worker output, independent probes and verification limits.

The unanswered question is whether the retained UI can support safe, responsive editing on a real Linux desktop. Phase 3 tests that decision before investing in broad parity.

## Phase 2 · Establish reliable builds and automation

**Status** · Linux implementation and local verification complete. Hosted CI and the Windows control harness await execution. See [results](PHASE_2_RESULTS.md), [build instructions](LINUX_BUILD.md) and the [fixture manifest](../Tests/FIXTURES.md).

**Dependencies** · D01, D05, D08, D10. Start with the version fallback and portable fixture runner in separate reviewable changes.

1. Support tagged checkouts, untagged forks and source archives. Generate protobuf files under intermediate outputs. Build portable projects explicitly on Linux and preserve Windows net481 and net8 coverage.
2. Use an isolated temporary directory per CLI case. Select a platform apphost or run the built DLL. Test invalid options, missing files, unsupported input, ambiguous formats and write errors. Define stable exit codes and diagnostics before changing behavior.
3. Build a fixture manifest from existing assets and synthetic cases. Record expected numeric addresses, metadata, active and spare mappings, permitted format losses and generated files. Include release and debug configurations. Make CLI type and extension decisions independently testable.

Suggested initial Linux commands after supplying an SDK in the build environment and addressing D01. These commands were not run in Phase 1.

```sh
dotnet build EDSEditorGUI2/EDSEditorGUI2.csproj -c Release -f net8.0 -p:BuildNet8=true
dotnet test Tests/Tests.csproj -c Release -f net8.0 -p:BuildNet8=true
dotnet test GUITests/GUITests.csproj -c Release -f net8.0 -p:BuildNet8=true
```

**Exit** · Clean Linux CI builds GUI2 and the CLI, exercises both test suites including real subprocess failures, and leaves tracked inputs unchanged. Windows builds and the [control harness](../EditorRegressionTests/run-tests.ps1) have a recorded baseline. Publish results and any explicit platform exclusions.

## Phase 3 · Prove the editor decision with one complete workflow

**Status** · [Phase 3 results](PHASE_3_RESULTS.md) cover the single-device implementation and headless trials. Interactive Linux verification remains open.

**Dependencies** · Phase 2, D02, D07, D09. Introduce the document session and operation results without changing public file formats. Route a single GUI2 device and CLI conversion through the same service.

- Open a copy of [minimal_project.xdd](../Tests/minimal_project.xdd) and an enriched fixture with order code, disabled entries, flags, a record and a mapping. Edit one scalar in GUI2. Save full XDD 1.1, close and reopen. Compare all untouched fields and report any unsupported extensions before saving.
- Exercise dirty close, undo, cancelled Save As, read-only paths and interrupted writes. Test focus changes and keyboard-only editing on Linux, including a non-ASCII path and spaces. Disable unavailable actions.
- Run V4 generation from the reopened device and the same file through the CLI in separate staging directories. Compare generated declarations, storage and entries after removing only documented volatile metadata. Keep production export gated until Phase 5.
- Measure startup, edit latency, scrolling and memory on a named Linux reference machine with a 5,000-entry synthetic OD. Proposed trial threshold is p95 below 100 ms for selection and simple field edits across 100 interactions. Record hardware, display server, scaling, dataset and timing method. Check keyboard navigation and screen reader labels separately.

**Decision gate** · Continue GUI2 if the workflow preserves semantics and handles desktop input and failures reliably. If it fails, isolate the cause in a minimal Avalonia view. Fix model or file failures in shared services. Prototype a replacement only for a reproducible toolkit limitation that survives focused remediation. Compare both shells using the same service, fixtures and measurements. Keep Windows releases available during the trial.

## Phase 4 · Make OD, profile and PDO edits safe

**Status** · [Phase 4 implementation and verification](PHASE_4_RESULTS.md) cover a bounded XDD 1.1 editing surface. Native Linux and Windows checks remain open.

**Dependencies** · Phase 3, D03, D04, D07. Move changes behind validated commands. Add typed address handling, explicit replacement and renumber policies, deep-copy profile insertion, undo and a single diagnostic view. Implement distinct RX/TX views over one decoder. Show bit allocation, invalid references, active count and unused capacity. Support keyboard editing alongside drag/drop.

**Exit** · Run the D03 and D04 boundary cases against commands and headless controls. Adding, moving or deleting an address must update or explicitly reject affected mappings. After undo, failed edits and reload, compare all addresses, metadata and mapping words. Preserve disabled entries and vendor fields. Run existing [issue regression tests](../Tests/IssueRegressionTests.cs) on both hosts' shared logic.

## Phase 4.5 · Professional desktop workstation

[Parity follow-up](PHASE_4_5_PARITY.md) · [118 capability groups](parity/MATRIX.md). Review timing and current XDD changes first. Remaining work includes format preservation, network ownership, structural and type support, commissioning, preferences and reporting. Acceptance and Phase 5 remain blocked.

[Implementation and verification](PHASE_4_5_RESULTS.md) integrate device, dictionary, profile and PDO editing in the default Avalonia window. [Design](phase-4.5/DESIGN.md) and [desktop review](phase-4.5/DESKTOP.md) cover visual quality, scaling and remaining native checks. The original in-memory GUI2 network screen remains available for compatibility.

**Gate** · Review the Linux x64 artifacts and visual evidence with the engineering owner. Phase 5 has not started and requires explicit approval.

## Phase 5 · Qualify interchange and firmware output

**Dependencies** · Phase 4, D05, D06, D08, D11. Align format selection and loss reporting for EDS, DCF, XDD, XDC and XPD. Separate project saves from stripped exports. Make V4 the first qualified generator while retaining explicitly selectable legacy behavior.

1. Build equivalent CLI and GUI fixtures for scalar, array, record, strings, custom storage, missing defaults, disabled objects and both PDO directions. Check warning codes and expected omissions as well as bytes.
2. Retain generated fixtures using [EDS_REGRESSION_OUTPUT_DIRECTORY](../Tests/IssueRegressionTests.cs#L36). Compile C11 on Linux against the [recorded CANopenNode v4.1 and legacy v1.3 revisions](../Tests/ISSUE-REGRESSIONS.txt#L34). Keep the existing Windows compiler check. Add a small linked test that looks up known OD entries and compares values, sizes and access.
3. Verify failed generation never publishes a partial pair. Check rollback by forcing the second file write to fail.

**Exit** · No unreviewed semantic differences across hosts, all supported fixtures compile against their designated stack, and invalid inputs fail predictably. Publish Linux preview artifacts with explicit format and generator limits. A linked host test does not establish on-device operation.

## Phase 6 · Deliver cross-platform parity and package the suite

**Dependencies** · Phases 3–5, D10–D13. Add network project editing, conflict reports, HTML/Markdown, protobuf interoperability and module display in that order unless user priorities change. Test real Linux packages on a clean machine under Wayland and X11 sessions. Check profile discovery, filesystem permissions, accessibility and high DPI. Run Windows and macOS package smoke tests before claiming support. Qualify ARM separately once host tools are portable.

**Exit** · Review the feature matrix against fixture results, document intentional gaps, distribute source and notices, and exercise upgrade and rollback with copies of existing projects. Retire WinForms only after users can complete required workflows in the new desktop and existing files survive migration. Maintain a separate backlog for live CAN features and hardware validation.
