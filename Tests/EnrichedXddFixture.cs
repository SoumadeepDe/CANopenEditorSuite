using libEDSsharp;
using System.Xml.Linq;

namespace Tests
{
    internal static class EnrichedXddFixture
    {
        public static void Create(string path)
        {
            var model = DeviceOperations.OpenXdd(path);
            model.di.OrderCode = "A-42";
            model.ods[0x1005].prop.CO_disabled = true;
            model.ods[0x1017].ObjFlags = 0x12345678;
            var helper = new PDOHelper(model);
            helper.addPDOslot(0x1800);
            helper.pdoslots[0].Mapping.Add(new PDOMappingEntry(model.ods[0x1001]));
            helper.buildmappingsfromlists(true);
            new CanOpenXDD_1_1().WriteXML(path, model, false, false);
            var expected = XDocument.Load(path);
            (expected.Root ?? throw new System.Xml.XmlException("Missing device root.")).Add(new XElement(XName.Get("extra", "urn:vendor"), "keep"));
            expected.Save(path);
        }
    }
}
