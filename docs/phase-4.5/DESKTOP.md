# Phase 4.5 desktop review

Use a disposable copy of a real XDD 1.1 device and an empty output directory. Start either [Linux build](../PHASE_4_5_RESULTS.md). Record OS, X11 or Wayland session, scale, screen size and whether the window is maximized. Capture the whole client area for any defect. The existing evidence uses a private X server and offscreen Skia. Complete the following checks on a physical desktop.

1. Verify File, Edit, Device, Tools, View and Help, the compact command bar, enabled New and Open, and disabled document commands. Use View to switch light, dark and system. Change the desktop theme in system mode. Inspect focus and contrast with Tab and Shift+Tab.
2. At 1280×720, 1366×768, 1920×1080 and 2560×1440 try 100%, 125%, 150% and 200%. Resize and drag splitters. Check the status bar, editor scrolling and the F8 output area. On narrow layouts navigate through Device. At very small logical heights, expect scrolling.
3. Use New, modify product, vendor, LSS and bit rates, apply, undo and redo. Cancel Save As, then save under a Unicode path with spaces. Close, reopen and confirm the values. Open a read-only source and save a copy. Change the source externally and check that saving refuses to overwrite it.
4. Use Ctrl+D, Ctrl+F, hexadecimal and text search, section filters, sorting, arrow keys, Space, double-click and row copy. Verify subobjects stay grouped. Create 2000 as UINT with readWrite access, optional PDO and default 25. Enter 70000 and verify the error, draft protection and reset. Create a record at 2001, append and remove its last member. Move it and check undo.
5. Open Profiles and select DS301_profile.xpd. Choose 1002. Preview offsets 1 and 4096 separately on the starter document. Check the first collision and the second destination. Change the input and verify confirmation is invalidated. Confirm, undo and redo.
6. Create TPDO 1800 with COB-ID 0x180 and type 254. Map 2000 by drag, then append using Enter. Try drag cancellation, drop between rows, Alt+Up, Alt+Down and Delete. Repeat with RPDO 1400 and ID 0x200. Verify offsets, proportional byte groups, spare storage, capacity rejection and mapped-delete protection. Inspect the saved and reopened pairs.
7. Use F7, F8 and Save. Generate Code to an empty folder, check OD.h and OD.c, then repeat into the occupied folder. Confirm existing files remain intact. Exercise native folder and file picker cancellation, failed saves, the close prompt and focus return.
8. Check Orca announcements, clipboard integration and keyboard-only editing. Repeat the large-device trial under normal desktop load. Record first paint, p95 interaction, memory and any stutter. Separately run Windows and macOS checks before claiming cross-platform desktop acceptance.

## Parity build review

Use a disposable copy of an actual device. Keep the original hash and a separate empty output directory. Follow [the parity report](../PHASE_4_5_PARITY.md) for launch instructions.

1. Open by filename argument, toolbar drop and File menu. Cancel a replacement with a pending edit. Confirm the loaded product, IDs, guarding roles, rates, creator and pair counts. Change one field, undo, redo and reopen.
2. Check TPDO 1800 and RPDO 1400 against the source. For allocated fields try 0 and 65535, then 65536. Try SYNC start 240 and 241. Invalid input must leave the document untouched. Check that Inactive changes only bit 31 and leaves the node expression intact. Avoid writing test parameters to a physical device.
3. Apply 1234 inhibit ticks, 5678 ms and start 123 on a TPDO. Save As, change heartbeat, reopen and compare the communication members, active count and spare words. Generate V4 and inspect the matching OD.c entries. Verify older RPDOs without 05 have no synthesized timer.
4. Search for a manufacturer variable. Test CANopenNode properties, reset, undo, clone and mapped-object protection. Check selection with mouse, keyboard and a native drag. Confirm a profile search limits Select visible and that Clear invalidates confirmation.
5. On a saved copy exercise Ctrl+E and Ctrl+P, reject an existing output, and compare generated artifacts. F7 checks counts and mappings. Check file picker cancellation, permission denial and write protection. Review warnings before using derived files.
6. Repeat in system, light and dark at laptop resolution and external monitor scaling. Check guarding labels, timing errors, menu positioning, table scrolling, focus and screen-reader names. Record OS, compositor, scaling and device digest with any issue. Physical desktop results remain outstanding.
