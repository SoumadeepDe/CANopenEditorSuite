# Phase 3 · GUI2 single-device trial

**Recommendation** · Continue with Avalonia GUI2 provisionally. The tested workflow preserves the device and meets the proposed headless timing target. Keep the architecture decision open until the Linux desktop checks below pass. No toolkit limitation in these tests warrants a replacement prototype.

## Reproduce

From the repository root with the [Linux SDK setup](LINUX_BUILD.md), run the following commands. The last command requires a graphical session.

```sh
./build/linux.sh Debug
./build/linux.sh Release
dotnet EDSEditorGUI2/bin/Release/net8.0/EDSEditorGUI2.dll
```

Use Ctrl+O on a copy of [minimal_project.xdd](../Tests/minimal_project.xdd). Select 0x1017, enter 75, apply, save with Ctrl+Shift+S to a new local .xdd path and reopen. Verify the new file reads 75 and the original still reads 0. The New command retains the separate profile workspace.

## Scope and safeguards

- [ProjectWindow](../EDSEditorGUI2/Views/ProjectWindow.axaml.cs) edits a single XDD 1.1 device. Only enabled top-level VARs with a unique parameter reference and a supported existing unsigned 8, 16 or 32-bit default are editable. Use decimal without leading zeros or 0x hexadecimal. Unsupported entries remain read-only. The window displays loader notices and warns about extra XML namespaces.
- [XddDocument](../libEDSsharp/XddDocument.cs) retains XML alongside the parsed device. It changes the mapped attribute, stages and flushes a sibling file, reopens it and checks XML equality and edited values before replacement. Undo spans saves. Cancelled publication, read-only targets and detected external changes leave edits available. XML formatting and encoding can change. This is neither full XSD validation nor protection against concurrent writes between the final check and replacement.
- The CLI and preview use [DeviceOperations](../libEDSsharp/DeviceOperations.cs). The preview generates from saved input in a separate directory. Production GUI export remains gated until Phase 5. The legacy warning collector is global, so this trial assumes single-owner operations. File I/O runs synchronously.

## Linux evidence

Debug and Release each passed 230 backend and CLI tests and 17 headless GUI tests with zero skips. [Window tests](../GUITests/ProjectWindowTests.cs) cover keyboard text input, focus changes, Ctrl+Z, invalid navigation, dirty close, a cancelled destination, non-ASCII paths with spaces and XML comparison on both fixtures. The [enriched fixture](../Tests/EnrichedXddFixture.cs) includes order code, disabled state, flags, a PDO communication record, mapping and vendor XML. [Document tests](../Tests/XddDocumentTests.cs) cover cancellation immediately before publishing, read-only and externally changed files, save and undo, numeric validation and matching V4 OD.c and OD.h text from separate CLI and preview runs. No volatile fields were removed.

Ubuntu 24.04 x64, Intel Xeon W-2265 3.50 GHz, .NET SDK 8.0.428, Avalonia Headless at scale 1 with no display server. The final trial in each configuration used a synthetic 5,000-object dictionary built by cloning the heartbeat parameter and object at new indices.

| Configuration | Open through window show | Selection, scroll and edit p95 | Process working set |
| --- | ---: | ---: | ---: |
| Debug | 448.1 ms | 36.56 ms | 206 MiB |
| Release | 369.2 ms | 22.35 ms | 206 MiB |

The stopwatch starts after fixture creation in an existing test process. Each of 100 samples selects a row, requests scrolling, sets the field, raises Apply and drains dispatcher jobs. The 95th sorted sample is below the proposed 100 ms target. Memory includes the test host. Timings vary by run. Find the latest sample under `Open/show` in `GUITests/bin/Release/results/GUITests.trx`.

## Outstanding decision checks

On a Linux desktop repeat both fixture workflows using only the keyboard, including native picker cancellation, overwrite prompts and dirty close choices. Check focus order and spoken labels with Orca. Record cold startup, rendered scrolling and input latency with the display server and scaling. Headless tests verify automation names and simulated controls only. Cancellation covers an interrupted publication before replacement. Power loss and process termination were not simulated. Windows regressions remain unverified. Avalonia warns that the editor window requires constructor arguments for runtime XAML loading. The tested path constructs it directly with a document.
