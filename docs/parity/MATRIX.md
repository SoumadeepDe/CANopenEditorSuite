# Windows GUI1 to Avalonia workbench

**118 capabilities** · 30 complete · 48 partial · 37 missing · 3 intentionally excluded

Count one workflow or closely related field family per row. Repeated menu, toolbar, key and dialog paths share a row unless their behavior differs. Each row compares the WinForms handler with the default workbench on this working tree. CLI and legacy network window availability do not count as workbench parity. Complete means equivalent scope for the stated operation, subject to the XDD 1.1 session boundary. Partial includes narrower address ranges, missing modes and output-only support. Missing means no equivalent action in that session. Exclusions are provisional engineering decisions pending owner review.

[Form and event trace](GUI1_TRACE.md) covers controls, dialogs, dynamic commands, menu wiring and calls. Source comparison is the minimum evidence for every row. GUI1 was inspected statically on Linux. No live Windows comparison was performed. GUI2 links point to the owning page, with adjacent AXAML and corresponding model files. For missing items the page is the proposed destination. Regression keys identify related suites, not guarantees that each path was executed. Complete rows require retention and physical desktop checks. For all other rows combine the difference with the action below.

## Evidence and corrective actions

- W · [WorkbenchTests](../../GUITests/WorkbenchTests.cs) and [screenshots](screenshots). Exercise remaining native interactions, keyboard focus, drop, selection and collision paths. Keep explicit confirmation on conflict unless skip semantics are approved.
- X · [XddDocumentTests](../../Tests/XddDocumentTests.cs) and [XddDocument](../../libEDSsharp/XddDocument.cs). Verify backup, read-only and changed-source handling on the target filesystem.
- D · [ParityTests](../../Tests/ParityTests.cs), NodeInspector and [XddParity](../../libEDSsharp/XddParity.cs). Expand protected identity and address support only with rules for 1018 synchronization, multilingual text, date offsets, array propagation and output group naming. Decide authoritative identity source. Untouched opaque fields cannot currently be authored.
- P · [XddPdo](../../libEDSsharp/XddPdo.cs), [PdoTiming](../../EDSEditorGUI2/ViewModels/PdoTiming.cs), TimingEditor, OlderReceiveRecordHasNoTimer, ConfigurePdo_Boundaries_UndoRedo_Persistence and [PdoAuditTests](../../Tests/PdoAuditTests.cs). Retain classic CAN limits. Require a separate compatibility decision and firmware tests before extending flags or widths.
- V · [ProjectIntegrationTests](../../Tests/ProjectIntegrationTests.cs), TimingPersistsThroughUnrelatedChangesAndV4 and [DeviceOperations](../../libEDSsharp/DeviceOperations.cs). Define validation severity and add negative export fixtures before making more checks blocking.
- E · CopyOnly tests exercise all eleven [derived output paths](../../libEDSsharp/XddParity.cs) on minimal input. No guarantee of complete conversion. Compare golden files and agree overwrite policy before remembering outputs.
- F · Source only for gaps. Existing parsers project data into EDSsharp. Re-serialization could discard unknown sections. Add per-format preservation tests, a commissioning model and read-only module browser. Decide whether explicit lossy import to a new XDD is acceptable. Continue using original editor for those projects.
- N · Source only for gaps. A single document cannot resolve network ownership, cross-device targets or shared output paths. Introduce a network session with isolated histories, collision checks and batch failure recovery. Decide whether networks own files or link to them.
- S · Source only for gaps. Port settings from [GUI1 settings](../../EDSEditorGUI/Properties/Settings.settings) to user-scoped preferences, including explicit recent-path clearing. Decide retention, default exporter, warning visibility and whether to keep explicit Apply and responsive zoom. Never hide errors. Current preferences are not migrated.
- O · [DictionaryCommandTests](../../Tests/DictionaryCommandTests.cs), [XddDictionary](../../libEDSsharp/XddDictionary.cs) and [XddProfiles](../../libEDSsharp/XddProfiles.cs) cover supported subsets. Implement reference-aware structural edits, selection and sorting. Decide how to handle sparse addresses, external references and disabled targets. Until then, protected edits remain blocked.
- T · Source only for unsupported types. [FieldSpec](../../libEDSsharp/FieldSpec.cs) covers the unsigned subset. Add type-specific parsing, range, encoding and C generator golden tests. Decide expression syntax, binary storage and allowable mapping widths. Preserve unsupported XML read-only.
- R · Source only. Windows MSHTML and print services are unavailable on this target. Decide between an external browser and sandboxed portable preview, then test CSS, print and pagination. Use exported HTML meanwhile.


