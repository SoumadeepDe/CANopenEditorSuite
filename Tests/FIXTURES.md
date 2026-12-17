# Portable regression fixtures

Run both configurations with [the Linux build script](../docs/LINUX_BUILD.md). Source fixtures stay read-only. Each CLI case writes into a new temporary directory. The same rules apply on Windows.

| Input or builder | Expected behavior | Test owner |
| --- | --- | --- |
| [minimal_project.xdd](minimal_project.xdd), schema 1.1 | EDS output keeps product `minimal_test` and 0x1017 default 0. A filename containing spaces and uppercase .EDS works. | [UniqueExtensionPreservesDeviceAndAddress](CLITest.cs) |
| Same device, explicitly selected XDD or NXDD | Single root ISO15745ProfileContainer or network root CanOpenProject_1_1. Conflicting type and extension returns 2 without writing. | [ExplicitTypeSelectsCorrectContainer](CLITest.cs) |
| Same device, legacy or V4 | OD.h contains 1017. OD.c references CO_SDO.h or 301/CO_ODinterface.h respectively. Both files are replaced together on success. A forced second publish failure restores the previous header. | [CodeGenerationWritesBothFiles and rollback cases](CLITest.cs) |
| Same device with escaped product name | HTML begins with a doctype and encodes the name as text. Markdown starts with the device documentation heading. | [HtmlAndMarkdownUseDistinctWriters](CLITest.cs) |
| Constructed XDD 1.0 and 1.1 models, First device and Second device | Device conversion preserves 0x2000 default 42. Network parsing preserves device order. Reject mixed schemas, malformed XML and DTDs. | [XddLoaderTests](XddLoaderTests.cs) |
| Synthetic EDS with absent FileInfo | Default file metadata is allowed with a warning. Preserve 0x2000 value 42. Missing mandatory section, missing declared 0x1001 or malformed entry causes CLI input failure. | [CliTest](CLITest.cs) |
| Synthetic RPDO 0x1400 / 0x1600 and TPDO 0x1800 / 0x1A00 | Mapping subindex 0 is 1. Subindex 1 is 0x20000010 for 0x2000:00, 16 bits. Slots 2–8 are zero. | [MappingFixturePreservesActiveWordAndSevenSpareSlots](PDOHelperTests.cs) |
| Disabled 0x1800 / 0x1A00, last TPDO 0x19FF, inactive mappings | Preserve disabled entries, metadata and final slot. Legacy storage still defines the eighth field even with no active mappings. | [IssueRegressionTests](IssueRegressionTests.cs) |
| [DS301 profile](../EDSEditorGUI/Profiles/DS301_profile.xpd) | Profile insertion with offsets 0, 2, 1 places Manufacturer status register at 0x1002 and 0x1004. Independent edit isolation remains a later acceptance check. | [ProfileImportTests](../GUITests/ProfileImportTests.cs) |

## Comparison policy

- Preserve numeric addresses, access, values and supported metadata. Compare semantic values rather than whitespace or XML prefixes. Differences in generator version comments are expected across source revisions.
- EDS does not promise to retain XDD template extensions or DCF commissioning fields. Check LastEDS only for DCF. A stripped XDD intentionally omits disabled objects and stack-specific properties. Treat stripping as an explicit export option. Do not use stripped output as a project backup.
- A generated C/header pair is an output fixture. Its existence does not qualify the firmware. See [the stack-specific compiler workflow](ISSUE-REGRESSIONS.txt) for pinned versions and limitations.
