using System;
using Xunit;
using libEDSsharp;

namespace Tests
{
    public class PDOHelperTests : libEDSsharp.EDSsharp
    {

        [Theory]
        [InlineData(0x1400, 0x1600)]
        [InlineData(0x1800, 0x1A00)]
        public void MappingFixturePreservesActiveWordAndSevenSpareSlots(int communication, int mapping)
        {
            var value = new ODentry("Value", 0x2000, DataType.UNSIGNED16, "42", AccessType.rw, PDOMappingType.optional);
            ods.Add(value.Index, value);
            var helper = new PDOHelper(this);
            helper.addPDOslot((ushort)communication);
            helper.pdoslots[0].Mapping.Add(new PDOMappingEntry(value));
            helper.buildmappingsfromlists(true);

            var entries = ods[(ushort)mapping].subobjects;
            Assert.Equal("1", entries[0].defaultvalue);
            Assert.Equal("0x20000010", entries[1].defaultvalue);
            for (ushort i = 2; i <= 8; i++)
                Assert.Equal("0x00000000", entries[i].defaultvalue);
            Assert.Empty(VerifyPDOMapping());
        }

        [Fact]
        public void Test_TPDO()
        {

            PDOHelper pdo = new PDOHelper(this);

            //configure a new slot
            PDOSlot slot = new PDOSlot();
            pdo.pdoslots.Add(slot);

            slot.COB = 0x180;
            slot.ConfigurationIndex = 0x1800;
            slot.transmissiontype = 254;
            slot.inhibit = 10;
            slot.eventtimer = 20;
            slot.syncstart = 30;


            //fill it with some dummy entries
            var od = new PDOMappingEntry();
            tryGetODEntry(0x0002, out od.entry);
            slot.Mapping.Add(od);

            tryGetODEntry(0x0003, out od.entry);
            slot.Mapping.Add(od);

            tryGetODEntry(0x0004, out od.entry);
            slot.Mapping.Add(od);

            pdo.buildmappingsfromlists(true);

            //check configuration object exists
            ODentry comparamOD;

            if (!tryGetODEntry(0x1800, out comparamOD))
            {
                throw new Exception("Communication paramaters not generated");
            }

            ODentry mappingOD;

            if (!tryGetODEntry(0x1a00, out mappingOD))
            {
                throw new Exception("Mapping paramaters not generated");
            }

            if (comparamOD.subobjects.Count != 6)
                throw new Exception("Wrong number of sub objects generated");

            if(comparamOD.Nosubindexes!=6)
                throw new Exception("Wrong number of sub objects generated");

            if (comparamOD.subobjects[1].datatype != DataType.UNSIGNED32)
                throw new Exception("Wrong data type for COB");
            if (comparamOD.subobjects[2].datatype != DataType.UNSIGNED8)
                throw new Exception("Wrong data type for Transmission type");
            if (comparamOD.subobjects[3].datatype != DataType.UNSIGNED16)
                throw new Exception("Wrong data type for Inhibit time");
            if (comparamOD.subobjects[5].datatype != DataType.UNSIGNED16)
                throw new Exception("Wrong data type for Event timer");
            if (comparamOD.subobjects[6].datatype != DataType.UNSIGNED8)
                throw new Exception("Wrong data type for Sync Start");

            if (comparamOD.subobjects[1].defaultvalue != "0x180") //180 hex
                throw new Exception("TPDO COB wrong");
            if (comparamOD.subobjects[2].defaultvalue != "254")
                throw new Exception("TPDO transmission type wrong");
            if (comparamOD.subobjects[3].defaultvalue != "10")
                throw new Exception("TPDO inhibit wrong");
            if (comparamOD.subobjects[5].defaultvalue != "20")
                throw new Exception("TPDO event timer wrong");
            if (comparamOD.subobjects[6].defaultvalue != "30")
                throw new Exception("TPDO sync start wrong");

        }

        [Fact]
        public void Test_RPDO()
        {

            PDOHelper pdo = new PDOHelper(this);

            //configure a new slot
            PDOSlot slot = new PDOSlot();
            pdo.pdoslots.Add(slot);

            slot.COB = 0x401;
            slot.ConfigurationIndex = 0x1400;
            
            slot.transmissiontype = 254;
            slot.inhibit = 10;
            slot.eventtimer = 20;
            slot.syncstart = 30;


            //fill it with some dummy entries
            var od = new PDOMappingEntry();
            tryGetODEntry(0x0002, out od.entry);
            slot.Mapping.Add(od);

            tryGetODEntry(0x0003, out od.entry);
            slot.Mapping.Add(od);

            tryGetODEntry(0x0004, out od.entry);
            slot.Mapping.Add(od);

            pdo.buildmappingsfromlists(true);

            //check configuration object exists
            ODentry comparamOD;

            if (!tryGetODEntry(0x1400, out comparamOD))
            {
                throw new Exception("Communication paramaters not generated");
            }

            ODentry mappingOD;

            if (!tryGetODEntry(0x1600, out mappingOD))
            {
                throw new Exception("Mapping paramaters not generated");
            }

            if (comparamOD.subobjects.Count != 4)
                throw new Exception("Wrong number of sub objects generated");

            if (comparamOD.Nosubindexes != 4)
                throw new Exception("Wrong number of sub objects generated");

            if (comparamOD.subobjects[1].datatype != DataType.UNSIGNED32)
                throw new Exception("Wrong data type for COB");
            if (comparamOD.subobjects[2].datatype != DataType.UNSIGNED8)
                throw new Exception("Wrong data type for Transmission type");
            if (comparamOD.subobjects[5].datatype != DataType.UNSIGNED16)
                throw new Exception("Wrong data type for Transmission type");
     
            if (comparamOD.subobjects[1].defaultvalue != "0x401") //481 hex
                throw new Exception("TPDO COB wrong");
            if (comparamOD.subobjects[2].defaultvalue != "254")
                throw new Exception("TPDO transmission type wrong");
            if (comparamOD.subobjects[5].defaultvalue != "20")
                throw new Exception("TPDO event timer wrong default value");
        }


      

    }
}
