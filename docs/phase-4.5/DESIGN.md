# Phase 4.5 · Workstation design

The [original dictionary](screenshots/before/tab1.png) clips all three section labels against the splitters and colors empty fields as errors. The [PDO tab](screenshots/before/tab2.png) wraps bit numbers over one another and crops the action strip. The [device page](screenshots/before/new.png) devotes 300 pixels to one item. Replace the top tabs and nested editors with one document and one selection per work area.

## Layout contract

    File   Edit   Device   Tools   View   Help
    New  Open  Save  Save As   |   Undo  Redo   |   Validate  Generate Code
    ─────────────────────────────────────────────────────────────────────────
    DEVICE            │ Object Dictionary                     │ Properties
    Device Information│ Search name or hex    Range   + Add   │ 0x2000
    Object Dictionary │ Index Sub Name Kind Type SDO Value PDO│ Name
    Transmit PDOs     │ 2000      Speed VAR UINT  rw  0    ...│ Type   Access
    Receive PDOs      │ 2001      Axis  RECORD                │ Value  PDO
    Profiles          │       01  Position                    │ Apply   Reset
    Modules (disabled)│                                       │ Address operations
    ─────────────────────────────────────────────────────────────────────────
    Diagnostics (toggle)   validation findings, publication paths or errors
    File   •   Modified                  Operation result       Validation

    Transmit PDOs
    Communication  Mapping  COB-ID  State  Count  Bits
    Selected pair     Index     COB-ID     Transmission     Apply
    Byte 0     1       2       3       4       5       6       7
    |    Speed     |           Position            |    Free      |
    Mapped signals and offsets                  │ Eligible objects
    Move up   Move down   Remove                │ Append or drag

Start with a 196 DIP explorer, 300 DIP inspector and flexible center. Splitter handles and scrolling preserve access on smaller screens. Keep the grid virtualized. Sort parents as units, retain child address order. Use the same layout for each PDO direction. A payload block spans N/64 of the track. Give narrow signals full names in the table and tooltips. Only applied commands enter document history. Protect pending drafts at transitions.

## Visual contract

Use Inter with platform fallback, compact Fluent controls, 4/8/12 DIP spacing, about 30 DIP control height and a small heading hierarchy. Surface and CanvasBrush separate work areas, Ink and Muted define text hierarchy, Line marks boundaries, Accent and Tint denote selection and primary actions, Danger denotes errors. Use dynamic resources in both themes. System follows Avalonia. Use original geometric path icons with text labels, native focus feedback and keyboard interaction. Keep modules unavailable. No blank tools or unsupported formats.

## Implemented conventions

[Workbench.axaml](../../EDSEditorGUI2/Workbench.axaml) scopes resources to the workstation so compatibility windows retain their original contracts. The custom path geometry set is original project work under the repository license. The default 13 DIP type uses the existing Avalonia Inter package. Controls use 3 DIP corners. Header text is 19 DIP, section headings 14 DIP and navigation captions 11 DIP. Text and backgrounds use theme dictionaries. OnAccent supplies foreground contrast for filled buttons and payload segments. Signal and SignalAlt distinguish adjacent signals by color as well as name, position and table row.

Use the surface border, tool and primary button classes and title, section, kicker, muted and error text classes. The view handles pointer and keyboard input. Keep native focus visuals. Error text collapses when empty. Disabled commands use muted contrast. Use ellipses with full tooltips in a grid and wrapping in the inspector. Field values do not determine input background color.

The explorer collapses below 1260 logical pixels. Ctrl+B can restore it where at least 830 pixels are available. Device always exposes all working sections. At compact sizes the dictionary freezes the address column and scrolls horizontally. The grid and inspector scroll separately. Long mapping lists use their own scroll regions. Detailed active and spare words remain in a disclosure below the mapping table.
