# Phase 4 · Dictionary, profile and PDO editing

18 December 2026 · Linux headless verification on `development/architecture-analysis` at `1af2e07` plus the uncommitted Phase 3 and 4 work. **Ready for review within the scope below. Desktop acceptance remains open.** Phase 5 has not started.

## Implemented workflow

Open a local XDD 1.1 device with Ctrl+O and use Ctrl+D for the dictionary. Apply commands before leaving the dialog. Done returns to the owner, where Ctrl+Z, Ctrl+Y, Ctrl+S and Ctrl+Shift+S operate on the same session. Unapplied dialog input is a draft. Closing the dialog discards that draft. Applied edits participate in the device window's dirty close prompt.

- **Objects** · Create VAR, ARRAY and RECORD objects at manufacturer addresses 2000–5FFF hex. A compound starts with count 00 and data member 01. Load a member by hex subindex. Edit name, description, unsigned USINT, UINT or UDINT type, SDO access, mapping eligibility, default and paired limits. Use decimal without leading zeros or 0x hex for values. Append contiguous members and remove only the last, keeping at least one. The XDD byte count limits new compounds to 254 data members. Retype the index to delete. Subindex 00 on Delete means the whole object. Move retains unique references. Occupied destinations, mapped address changes and incompatible edits are rejected. No automatic shifting or replacement occurs.
- **Profiles** · Load bundled or local XPD/XDD 1.1 files. Select one or more objects, preview decimal offsets and apply all destinations together. Copies retain object-local XML, disabled state, declarations and parameters. Collisions block the whole command. Referenced definitions outside the copied graph and PDO pairs are excluded. Offsets do not rewrite opaque vendor payloads. The separate New workspace retains its original skip-collisions policy and now deep-copies accepted rows and children. It remains a separate, nonpersistent workspace.
- **RPDO and TPDO** · Use communication indices 1400–15FF or 1800–19FF. Refresh targets and append a selection or enter active words in order. The configured mapping is at the communication index plus 0200 hex. The editor validates actual targets, access, direction, width, active slots and the 64-bit maximum. It shows allocation and spares. Load a pair before updating. Eight slots are allocated on new pairs. Removing an active word retains unused storage by default. Explicitly clear unused words to release spare references. The legacy scanner now skips damaged pairs without marking them for removal and continues scanning later pairs.

## Verification

Use [Linux build prerequisites](LINUX_BUILD.md) and run from the repository root.

```sh
./build/linux.sh Debug
./build/linux.sh Release
./build/check-linux-build.sh Debug
./build/check-linux-build.sh Release
git diff --check
```

| Configuration | Phase 3 before changes | Backend and CLI | Headless GUI | Total | Failed or skipped |
| --- | ---: | ---: | ---: | ---: | ---: |
| Debug | 247 | 258 | 23 | 281 | 0 |
| Release | 247 | 258 | 23 | 281 | 0 |

Both baseline runs had 230 backend and CLI cases and 17 GUI cases. Both final runs added 34 cases. All four archive, Git version and incremental build checks passed in both configurations. Existing issue regressions ran on Linux. Avalonia reports AVLN3001 for the document-backed windows because their constructors take arguments. Headless tests construct them with a document. The builds also retain existing warnings.

[Command tests](../Tests/DictionaryCommandTests.cs), [PDO boundaries](../Tests/PdoAuditTests.cs) and [integration tests](../Tests/ProjectIntegrationTests.cs) exercise mixed undo across saves, duplicate and invalid operations, 63/64/65 bits, sparse keys, 256 keys under timeout, decimal words, broken pairs before valid pairs, nonzero spares, profile independence and retained vendor attributes. [GUI cases](../GUITests/DictionaryWindowTests.cs) and [workspace cases](../GUITests/ProfileImportTests.cs) cover keyboard activation, device-window undo/redo, profile preview, offset handling, both mapping directions and rejection of bad targets.

For each PDO direction the reopened edited XDD generated OD.h and OD.c text identical to a separate CLI process using the same input. Both routes share the exporter. This checks parity. It does not establish independent C correctness. Existing enriched XML and minimal project checks still pass. EDS and DCF conversion tests verified a representative scalar type, default and high limit. Full format equivalence, C compilation, live bus behavior and firmware qualification remain outside this trial.

