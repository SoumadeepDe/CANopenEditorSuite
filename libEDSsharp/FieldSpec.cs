using System;
using System.Globalization;
using System.Xml;

namespace libEDSsharp
{
    /// <summary>Mutable object-dictionary editing buffer for a single EDS field.</summary>
    public sealed class FieldSpec
    {
        /// <summary>Object or member name.</summary>
        public string Name { get; set; } = "";
        /// <summary>Unsigned XDD primitive type.</summary>
        public string Type { get; set; } = "USINT";
        /// <summary>SDO access.</summary>
        public string Access { get; set; } = "read";
        /// <summary>PDO eligibility.</summary>
        public string Mapping { get; set; } = "no";
        /// <summary>Default value.</summary>
        public string Value { get; set; } = "0";
        /// <summary>Optional lower bound.</summary>
        public string Low { get; set; } = "";
        /// <summary>Optional upper bound.</summary>
        public string High { get; set; } = "";
        /// <summary>Human-readable description.</summary>
        public string Description { get; set; } = "";

        /// <summary>Reject unsupported field combinations before changing the XML.</summary>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Name must be a non-blank identifier.");

            if (!IsXmlSafe(Name))
                throw new ArgumentException("Name contains characters invalid in XML 1.0.");

            if (!IsXmlSafe(Description))
                throw new ArgumentException("Description contains characters invalid in XML 1.0.");

            if (Type != "USINT" && Type != "UINT" && Type != "UDINT")
                throw new ArgumentException("Type must be USINT, UINT, or UDINT.");

            if (Access != "read" && Access != "write" && Access != "readWrite")
                throw new ArgumentException("Access must be read, write, or readWrite.");

            if (Mapping != "no" && Mapping != "optional" && Mapping != "TPDO" && Mapping != "RPDO")
                throw new ArgumentException("Mapping must be no, optional, TPDO, or RPDO.");

            // Access / Mapping interaction
            if (Mapping == "TPDO" && Access != "read" && Access != "readWrite")
                throw new ArgumentException("Mapping TPDO requires Access read or readWrite.");
            if (Mapping == "RPDO" && Access != "write" && Access != "readWrite")
                throw new ArgumentException("Mapping RPDO requires Access write or readWrite.");
            if (Mapping == "optional" && Access != "readWrite")
                throw new ArgumentException("Mapping optional requires Access readWrite.");

            // Value format
            ulong val;
            if (!TryParseValue(Value, out val))
                throw new ArgumentException("Value must be a decimal integer (no leading zeros) or 0x-prefixed hex.");

            // Paired limits
            bool lowSet = !string.IsNullOrEmpty(Low);
            bool highSet = !string.IsNullOrEmpty(High);
            if (lowSet != highSet)
                throw new ArgumentException("Low and High must be set together (both blank or both non-blank).");

            ulong lo = 0, hi = ulong.MaxValue;
            if (lowSet)
            {
                if (!TryParseValue(Low, out lo))
                    throw new ArgumentException("Low must be a decimal integer (no leading zeros) or 0x-prefixed hex.");
                if (!TryParseValue(High, out hi))
                    throw new ArgumentException("High must be a decimal integer (no leading zeros) or 0x-prefixed hex.");
                if (lo > hi)
                    throw new ArgumentException("Low (" + Low + ") must not exceed High (" + High + ").");
            }

            // Datatype bounds
            ulong dMax;
            switch (Type)
            {
                case "USINT": dMax = 255; break;
                case "UINT": dMax = 65535; break;
                default: dMax = 4294967295; break;
            }

            if (val > dMax)
                throw new ArgumentException("Value " + Value + " is outside " + Type + " range [0, " + dMax + "].");

            if (lowSet)
            {
                if (lo > dMax)
                    throw new ArgumentException("Low " + Low + " exceeds " + Type + " maximum " + dMax + ".");
                if (hi > dMax)
                    throw new ArgumentException("High " + High + " exceeds " + Type + " maximum " + dMax + ".");
                if (val < lo || val > hi)
                    throw new ArgumentException("Value " + Value + " is outside specified range [" + Low + ", " + High + "].");
            }
        }

        private static bool TryParseValue(string s, out ulong result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;

            if (s.Length >= 2 && s[0] == '0' && (s[1] == 'x' || s[1] == 'X'))
            {
                string hex = s.Substring(2);
                if (hex.Length == 0) return false;
                return ulong.TryParse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out result);
            }

            // Decimal: all digits, no leading zeros unless the value is exactly "0"
            if (s.Length > 1 && s[0] == '0') return false;
            foreach (char c in s)
            {
                if (c < '0' || c > '9') return false;
            }
            return ulong.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out result);
        }

        private static bool IsXmlSafe(string s)
        {
            try { XmlConvert.VerifyXmlChars(s ?? ""); return true; }
            catch (XmlException) { return false; }
        }
    }
}
