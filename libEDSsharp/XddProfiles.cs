using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace libEDSsharp
{
    public sealed partial class XddDocument
    {
        /// <summary>Apply selected profile objects as one command, never replacing an existing address.</summary>
        public void ApplyProfile(XddDocument profile, IEnumerable<ushort> selection, IEnumerable<int> offsets)
        {
            var plan = PlanProfile(profile, selection, offsets);
            var tree = new XDocument(xml);
            foreach (var item in plan)
                CopyObject(profile.xml, tree, item.Value, item.Key);
            Publish(plan.Keys.First(), tree, device =>
            {
                foreach (var item in plan)
                {
                    var expected = profile.model.ods[item.Value];
                    if (!device.ods.TryGetValue(item.Key, out var actual) || expected.objecttype != actual.objecttype ||
                        !expected.subobjects.Keys.SequenceEqual(actual.subobjects.Keys) ||
                        expected.prop.CO_disabled != actual.prop.CO_disabled || expected.ObjFlags != actual.ObjFlags)
                        throw new InvalidOperationException($"Profile verification failed at 0x{item.Key:X4}.");
                }
            });
        }

        /// <summary>Preview destination to source addresses with the same collision checks as apply.</summary>
        public IReadOnlyDictionary<ushort, ushort> PlanProfile(XddDocument profile, IEnumerable<ushort> selection, IEnumerable<int> offsets)
        {
            var sources = selection.ToArray();
            var plan = new Dictionary<ushort, ushort>();
            foreach (var offset in offsets)
            foreach (var source in sources)
            {
                long candidate = (long)source + offset;
                if (source < 0x1000 || candidate < 0x1000 || candidate > 0x9FFF || !profile.model.ods.ContainsKey(source))
                    throw new ArgumentException("Select valid profile addresses from 1000 through 9FFF.");
                ushort destination = (ushort)candidate;
                if (IsPdo(source) || IsPdo(destination))
                    throw new ArgumentException("Use the PDO commands for communication and mapping records.");
                if (model.ods.ContainsKey(destination) || plan.ContainsKey(destination))
                    throw new ArgumentException($"Collision at 0x{destination:X4}. Deselect or change the offset.");
                GuardMappings(destination, null);
                plan.Add(destination, source);
            }
            if (plan.Count == 0) throw new ArgumentException("Select objects and at least one offset.");
            return plan;
        }

        // Keep object-local XML, including vendor extensions. Copy the parameter and
        // optional compound declaration graph with fresh IDs for each destination.
        private static void CopyObject(XDocument source, XDocument tree, ushort index, ushort destination)
        {
            var original = ObjectAt(source, index);
            var copy = new XElement(original);
            copy.SetAttributeValue("index", destination.ToString("X4"));
            var parts = new List<XElement> { copy };
            var parameters = Parameters(source).Elements(Schema + "parameter")
                .ToDictionary(x => (string)x.Attribute("uniqueID"));
            foreach (var obj in original.Elements("CANopenSubObject").Prepend(original))
            {
                if (!parameters.TryGetValue((string)obj.Attribute("uniqueIDRef") ?? "", out var parameter))
                    throw new ArgumentException($"0x{index:X4} has incomplete parameter references.");
                parts.Add(new XElement(parameter));
            }
            if (original.Elements("CANopenSubObject").Any())
                parts.Add(new XElement(Definition(original)));
            var ids = parts.SelectMany(x => x.DescendantsAndSelf()).Attributes("uniqueID")
                .ToDictionary(a => a.Value, a => "UID_" + Guid.NewGuid().ToString("N"));
            foreach (var node in parts.SelectMany(x => x.DescendantsAndSelf()))
            foreach (var attr in node.Attributes().Where(a => a.Name == "uniqueID" || a.Name.LocalName.EndsWith("IDRef", StringComparison.Ordinal)))
            {
                if (!ids.TryGetValue(attr.Value, out var fresh))
                    throw new ArgumentException($"0x{index:X4} uses an external definition. Import cancelled.");
                attr.Value = fresh;
            }
            Objects(tree).Add(copy);
            foreach (var part in parts.Skip(1))
            {
                if (part.Name == Schema + "parameter") Parameters(tree).Add(part);
                else if (part.Name == Schema + "array") Types(tree).AddFirst(part);
                else Types(tree).Add(part);
            }
        }
    }
}
