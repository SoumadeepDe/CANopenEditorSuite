# GUI1 command and form trace

Generated from the current WinForms source. Each form lists its design-time labels, event wiring, code paths and direct calls of engineering interest. Layout and mouse events are recorded for traceability. Feature counts are consolidated in the [matrix](MATRIX.md). A label alone does not establish functionality.

## ChangeMappingWidth

Enter the new width (bits), OK, Cancel

- [ChangeMappingWidth.Designer.cs L79](../../EDSEditorGUI/ChangeMappingWidth.Designer.cs#L79) `this.button_ok.Click += new System.EventHandler(this.button_ok_Click);`
- [ChangeMappingWidth.Designer.cs L90](../../EDSEditorGUI/ChangeMappingWidth.Designer.cs#L90) `this.button_cancel.Click += new System.EventHandler(this.button_cancel_Click);`
- [ChangeMappingWidth.Designer.cs L105](../../EDSEditorGUI/ChangeMappingWidth.Designer.cs#L105) `this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ChangeMappingWidth_KeyDown);`

| Source and method | Calls and actions |
|---|---|
| [ChangeMappingWidth](../../EDSEditorGUI/ChangeMappingWidth.cs#L21) | InitializeComponent |
| [button_ok_Click](../../EDSEditorGUI/ChangeMappingWidth.cs#L37) | this.Close |
| [button_cancel_Click](../../EDSEditorGUI/ChangeMappingWidth.cs#L51) | this.Close |
| [ChangeMappingWidth_KeyDown](../../EDSEditorGUI/ChangeMappingWidth.cs#L57) | this.button_cancel_Click, this.button_ok_Click |

## DeviceInfoAdditionalFields




| Source and method | Calls and actions |
|---|---|
| [InitializeAdditionalFields](../../EDSEditorGUI/DeviceInfoAdditionalFields.cs#L13) | ColumnStyle, Padding, Point, Size, group.Controls.Add, layout.ColumnStyles.Add, layout.Controls.Add, panel1.Controls.Add |
| [PopulateAdditionalFields](../../EDSEditorGUI/DeviceInfoAdditionalFields.cs#L40) | eds.di.RevisionNumber.ToString |
| [ParseRevisionNumber](../../EDSEditorGUI/DeviceInfoAdditionalFields.cs#L47) | EDSsharp.ConvertToUInt32, string.IsNullOrWhiteSpace |
| [CommitAdditionalFields](../../EDSEditorGUI/DeviceInfoAdditionalFields.cs#L52) | See source |

## DeviceInfoView

Project Info, Documentation file, XDD v1.1 file - stripped, CANopenNode file (ver), DCF file, EDS file, Project file (version), Device commissioning, CANopen Manager, LSS Serial no, Net name, Net number, Baudrate, Node name, Concrete node ID, Device Info, Product ID, Product name, Vendor ID, Vendor name, Baudrates, auto, 125 kbps, 10 kbps, 20 kbps, 50 kbps, 250 kbps, 1000 kbps, 500 kbps, 800 kbps, General and Master Features, No of monitored nodes, Node guarding Master, Node guarding Slave, Granularity, LSS Master, TPDO count, RPDO count, LSS Slave, File Info, Modified by, Modification Date/Time, Created By, Creation Date/Time, Description, File version

- [DeviceInfoView.cs L130](../../EDSEditorGUI/DeviceInfoView.cs#L130) `((TextBox)subctrl).TextChanged +=`
- [DeviceInfoView.cs L134](../../EDSEditorGUI/DeviceInfoView.cs#L134) `((CheckBox)subctrl).CheckedChanged +=`

| Source and method | Calls and actions |
|---|---|
| [DeviceInfoView](../../EDSEditorGUI/DeviceInfoView.cs#L34) | AddOnChangeHandlerToInputControls, InitializeAdditionalFields, InitializeComponent |
| [populatedeviceinfo](../../EDSEditorGUI/DeviceInfoView.cs#L41) | Path.GetFileName, Path.GetFileNameWithoutExtension, PopulateAdditionalFields, eds.dc.Baudrate.ToString, eds.dc.LSS_SerialNumber.ToString, eds.dc.NetNumber.ToString, eds.dc.NodeID.ToString, eds.di.Granularity.ToString, eds.di.NrOfNG_MonitoredNodes.ToString, eds.di.NrOfRXPDO.ToString, eds.di.NrOfTXPDO.ToString, eds.fi.CreationDateTime.ToString, eds.fi.ModificationDateTime.ToString |
| [AddOnChangeHandlerToInputControls](../../EDSEditorGUI/DeviceInfoView.cs#L125) | EventHandler, this.AddOnChangeHandlerToInputControls |
| [update_devfile_info](../../EDSEditorGUI/DeviceInfoView.cs#L144) | CommitAdditionalFields, Convert.ToByte, Convert.ToUInt16, Convert.ToUInt32, DateTime.Parse, Guardtime, MessageBox.Show, ParseRevisionNumber, System.UInt16.TryParse, active, doUpdatePDOs, eds.di.NrOfRXPDO.ToString, eds.di.NrOfTXPDO.ToString, ex.ToString, list, time |
| [InputControls_OnChange](../../EDSEditorGUI/DeviceInfoView.cs#L214) | update_devfile_info |

## DeviceODView

Index, Name, Communication Specific Parameters, Manufacturer Specific Parameters, Index, Name, Device Profile Specific Parameters, Index, Name, Sub, Name, Obj Type, Data Type, SDO, PDO, SRDO, Default Value, Sub Index, Object settings, Autosave changes, String Len Min, Count Label, Access SRDO, Actual Value, LowLimit, HighLimit, Save Changes, Storage Group, Enabled, Object Type, Data Type, TPDO COS, Access SDO, Access PDO, Default value, Denotation, Index, Name, Description, Clone..., Add..., Delete..., Toggle, Add, Remove (shift up), Remove (leave gap)

- [DeviceODView.Designer.cs L201](../../EDSEditorGUI/DeviceODView.Designer.cs#L201) `this.listView_communication_objects.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListView_objects_ColumnClick);`
- [DeviceODView.Designer.cs L202](../../EDSEditorGUI/DeviceODView.Designer.cs#L202) `this.listView_communication_objects.SelectedIndexChanged += new System.EventHandler(this.ListView_objects_SelectedIndexChanged);`
- [DeviceODView.Designer.cs L203](../../EDSEditorGUI/DeviceODView.Designer.cs#L203) `this.listView_communication_objects.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ListView_objects_MouseClick);`
- [DeviceODView.Designer.cs L281](../../EDSEditorGUI/DeviceODView.Designer.cs#L281) `this.listView_manufacturer_objects.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListView_objects_ColumnClick);`
- [DeviceODView.Designer.cs L282](../../EDSEditorGUI/DeviceODView.Designer.cs#L282) `this.listView_manufacturer_objects.SelectedIndexChanged += new System.EventHandler(this.ListView_objects_SelectedIndexChanged);`
- [DeviceODView.Designer.cs L283](../../EDSEditorGUI/DeviceODView.Designer.cs#L283) `this.listView_manufacturer_objects.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ListView_objects_MouseClick);`
- [DeviceODView.Designer.cs L332](../../EDSEditorGUI/DeviceODView.Designer.cs#L332) `this.listView_deviceProfile_objects.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListView_objects_ColumnClick);`
- [DeviceODView.Designer.cs L333](../../EDSEditorGUI/DeviceODView.Designer.cs#L333) `this.listView_deviceProfile_objects.SelectedIndexChanged += new System.EventHandler(this.ListView_objects_SelectedIndexChanged);`
- [DeviceODView.Designer.cs L334](../../EDSEditorGUI/DeviceODView.Designer.cs#L334) `this.listView_deviceProfile_objects.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ListView_objects_MouseClick);`
- [DeviceODView.Designer.cs L396](../../EDSEditorGUI/DeviceODView.Designer.cs#L396) `this.listView_subObjects.SelectedIndexChanged += new System.EventHandler(this.ListView_subObjects_SelectedIndexChanged);`
- [DeviceODView.Designer.cs L397](../../EDSEditorGUI/DeviceODView.Designer.cs#L397) `this.listView_subObjects.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ListView_subObjects_MouseClick);`
- [DeviceODView.Designer.cs L523](../../EDSEditorGUI/DeviceODView.Designer.cs#L523) `this.textBox_stringLengthMin.TextChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L551](../../EDSEditorGUI/DeviceODView.Designer.cs#L551) `this.comboBox_countLabel.SelectedIndexChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L570](../../EDSEditorGUI/DeviceODView.Designer.cs#L570) `this.comboBox_accessSRDO.SelectedIndexChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L579](../../EDSEditorGUI/DeviceODView.Designer.cs#L579) `this.textBox_actualValue.TextChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L587](../../EDSEditorGUI/DeviceODView.Designer.cs#L587) `this.textBox_lowLimit.TextChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L595](../../EDSEditorGUI/DeviceODView.Designer.cs#L595) `this.textBox_highLimit.TextChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L634](../../EDSEditorGUI/DeviceODView.Designer.cs#L634) `this.button_saveChanges.Click += new System.EventHandler(this.Button_saveChanges_Click);`
- [DeviceODView.Designer.cs L653](../../EDSEditorGUI/DeviceODView.Designer.cs#L653) `this.comboBox_storageGroup.SelectedIndexChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L672](../../EDSEditorGUI/DeviceODView.Designer.cs#L672) `this.checkBox_enabled.CheckedChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L692](../../EDSEditorGUI/DeviceODView.Designer.cs#L692) `this.comboBox_objectType.SelectedIndexChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L711](../../EDSEditorGUI/DeviceODView.Designer.cs#L711) `this.comboBox_dataType.SelectedIndexChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L739](../../EDSEditorGUI/DeviceODView.Designer.cs#L739) `this.checkBox_pdoFlags.CheckedChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L749](../../EDSEditorGUI/DeviceODView.Designer.cs#L749) `this.comboBox_accessSDO.SelectedIndexChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L757](../../EDSEditorGUI/DeviceODView.Designer.cs#L757) `this.textBox_defaultValue.TextChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L785](../../EDSEditorGUI/DeviceODView.Designer.cs#L785) `this.comboBox_accessPDO.SelectedIndexChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L796](../../EDSEditorGUI/DeviceODView.Designer.cs#L796) `this.textBox_denotation.TextChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L842](../../EDSEditorGUI/DeviceODView.Designer.cs#L842) `this.textBox_name.TextChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L858](../../EDSEditorGUI/DeviceODView.Designer.cs#L858) `this.textBox_description.TextChanged += new System.EventHandler(this.DataDirty);`
- [DeviceODView.Designer.cs L876](../../EDSEditorGUI/DeviceODView.Designer.cs#L876) `this.contextMenu_object_addNewObjectToolStripMenuItem.Click += new System.EventHandler(this.ContextMenu_object_clone_ToolStripMenuItem_Click);`
- [DeviceODView.Designer.cs L884](../../EDSEditorGUI/DeviceODView.Designer.cs#L884) `this.addToolStripMenuItem.Click += new System.EventHandler(this.ContextMenu_object_add_ToolStripMenuItem_Click);`
- [DeviceODView.Designer.cs L892](../../EDSEditorGUI/DeviceODView.Designer.cs#L892) `this.contextMenu_object_deleteObjectToolStripMenuItem.Click += new System.EventHandler(this.ContextMenu_object_delete_ToolStripMenuItem_Click);`
- [DeviceODView.Designer.cs L899](../../EDSEditorGUI/DeviceODView.Designer.cs#L899) `this.contextMenu_object_toggleObjectToolStripMenuItem.Click += new System.EventHandler(this.ContextMenu_object_toggle_ToolStripMenuItem_Click);`
- [DeviceODView.Designer.cs L917](../../EDSEditorGUI/DeviceODView.Designer.cs#L917) `this.contextMenu_subObject_addSubItemToolStripMenuItem.Click += new System.EventHandler(this.ContextMenu_subObject_add_ToolStripMenuItem_Click);`
- [DeviceODView.Designer.cs L925](../../EDSEditorGUI/DeviceODView.Designer.cs#L925) `this.contextMenu_subObject_removeSubItemToolStripMenuItem.Click += new System.EventHandler(this.ContextMenu_subObject_remove_ToolStripMenuItem_Click);`
- [DeviceODView.Designer.cs L933](../../EDSEditorGUI/DeviceODView.Designer.cs#L933) `this.contextMenu_subObject_removeSubItemLeaveGapToolStripMenuItem.Click += new System.EventHandler(this.ContextMenu_subObject_remove_ToolStripMenuItem_Click);`
- [DeviceODView.cs L57](../../EDSEditorGUI/DeviceODView.cs#L57) `comboBox_countLabel.SelectedIndexChanged += new System.EventHandler(this.ComboBox_countLabel_Add);`
- [DeviceODView.cs L59](../../EDSEditorGUI/DeviceODView.cs#L59) `comboBox_storageGroup.SelectedIndexChanged += new System.EventHandler(this.ComboBox_storageGroup_Add);`

| Source and method | Calls and actions |
|---|---|
| [DeviceODView](../../EDSEditorGUI/DeviceODView.cs#L48) | InitializeComponent, PopulateObjectLists, RebuildControls, System.EventHandler, comboBox_countLabel.Items.Add, comboBox_storageGroup.Items.Add, listView_communication_objects.DoubleBuffering, listView_deviceProfile_objects.DoubleBuffering, listView_manufacturer_objects.DoubleBuffering, listView_subObjects.DoubleBuffering |
| [RebuildControls](../../EDSEditorGUI/DeviceODView.cs#L68) | DataType.BOOLEAN.ToString, DataType.DOMAIN.ToString, DataType.INTEGER16.ToString, DataType.INTEGER32.ToString, DataType.INTEGER64.ToString, DataType.INTEGER8.ToString, DataType.OCTET_STRING.ToString, DataType.REAL32.ToString, DataType.REAL64.ToString, DataType.UNICODE_STRING.ToString, DataType.UNSIGNED16.ToString, DataType.UNSIGNED32.ToString, DataType.UNSIGNED64.ToString, DataType.UNSIGNED8.ToString, DataType.VISIBLE_STRING.ToString, Enum.GetValues, ExporterTypeV4, ObjectType.ARRAY.ToString, ObjectType.RECORD.ToString, ObjectType.VAR.ToString, comboBox_accessPDO.Items.Add, comboBox_accessPDO.Items.Clear, comboBox_accessSDO.Items.Add, comboBox_accessSDO.Items.Clear, comboBox_accessSRDO.Items.Add, comboBox_accessSRDO.Items.Clear, comboBox_dataType.Items.Add, comboBox_dataType.Items.Clear, comboBox_objectType.Items.Add, comboBox_objectType.Items.Clear, foo.ToString |
| [ExporterTypeV4](../../EDSEditorGUI/DeviceODView.cs#L130) | See source |
| [Checkdirty](../../EDSEditorGUI/DeviceODView.cs#L135) | MessageBox.Show, ObjectSave, String.Format |
| [ComboBoxSet](../../EDSEditorGUI/DeviceODView.cs#L173) | comboBox.Items.Add, comboBox.Items.Contains |
| [PopulateObjectLists](../../EDSEditorGUI/DeviceODView.cs#L184) | ListViewItem, comboBox_countLabel.Items.Contains, comboBox_countLabel.Items.Insert, comboBox_storageGroup.Items.Contains, comboBox_storageGroup.Items.Insert, doUpdateDeviceInfo, doUpdatePDOs, eds.UpdatePDOcount, listView_communication_objects.BeginUpdate, listView_communication_objects.EndUpdate, listView_communication_objects.Items.Add, listView_communication_objects.Items.Clear, listView_deviceProfile_objects.BeginUpdate, listView_deviceProfile_objects.EndUpdate, listView_deviceProfile_objects.Items.Add, listView_deviceProfile_objects.Items.Clear, listView_manufacturer_objects.BeginUpdate, listView_manufacturer_objects.EndUpdate, listView_manufacturer_objects.Items.Add, listView_manufacturer_objects.Items.Clear, string.Format |
| [PopulateSubList](../../EDSEditorGUI/DeviceODView.cs#L258) | ListViewItem, ToString, listView_subObjects.Items.Add, listView_subObjects.Items.Clear, od.AccessPDO, od.AccessSDO, od.ObjectTypeString, od.datatype.ToString, od.prop.CO_accessSRDO.ToString, string.Format, subod.AccessPDO, subod.AccessSDO, subod.ObjectTypeString, subod.datatype.ToString, subod.prop.CO_accessSRDO.ToString |
| [PopulateObject](../../EDSEditorGUI/DeviceODView.cs#L312) | ComboBoxSet, ExporterTypeV4, RebuildControls, Regex.Replace, ToString, od.AccessPDO, od.AccessSDO, od.ObjectTypeString, od.PDOtype.ToString, od.accesstype.ToString, od.datatype.ToString, od.parent.datatype.ToString, od.prop.CO_accessSRDO.ToString, od.prop.CO_stringLengthMin.ToString, string.Format |
| [DataDirty](../../EDSEditorGUI/DeviceODView.cs#L436) | See source |
| [Button_saveChanges_Click](../../EDSEditorGUI/DeviceODView.cs#L442) | ObjectSave |
| [ObjectSave](../../EDSEditorGUI/DeviceODView.cs#L447) | Convert.ToInt32, ConvertFromString, Enum.Parse, ExporterTypeV4, MessageBox.Show, PopulateObject, PopulateObjectLists, PopulateSubList, RebuildControls, Show, System.ComponentModel.UInt32Converter, ToList, Warnings.AddWarning, WarningsFrm, Where, comboBox_accessPDO.SelectedItem.ToString, comboBox_accessSDO.SelectedItem.ToString, comboBox_accessSRDO.SelectedItem.ToString, comboBox_dataType.SelectedItem.ToString, comboBox_objectType.SelectedItem.ToString, eds.VerifyPDOMapping, elements, od.AccessPDO, od.AccessSDO, od.ObjectTypeString, previousMappingErrors.Contains, string.Join, textBox_description.Text.Replace |
| [ListView_objects_MouseClick](../../EDSEditorGUI/DeviceODView.cs#L642) | Checkdirty, Convert.ToString, PopulateObject, PopulateSubList, contextMenu_object.Show, listView_subObjects.Focus, selectedList.FindItemWithText, selectedList.Select |
| [ListView_objects_SelectedIndexChanged](../../EDSEditorGUI/DeviceODView.cs#L679) | ListView_objects_MouseClick, MouseEventArgs |
| [ListView_objects_ColumnClick](../../EDSEditorGUI/DeviceODView.cs#L685) | ListView_objects_MouseClick, MouseEventArgs, PopulateObject, PopulateSubList, SelectedItems.Clear, contextMenu_object.Show |
| [ListView_subObjects_MouseClick](../../EDSEditorGUI/DeviceODView.cs#L696) | Checkdirty, PopulateObject, contextMenu_subObject.Show, isClickOnItem |
| [isClickOnItem](../../EDSEditorGUI/DeviceODView.cs#L725) | item.Bounds.Contains, listView_subObjects.FocusedItem.Bounds.Contains |
| [ListView_subObjects_SelectedIndexChanged](../../EDSEditorGUI/DeviceODView.cs#L743) | ListView_subObjects_MouseClick, MouseEventArgs |
| [ComboBox_countLabel_Add](../../EDSEditorGUI/DeviceODView.cs#L748) | NewItem, comboBox.FindStringExact, comboBox.Items.Insert, comboBox.SelectedItem.ToString, dialog.ShowDialog |
| [ComboBox_storageGroup_Add](../../EDSEditorGUI/DeviceODView.cs#L763) | NewItem, comboBox.FindStringExact, comboBox.Items.Insert, comboBox.SelectedItem.ToString, dialog.ShowDialog, eds.CO_storageGroups.Add, string.IsNullOrWhiteSpace |
| [ContextMenu_object_clone_ToolStripMenuItem_Click](../../EDSEditorGUI/DeviceODView.cs#L787) | InsertObjects, Invoke, PopulateObject, PopulateObjectLists, PopulateSubList, UpdateODViewEventArgs, insObjForm.GetModifiedEDS, insObjForm.ShowDialog, srcObjects.Add |
| [ContextMenu_object_add_ToolStripMenuItem_Click](../../EDSEditorGUI/DeviceODView.cs#L819) | NewIndex, PopulateObject, PopulateObjectLists, PopulateSubList, ni.ShowDialog |
| [ContextMenu_object_delete_ToolStripMenuItem_Click](../../EDSEditorGUI/DeviceODView.cs#L833) | MessageBox.Show, PopulateObject, PopulateObjectLists, PopulateSubList, eds.ods.Remove, string.Format |
| [ContextMenu_object_toggle_ToolStripMenuItem_Click](../../EDSEditorGUI/DeviceODView.cs#L857) | PopulateObject, PopulateObjectLists |
| [ContextMenu_subObject_add_ToolStripMenuItem_Click](../../EDSEditorGUI/DeviceODView.cs#L874) | PopulateObject, PopulateSubList, od.AddSubEntry |
| [ContextMenu_subObject_remove_ToolStripMenuItem_Click](../../EDSEditorGUI/DeviceODView.cs#L892) | PopulateObject, PopulateSubList, od.RemoveSubEntry |
| [DoubleBuffering](../../EDSEditorGUI/DeviceODView.cs#L917) | GetMethod, method.Invoke |

## DevicePDOView2

Add new PDO, Communication parameters, Mapping, Invalid, Sync start, Inhibit, Event Timer, Type, COB, Communication, Save , Delete PDO, Index, Sub, Name, Datatype, Bits, Zoom In, Remove Item, Remove Item, Insert Item, Change mapping width, Zoom Out, Available Objects for PDO

- [DevicePDOView2.Designer.cs L82](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L82) `this.button_addPDO.Click += new System.EventHandler(this.button_addPDO_Click);`
- [DevicePDOView2.Designer.cs L134](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L134) `this.checkBox_invalidpdo.CheckedChanged += new System.EventHandler(this.checkBox_invalidpdo_CheckedChanged);`
- [DevicePDOView2.Designer.cs L242](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L242) `this.button_savepdochanges.Click += new System.EventHandler(this.button_savepdochanges_Click_1);`
- [DevicePDOView2.Designer.cs L254](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L254) `this.button_deletePDO.Click += new System.EventHandler(this.button_deletePDO_Click);`
- [DevicePDOView2.Designer.cs L273](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L273) `this.listView_TXPDO.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.listView_TXPDO_ItemDrag);`
- [DevicePDOView2.Designer.cs L274](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L274) `this.listView_TXPDO.SelectedIndexChanged += new System.EventHandler(this.listView_TXPDO_SelectedIndexChanged);`
- [DevicePDOView2.Designer.cs L310](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L310) `this.button_up.Click += new System.EventHandler(this.button_up_Click);`
- [DevicePDOView2.Designer.cs L360](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L360) `this.grid1.DragDrop += new System.Windows.Forms.DragEventHandler(this.grid1_DragDrop);`
- [DevicePDOView2.Designer.cs L361](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L361) `this.grid1.DragEnter += new System.Windows.Forms.DragEventHandler(this.grid1_DragEnter);`
- [DevicePDOView2.Designer.cs L362](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L362) `this.grid1.DragOver += new System.Windows.Forms.DragEventHandler(this.grid1_DragOver);`
- [DevicePDOView2.Designer.cs L374](../../EDSEditorGUI/DevicePDOView2.Designer.cs#L374) `this.button_down.Click += new System.EventHandler(this.button_down_Click);`
- [DevicePDOView2.cs L46](../../EDSEditorGUI/DevicePDOView2.cs#L46) `grid1.Click += Grid1_Click;`
- [DevicePDOView2.cs L74](../../EDSEditorGUI/DevicePDOView2.cs#L74) `contextMenuStrip_removeitem.ItemClicked += ContextMenuStrip_removeitem_ItemClicked;`
- [DevicePDOView2.cs L76](../../EDSEditorGUI/DevicePDOView2.cs#L76) `Invalidated += DevicePDOView2_Invalidated;`
- [DevicePDOView2.cs L524](../../EDSEditorGUI/DevicePDOView2.cs#L524) `vcc.ValueChangedEvent += Vcc_ValueChangedEvent;`
- [DevicePDOView2.cs L546](../../EDSEditorGUI/DevicePDOView2.cs#L546) `vcc.ValueChangedEvent += Vcc_ValueChangedEvent;`

| Source and method | Calls and actions |
|---|---|
| [DevicePDOView2](../../EDSEditorGUI/DevicePDOView2.cs#L36) | InitializeComponent, MyHeader, grid1.Redim, string.Format |
| [DevicePDOView2_Invalidated](../../EDSEditorGUI/DevicePDOView2.cs#L79) | UpdatePDOinfo |
| [ContextMenuStrip_removeitem_ItemClicked](../../EDSEditorGUI/DevicePDOView2.cs#L85) | ChangeMappingWidth, Math.Min, PDOMappingEntry, UpdatePDOinfo, getItemAtGridPoint, helper.buildmappingsfromlists, location.slot.Mapping.Insert, location.slot.Mapping.Remove, mapping.entry.Sizeofdatatype, od.entry.Sizeofdatatype, temp.ShowDialog |
| [Vcc_ValueChangedEvent](../../EDSEditorGUI/DevicePDOView2.cs#L136) | ChangeMappingWidth, EDSsharp.ConvertToUInt16, Math.Min, PDOMappingEntry, Split, UpdatePDOinfo, cell.Value.ToString, change_pdo_entry_width.ShowDialog, doUpdateOD, eds.tryGetODEntry, helper.buildmappingsfromlists, newmapping.entry.Sizeofdatatype, slot.Mapping.Add |
| [getItemAtGridPoint](../../EDSEditorGUI/DevicePDOView2.cs#L195) | Console.WriteLine, grid1.Columns.GetWidth, grid1.GetCell, string.Format |
| [Grid1_Click](../../EDSEditorGUI/DevicePDOView2.cs#L241) | Point, ToolTip, contextMenuStrip_removeitem.Show, getItemAtGridPoint, grid1.HScrollBar.Value.ToString, grid1.Selection.ResetSelection, grid1.Selection.SelectRow, loc.ToString, toolTip1.Show, updateslotdisplay |
| [Init](../../EDSEditorGUI/DevicePDOView2.cs#L305) | See source |
| [addPDOchoices](../../EDSEditorGUI/DevicePDOView2.cs#L320) | AddTXPDOoption, listView_TXPDO.BeginUpdate, listView_TXPDO.EndUpdate, listView_TXPDO.Items.Clear |
| [AddTXPDOoption](../../EDSEditorGUI/DevicePDOView2.cs#L358) | ListViewItem, String.Format, TXchoices.Add, ToString, dt.ToString, listView_TXPDO.Items.Add, lvi.SubItems.Add, od.Sizeofdatatype |
| [updateslotdisplay](../../EDSEditorGUI/DevicePDOView2.cs#L380) | string.Format |
| [UpdatePDOinfo](../../EDSEditorGUI/DevicePDOView2.cs#L396) | AddController, Console.WriteLine, MessageBox.Show, PDOlocator, SourceGrid.Cells.Cell, SourceGrid.Cells.Editors.ComboBox, String.Format, TXchoices.Add, TXchoices.Clear, TXchoices.CopyTo, ValueChangedController, addPDOchoices, grid1.Redim, grid1.Rows.RemoveRange, helper.build_PDOlists, libEDSsharp.PDOHelper, location.ToString, message, pdoNumber.ToString, redrawtable, slot.getTargetName, slot.isTXPDO, string.Format, string.Join, tableLayoutPanel1.SuspendLayout, updateslotdisplay |
| [redrawtable](../../EDSEditorGUI/DevicePDOView2.cs#L566) | See source |
| [MyHeader](../../EDSEditorGUI/DevicePDOView2.cs#L573) | Font, SourceGrid.Cells.Views.ColumnHeader, value.ToString |
| [ToString](../../EDSEditorGUI/DevicePDOView2.cs#L600) | String.Format, mappingentry.ToString, slot.ToString |
| [clickEvent_Click](../../EDSEditorGUI/DevicePDOView2.cs#L610) | MessageBox.Show, context.Position.ToString |
| [button_down_Click](../../EDSEditorGUI/DevicePDOView2.cs#L616) | Console.WriteLine, newwidth.ToString |
| [button_up_Click](../../EDSEditorGUI/DevicePDOView2.cs#L631) | Console.WriteLine, newwidth.ToString |
| [CellBackColorAlternate](../../EDSEditorGUI/DevicePDOView2.cs#L646) | DevAge.Drawing.VisualElements.BackgroundSolid |
| [PrepareView](../../EDSEditorGUI/DevicePDOView2.cs#L666) | Math.IEEERemainder, base.PrepareView |
| [listView_TXPDO_ItemDrag](../../EDSEditorGUI/DevicePDOView2.cs#L677) | DataObject, data.SetData, entries.Add, entries.ToArray, item.Tag.GetType, listView_TXPDO.DoDragDrop |
| [grid1_DragOver](../../EDSEditorGUI/DevicePDOView2.cs#L697) | Point, getItemAtGridPoint, grid1.PointToClient |
| [grid1_DragDrop](../../EDSEditorGUI/DevicePDOView2.cs#L715) | PDOMappingEntry, Point, UpdatePDOinfo, base.OnDragDrop, e.Data.GetData, entry.Sizeofdatatype, getItemAtGridPoint, grid1.PointToClient, helper.buildmappingsfromlists, location.slot.insertMapping |
| [grid1_DragEnter](../../EDSEditorGUI/DevicePDOView2.cs#L741) | See source |
| [OnValueChanged](../../EDSEditorGUI/DevicePDOView2.cs#L751) | Invoke, base.OnValueChanged |
| [button_deletePDO_Click](../../EDSEditorGUI/DevicePDOView2.cs#L761) | MessageBox.Show, UpdatePDOinfo, doUpdateOD, helper.buildmappingsfromlists, helper.removePDOslot, string.Format |
| [button_addPDO_Click](../../EDSEditorGUI/DevicePDOView2.cs#L781) | addnewPDO |
| [addnewPDO](../../EDSEditorGUI/DevicePDOView2.cs#L786) | UpdatePDOinfo, doUpdateOD, helper.addPDOslot, helper.buildmappingsfromlists, helper.findPDOslotgap |
| [checkBox_invalidpdo_CheckedChanged](../../EDSEditorGUI/DevicePDOView2.cs#L797) | string.Format |
| [button_savepdochanges_Click](../../EDSEditorGUI/DevicePDOView2.cs#L807) | See source |
| [button_savepdochanges_Click_1](../../EDSEditorGUI/DevicePDOView2.cs#L812) | MessageBox.Show, UpdatePDOinfo, doUpdateOD, ex.ToString, helper.buildmappingsfromlists, libEDSsharp.EDSsharp.ConvertToByte, libEDSsharp.EDSsharp.ConvertToUInt16, libEDSsharp.EDSsharp.ConvertToUInt32, string.Format |
| [listView_TXPDO_SelectedIndexChanged](../../EDSEditorGUI/DevicePDOView2.cs#L860) | See source |

## DeviceView

RX PDO Mapping, TX PDO Mapping, Object Dictionary, Device Info, Modules


| Source and method | Calls and actions |
|---|---|
| [DeviceView](../../EDSEditorGUI/DeviceView.cs#L35) | InitializeComponent, devicePDOView1.Init, devicePDOView2.Init |
| [DeviceODView1_UpdateODView](../../EDSEditorGUI/DeviceView.cs#L65) | handler |
| [dispatch_updatedevice](../../EDSEditorGUI/DeviceView.cs#L78) | deviceInfoView.populatedeviceinfo, moduleInfo1.populatemoduleinfo |
| [dispatch_updatePDOinfo](../../EDSEditorGUI/DeviceView.cs#L91) | devicePDOView1.UpdatePDOinfo, devicePDOView2.UpdatePDOinfo |
| [dispatch_updateOD](../../EDSEditorGUI/DeviceView.cs#L104) | deviceODView1.PopulateObject, deviceODView1.PopulateObjectLists, deviceODView1.PopulateSubList |

## Form1

menuStrip1, File, New, Open, Save Project, Save Project As..., Open Network XML, Save Network XML, Recent Files, Export..., Export CanOpenNode..., Save All, Close file, Quit, Insert Profile, Reports, Documentation, Network PDO, Tools, Preferences

- [Form1.Designer.cs L108](../../EDSEditorGUI/Form1.Designer.cs#L108) `this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);`
- [Form1.Designer.cs L117](../../EDSEditorGUI/Form1.Designer.cs#L117) `this.openCanOpenNodeXMLToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);`
- [Form1.Designer.cs L127](../../EDSEditorGUI/Form1.Designer.cs#L127) `this.saveProjectToolStripMenuItem.Click += new System.EventHandler(this.saveProjectToolStripMenuItem_Click);`
- [Form1.Designer.cs L137](../../EDSEditorGUI/Form1.Designer.cs#L137) `this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);`
- [Form1.Designer.cs L150](../../EDSEditorGUI/Form1.Designer.cs#L150) `this.loadNetworkXmlToolStripMenuItem.Click += new System.EventHandler(this.loadNetworkXmlToolStripMenuItem_Click);`
- [Form1.Designer.cs L159](../../EDSEditorGUI/Form1.Designer.cs#L159) `this.saveNetworkXmlToolStripMenuItem.Click += new System.EventHandler(this.saveNetworkXmlToolStripMenuItem_Click);`
- [Form1.Designer.cs L184](../../EDSEditorGUI/Form1.Designer.cs#L184) `this.exportDeviceFileToolStripMenuItem.Click += new System.EventHandler(this.exportDeviceFileToolStripMenuItem_Click);`
- [Form1.Designer.cs L193](../../EDSEditorGUI/Form1.Designer.cs#L193) `this.exportCanOpenNodeToolStripMenuItem.Click += new System.EventHandler(this.exportCanOpenNodeToolStripMenuItem_Click);`
- [Form1.Designer.cs L201](../../EDSEditorGUI/Form1.Designer.cs#L201) `this.saveExportAllToolStripMenuItem.Click += new System.EventHandler(this.saveExportAllToolStripMenuItem_Click);`
- [Form1.Designer.cs L215](../../EDSEditorGUI/Form1.Designer.cs#L215) `this.closeFileToolStripMenuItem.Click += new System.EventHandler(this.closeFileToolStripMenuItem_Click);`
- [Form1.Designer.cs L228](../../EDSEditorGUI/Form1.Designer.cs#L228) `this.quitToolStripMenuItem.Click += new System.EventHandler(this.quitToolStripMenuItem_Click);`
- [Form1.Designer.cs L253](../../EDSEditorGUI/Form1.Designer.cs#L253) `this.documentationToolStripMenuItem.Click += new System.EventHandler(this.documentationToolStripMenuItem_Click);`
- [Form1.Designer.cs L264](../../EDSEditorGUI/Form1.Designer.cs#L264) `this.networkPDOToolStripMenuItem.Click += new System.EventHandler(this.networkPDOToolStripMenuItem_Click);`
- [Form1.Designer.cs L279](../../EDSEditorGUI/Form1.Designer.cs#L279) `this.preferencesToolStripMenuItem.Click += new System.EventHandler(this.preferencesToolStripMenuItem_Click);`
- [Form1.Designer.cs L296](../../EDSEditorGUI/Form1.Designer.cs#L296) `this.tabControl1.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tabControl1_DrawItem);`
- [Form1.Designer.cs L297](../../EDSEditorGUI/Form1.Designer.cs#L297) `this.tabControl1.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.tabControl1_ControlsChanged);`
- [Form1.Designer.cs L298](../../EDSEditorGUI/Form1.Designer.cs#L298) `this.tabControl1.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.tabControl1_Controlsremoved);`
- [Form1.Designer.cs L299](../../EDSEditorGUI/Form1.Designer.cs#L299) `this.tabControl1.DragDrop += new System.Windows.Forms.DragEventHandler(this.ODEditor_MainForm_DragDrop);`
- [Form1.Designer.cs L300](../../EDSEditorGUI/Form1.Designer.cs#L300) `this.tabControl1.DragEnter += new System.Windows.Forms.DragEventHandler(this.ODEditor_MainForm_DragEnter);`
- [Form1.Designer.cs L301](../../EDSEditorGUI/Form1.Designer.cs#L301) `this.tabControl1.DragOver += new System.Windows.Forms.DragEventHandler(this.ODEditor_MainForm_DragOver);`
- [Form1.Designer.cs L302](../../EDSEditorGUI/Form1.Designer.cs#L302) `this.tabControl1.DragLeave += new System.EventHandler(this.ODEditor_MainForm_DragLeave);`
- [Form1.Designer.cs L303](../../EDSEditorGUI/Form1.Designer.cs#L303) `this.tabControl1.QueryContinueDrag += new System.Windows.Forms.QueryContinueDragEventHandler(this.ODEditor_MainForm_QueryContinueDrag);`
- [Form1.Designer.cs L318](../../EDSEditorGUI/Form1.Designer.cs#L318) `this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ODEditor_MainForm_FormClosing);`
- [Form1.Designer.cs L319](../../EDSEditorGUI/Form1.Designer.cs#L319) `this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ODEditor_MainForm_FormClosed);`
- [Form1.Designer.cs L320](../../EDSEditorGUI/Form1.Designer.cs#L320) `this.Load += new System.EventHandler(this.ODEditor_MainForm_Load);`
- [Form1.Designer.cs L321](../../EDSEditorGUI/Form1.Designer.cs#L321) `this.DragDrop += new System.Windows.Forms.DragEventHandler(this.ODEditor_MainForm_DragDrop);`
- [Form1.Designer.cs L322](../../EDSEditorGUI/Form1.Designer.cs#L322) `this.DragEnter += new System.Windows.Forms.DragEventHandler(this.ODEditor_MainForm_DragEnter);`
- [Form1.Designer.cs L323](../../EDSEditorGUI/Form1.Designer.cs#L323) `this.DragOver += new System.Windows.Forms.DragEventHandler(this.ODEditor_MainForm_DragOver);`
- [Form1.Designer.cs L324](../../EDSEditorGUI/Form1.Designer.cs#L324) `this.DragLeave += new System.EventHandler(this.ODEditor_MainForm_DragLeave);`
- [Form1.Designer.cs L325](../../EDSEditorGUI/Form1.Designer.cs#L325) `this.QueryContinueDrag += new System.Windows.Forms.QueryContinueDragEventHandler(this.ODEditor_MainForm_QueryContinueDrag);`
- [Form1.Designer.cs L326](../../EDSEditorGUI/Form1.Designer.cs#L326) `this.MouseCaptureChanged += new System.EventHandler(this.ODEditor_MainForm_Leave);`
- [Form1.Designer.cs L327](../../EDSEditorGUI/Form1.Designer.cs#L327) `this.MouseLeave += new System.EventHandler(this.ODEditor_MainForm_Leave);`
- [Form1.cs L80](../../EDSEditorGUI/Form1.cs#L80) `item.Click += ProfileAddClick;`
- [Form1.cs L92](../../EDSEditorGUI/Form1.cs#L92) `item.Click += ProfileAddClick;`
- [Form1.cs L822](../../EDSEditorGUI/Form1.cs#L822) `item.Click += OpenRecentFile;`

| Source and method | Calls and actions |
|---|---|
| [ODEditor_MainForm](../../EDSEditorGUI/Form1.cs#L48) | InitializeComponent, loadprofiles |
| [loadprofiles](../../EDSEditorGUI/Form1.cs#L56) | Directory.Exists, Directory.GetFiles, MessageBox.Show, Path.Combine, Path.GetExtension, Path.GetFileName, System.Environment.GetFolderPath, System.IO.Path.GetDirectoryName, System.Reflection.Assembly.GetExecutingAssembly, ToList, ToLower, ToolStripMenuItem, e.ToString, insertToolStripMenuItem.DropDownItems.AddRange, items.Add, items.ToArray, profilelist.AddRange |
| [ProfileAddClick](../../EDSEditorGUI/Form1.cs#L107) | 1.1, InsertObjects, MessageBox.Show, OpenFileDialog, Path.GetExtension, System.IO.Path.GetDirectoryName, System.Reflection.Assembly.GetExecutingAssembly, ToLower, XddLoader.Load, devView.dispatch_updateOD, devView.dispatch_updatePDOinfo, devView.dispatch_updatedevice, devView.eds.UpdatePDOcount, dv.dispatch_updateOD, dv.dispatch_updatePDOinfo, dv.dispatch_updatedevice, dv.eds.UpdatePDOcount, files, insObjForm.GetModifiedEDS, insObjForm.ShowDialog, odf.ShowDialog |
| [openEDSfile](../../EDSEditorGUI/Form1.cs#L183) | Controls.Add, DeviceView, EDSsharp, Warnings.warning_list.Add, Warnings.warning_list.AddRange, Warnings.warning_list.Clear, WarningsFrm, device.dispatch_updateOD, eds.Loadfile, eds.VerifyCompoundSubIndexZero, ex.ToString, frm.Show, network.Add, tabControl1.TabPages.Add |
| [exportCanOpenNode](../../EDSEditorGUI/Form1.cs#L219) | ExporterFactory.getExporter, MessageBox.Show, Path.GetDirectoryName, Path.GetFileNameWithoutExtension, Warnings.warning_list.AddRange, Warnings.warning_list.Clear, WarningsFrm, dv.dispatch_updateOD, dv.eds.VerifyCompoundSubIndexZero, ex.ToString, exporter.export, frm.Show |
| [exportCanOpenNodeToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L249) | CANopenNode, Path.GetDirectoryName, SaveFileDialog, exportCanOpenNode, sfd.ShowDialog |
| [openToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L278) | File, OpenFileDialog, OpenProtobufferfile, Path.GetExtension, Protobuffer, Sheet, ToLower, Warnings.warning_list.Clear, XDC, XDD, XPD, addtoMRU, files, odf.ShowDialog, openEDSfile, openXDDfile |
| [openXDDfile](../../EDSEditorGUI/Form1.cs#L329) | Controls.Add, DeviceView, Warnings.warning_list.Add, Warnings.warning_list.AddRange, WarningsFrm, XddLoader.Load, device.dispatch_updateOD, eds.VerifyCompoundSubIndexZero, ex.ToString, frm.Show, network.Add, tabControl1.TabPages.Add |
| [OpenProtobufferfile](../../EDSEditorGUI/Form1.cs#L366) | CanOpenXDD_1_1, Controls.Add, DeviceView, Warnings.warning_list.Add, Warnings.warning_list.Clear, WarningsFrm, coxml_1_1.ReadProtobuf, device.dispatch_updateOD, ex.ToString, frm.Show, network.Add, tabControl1.TabPages.Add |
| [Device_UpdateODViewForEDS](../../EDSEditorGUI/Form1.cs#L409) | c.GetType, d.dispatch_updateOD |
| [Eds_onDataDirty](../../EDSEditorGUI/Form1.cs#L429) | c.GetType, default |
| [tabControl1_DrawItem](../../EDSEditorGUI/Form1.cs#L454) | Font, SolidBrush, StringFormat, System.Drawing.SolidBrush, e.DrawBackground, g.DrawString, g.FillRectangle, tabControl1.GetTabRect |
| [closeFileToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L488) | Controls.Add, MessageBox.Show, network.Remove, tabControl1.TabPages.Remove |
| [quitToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L509) | Close |
| [exportDeviceFileToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L514) | Documentation, File, Path.GetDirectoryName, Path.GetFileNameWithoutExtension, SaveFileDialog, Sheet, dosave, experimental, old, sfd.ShowDialog, stripped |
| [saveProjectToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L543) | dosave, saveAsToolStripMenuItem_Click |
| [saveAsToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L561) | Path.GetDirectoryName, Path.GetFileNameWithoutExtension, SaveFileDialog, dosave, sfd.ShowDialog, v1.1 |
| [dosave](../../EDSEditorGUI/Form1.cs#L593) | CanOpenXDD, CanOpenXDD_1_1, DocumentationGenMarkup, Path.GetExtension, Warnings.warning_list.Clear, WarningsFrm, copb.WriteProtobuf, coxdd.WriteXML, coxdd.writeXML, docgen.genmddoc, dv.dispatch_updateOD, dv.eds.Savefile, frm.Show |
| [newToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L667) | Controls.Add, DeviceView, EDSsharp, Environment.GetFolderPath, device.dispatch_updateOD, network.Add, tabControl1.TabPages.Add |
| [TabControl1_Selected](../../EDSEditorGUI/Form1.cs#L689) | dv.dispatch_updateOD, dv.dispatch_updatePDOinfo, dv.dispatch_updatedevice, dv.eds.UpdatePDOcount |
| [tabControl1_ControlsChanged](../../EDSEditorGUI/Form1.cs#L700) | enablesavemenus |
| [tabControl1_Controlsremoved](../../EDSEditorGUI/Form1.cs#L705) | enablesavemenus |
| [enablesavemenus](../../EDSEditorGUI/Form1.cs#L712) | See source |
| [OpenRecentFile](../../EDSEditorGUI/Form1.cs#L727) | OpenProtobufferfile, Path.GetExtension, addtoMRU, ext.ToLower, openEDSfile, openXDDfile |
| [ODEditor_MainForm_FormClosed](../../EDSEditorGUI/Form1.cs#L754) | Path.Combine, System.IO.File.WriteAllLines |
| [ODEditor_MainForm_Load](../../EDSEditorGUI/Form1.cs#L760) | Directory.CreateDirectory, Directory.Exists, Environment.GetFolderPath, GetManifestResourceStream, Path.Combine, StreamReader, System.IO.File.Exists, System.IO.File.ReadAllLines, System.Reflection.Assembly.GetExecutingAssembly, TrimEnd, _mru.AddRange, populateMRU, reader.ReadToEnd |
| [addtoMRU](../../EDSEditorGUI/Form1.cs#L797) | _mru.Contains, _mru.Insert, _mru.Remove, _mru.RemoveAt, populateMRU |
| [populateMRU](../../EDSEditorGUI/Form1.cs#L813) | Path.GetExtension, ToolStripMenuItem, mnuRecentlyUsed.DropDownItems.Add, mnuRecentlyUsed.DropDownItems.Clear |
| [saveNetworkXmlToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L840) | CanOpenXDD, CanOpenXDD_1_1, Path.GetDirectoryName, Path.GetFileNameWithoutExtension, SaveFileDialog, old, sfd.ShowDialog, v1.1, xdc_1_1.WriteMultiXML, xdd.writeMultiXML, xdd_1_1.WriteMultiXML |
| [loadNetworkXmlToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L874) | OpenFileDialog, Path.GetExtension, ToLower, XDC, XDD, files, odf.ShowDialog, openXDDNetworkfile |
| [openXDDNetworkfile](../../EDSEditorGUI/Form1.cs#L895) | Controls.Add, DeviceView, MessageBox.Show, XddLoader.LoadNetwork, addtoMRU, device.dispatch_updateOD, network.Add, tabControl1.TabPages.Add |
| [networkPDOToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L930) | GetTemporaryDirectory, IsRunningOnMono, NetworkPDOreport, Path.Combine, ReportView, System.Diagnostics.Process.Start, System.Environment.GetFolderPath, System.IO.File.Copy, System.IO.File.Exists, npr.gennetpdodoc, rv.Show |
| [GetTemporaryDirectory](../../EDSEditorGUI/Form1.cs#L965) | Directory.CreateDirectory, Directory.Exists, Path.Combine, Path.GetRandomFileName, Path.GetTempPath |
| [IsRunningOnMono](../../EDSEditorGUI/Form1.cs#L979) | Type.GetType |
| [documentationToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L984) | DocumentationGenHtml, DocumentationGenMarkup, GetTemporaryDirectory, IsRunningOnMono, Path.Combine, ReportView, RuntimeInformation.IsOSPlatform, SaveFileDialog, System.Diagnostics.Process.Start, System.Diagnostics.ProcessStartInfo, System.Environment.GetFolderPath, System.IO.File.Copy, System.IO.File.Exists, Warnings.warning_list.Add, Warnings.warning_list.Clear, WarningsFrm, docgenHtml.genhtmldoc, docgenMarkup.genmddoc, ex.ToString, frm.Show, rv.Show |
| [saveExportAllToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L1051) | DocumentationGenMarkup, MessageBox.Show, docgen.genmddoc, dosave, dv.dispatch_updatedevice, dv.eds.Savefile, exportCanOpenNode |
| [ODEditor_MainForm_FormClosing](../../EDSEditorGUI/Form1.cs#L1116) | MessageBox.Show, c.GetType |
| [fileTypeSupported](../../EDSEditorGUI/Form1.cs#L1142) | Path.GetExtension, Path.HasExtension, ToLower |
| [ODEditor_MainForm_DragEnter](../../EDSEditorGUI/Form1.cs#L1167) | disableDragDropTooltip, e.Data.GetData, enableDragDropTooltip, fileTypeSupported, rawFileNames.Distinct, this.Activate |
| [enableDragDropTooltip](../../EDSEditorGUI/Form1.cs#L1213) | this.PointToClient, toolTip1.Show |
| [disableDragDropTooltip](../../EDSEditorGUI/Form1.cs#L1223) | See source |
| [ODEditor_MainForm_DragLeave](../../EDSEditorGUI/Form1.cs#L1228) | disableDragDropTooltip |
| [ODEditor_MainForm_DragDrop](../../EDSEditorGUI/Form1.cs#L1234) | OpenProtobufferfile, Path.GetExtension, ToLower, addtoMRU, disableDragDropTooltip, e.Data.GetData, openEDSfile, openXDDNetworkfile, openXDDfile, rawFileNames.Distinct |
| [ODEditor_MainForm_QueryContinueDrag](../../EDSEditorGUI/Form1.cs#L1287) | disableDragDropTooltip |
| [ODEditor_MainForm_Leave](../../EDSEditorGUI/Form1.cs#L1296) | disableDragDropTooltip |
| [ODEditor_MainForm_DragOver](../../EDSEditorGUI/Form1.cs#L1301) | enableDragDropTooltip |
| [preferencesToolStripMenuItem_Click](../../EDSEditorGUI/Form1.cs#L1306) | Preferences, p.ShowDialog |
| [tabControl1_MouseClick](../../EDSEditorGUI/Form1.cs#L1312) | Contains, MessageBox.Show, network.Remove, tabControl1.GetTabRect, tabControl1.TabPages.Remove |

## InsertObjects

Index Offset (single or space separated list for multiple insert), 1, Insert, Cancel, Uncheck all, Target

- [InsertObjects.Designer.cs L61](../../EDSEditorGUI/InsertObjects.Designer.cs#L61) `this.textBox_offsets.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_offsets_KeyPress);`
- [InsertObjects.Designer.cs L62](../../EDSEditorGUI/InsertObjects.Designer.cs#L62) `this.textBox_offsets.Leave += new System.EventHandler(this.TextBox_offsets_Leave);`
- [InsertObjects.Designer.cs L73](../../EDSEditorGUI/InsertObjects.Designer.cs#L73) `this.button_insert.Click += new System.EventHandler(this.Button_create_Click);`
- [InsertObjects.Designer.cs L84](../../EDSEditorGUI/InsertObjects.Designer.cs#L84) `this.button_cancel.Click += new System.EventHandler(this.Button_cancel_Click);`
- [InsertObjects.Designer.cs L101](../../EDSEditorGUI/InsertObjects.Designer.cs#L101) `this.dataGridView.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DataGridView_ColumnHeaderMouseClick);`
- [InsertObjects.Designer.cs L102](../../EDSEditorGUI/InsertObjects.Designer.cs#L102) `this.dataGridView.Leave += new System.EventHandler(this.DataGridView_Leave);`
- [InsertObjects.Designer.cs L113](../../EDSEditorGUI/InsertObjects.Designer.cs#L113) `this.button_uncheck.Click += new System.EventHandler(this.button_uncheck_Click);`
- [InsertObjects.Designer.cs L131](../../EDSEditorGUI/InsertObjects.Designer.cs#L131) `this.cbox_Target.SelectedIndexChanged += new System.EventHandler(this.cbox_Target_SelectedIndexChanged);`

| Source and method | Calls and actions |
|---|---|
| [InsertObjects](../../EDSEditorGUI/InsertObjects.cs#L45) | DataGridViewCheckBoxColumn, InitializeComponent, Verify, cbox_Target.Items.Add, cbox_Target.Items.Clear, dataGridView.Columns.Add |
| [Button_cancel_Click](../../EDSEditorGUI/InsertObjects.cs#L82) | Close |
| [Verify](../../EDSEditorGUI/InsertObjects.cs#L87) | ConvertFromString, Font, Int32.Parse, MessageBox.Show, Regex.Split, System.ComponentModel.Int32Converter, System.Text.RegularExpressions.Regex.Matches, dataGridView.ClearSelection, dataGridView.Rows.Add, dataGridView.Rows.Clear, eds.ods.ContainsKey, newIndexes.Add, newIndexes.Contains, offsets.Add, textBox_offsets.Text.Contains, textBox_offsets.Text.Split |
| [Button_create_Click](../../EDSEditorGUI/InsertObjects.cs#L222) | Close, Int32.Parse, Regex.Split, System.Text.RegularExpressions.Regex.Matches, Verify, eds.ods.Add, od.Clone |
| [TextBox_offsets_KeyPress](../../EDSEditorGUI/InsertObjects.cs#L262) | Verify |
| [TextBox_offsets_Leave](../../EDSEditorGUI/InsertObjects.cs#L270) | Verify |
| [DataGridView_ColumnHeaderMouseClick](../../EDSEditorGUI/InsertObjects.cs#L275) | dataGridView.ClearSelection |
| [DataGridView_Leave](../../EDSEditorGUI/InsertObjects.cs#L289) | dataGridView.ClearSelection |
| [button_uncheck_Click](../../EDSEditorGUI/InsertObjects.cs#L301) | See source |
| [cbox_Target_SelectedIndexChanged](../../EDSEditorGUI/InsertObjects.cs#L313) | Verify |
| [GetModifiedEDS](../../EDSEditorGUI/InsertObjects.cs#L330) | See source |

## ListViewEx



- [ListViewEx.cs L142](../../EDSEditorGUI/ListViewEx.cs#L142) `this.textBox.Leave += new EventHandler(textBox_Leave);`
- [ListViewEx.cs L150](../../EDSEditorGUI/ListViewEx.cs#L150) `this.combo.SelectedIndexChanged += new EventHandler(combo_SelectedIndexChanged);`

| Source and method | Calls and actions |
|---|---|
| [SubItem](../../EDSEditorGUI/ListViewEx.cs#L54) | ComboBox, Hashtable, TextBox |
| [ListViewEx](../../EDSEditorGUI/ListViewEx.cs#L127) | this.InitializeComponent |
| [InitializeComponent](../../EDSEditorGUI/ListViewEx.cs#L136) | ComboBox, EventHandler, TextBox, this.Controls.Add |
| [GetSubItemRect](../../EDSEditorGUI/ListViewEx.cs#L159) | Rectangle, this.GetItemAt |
| [AddEditableCell](../../EDSEditorGUI/ListViewEx.cs#L216) | SubItem |
| [AddComboBoxCell](../../EDSEditorGUI/ListViewEx.cs#L236) | SubItem |
| [AddComboBoxCell](../../EDSEditorGUI/ListViewEx.cs#L256) | StringCollection, Trace.WriteLine, ex.ToString, param.AddRange, this.AddComboBoxCell |
| [ShowComboBox](../../EDSEditorGUI/ListViewEx.cs#L276) | Console.WriteLine, String.Format, combo.Invalidate, combo.Items.Add, combo.Items.Clear, combo.Show, location.ToString, sz.ToString, this.GetDropDownWidth, this.Invalidate, this.Parent.Invalidate, this.Parent.Parent.Invalidate |
| [ShowTextBox](../../EDSEditorGUI/ListViewEx.cs#L319) | textBox.Focus, textBox.Show |
| [OnMouseUp](../../EDSEditorGUI/ListViewEx.cs#L342) | Console.WriteLine, GetKey, Point, Size, SubItem, Trace.WriteLine, ValidateAndAddSubItems, control, ex.ToString, this.GetSubItemRect, this.ShowComboBox, this.ShowTextBox |
| [ValidateAndAddSubItems](../../EDSEditorGUI/ListViewEx.cs#L415) | SubItems.Add, Trace.WriteLine, ex.ToString |
| [GetDropDownWidth](../../EDSEditorGUI/ListViewEx.cs#L437) | MeasureString, this.CreateGraphics |
| [GetKey](../../EDSEditorGUI/ListViewEx.cs#L469) | Trace.WriteLine, control, ex.ToString |
| [OnMouseDown](../../EDSEditorGUI/ListViewEx.cs#L508) | Trace.WriteLine, ex.ToString, this.combo.Hide, this.textBox.Hide |
| [textBox_Leave](../../EDSEditorGUI/ListViewEx.cs#L532) | Trace.WriteLine, ex.ToString, this.textBox.Hide |
| [combo_SelectedIndexChanged](../../EDSEditorGUI/ListViewEx.cs#L557) | Trace.WriteLine, ex.ToString, onComboBoxIndexChanged |

## ModuleInfo

Nr Supported Modules, Index, Name, Version, Revision, OrderCode, Index, Description, List of modules, Module comments, Module objects

- [ModuleInfo.Designer.cs L80](../../EDSEditorGUI/ModuleInfo.Designer.cs#L80) `this.listView_modules.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listView_modules_MouseClick);`
- [ModuleInfo.cs L28](../../EDSEditorGUI/ModuleInfo.cs#L28) `Invalidated += ModuleInfo_Invalidated;`

| Source and method | Calls and actions |
|---|---|
| [ModuleInfo](../../EDSEditorGUI/ModuleInfo.cs#L18) | InitializeComponent |
| [ModuleInfo_Invalidated](../../EDSEditorGUI/ModuleInfo.cs#L32) | See source |
| [populatemoduleinfo](../../EDSEditorGUI/ModuleInfo.cs#L39) | ListViewItem, String.Format, eds.cm.connectedmodulelist.ContainsKey, eds.sm.NrOfEntries.ToString, listView_modules.Items.Add, lvi2.SubItems.Add, string.Format, this.listView_modules.Items.Clear |
| [listView_modules_MouseClick](../../EDSEditorGUI/ModuleInfo.cs#L81) | Convert.ToUInt16, ListViewItem, eds.modules.ContainsKey, eds.ods.ContainsKey, listView_extends.Items.Add, listView_extends.Items.Clear, lvi.SubItems.Add, modulesubext.ContainsKey, string.Format, textBox_modulecomments.AppendText, textBox_modulecomments.Clear |

## MyTabUserControl




| Source and method | Calls and actions |
|---|---|
| [doUpdatePDOs](../../EDSEditorGUI/MyTabUserControl.cs#L41) | UpdateDeviceInfo_Handler, UpdatePDOs |
| [doUpdateDeviceInfo](../../EDSEditorGUI/MyTabUserControl.cs#L50) | UpdateDeviceInfo, UpdateOD_Handler |
| [doUpdateOD](../../EDSEditorGUI/MyTabUserControl.cs#L59) | UpdateOD |
| [InitializeComponent](../../EDSEditorGUI/MyTabUserControl.cs#L67) | System.Drawing.Size, this.ResumeLayout, this.SuspendLayout |

## NewIndex

VAR, Object Type, RECORD, ARRAY, Index (hex), Name, New Object, Create, Cancel

- [NewIndex.Designer.cs L149](../../EDSEditorGUI/NewIndex.Designer.cs#L149) `this.button_create.Click += new System.EventHandler(this.Button_create_Click);`
- [NewIndex.Designer.cs L159](../../EDSEditorGUI/NewIndex.Designer.cs#L159) `this.button_cancel.Click += new System.EventHandler(this.Button_cancel_Click);`

| Source and method | Calls and actions |
|---|---|
| [NewIndex](../../EDSEditorGUI/NewIndex.cs#L31) | InitializeComponent |
| [Button_cancel_Click](../../EDSEditorGUI/NewIndex.cs#L42) | Close |
| [Button_create_Click](../../EDSEditorGUI/NewIndex.cs#L47) | Close, MessageBox.Show, String.Format, eds.ods.Add, eds.ods.ContainsKey, od.subobjects.Add |

## NewItem

Create, Cancel, Name

- [NewItem.Designer.cs L45](../../EDSEditorGUI/NewItem.Designer.cs#L45) `this.button_create.Click += new System.EventHandler(this.button_create_Click);`
- [NewItem.Designer.cs L55](../../EDSEditorGUI/NewItem.Designer.cs#L55) `this.button_cancel.Click += new System.EventHandler(this.button_cancel_Click);`
- [NewItem.Designer.cs L72](../../EDSEditorGUI/NewItem.Designer.cs#L72) `this.textBox_name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_name_KeyPress);`

| Source and method | Calls and actions |
|---|---|
| [NewItem](../../EDSEditorGUI/NewItem.cs#L30) | InitializeComponent |
| [Create](../../EDSEditorGUI/NewItem.cs#L38) | Close, MessageBox.Show |
| [button_cancel_Click](../../EDSEditorGUI/NewItem.cs#L53) | Close |
| [button_create_Click](../../EDSEditorGUI/NewItem.cs#L58) | Create |
| [textBox_name_KeyPress](../../EDSEditorGUI/NewItem.cs#L63) | Close, Create |

## Preferences

Selected exporter, Save and close, Close, Show Generic Warnings, Show Rename Warnings, Show Build Warnings, Show String Warnings, Show Struct Warnings

- [Preferences.Designer.cs L67](../../EDSEditorGUI/Preferences.Designer.cs#L67) `this.button_save.Click += new System.EventHandler(this.button_save_Click);`
- [Preferences.Designer.cs L77](../../EDSEditorGUI/Preferences.Designer.cs#L77) `this.button_close.Click += new System.EventHandler(this.button_close_Click);`
- [Preferences.Designer.cs L88](../../EDSEditorGUI/Preferences.Designer.cs#L88) `this.checkBox_genericwarning.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);`

| Source and method | Calls and actions |
|---|---|
| [Preferences](../../EDSEditorGUI/Preferences.cs#L16) | Enum.GetValues, InitializeComponent |
| [button_close_Click](../../EDSEditorGUI/Preferences.cs#L40) | this.Close |
| [button_save_Click](../../EDSEditorGUI/Preferences.cs#L45) | Properties.Settings.Default.Save, comboBox_exporter.SelectedValue.ToString, this.Close |
| [checkBox1_CheckedChanged](../../EDSEditorGUI/Preferences.cs#L74) | See source |

## Program




| Source and method | Calls and actions |
|---|---|
| [Main](../../EDSEditorGUI/Program.cs#L34) | Application.EnableVisualStyles, Application.Run, Application.SetCompatibleTextRenderingDefault, ODEditor_MainForm |

## ReportView

toolStripContainer1, Print, Print, Print preview, Save

- [ReportView.Designer.cs L91](../../EDSEditorGUI/ReportView.Designer.cs#L91) `this.toolStripButton_print.Click += new System.EventHandler(this.toolStripButton_print_Click);`
- [ReportView.Designer.cs L101](../../EDSEditorGUI/ReportView.Designer.cs#L101) `this.toolStripButton_preview.Click += new System.EventHandler(this.toolStripButton_preview_Click);`
- [ReportView.Designer.cs L111](../../EDSEditorGUI/ReportView.Designer.cs#L111) `this.toolStripButton_save.Click += new System.EventHandler(this.toolStripButton_save_Click);`

| Source and method | Calls and actions |
|---|---|
| [ReportView](../../EDSEditorGUI/ReportView.cs#L10) | InitializeComponent, Uri |
| [WebBrowser1_Navigated](../../EDSEditorGUI/ReportView.cs#L23) | CurrentDocument.createStyleSheet, File.Exists, Path.Combine, System.Environment.GetFolderPath, System.IO.File.ReadAllText |
| [toolStripButton_print_Click](../../EDSEditorGUI/ReportView.cs#L46) | webBrowser1.ShowPrintDialog |
| [toolStripButton_preview_Click](../../EDSEditorGUI/ReportView.cs#L51) | webBrowser1.ShowPrintPreviewDialog |
| [toolStripButton_save_Click](../../EDSEditorGUI/ReportView.cs#L56) | webBrowser1.ShowSaveAsDialog |

## TableLayoutDB




| Source and method | Calls and actions |
|---|---|
| [DBLayoutPanel](../../EDSEditorGUI/TableLayoutDB.cs#L11) | InitializeComponent, SetStyle |
| [DBLayoutPanel](../../EDSEditorGUI/TableLayoutDB.cs#L19) | InitializeComponent, SetStyle, container.Add |

## UpdateODViewEventArgs




| Source and method | Calls and actions |
|---|---|
| [UpdateODViewEventArgs](../../EDSEditorGUI/UpdateODViewEventArgs.cs#L14) | See source |

## Warnings

Close

- [Warnings.Designer.cs L78](../../EDSEditorGUI/Warnings.Designer.cs#L78) `this.button_close.Click += new System.EventHandler(this.button_close_Click);`

| Source and method | Calls and actions |
|---|---|
| [WarningsFrm](../../EDSEditorGUI/Warnings.cs#L16) | InitializeComponent, textBox1.AppendText |
| [button_close_Click](../../EDSEditorGUI/Warnings.cs#L26) | this.Close |
