using System;
using libEDSsharp;
using System.Linq;
using Xunit;

namespace Tests
{
    public class PdoAuditTests
    {
        private static EDSsharp Build(ushort mapIdx, int active, params uint[] words)
        {
            var d = new EDSsharp();
            d.ods[0x2000] = new ODentry
            {
                objecttype = ObjectType.VAR,
                datatype = DataType.BOOLEAN,
                accesstype = EDSsharp.AccessType.rw,
                PDOtype = PDOMappingType.optional,
                defaultvalue = "1"
            };
            var rec = new ODentry { objecttype = ObjectType.RECORD };
            rec.subobjects[0] = new ODentry { defaultvalue = active.ToString() };
            for (int i = 0; i < words.Length; i++)
                rec.subobjects[(ushort)(i + 1)] = new ODentry { defaultvalue = "0x" + words[i].ToString("X8") };
            d.ods[mapIdx] = rec;
            return d;
        }

        private static uint W(ushort idx, byte sub, byte bits)
            => (uint)((idx << 16) | (sub << 8) | bits);

        // --- 63 / 64 / 65 bit aggregate (boolean 1-bit repeated) ---

        [Theory]
        [InlineData(63, true)]
        [InlineData(64, true)]
        [InlineData(65, false)]
        public void Check_BitAggregate_Boundary(int count, bool shouldPass)
        {
            var words = Enumerable.Range(0, count)
                .Select(i => W(0x2000, 0, 1))
                .ToArray();
            var d = Build(0x1A00, count, words);
            var diag = PdoAudit.Check(d, 0x1A00, words, out int bits);
            Assert.Equal(count, bits);
            if (shouldPass) Assert.Empty(diag);
            else Assert.NotEmpty(diag);
        }

        [Theory]
        [InlineData(63, true)]
        [InlineData(64, true)]
        [InlineData(65, false)]
        public void Inspect_BitAggregate_Boundary(int count, bool shouldPass)
        {
            var words = Enumerable.Range(0, count)
                .Select(i => W(0x2000, 0, 1))
                .ToArray();
            var d = Build(0x1600, count, words);
            var diag = PdoAudit.Inspect(d, 0x1600, out int bits);
            Assert.Equal(count, bits);
            if (shouldPass) Assert.Empty(diag);
            else Assert.NotEmpty(diag);
        }

        // --- Missing target followed by valid ---

        [Fact]
        public void Check_MissingTargetThenValid_NonEmpty()
        {
            var words = new[] { W(0x9999, 0x01, 0x01), W(0x2000, 0, 1) };
            var d = Build(0x1A00, 2, words);
            var diag = PdoAudit.Check(d, 0x1A00, words, out int bits);
            Assert.Equal(2, bits);
            Assert.Single(diag);
        }

        [Fact]
        public void Inspect_MissingTargetThenValid_NonEmpty()
        {
            var words = new[] { W(0x9999, 0x01, 0x01), W(0x2000, 0, 1) };
            var d = Build(0x1600, 2, words);
            var diag = PdoAudit.Inspect(d, 0x1600, out int bits);
            Assert.Equal(2, bits);
            Assert.Single(diag);
        }

        // --- Inactive spare ignored ---

        [Fact]
        public void Check_InactiveSpare_Ignored()
        {
            // active = 1, but sub2 holds a spare word that must be skipped
            var words = new[] { W(0x2000, 0, 1), W(0x2000, 0x02, 0x01) };
            var d = Build(0x1A00, 1, words);
            var diag = PdoAudit.Check(d, 0x1A00, words.Take(1), out int bits);
            Assert.Equal(1, bits);
            Assert.Empty(diag);
        }

        [Fact]
        public void Inspect_InactiveSpare_Ignored()
        {
            var words = new[] { W(0x2000, 0, 1), W(0x2000, 0x02, 0x01) };
            var d = Build(0x1600, 1, words);
            var diag = PdoAudit.Inspect(d, 0x1600, out int bits);
            Assert.Equal(1, bits);
            Assert.Empty(diag);
        }

        [Fact]
        public void MissingActiveKeyIsDiagnosed()
        {
            var d = Build(0x1600, 2, W(0x2000, 0, 1), W(0x2000, 0, 1));
            d.ods[0x1600].subobjects.Remove(1);
            Assert.NotEmpty(d.VerifyPDOMapping());
            d.ods[0x1600].prop.CO_disabled = true;
            Assert.Empty(d.VerifyPDOMapping());
        }

        [Fact(Timeout = 5000)]
        public async System.Threading.Tasks.Task FullByteKeySpaceTerminates()
        {
            var d = Build(0x1A00, 1, Enumerable.Repeat(W(0x2000, 0, 1), 255).ToArray());
            Assert.Equal(256, d.ods[0x1A00].subobjects.Count);
            Assert.Empty(await System.Threading.Tasks.Task.Run(d.VerifyPDOMapping));
            d.ods[0x1A00].subobjects[0].defaultvalue = "256";
            Assert.NotEmpty(d.VerifyPDOMapping());
        }

        [Theory]
        [InlineData(0x1600, PDOMappingType.optional, EDSsharp.AccessType.ro)]
        [InlineData(0x1A00, PDOMappingType.optional, EDSsharp.AccessType.wo)]
        [InlineData(0x1600, PDOMappingType.TPDO, EDSsharp.AccessType.rw)]
        [InlineData(0x1A00, PDOMappingType.RPDO, EDSsharp.AccessType.rw)]
        [InlineData(0x1A00, PDOMappingType.no, EDSsharp.AccessType.rw)]
        public void RejectsDirectionAndAccess(int index, PDOMappingType pdo, EDSsharp.AccessType access)
        {
            var d = Build((ushort)index, 1, W(0x2000, 0, 1));
            d.ods[0x2000].PDOtype = pdo;
            d.ods[0x2000].accesstype = access;
            Assert.NotEmpty(d.VerifyPDOMapping());
        }
    }
}
