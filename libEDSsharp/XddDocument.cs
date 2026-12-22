using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Linq;

namespace libEDSsharp
{
    /// <summary>Single-owner XDD 1.1 session. Retain XML outside the supported edit surface.</summary>
    public sealed partial class XddDocument
    {
        private static readonly XNamespace Schema = "http://www.canopen.org/xml/1.1";
        private static readonly object WarningGate = new object();
        private XDocument xml, savedXml;
        private EDSsharp model;
        private Dictionary<ushort, XAttribute> defaults = new Dictionary<ushort, XAttribute>();
        private sealed class Change
        {
            public ushort Index;
            public string Before, After;
            public XDocument Previous, Next;
        }
        private readonly Stack<Change> undo = new Stack<Change>();
        private readonly Stack<Change> redo = new Stack<Change>();
        private Dictionary<ushort, string> saved;
        private byte[] original;

        /// <summary>Absolute path of the current saved file.</summary>
        public string Filename { get; private set; }
        /// <summary>Device product name from the XDD identity.</summary>
        public string Product => model.di.ProductName;
        /// <summary>Loader and extension notices captured at open.</summary>
        public string[] Diagnostics { get; private set; }
        /// <summary>Top-level object indices in dictionary order.</summary>
        public IEnumerable<ushort> Indices => model.ods.Keys;
        /// <summary>Return the parameter name for a top-level object.</summary>
        public string Name(ushort index) => model.ods[index].parameter_name;
        /// <summary>Return the current textual default for an object.</summary>
        public string Value(ushort index) => model.ods[index].defaultvalue;
        /// <summary>Whether this object has a supported, unambiguous default.</summary>
        public bool CanEdit(ushort index) => defaults.ContainsKey(index);
        /// <summary>Whether an applied edit can be undone.</summary>
        public bool CanUndo => undo.Count != 0;
        /// <summary>Whether any applied default differs from the saved snapshot.</summary>
        public bool Dirty => xml != savedXml || saved.Any(pair => Value(pair.Key) != pair.Value);

        /// <summary>Read a single device and retain the original XML for preservation.</summary>
        public static XddDocument Open(string filename)
        {
            lock (WarningGate)
            {
                var previous = Warnings.warning_list;
                Warnings.warning_list = new List<string>();
                try { return new XddDocument(Path.GetFullPath(filename)); }
                finally { Warnings.warning_list = previous; }
            }
        }

