using libEDSsharp;
using System.Globalization;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EDSEditorGUI2.ViewModels
{
    public partial class DictionaryEditorViewModel : ObservableObject
    {
        private readonly XddDocument _document;

        [ObservableProperty]
        private string _address = string.Empty;

        [ObservableProperty]
        private string _member = "00";

        [ObservableProperty]
        private string _destination = string.Empty;

        [ObservableProperty]
        private string _kind = "VAR";

        public string[] Kinds { get; } = ["VAR", "ARRAY", "RECORD"];
        public string[] Types { get; } = ["USINT", "UINT", "UDINT"];
        public string[] Accesses { get; } = ["read", "write", "readWrite"];
        public string[] Mappings { get; } = ["no", "optional", "TPDO", "RPDO"];

        [ObservableProperty]
        private FieldSpec _field = new();

        [ObservableProperty]
        private string _status = string.Empty;

        [ObservableProperty]
        private string _deleteAddress = string.Empty;

        public event Action<ushort>? Changed;

        public DictionaryEditorViewModel(XddDocument document)
        {
            _document = document;
        }

        private static bool TryParseHex(string input, out ushort result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;
            string clean = input.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? input[2..] : input;
            return clean.Length <= 4 && ushort.TryParse(clean, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out result);
        }

        [RelayCommand]
        private void Load()
        {
            try
            {
                if (!TryParseHex(Address, out var addr)) { Status = "Invalid Address"; return; }
                if (!TryParseHex(Member, out var sub) || sub > 255) { Status = "Invalid Member"; return; }

                var kind = _document.Kind(addr);
                if (kind != ObjectType.VAR && sub == 0) sub = 1;
                Field = _document.ReadField(addr, (byte)sub);
                Member = sub.ToString("X2");
                Kind = kind.ToString();
                Status = $"Loaded 0x{addr:X4} member {sub:X2}.";
            }
            catch (Exception ex) { Status = ex.Message; }
        }

        [RelayCommand]
        private void Create()
        {
            try
            {
                if (!TryParseHex(Address, out var addr)) { Status = "Invalid Address"; return; }
                if (string.IsNullOrEmpty(Kind)) { Status = "Kind required"; return; }

                var type = Enum.Parse<ObjectType>(Kind);
                _document.Create(addr, type, Field);
                Member = type == ObjectType.VAR ? "00" : "01";
                Status = $"Applied change at 0x{addr:X4}.";
                Changed?.Invoke(addr);
            }
            catch (Exception ex) { Status = ex.Message; }
        }

        [RelayCommand]
        private void Append()
        {
            try
            {
                if (!TryParseHex(Address, out var addr)) { Status = "Invalid Address"; return; }
                if (!TryParseHex(Member, out var sub) || sub > 255) { Status = "Invalid Member"; return; }

                _document.Append(addr, (byte)sub, Field);
                Status = $"Applied change at 0x{addr:X4}.";
                Changed?.Invoke(addr);
            }
            catch (Exception ex) { Status = ex.Message; }
        }

        [RelayCommand]
        private void Update()
        {
            try
            {
                if (!TryParseHex(Address, out var addr)) { Status = "Invalid Address"; return; }
                if (!TryParseHex(Member, out var sub) || sub > 255) { Status = "Invalid Member"; return; }

                _document.Update(addr, (byte)sub, Field);
                Status = $"Applied change at 0x{addr:X4}.";
                Changed?.Invoke(addr);
            }
            catch (Exception ex) { Status = ex.Message; }
        }

        [RelayCommand]
        private void Move()
        {
            try
            {
                if (!TryParseHex(Address, out var addr)) { Status = "Invalid Address"; return; }
                if (!TryParseHex(Destination, out var dest)) { Status = "Invalid Destination"; return; }

                _document.Move(addr, dest);
                Address = dest.ToString("X4");
                Status = $"Moved to 0x{dest:X4}.";
                Changed?.Invoke(dest);
            }
            catch (Exception ex) { Status = ex.Message; }
        }

        [RelayCommand]
        private void Delete()
        {
            try
            {
                if (!TryParseHex(Address, out var addr)) { Status = "Invalid Address"; return; }
                if (!TryParseHex(Member, out var sub) || sub > 255) { Status = "Invalid Member"; return; }

                if (!TryParseHex(DeleteAddress, out var confirm) || confirm != addr)
                {
                    Status = "Retype the object index to confirm deletion.";
                    return;
                }
                DeleteAddress = "";
                _document.Delete(addr, sub == 0 ? null : (byte)sub);
                Status = $"Deleted selection at 0x{addr:X4}.";
                Changed?.Invoke(addr);
            }
            catch (Exception ex) { Status = ex.Message; }
        }
    }
}