## Headless performance

Ubuntu 24.04 x64, Xeon W-2265, .NET SDK 8.0.428, Avalonia Headless at scale 1. The [same benchmark](../GUITests/ProjectWindowTests.cs) opens a synthetic 5,000-entry device in an existing test process, shows the window and drains dispatcher work. It sorts 100 selection, scroll, scalar edit and Apply timings and records sample 95. Working set includes the entire test host.

| Full suite | Open and show | Interaction p95 | Working set |
| --- | ---: | ---: | ---: |
| Debug baseline this session | 347.5 ms | 32.48 ms | 208 MiB |
| Debug final | 510.2 ms | 40.30 ms | 203 MiB |
| Release baseline this session | 407.5 ms | 28.82 ms | 206 MiB |
| Release final | 382.3 ms | 27.69 ms | 212 MiB |

Both final p95 values meet the proposed 100 ms target. Release working set rose 6 MiB. Debug opening was 162.7 ms slower in this comparison. A prior Phase 4 Debug pass opened in 388.8 ms. These single full-suite samples do not establish a stable regression. Structural commands retain and reparse XML trees. Large profile imports, prolonged structural undo history, native rendering and cold application startup require separate measurement.

Three additional isolated test processes per configuration gave Debug p95 values of 30.27, 32.32 and 35.19 ms and Release values of 25.71, 32.07 and 26.06 ms. Working sets were 180–182 MiB. First document open and show took 1,015.7–1,135.8 ms with no earlier GUI tests to warm the process. These isolated runs lack a matching isolated Phase 3 baseline. Reproduce with the following command, substituting Debug as needed.

```sh
dotnet test GUITests/GUITests.csproj --no-build -f net8.0 -p:BuildNet8=true -c Release --filter FullyQualifiedName~MeasureLargeDictionary --logger "console;verbosity=detailed"
```

## Remaining boundaries

Editing excludes signed, floating-point, string and domain fields, arbitrary record reshaping, complex constraints, automatic remapping and general profile authoring. Existing unsupported data stays in the XML. The editor supports classic 11-bit identifiers with optional $NODEID+, direction-specific flags and transmission types 0–240, 254 or 255. Duplicate detection covers enabled IDs using the same literal or relative form. It does not resolve a mixed formula and literal at every possible node address. Extended frames, RTR modes, timing-field editing and PDO removal are outside the new controls. Existing timing data stays in place. Error text is actionable in the dialog but has no stable diagnostic codes yet.

## Desktop verification still required

Neither DISPLAY nor WAYLAND_DISPLAY was available. The following actions and expected outcomes are a manual checklist.

1. On a Linux desktop run `dotnet EDSEditorGUI2/bin/Release/net8.0/EDSEditorGUI2.dll`. Use Ctrl+O to select a copy of Tests/minimal_project.xdd. Verify picker cancellation, focus return and Ctrl+D.
2. Create VAR 2000 named Speed with UINT, readWrite, optional and 25. Repeat Create and check the collision message. Check Tab order, keyboard-only navigation and spoken control names with Orca.
3. On TPDO choose 1800, COB-ID 0x180 and type 254. Refresh targets and drag Speed into the active words box. Expect 0x20000010. Create the pair and check 16 of 64 bits used. Repeat with keyboard Append on RPDO 1400 using a distinct ID. Verify a mapped delete is blocked.
4. Choose Done, then Ctrl+Z and Ctrl+Y. Reload both pairs, check spare words and try dirty close. Cancel Save As, then save a copy under a Unicode path with spaces. Reopen and verify both pairs and Speed. Confirm the original copy remains unchanged.
5. Repeat the 5,000-object trial with a real display. Record display server, scale, cold startup, rendered scrolling, p95 input latency and memory. Exercise drag cancellation, overwrite prompts and screen reader announcements. Run the Windows solution and legacy regression harness separately.

See the [architecture](ARCHITECTURE.md) and [measured delegation log](DELEGATION_LOG.md). No additional system software or project dependencies were installed.
