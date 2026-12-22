using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace libEDSsharp
{
    public sealed partial class XddDocument
    {
        private static XElement Objects(XDocument source) => source.Descendants(Schema + "CANopenObjectList").Single();
        private static XElement Parameters(XDocument source) => source.Descendants(Schema + "parameterList").Single();

        private static XElement Types(XDocument source)
        {
            var parameters = Parameters(source);
            var list = parameters.Parent.Element(Schema + "dataTypeList");
            if (list == null)
            {
                list = new XElement(Schema + "dataTypeList");
                parameters.AddBeforeSelf(list);
            }
            return list;
        }

        private static ushort Address(XElement node) => ushort.Parse((string)(node.Attribute("index")
            ?? node.Attribute("subIndex")), NumberStyles.HexNumber, CultureInfo.InvariantCulture);

        private static XElement ObjectAt(XDocument tree, ushort index) =>
            Objects(tree).Elements("CANopenObject").Single(x => Address(x) == index);

        // Reject shared parameters and types rather than editing an unrelated owner.
        private static XElement Resolve(XElement owner)
        {
            string id = (string)owner.Attribute("uniqueIDRef");
            if (string.IsNullOrEmpty(id) || owner.Document.Descendants().Attributes("uniqueIDRef").Count(a => a.Value == id) != 1)
                throw new InvalidOperationException("A missing or shared XDD reference cannot be edited safely.");
            return owner.Document.Descendants().Single(x => (string)x.Attribute("uniqueID") == id);
        }

        private static XElement Definition(XElement obj) => Resolve(Resolve(obj).Element(Schema + "dataTypeIDRef")
            ?? throw new InvalidOperationException("Missing array or record definition."));

        private static XElement Child(XElement obj, ushort sub) =>
            obj.Elements("CANopenSubObject").Single(x => Address(x) == sub);

        private static void Manufacturer(ushort index)
        {
            if (index < 0x2000 || index > 0x5FFF)
                throw new ArgumentException("Use a manufacturer index from 2000 to 5FFF.");
        }

        private void Available(ushort index)
        {
            Manufacturer(index);
            if (model.ods.ContainsKey(index))
                throw new ArgumentException($"0x{index:X4} already exists. Choose a free index.");
        }

        private ODentry Editable(ushort index)
        {
            Manufacturer(index);
            if (!model.ods.TryGetValue(index, out var entry) || entry.prop.CO_disabled)
                throw new ArgumentException($"0x{index:X4} is missing or disabled.");
            return entry;
        }

        private void GuardMappings(ushort index, byte? sub)
        {
            foreach (var pair in model.ods.Where(p => PdoAudit.IsClassic(p.Key)))
            foreach (var slot in pair.Value.subobjects.Where(p => p.Key != 0))
            {
                string text = slot.Value.defaultvalue;
                if (string.IsNullOrEmpty(text)) continue;
                if (!PdoAudit.TryWord(text, out uint word))
                    throw new InvalidOperationException($"Resolve invalid mapping 0x{pair.Key:X4}:{slot.Key:X2} first.");
                if (word >> 16 == index && (!sub.HasValue || (word >> 8 & 255) == sub.Value))
                    throw new InvalidOperationException($"Referenced by 0x{pair.Key:X4}:{slot.Key:X2}. Clear the mapping first.");
            }
        }

        /// <summary>Read the object kind without exposing the mutable model.</summary>
        public ObjectType Kind(ushort index) => model.ods[index].objecttype;

        /// <summary>Return actual keys, including sparse subindices.</summary>
        public ushort[] Children(ushort index) => model.ods[index].subobjects.Keys.ToArray();

        private static string ScalarType(ODentry entry)
        {
            switch (entry.datatype)
            {
                case DataType.UNSIGNED8: return "USINT";
                case DataType.UNSIGNED16: return "UINT";
                case DataType.UNSIGNED32: return "UDINT";
                default: throw new ArgumentException("Only unsigned 8, 16 and 32 bit fields are editable.");
            }
        }

        /// <summary>Return a detached edit buffer for a VAR or compound member.</summary>
        public FieldSpec ReadField(ushort index, byte sub = 0)
        {
            var entry = model.ods[index];
            if (entry.objecttype != ObjectType.VAR) entry = entry.subobjects[sub];
            else if (sub != 0) throw new ArgumentException("VAR requires subindex 00.");
            return new FieldSpec
            {
                Name = entry.parameter_name, Type = ScalarType(entry), Value = entry.defaultvalue,
                Mapping = entry.PDOtype.ToString(), Description = entry.Description ?? "",
                Access = entry.accesstype == EDSsharp.AccessType.ro ? "read" :
                    entry.accesstype == EDSsharp.AccessType.wo ? "write" :
                    entry.accesstype == EDSsharp.AccessType.rw ? "readWrite" : entry.accesstype.ToString(),
                Low = entry.LowLimit ?? "", High = entry.HighLimit ?? ""
            };
        }

        private static XElement NewParameter(string id, FieldSpec field)
        {
            var parameter = new XElement(Schema + "parameter", new XAttribute("uniqueID", id),
                new XAttribute("access", field.Access),
                new XElement("label", new XAttribute("lang", "en"), field.Name),
                new XElement(field.Type), new XElement(Schema + "defaultValue", new XAttribute("value", field.Value)));
            if (!string.IsNullOrEmpty(field.Description))
                parameter.Element("label").AddAfterSelf(new XElement("description", new XAttribute("lang", "en"), field.Description));
            if (!string.IsNullOrEmpty(field.Low))
                parameter.Add(new XElement(Schema + "allowedValues", new XElement(Schema + "range",
                    new XElement("minValue", new XAttribute("value", field.Low)),
                    new XElement("maxValue", new XAttribute("value", field.High)))));
            return parameter;
        }

        private static void AddField(XElement parent, ushort address, FieldSpec field, XElement definition = null)
        {
            bool member = parent.Name == "CANopenObject";
            string id = "UID_" + Guid.NewGuid().ToString("N");
            var obj = new XElement(member ? "CANopenSubObject" : "CANopenObject",
                new XAttribute(member ? "subIndex" : "index", address.ToString(member ? "X2" : "X4")),
                new XAttribute("name", field.Name), new XAttribute("objectType", 7),
                new XAttribute("PDOmapping", field.Mapping), new XAttribute("uniqueIDRef", id));
            parent.Add(obj);
            Parameters(parent.Document).Add(NewParameter(id, field));
            if (definition?.Name == Schema + "struct")
                definition.Add(new XElement(Schema + "varDeclaration", new XAttribute("name", field.Name),
                    new XAttribute("uniqueID", "UID_REC_" + id), new XElement(field.Type)));
        }

        /// <summary>Create a manufacturer object. For a compound, field describes its first member.</summary>
        public void Create(ushort index, ObjectType kind, FieldSpec field)
        {
            Available(index);
            field.Validate();
            GuardMappings(index, null);
            var tree = new XDocument(xml);
            if (kind == ObjectType.VAR)
                AddField(Objects(tree), index, field);
            else if (kind == ObjectType.ARRAY || kind == ObjectType.RECORD)
            {
                string id = "UID_" + Guid.NewGuid().ToString("N");
                var obj = new XElement("CANopenObject", new XAttribute("index", index.ToString("X4")),
                    new XAttribute("name", field.Name), new XAttribute("objectType", (int)kind),
                    new XAttribute("uniqueIDRef", id), new XAttribute("subNumber", 2));
                Objects(tree).Add(obj);
                Parameters(tree).Add(new XElement(Schema + "parameter", new XAttribute("uniqueID", id),
                    new XElement("label", new XAttribute("lang", "en"), field.Name),
                    new XElement(Schema + "dataTypeIDRef", new XAttribute("uniqueIDRef", id + "_type"))));
                var definition = new XElement(Schema + (kind == ObjectType.ARRAY ? "array" : "struct"),
                    new XAttribute("name", field.Name), new XAttribute("uniqueID", id + "_type"));
                if (kind == ObjectType.ARRAY)
                {
                    definition.Add(new XElement(Schema + "subrange", new XAttribute("lowerLimit", 0),
                        new XAttribute("upperLimit", 1)), new XElement(field.Type));
                    Types(tree).AddFirst(definition);
                }
                else Types(tree).Add(definition);
                AddField(obj, 0, new FieldSpec { Name = "Highest sub-index supported", Type = "USINT",
                    Value = "1", Access = "read", Mapping = "no" }, definition);
                AddField(obj, 1, field, definition);
            }
            else throw new ArgumentException("Select VAR, ARRAY or RECORD.");
            Publish(index, tree, device => CheckField(device.ods[index], kind == ObjectType.VAR ? 0 : 1, field));
        }

        private static void CheckField(ODentry parent, int sub, FieldSpec field)
        {
            var entry = sub == 0 ? parent : parent.subobjects[(ushort)sub];
            var access = field.Access == "write" ? EDSsharp.AccessType.wo :
                field.Access == "read" ? EDSsharp.AccessType.ro : EDSsharp.AccessType.rw;
            if (entry.accesstype != access || (entry.Description ?? "") != (field.Description ?? "") ||
                entry.parameter_name != field.Name || entry.defaultvalue != field.Value ||
                entry.PDOtype.ToString() != field.Mapping || ScalarType(entry) != field.Type ||
                (entry.LowLimit ?? "") != (field.Low ?? "") || (entry.HighLimit ?? "") != (field.High ?? ""))
                throw new InvalidOperationException("XDD did not retain the requested field.");
        }

        /// <summary>Change the supported fields of an unambiguous unsigned parameter in place.</summary>
        public void Update(ushort index, byte sub, FieldSpec field)
        {
            var parent = Editable(index);
            if (parent.objecttype != ObjectType.VAR &&
                (sub == 0 || !parent.subobjects.ContainsKey(sub) || parent.subobjects[sub].prop.CO_disabled))
                throw new ArgumentException("Choose an enabled data member, not the count.");
            field.Validate();
            var old = ReadField(index, sub);
            if (old.Type != field.Type || old.Access != field.Access || old.Mapping != field.Mapping)
                GuardMappings(index, sub);
            if (parent.objecttype == ObjectType.ARRAY && old.Type != field.Type)
                throw new ArgumentException("An array member cannot change type independently.");

            var tree = new XDocument(xml);
            var obj = ObjectAt(tree, index);
            var target = sub == 0 ? obj : Child(obj, sub);
            var parameter = Resolve(target);
            if (new[] { "dataType", "accessType", "lowLimit", "highLimit", "actualValue" }.Any(a => target.Attribute(a) != null)
                || parameter.Element(Schema + "actualValue") != null || parameter.Attribute("templateIDRef") != null)
                throw new InvalidOperationException("This field has additional definitions. Editing is disabled.");
            var type = parameter.Elements(old.Type).Single();
            if (old.Type != field.Type) type.Name = field.Type;
            target.SetAttributeValue("name", field.Name);
            target.SetAttributeValue("PDOmapping", field.Mapping);
            parameter.SetAttributeValue("access", field.Access);
            SetDefault(target, field.Value);
            foreach (var label in parameter.Elements("label").Where(l => l.Value == old.Name && !l.HasElements))
                label.Value = field.Name;
            if (old.Description != field.Description)
            {
                var description = parameter.Elements("description").SingleOrDefault();
                if (description == null)
                    type.AddBeforeSelf(new XElement("description", new XAttribute("lang", "en"), field.Description));
                else if (description.HasElements) throw new InvalidOperationException("Complex description is read-only.");
                else description.Value = field.Description ?? "";
            }
            var limits = parameter.Elements(Schema + "allowedValues").SingleOrDefault();
            if (limits != null)
            {
                var expected = NewParameter("old", old).Element(Schema + "allowedValues");
                var shape = new XElement(limits);
                shape.DescendantNodes().OfType<XText>().Where(t => string.IsNullOrWhiteSpace(t.Value)).Remove();
                shape.DescendantsAndSelf().Attributes().Where(a => a.IsNamespaceDeclaration).Remove();
                if (expected == null || !XNode.DeepEquals(shape, expected))
                    throw new InvalidOperationException("Complex limits are read-only.");
                if (old.Low != field.Low || old.High != field.High)
                {
                    if (string.IsNullOrEmpty(field.Low)) limits.Remove();
                    else
                    {
                        limits.Descendants("minValue").Single().SetAttributeValue("value", field.Low);
                        limits.Descendants("maxValue").Single().SetAttributeValue("value", field.High);
                    }
                }
            }
            else if (!string.IsNullOrEmpty(field.Low))
                parameter.Element(Schema + "defaultValue").AddAfterSelf(NewParameter("new", field).Element(Schema + "allowedValues"));
            if (parent.objecttype == ObjectType.RECORD)
            {
                LastMember(parent);
                var decl = Definition(obj).Elements(Schema + "varDeclaration").ElementAt(sub);
                if ((string)decl.Attribute("name") != old.Name)
                    throw new InvalidOperationException("Record declaration does not match this member.");
                decl.SetAttributeValue("name", field.Name);
                decl.Elements(old.Type).Single().Name = field.Type;
            }
            Publish(index, tree, device => CheckField(device.ods[index], sub, field));
        }

        private static int LastMember(ODentry parent)
        {
            int last = parent.subobjects.Count - 1;
            if ((parent.objecttype != ObjectType.ARRAY && parent.objecttype != ObjectType.RECORD) ||
                last < 1 || parent.subobjects.Keys.Last() != last ||
                !PdoAudit.TryWord(parent.subobjects[0].defaultvalue, out uint count) || count != last)
                throw new ArgumentException("Expected contiguous members and highest subindex in 00.");
            return last;
        }

        private static void Resize(XElement obj, XElement definition, int last)
        {
            obj.SetAttributeValue("subNumber", last + 1);
            SetDefault(Child(obj, 0), last.ToString(CultureInfo.InvariantCulture));
            if (definition.Name == Schema + "array")
                definition.Elements(Schema + "subrange").Single().SetAttributeValue("upperLimit", last);
        }

        /// <summary>Append only. Existing subindices never shift.</summary>
        public void Append(ushort index, byte sub, FieldSpec field)
        {
            var parent = Editable(index);
            int next = LastMember(parent) + 1;
            if (sub != next || next > 254)
                throw new ArgumentException($"Append at {next:X2}. XDD subNumber permits 254 data members.");
            field.Validate();
            if (parent.objecttype == ObjectType.ARRAY && field.Type != ScalarType(parent.subobjects[1]))
                throw new ArgumentException("Array members must use the same type.");
            GuardMappings(index, sub);
            var tree = new XDocument(xml);
            var obj = ObjectAt(tree, index);
            var definition = Definition(obj);
            AddField(obj, sub, field, definition);
            Resize(obj, definition, sub);
            Publish(index, tree, device => CheckField(device.ods[index], sub, field));
        }

        private static void SetDefault(XElement obj, string value)
        {
            var parameter = Resolve(obj);
            var attr = parameter.Elements(Schema + "defaultValue").Single().Attribute("value");
            if (attr == null || obj.Attribute("defaultValue") != null || parameter.Element(Schema + "actualValue") != null)
                throw new ArgumentException("Conflicting or missing default. Check the device XML.");
            attr.Value = value;
        }

        /// <summary>Delete a whole object or its last data member. Reject references, holes and empty compounds.</summary>
        public void Delete(ushort index, byte? sub = null)
        {
            var entry = Editable(index);
            GuardMappings(index, sub);
            var tree = new XDocument(xml);
            var obj = ObjectAt(tree, index);
            if (sub.HasValue)
            {
                if (sub.Value != LastMember(entry) || sub.Value <= 1)
                    throw new ArgumentException("Only the last member can be removed. Retain at least one member.");
                var definition = Definition(obj);
                if (definition.Name == Schema + "struct") definition.Elements(Schema + "varDeclaration").Last().Remove();
                var child = Child(obj, sub.Value);
                Resolve(child).Remove();
                child.Remove();
                Resize(obj, definition, sub.Value - 1);
            }
            else
            {
                if (entry.objecttype != ObjectType.VAR) Definition(obj).Remove();
                foreach (var child in obj.Elements("CANopenSubObject")) Resolve(child).Remove();
                Resolve(obj).Remove();
                obj.Remove();
            }
            Publish(index, tree, device =>
            {
                if (sub.HasValue ? device.ods[index].subobjects.ContainsKey(sub.Value) : device.ods.ContainsKey(index))
                    throw new InvalidOperationException("Removal failed.");
            });
        }

        /// <summary>Move an unmapped manufacturer object, retaining its stable XDD references.</summary>
        public void Move(ushort index, ushort destination)
        {
            Editable(index);
            Available(destination);
            GuardMappings(index, null);
            GuardMappings(destination, null);
            var tree = new XDocument(xml);
            ObjectAt(tree, index).SetAttributeValue("index", destination.ToString("X4"));
            Publish(destination, tree, device =>
            {
                if (!device.ods.ContainsKey(destination) || device.ods.ContainsKey(index))
                    throw new InvalidOperationException("Move failed.");
            });
        }
    }
}
