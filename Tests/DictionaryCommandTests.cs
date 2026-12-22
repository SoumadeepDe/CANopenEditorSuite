using libEDSsharp;
using System;
using System.IO;
using Xunit;

namespace Tests
{
    public class DictionaryCommandTests : IDisposable
    {
        private readonly string _tempPath;
        private readonly XddDocument _doc;

        public DictionaryCommandTests()
        {
            _tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_tempPath);

            string src = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "minimal_project.xdd");
            string dst = Path.Combine(_tempPath, "minimal_project.xdd");

            File.Copy(src, dst);

            _doc = XddDocument.Open(dst);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempPath)) Directory.Delete(_tempPath, true);
        }

        [Fact]
        public void ValidEdits_Persistence()
        {
            ushort idx = 0x2000;
            var f = new FieldSpec
            {
                Name = "Test",
                Description = "Unicode: ♠♣♥♦",
                Type = "UINT",
                Access = "readWrite",
                Mapping = "optional",
                Value = "0",
                Low = "0",
                High = "100"
            };

            _doc.Create(idx, ObjectType.VAR, f);
            f.Value = "75";
            f.Type = "UDINT";
            _doc.Update(idx, 0, f);
            _doc.Save(Path.Combine(_tempPath, "save.xdd"));
            Assert.False(_doc.Dirty);
            var saved = XddDocument.Open(_doc.Filename).ReadField(idx);
            Assert.Equal(f.Description, saved.Description);
            Assert.Equal("75", saved.Value);
            Assert.Equal("100", saved.High);
            Assert.Equal("UDINT", saved.Type);
            _doc.Edit(idx, "76");
            _doc.Undo();
            Assert.False(_doc.Dirty);
            _doc.Undo();
            Assert.True(_doc.Dirty);
            _doc.Redo();
            Assert.False(_doc.Dirty);
            _doc.Edit(idx, "81");
            Assert.False(_doc.CanRedo);
        }

        [Theory]
        [InlineData(ObjectType.RECORD)]
        [InlineData(ObjectType.ARRAY)]
        public void UndoRedo_MoveDelete(ObjectType kind)
        {
            var field = new FieldSpec { Name = "Setpoint", Value = "3" };
            _doc.Create(0x2001, kind, field);
            _doc.Undo();
            Assert.False(_doc.CanUndo);
            _doc.Redo();
            Assert.False(_doc.CanRedo);
            _doc.Append(0x2001, 2, field);
            Assert.Throws<ArgumentException>(() => _doc.Append(0x2001, 2, field));
            Assert.Throws<ArgumentException>(() => _doc.Append(0x2001, 4, field));
            Assert.Throws<ArgumentException>(() => _doc.Delete(0x2001, 1));
            field.Type = "UINT";
            if (kind == ObjectType.ARRAY)
                Assert.Throws<ArgumentException>(() => _doc.Update(0x2001, 2, field));
            else _doc.Update(0x2001, 2, field);
            _doc.Move(0x2001, 0x5FFF);
            _doc.Save(_doc.Filename);
            var reopened = XddDocument.Open(_doc.Filename);
            Assert.Equal(kind, reopened.Kind(0x5FFF));
            Assert.Equal("2", reopened.MemberValue(0x5FFF, 0));
            reopened.Delete(0x5FFF, 2);
            Assert.Equal("1", reopened.MemberValue(0x5FFF, 0));
            reopened.Delete(0x5FFF);
            Assert.DoesNotContain((ushort)0x5FFF, reopened.Indices);
            reopened.Undo();
            reopened.Undo();
            Assert.False(reopened.Dirty);
        }

        [Fact]
        public void InvalidEditsLeaveRevisionUntouched()
        {
            var field = new FieldSpec { Name = "Value" };
            Assert.Throws<ArgumentException>(() => _doc.Create(0x1FFF, ObjectType.VAR, field));
            Assert.Throws<ArgumentException>(() => _doc.Create(0x6000, ObjectType.VAR, field));
            _doc.Create(0x2000, ObjectType.VAR, field);
            Assert.Throws<ArgumentException>(() => _doc.Create(0x2000, ObjectType.VAR, field));
            field.High = "1";
            Assert.Throws<ArgumentException>(() => _doc.Update(0x2000, 0, field));
            field.Low = "2";
            Assert.Throws<ArgumentException>(() => _doc.Update(0x2000, 0, field));
            field.High = "255";
            Assert.Throws<ArgumentException>(() => _doc.Update(0x2000, 0, field));
            field.Value = "11";
            field.Mapping = "RPDO";
            Assert.Throws<ArgumentException>(() => _doc.Update(0x2000, 0, field));
            _doc.Undo();
            Assert.False(_doc.Dirty);
        }
    }
}