        private XddDocument(string filename, XDocument candidate = null)
        {
            Filename = filename;
            if (candidate != null)
                xml = candidate;
            else
            {
                original = File.ReadAllBytes(filename);
                using (var reader = XmlReader.Create(new MemoryStream(original),
                    new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                    xml = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
            }
            if (xml.Root.Name != Schema + "ISO15745ProfileContainer")
                throw new InvalidDataException("Project editing requires an XDD 1.1 device.");
            using (var reader = xml.CreateReader())
                model = XddLoader.Load(reader, filename);
            model.projectFilename = filename;

            var parameters = xml.Descendants(Schema + "parameter").ToLookup(p => (string)p.Attribute("uniqueID"));
            var references = xml.Descendants().Attributes("uniqueIDRef").ToLookup(a => a.Value);
            foreach (var pair in model.ods)
            {
                var entry = pair.Value;
                string id = entry.uniqueID;
                if (IsPdo(pair.Key) || entry.objecttype != ObjectType.VAR || entry.prop.CO_disabled || string.IsNullOrEmpty(id)
                    || !Supported(entry.datatype) || parameters[id].Count() != 1 || references[id].Count() != 1)
                    continue;
                var values = parameters[id].Single().Elements(Schema + "defaultValue").Attributes("value").ToArray();
                if (values.Length == 1 && values[0].Value == entry.defaultvalue
                    && references[id].Single().Parent.Attribute("defaultValue") == null
                    && Valid(entry, entry.defaultvalue))
                    defaults.Add(pair.Key, values[0]);
            }
            savedXml = xml;
            saved = Snapshot();
            if (xml.Descendants().Any(e => e.Name.Namespace != Schema && e.Name.Namespace != XNamespace.None
                || e.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name.Namespace != XNamespace.None
                    && a.Name.NamespaceName != "http://www.w3.org/2001/XMLSchema-instance" && a.Name.Namespace != XNamespace.Xml)))
                Warnings.AddWarning("Additional XML namespaces are preserved but not interpreted.");
            Diagnostics = Warnings.warning_list.ToArray();
        }

        private Dictionary<ushort, string> Snapshot() => defaults.Keys.ToDictionary(i => i, Value);

        private static bool Supported(DataType type) =>
            type == DataType.UNSIGNED8 || type == DataType.UNSIGNED16 || type == DataType.UNSIGNED32;

        private static bool Valid(ODentry entry, string text)
        {
            // The legacy converter treats a leading zero as octal.
            if (text == null || !Regex.IsMatch(text, @"\A(?:0|[1-9][0-9]*|0[xX][0-9a-fA-F]+)\z"))
                return false;
            try
            {
                uint value = EDSsharp.ConvertToUInt32(text);
                uint max = entry.datatype == DataType.UNSIGNED8 ? byte.MaxValue :
                    entry.datatype == DataType.UNSIGNED16 ? ushort.MaxValue : uint.MaxValue;
                return value <= max && (string.IsNullOrEmpty(entry.LowLimit) || value >= EDSsharp.ConvertToUInt32(entry.LowLimit))
                    && (string.IsNullOrEmpty(entry.HighLimit) || value <= EDSsharp.ConvertToUInt32(entry.HighLimit));
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is ArgumentException)
            {
                return false;
            }
        }

        /// <summary>Validate and apply a decimal or hexadecimal unsigned default.</summary>
        public void Edit(ushort index, string text)
        {
            if (!CanEdit(index) || !Valid(model.ods[index], text))
                throw new ArgumentException($"Invalid or unsupported default for 0x{index:X4}.");
            if (text == Value(index)) return;
            undo.Push(new Change { Index = index, Before = Value(index), After = text });
            redo.Clear();
            Set(index, text);
        }

        private void Set(ushort index, string text)
        {
            model.ods[index].defaultvalue = text;
            defaults[index].Value = text;
        }

        /// <summary>Restore the last changed value and return its object index.</summary>
        public ushort Undo() => Replay(undo, redo, false);

        /// <summary>Whether a previously undone command can be replayed.</summary>
        public bool CanRedo => redo.Count != 0;

        /// <summary>Reapply the last undone command.</summary>
        public ushort Redo() => Replay(redo, undo, true);

        private ushort Replay(Stack<Change> source, Stack<Change> target, bool forward)
        {
            var change = source.Peek();
            if (change.Previous == null)
                Set(change.Index, forward ? change.After : change.Before);
            else
                Adopt(Parse(forward ? change.Next : change.Previous));
            target.Push(source.Pop());
            return change.Index;
        }

        private XddDocument Parse(XDocument candidate)
        {
            lock (WarningGate)
            {
                var previous = Warnings.warning_list;
                Warnings.warning_list = new List<string>();
                try { return new XddDocument(Filename, candidate); }
                finally { Warnings.warning_list = previous; }
            }
        }

        private void Adopt(XddDocument next)
        {
            xml = next.xml;
            model = next.model;
            defaults = next.defaults;
            Diagnostics = next.Diagnostics;
        }

        // Scalar edits keep the inexpensive attribute path. Structural operations
        // validate a private XML tree and its libEDSsharp projection before publication.
        private void Publish(ushort index, XDocument candidate, Action<EDSsharp> verify)
        {
            if (XNode.DeepEquals(xml, candidate)) return;
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in candidate.Descendants().Attributes("uniqueID"))
                if (string.IsNullOrWhiteSpace(id.Value) || !ids.Add(id.Value))
                    throw new InvalidOperationException("Empty or duplicate XDD uniqueID. Resolve it before editing.");
            var next = Parse(candidate);
            verify(next.model);
            undo.Push(new Change { Index = index, Previous = xml, Next = candidate });
            redo.Clear();
            Adopt(next);
        }

        /// <summary>Generate comparison artifacts from a saved snapshot, outside the editing model.</summary>
        public string[] GenerateV4Preview(string directory)
        {
            if (Dirty || !File.ReadAllBytes(Filename).SequenceEqual(original))
                throw new InvalidOperationException("Save or reopen the current document first.");
            lock (WarningGate)
            {
                var previous = Warnings.warning_list;
                Warnings.warning_list = new List<string>();
                try
                {
                    var exporter = Filetypes.GetExporters().Single(e => e.Description == "CanOpenNodeV4");
                    DeviceOperations.Export(Path.Combine(directory, "OD.h"), exporter, DeviceOperations.OpenXdd(Filename));
                    return Warnings.warning_list.ToArray();
                }
                finally { Warnings.warning_list = previous; }
            }
        }

        /// <summary>Stage, reopen and verify the XML before publishing. Cancellation is checked before publication.</summary>
        public void Save(string destination, CancellationToken cancellation = default)
        {
            string path = Path.GetFullPath(destination);
            if (!string.Equals(Path.GetExtension(path), ".xdd", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Choose a .xdd file.");
            string temp = Path.Combine(Path.GetDirectoryName(path), "." + Guid.NewGuid().ToString("N") + ".tmp");
            var snapshot = Snapshot();
            try
            {
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    xml.Save(stream, SaveOptions.DisableFormatting);
                    stream.Flush(true);
                }
                var check = Open(temp);
                if (!XNode.DeepEquals(xml, check.xml) || snapshot.Any(p => check.Value(p.Key) != p.Value))
                    throw new InvalidDataException("Saved XML did not pass verification.");
                cancellation.ThrowIfCancellationRequested();
                if (File.Exists(path))
                {
                    if ((File.GetAttributes(path) & (FileAttributes.ReadOnly | FileAttributes.ReparsePoint)) != 0)
                        throw new IOException("Choose a writable, regular destination.");
                    if (path == Filename && !File.ReadAllBytes(path).SequenceEqual(original))
                        throw new IOException("The file changed on disk. Use Save As.");
                    File.Replace(temp, path, null);
                }
                else
                    File.Move(temp, path);
                Filename = model.projectFilename = model.xddfilename_1_1 = path;
                original = check.original;
                savedXml = xml;
                saved = snapshot;
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }
}