## File

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G001 | New device | [Form1:667](../../EDSEditorGUI/Form1.cs#L667) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | New creates a persistent-ready minimal XDD instead of a blank network item | W |
| G002 | Multiple devices and tab switching | [Form1:689](../../EDSEditorGUI/Form1.cs#L689) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | Single session. Add per-document history and tab close coordination | N |
| G003 | Open local XDD 1.1 | [Form1:329](../../EDSEditorGUI/Form1.cs#L329) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | OpenPath retains the original XML | X |
| G004 | XDD 1.0 open | [Form1:329](../../EDSEditorGUI/Form1.cs#L329) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No preserving legacy session | F |
| G005 | XDC and XPD open as projects | [Form1:297](../../EDSEditorGUI/Form1.cs#L297) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Profile reader only, no configuration project mode | F |
| G006 | EDS import | [Form1:183](../../EDSEditorGUI/Form1.cs#L183) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | CLI retains EDS loader | F |
| G007 | DCF import | [Form1:183](../../EDSEditorGUI/Form1.cs#L183) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | CLI retains commissioning loader | F |
| G008 | Binary protobuf open | [Form1:366](../../EDSEditorGUI/Form1.cs#L366) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No binary project session | F |
| G009 | JSON protobuf open | [Form1:366](../../EDSEditorGUI/Form1.cs#L366) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No JSON project session | F |
| G010 | File drop | [Form1:1234](../../EDSEditorGUI/Form1.cs#L1234) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | One local XDD on toolbar only. Extend dispatch after multi-file support | F |
| G011 | Recent files | [Form1:797](../../EDSEditorGUI/Form1.cs#L797) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No persisted paths. Add opt-in clearable MRU | S |
| G012 | Right-click tab close | [Form1:1312](../../EDSEditorGUI/Form1.cs#L1312) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | Use Close file on sole session. No tab strip | N |
| G013 | Build version display | [Form1:760](../../EDSEditorGUI/Form1.cs#L760) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | About shows product and license only. Embed version resource | S |
| G014 | Save XDD and Save As | [Form1:543](../../EDSEditorGUI/Form1.cs#L543) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | SaveFile uses atomic XddDocument.Save and changed-source detection | X |
| G015 | Preserve vendor extensions on ordinary XDD save | [Form1:543](../../EDSEditorGUI/Form1.cs#L543) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | Private XML tree. Derived format exports may discard extensions | X |
| G016 | Save As XDC or XPD | [Form1:561](../../EDSEditorGUI/Form1.cs#L561) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Derived XDC only. No source rebinding to either format | F |
| G017 | Dirty title and close cancellation | [Form1:429](../../EDSEditorGUI/Form1.cs#L429) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | Title, draft and confirmation guards | W |
| G018 | Close file and quit | [Form1:488](../../EDSEditorGUI/Form1.cs#L488) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | CloseDevice and Quit | W |
| G019 | Save All and re-export remembered outputs | [Form1:1051](../../EDSEditorGUI/Form1.cs#L1051) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No output manifest. Require per-path overwrite review | N |
| G020 | Open network NXDD and NXDC | [Form1:874](../../EDSEditorGUI/Form1.cs#L874) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No project aggregate or active device selector | N |
| G021 | Save NXDD 1.0 and 1.1 or NXDC | [Form1:840](../../EDSEditorGUI/Form1.cs#L840) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No network writer UI | N |
| G022 | Export EDS | [Form1:514](../../EDSEditorGUI/Form1.cs#L514) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Saved XDD via eds.Savefile, no overwrite | E |
| G023 | Export DCF | [Form1:514](../../EDSEditorGUI/Form1.cs#L514) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Writer available but commissioning input incomplete | E |
| G024 | JSON protobuf output | [Form1:514](../../EDSEditorGUI/Form1.cs#L514) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Derived copy. No source rebind or re-export history | E |
| G025 | binary protobuf output | [Form1:514](../../EDSEditorGUI/Form1.cs#L514) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Derived copy. No source rebind or re-export history | E |
| G026 | Export stripped XDD 1.1 | [Form1:514](../../EDSEditorGUI/Form1.cs#L514) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | CanOpenXDD_1_1 via ExportCopy. No retained output path | E |
| G027 | Export legacy XDD 1.0 | [Form1:514](../../EDSEditorGUI/Form1.cs#L514) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | CanOpenXDD via ExportCopy. No retained output path | E |
| G028 | Export CANopenNode V4 | [Form1:219](../../EDSEditorGUI/Form1.cs#L219) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | GenerateAsync and named ExportCopy use staged C and H output | V |
| G029 | Export legacy CANopenNode | [Form1:219](../../EDSEditorGUI/Form1.cs#L219) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Explicit CanOpenNode output, no stored default | E |
| G030 | Markdown documentation | [Form1:984](../../EDSEditorGUI/Form1.cs#L984) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | DocumentationGenMarkup export only | E |
| G031 | HTML documentation | [Form1:984](../../EDSEditorGUI/Form1.cs#L984) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | DocumentationGenHtml export only. No custom stylesheet selection | E |
| G032 | Network PDO report | [Form1:930](../../EDSEditorGUI/Form1.cs#L930) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | NetworkPDOreport requires multiple device inputs | N |
| G033 | Profile file selection and bundled/user scan | [Form1:56](../../EDSEditorGUI/Form1.cs#L56) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | ProfilesPage scans both folders. XDC and old versions absent | F |
| G034 | File shortcut keys Ctrl+N/O/S/Shift+S | [Form1.Designer:105](../../EDSEditorGUI/Form1.Designer.cs#L105) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | Shortcut tunnel and menus. Source lines in Form1.Designer.cs | W |
| G035 | Ctrl+E and Ctrl+P | [Form1.Designer:181](../../EDSEditorGUI/Form1.Designer.cs#L181) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Export menu and HTML file instead of preview. Ctrl+Shift+P absent. Designer bindings | N |

## Device

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G036 | Product and vendor names | [DeviceInfoView:144](../../EDSEditorGUI/DeviceInfoView.cs#L144) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | complete | DeviceSettings and UpdateDevice | W |
| G037 | Product and vendor identifiers | [DeviceInfoView:144](../../EDSEditorGUI/DeviceInfoView.cs#L144) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | partial | Decimal and hex only. Missing XML identities blocked | D |
| G038 | Supported baud rates and automatic detection | [DeviceInfoView:144](../../EDSEditorGUI/DeviceInfoView.cs#L144) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | complete | Supported values retained including opaque rates | W |
| G039 | LSS slave and master | [DeviceInfoView:144](../../EDSEditorGUI/DeviceInfoView.cs#L144) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | complete | Undoable device settings | W |
| G040 | Granularity | [DeviceInfoView:144](../../EDSEditorGUI/DeviceInfoView.cs#L144) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | complete | Validated byte with projection verification | D |
| G041 | Node guarding master and slave | [DeviceInfoView:177](../../EDSEditorGUI/DeviceInfoView.cs#L177) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | complete | XML network management flags | D |
| G042 | Monitored nodes | [DeviceInfoView:184](../../EDSEditorGUI/DeviceInfoView.cs#L184) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | complete | Reject above 127 rather than merely warn | D |
| G043 | PDO totals | [DeviceInfoView:191](../../EDSEditorGUI/DeviceInfoView.cs#L191) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | complete | DevicePage counts configured pairs, including inactive IDs | D |
| G044 | Version, description, creator, modifier and timestamps | [DeviceInfoView:144](../../EDSEditorGUI/DeviceInfoView.cs#L144) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | partial | Creator, modifier and version editable. Preserve description and timestamp XML until language and timezone rules are defined | D |
| G045 | Associated project and export paths | [DeviceInfoView:41](../../EDSEditorGUI/DeviceInfoView.cs#L41) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | partial | Filename and diagnostics only. Add explicit output history | S |
| G046 | Node ID, node name and configured rate | [DeviceInfoView:197](../../EDSEditorGUI/DeviceInfoView.cs#L197) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | missing | No commissioning UI | F |
| G047 | Network number, manager and LSS serial | [DeviceInfoView:197](../../EDSEditorGUI/DeviceInfoView.cs#L197) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | missing | No commissioning UI | F |
| G048 | Revision and order code | [DeviceInfoAdditionalFields:52](../../EDSEditorGUI/DeviceInfoAdditionalFields.cs#L52) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | missing | Not editable. Establish identity-record synchronization and XDD support | D |
| G049 | Network name | [DeviceInfoAdditionalFields:52](../../EDSEditorGUI/DeviceInfoAdditionalFields.cs#L52) | [DevicePage](../../EDSEditorGUI2/Views/DevicePage.axaml.cs) | missing | Not editable | F |

## Dictionary

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G050 | Communication, manufacturer and profile sections | [DeviceODView:184](../../EDSEditorGUI/DeviceODView.cs#L184) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | complete | Range selector replaces parallel lists | W |
| G051 | Index, name, key and member selection | [DeviceODView:258](../../EDSEditorGUI/DeviceODView.cs#L258) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | complete | DictionaryRows plus virtualized grid and inspector | W |
| G052 | Column sorting | [DeviceODView:685](../../EDSEditorGUI/DeviceODView.cs#L685) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Group-preserving text sort. Numeric defaults sort lexically | O |
| G053 | Explicit save and dirty checks | [DeviceODView:442](../../EDSEditorGUI/DeviceODView.cs#L442) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | complete | Apply, draft checks and Undo | W |
| G054 | Autosave on selection | [DeviceODView:135](../../EDSEditorGUI/DeviceODView.cs#L135) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | intentionally excluded | Explicit Apply or Reset to avoid implicit writes. Optional policy needed | S |
| G055 | Create objects | [DeviceODView:819](../../EDSEditorGUI/DeviceODView.cs#L819) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | VAR, ARRAY and RECORD only at 2000–5FFF | O |
| G056 | Clone objects | [DeviceODView:787](../../EDSEditorGUI/DeviceODView.cs#L787) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Self-profile deep copy, manufacturer destinations and internal references only | D |
| G057 | Delete objects | [DeviceODView:833](../../EDSEditorGUI/DeviceODView.cs#L833) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Enabled, unmapped manufacturer objects with confirmation | O |
| G058 | Enable and disable | [DeviceODView:626](../../EDSEditorGUI/DeviceODView.cs#L626) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Top-level manufacturer objects only. Guard stored mappings | D |
| G059 | Renumber objects | [DeviceODView:447](../../EDSEditorGUI/DeviceODView.cs#L447) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | No shifts or automatic reference changes | O |
| G060 | Append subobjects | [DeviceODView:874](../../EDSEditorGUI/DeviceODView.cs#L874) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Contiguous tail only | O |
| G061 | Remove member and shift | [DeviceODView:892](../../EDSEditorGUI/DeviceODView.cs#L892) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Final member only. Preserve address references | O |
| G062 | Remove member leaving gap | [DeviceODView:892](../../EDSEditorGUI/DeviceODView.cs#L892) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | No sparse rewrite | O |
| G063 | Object kind conversion | [DeviceODView:447](../../EDSEditorGUI/DeviceODView.cs#L447) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | Kind fixed after creation. Define safe scalar to compound transformations | O |
| G064 | Member name and description | [DeviceODView:447](../../EDSEditorGUI/DeviceODView.cs#L447) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Supported unsigned manufacturer fields only | O |
| G065 | Denotation and actual values | [DeviceODView:447](../../EDSEditorGUI/DeviceODView.cs#L447) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | Not editable. Preserve untouched configuration XML | F |
| G066 | Boolean | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | Read-only type | T |
| G067 | INTEGER8,16,24,32,40,48,56,64 | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | Read-only signed values | T |
| G068 | UNSIGNED8,16,32 | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | USINT, UINT, UDINT only where unambiguous | O |
| G069 | UNSIGNED24,40,48,56,64 | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | Read-only extended widths | T |
| G070 | REAL32 and REAL64 | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | Read-only reals | T |
| G071 | VISIBLE_STRING, OCTET_STRING, UNICODE_STRING | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | Read-only strings | T |
| G072 | TIME_OF_DAY and TIME_DIFFERENCE | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | Read-only times | T |
| G073 | DOMAIN | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | No payload editor | T |
| G074 | Special PDO communication, PDO mapping, SDO and identity types | [DeviceODView:474](../../EDSEditorGUI/DeviceODView.cs#L474) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Structured PDO editing only. Enum presence alone does not prove valid scalar editing | T |
| G075 | SDO access | [DeviceODView:485](../../EDSEditorGUI/DeviceODView.cs#L485) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Read, write and readWrite only | O |
| G076 | PDO access | [DeviceODView:495](../../EDSEditorGUI/DeviceODView.cs#L495) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | No, optional, TX and RX choices with backend guards | O |
| G077 | SRDO access | [DeviceODView:530](../../EDSEditorGUI/DeviceODView.cs#L530) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | no, tx, rx, trx on manufacturer variables and record data members only. Neither UI has a dedicated SRDO pair editor | D |
| G078 | Default value | [DeviceODView:447](../../EDSEditorGUI/DeviceODView.cs#L447) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Validated unsigned inputs, no arbitrary expressions | T |
| G079 | Low and high limits | [DeviceODView:447](../../EDSEditorGUI/DeviceODView.cs#L447) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Paired numeric limits only | T |
| G080 | Minimum string length | [DeviceODView:590](../../EDSEditorGUI/DeviceODView.cs#L590) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | missing | No string editor | T |
| G081 | Count label and storage group pickers | [DeviceODView:624](../../EDSEditorGUI/DeviceODView.cs#L624) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Identifier text on manufacturer parents. No library of predefined groups | D |
| G082 | TPDO change-of-state flag | [DeviceODView:627](../../EDSEditorGUI/DeviceODView.cs#L627) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | CO_flagsPDO on enabled manufacturer objects only | D |
| G083 | Context actions | [DeviceODView:642](../../EDSEditorGUI/DeviceODView.cs#L642) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Copy, expand, add. Others in inspector. No multi-selection operations | O |
| G084 | Hex address and kind dialog | [NewIndex:47](../../EDSEditorGUI/NewIndex.cs#L47) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Inline create and reset. Restricted index range | O |
| G085 | Name prompt and keyboard confirmation | [NewItem:38](../../EDSEditorGUI/NewItem.cs#L38) | [DictionaryPage](../../EDSEditorGUI2/Views/DictionaryPage.axaml.cs) | partial | Inline field with Apply or Reset | O |

## PDO

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G086 | TX and RX pair browsing | [DevicePDOView2:396](../../EDSEditorGUI/DevicePDOView2.cs#L396) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | PairInfo shows configured addresses, usage and state | W |
| G087 | Direction-specific available targets | [DevicePDOView2:320](../../EDSEditorGUI/DevicePDOView2.cs#L320) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | MappingChoices enforces width, access and direction | W |
| G088 | Create pair | [DevicePDOView2:786](../../EDSEditorGUI/DevicePDOView2.cs#L786) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | Canonical sparse V4 templates and eight slots | P |
| G089 | Delete pair | [DevicePDOView2:761](../../EDSEditorGUI/DevicePDOView2.cs#L761) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | missing | No deletion. Require ownership checks for declarations and external references | O |
| G090 | Move communication and mapping indices | [DevicePDOView2:815](../../EDSEditorGUI/DevicePDOView2.cs#L815) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | missing | Existing address fixed. Require atomic pair renumbering | O |
| G091 | COB-ID including NODEID | [DevicePDOView2:836](../../EDSEditorGUI/DevicePDOView2.cs#L836) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | partial | Classic literals and formulas. No extended or unsupported flags | P |
| G092 | Invalid flag | [DevicePDOView2:797](../../EDSEditorGUI/DevicePDOView2.cs#L797) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | Inactive checkbox toggles bit 31 and preserves NODEID and bit 30 | P |
| G093 | Transmission type | [DevicePDOView2:838](../../EDSEditorGUI/DevicePDOView2.cs#L838) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | 0–240, 254 or 255 | P |
| G094 | TPDO inhibit time | [DevicePDOView2:834](../../EDSEditorGUI/DevicePDOView2.cs#L834) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | 03 unsigned 16, 100 µs increments | P |
| G095 | Event timer | [DevicePDOView2:835](../../EDSEditorGUI/DevicePDOView2.cs#L835) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | 05 unsigned 16 ms on TPDO and allocated RPDO | P |
| G096 | TPDO SYNC start | [DevicePDOView2:837](../../EDSEditorGUI/DevicePDOView2.cs#L837) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | 06 counter 0–240 | P |
| G097 | Payload visualization | [DevicePDOView2:380](../../EDSEditorGUI/DevicePDOView2.cs#L380) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | Proportional slots and table replace SourceGrid | W |
| G098 | Zoom controls | [DevicePDOView2:616](../../EDSEditorGUI/DevicePDOView2.cs#L616) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | intentionally excluded | Responsive byte ruler and splitters. No zoom preference | S |
| G099 | Drag target and insert | [DevicePDOView2:715](../../EDSEditorGUI/DevicePDOView2.cs#L715) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | partial | Mapped grid drop and keyboard append. Full native drag pending | W |
| G100 | Reorder and remove | [DevicePDOView2:85](../../EDSEditorGUI/DevicePDOView2.cs#L85) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | complete | Commands, keyboard and drop handler | W |
| G101 | Raw active words and spare allocation | [DevicePDOView2:136](../../EDSEditorGUI/DevicePDOView2.cs#L136) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | partial | V4 word validation and explicit unused clearing. No arbitrary width | P |
| G102 | Partial width dialog | [ChangeMappingWidth:37](../../EDSEditorGUI/ChangeMappingWidth.cs#L37) | [PdoEditor](../../EDSEditorGUI2/Views/PdoEditor.axaml.cs) | intentionally excluded | Reject widths inconsistent with target. Decide binding to firmware bit packing before enabling | T |

## Profiles

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G103 | Object selection and offset lists | [InsertObjects:222](../../EDSEditorGUI/InsertObjects.cs#L222) | [ProfilesPage](../../EDSEditorGUI2/Views/ProfilesPage.axaml.cs) | complete | Multiple selection and decimal offsets | W |
| G104 | Target device selector | [InsertObjects:313](../../EDSEditorGUI/InsertObjects.cs#L313) | [ProfilesPage](../../EDSEditorGUI2/Views/ProfilesPage.axaml.cs) | missing | Current session only | N |
| G105 | Collision handling | [InsertObjects:222](../../EDSEditorGUI/InsertObjects.cs#L222) | [ProfilesPage](../../EDSEditorGUI2/Views/ProfilesPage.axaml.cs) | partial | Atomic block at first conflict instead of skipping collisions | W |
| G106 | Select all, clear all and header sort | [InsertObjects:275](../../EDSEditorGUI/InsertObjects.cs#L275) | [ProfilesPage](../../EDSEditorGUI2/Views/ProfilesPage.axaml.cs) | partial | Select visible and clear. Add sort by index and name | O |
| G107 | Transactional profile insertion | [InsertObjects:222](../../EDSEditorGUI/InsertObjects.cs#L222) | [ProfilesPage](../../EDSEditorGUI2/Views/ProfilesPage.axaml.cs) | partial | Independent XML copies. No external graphs or PDO pairs | O |

## Modules

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G108 | Supported and connected module list | [ModuleInfo:46](../../EDSEditorGUI/ModuleInfo.cs#L46) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | Disabled. Module projection required | F |
| G109 | Version, revision, order code and product name | [ModuleInfo:55](../../EDSEditorGUI/ModuleInfo.cs#L55) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Creator, modifier and version editable. Preserve description and timestamp XML until language and timezone rules are defined | F |
| G110 | Module object list | [ModuleInfo:81](../../EDSEditorGUI/ModuleInfo.cs#L81) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No module inspection | F |

## Reports

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G111 | Embedded preview and custom CSS | [ReportView:23](../../EDSEditorGUI/ReportView.cs#L23) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | Export only. Need portable safe document renderer | R |
| G112 | Print and print preview | [ReportView:46](../../EDSEditorGUI/ReportView.cs#L46) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No native print service | R |
| G113 | Save report | [ReportView:56](../../EDSEditorGUI/ReportView.cs#L56) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | HTML and Markdown output without preview | E |

## Settings

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G114 | Persistent exporter selection | [Preferences:45](../../EDSEditorGUI/Preferences.cs#L45) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | Per-operation choice only | S |
| G115 | Warning mask for generic, rename, build, string and struct | [Preferences:45](../../EDSEditorGUI/Preferences.cs#L45) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | missing | No filtering. All available notices shown | S |

## Validation

| ID | Operation | GUI1 | Workbench | Status | Difference or next step | Key |
|---|---|---|---|---|---|---|
| G116 | Warnings dialog | [Warnings:16](../../EDSEditorGUI/Warnings.cs#L16) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Diagnostics output without warning categories | S |
| G117 | Compound subindex-zero verification | [Form1:219](../../EDSEditorGUI/Form1.cs#L219) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | complete | Explicit validation via VerifyCompoundSubIndexZero | D |
| G118 | PDO validation and generation notices | [Form1:219](../../EDSEditorGUI/Form1.cs#L219) | [WorkbenchWindow](../../EDSEditorGUI2/Views/WorkbenchWindow.axaml.cs) | partial | Active mappings, missing partners and exporter warnings. No complete semantic audit | V |
