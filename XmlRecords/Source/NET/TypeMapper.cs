using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using OutSystems.HubEdition.RuntimePlatform.Db;
using System.Reflection;
using System.Security;
using System.Globalization;

using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssXmlRecords
{
    
    class TypeMapper
    {

        public string _decimalCulture = "en-US";
        private readonly XmlDateTimeConverter _dateTimeConverter;

        public TypeMapper(STDefaultXmlConfigStructure defaultConfig)
        {
            if (!string.IsNullOrEmpty(defaultConfig.ssTypeDecimalCulture))
                this._decimalCulture = defaultConfig.ssTypeDecimalCulture;

            this._dateTimeConverter = new XmlDateTimeConverter(
                defaultConfig.ssTypeDateTimeFormat,
                defaultConfig.ssTypeDateFormat,
                defaultConfig.ssTypeTimeFormat);

        }
        /// <summary>
        /// The text a basic value is written as, not yet escaped for XML (the writer escapes it for where
        /// it goes: element text or an XML attribute). Binary Data is base64 (BUG-23). A list of a basic type
        /// is written item by item, each with this text (BUG-24).
        /// </summary>
        public string ValueText(object value)
        {
            if (value == null)
                return string.Empty;
            if (value is string)
                return (string)value;
            if (value is int)
                return ((int)value).ToString(CultureInfo.InvariantCulture);
            if (value is long)
                return ((long)value).ToString(CultureInfo.InvariantCulture);
            if (value is bool)
                return (bool)value ? "true" : "false";
            if (value is DateTime)
                return _dateTimeConverter.ToText((DateTime)value);
            if (value is Decimal)
                return ((Decimal)value).ToString(new CultureInfo(_decimalCulture));
            if (value is byte[])
                return Convert.ToBase64String((byte[])value); // xs:base64Binary; an empty Binary Data is empty text
            return value.ToString();
        }

        public object StringToType(string value, Type t)
        {
            if (t == typeof(String))
            {
                return value;
            }
            else if (t == typeof(Int32))
            {
                return Int32.Parse(AsciiMinus(value), NumberStyles.Integer, CultureInfo.InvariantCulture);
            }
            else if (t == typeof(Decimal))
            {
                return ParseDecimal(value);
            }
            else if (t == typeof(Boolean))
            {
                value = value.Replace("1", "True").Replace("0", "False");
                return Boolean.Parse(value);
            }
            else if (t == typeof(Int64))
            {
                return Int64.Parse(AsciiMinus(value), NumberStyles.Integer, CultureInfo.InvariantCulture);
            }
            else if (t == typeof(DateTime))
            {
                return _dateTimeConverter.FromXml(value);
            }
            else if (t == typeof(byte[]))
            {
                // xs:base64Binary (whitespace between the characters is allowed)
                return Convert.FromBase64String(value);
            }
            else
            {
                throw new NotSupportedException("Not able to deserialize type " + t.ToString());
            }
        }

        // Reads a Decimal with TypeDecimalCulture. Group separators are accepted only where the culture's group
        // sizes put them (en-US: 1,234,567.5), so "2,5" or "1,2345" is an error and not 25 or 12345.
        private decimal ParseDecimal(string value)
        {
            CultureInfo culture = new CultureInfo(_decimalCulture);
            decimal result;
            if (Decimal.TryParse(value, NumberStyles.Number & ~NumberStyles.AllowThousands, culture, out result))
                return result;

            NumberFormatInfo nfi = culture.NumberFormat;
            bool wellGrouped;
            if (HasGroupSeparator(value, nfi, out wellGrouped) && !wellGrouped)
                throw new FormatException("The Decimal value has a group separator '" + nfi.NumberGroupSeparator
                    + "' where TypeDecimalCulture " + culture.Name + " doesn't put one: digits are grouped by "
                    + string.Join(", ", nfi.NumberGroupSizes.Select(n => n.ToString(CultureInfo.InvariantCulture)))
                    + " before the decimal separator '" + nfi.NumberDecimalSeparator + "'.");

            return Decimal.Parse(value, NumberStyles.Number, culture);
        }

        // Whether the text has a group separator and, if so, whether every one of them is where the culture's
        // group sizes put it: only in the integer part, the last group of NumberGroupSizes[0] digits, the one
        // before it of NumberGroupSizes[1], and so on (the last size repeats; 0 means no more groups).
        private static bool HasGroupSeparator(string value, NumberFormatInfo nfi, out bool wellGrouped)
        {
            wellGrouped = true;
            string group = nfi.NumberGroupSeparator;
            string point = nfi.NumberDecimalSeparator;
            if (string.IsNullOrEmpty(group) || group == point)
                return false;
            // .NET also takes a space for a no-break space group separator
            string text = group == "\u00A0" ? value.Replace(' ', '\u00A0') : value;
            text = TrimNumberWhite(text);
            if (text.IndexOf(group, StringComparison.Ordinal) < 0)
                return false;

            foreach (string sign in new string[] { nfi.NegativeSign, nfi.PositiveSign })
            {
                if (string.IsNullOrEmpty(sign)) continue;
                if (text.StartsWith(sign, StringComparison.Ordinal)) { text = TrimNumberWhite(text.Substring(sign.Length)); break; }
                if (text.EndsWith(sign, StringComparison.Ordinal)) { text = TrimNumberWhite(text.Substring(0, text.Length - sign.Length)); break; }
            }

            string integerPart = text;
            int pointAt = string.IsNullOrEmpty(point) ? -1 : text.IndexOf(point, StringComparison.Ordinal);
            if (pointAt >= 0)
            {
                integerPart = text.Substring(0, pointAt);
                if (text.IndexOf(group, pointAt + point.Length, StringComparison.Ordinal) >= 0)
                {
                    wellGrouped = false;
                    return true;
                }
            }
            // anything else than digits is left to Decimal.Parse's own error
            if (!AllDigits(integerPart.Replace(group, "")))
                return true;

            string[] groups = integerPart.Split(new string[] { group }, StringSplitOptions.None);
            int[] sizes = nfi.NumberGroupSizes;
            int sizeIndex = 0;
            for (int i = groups.Length - 1; i >= 0; i--)
            {
                int size = sizes.Length == 0 ? 0 : sizes[Math.Min(sizeIndex, sizes.Length - 1)];
                sizeIndex++;
                string digits = groups[i];
                bool ok = i == 0
                    ? digits.Length > 0 && (size == 0 || digits.Length <= size)
                    : size > 0 && digits.Length == size;
                if (!ok)
                {
                    wellGrouped = false;
                    return true;
                }
            }
            return true;
        }

        private static string TrimNumberWhite(string text)
        {
            return text.Trim(' ', '\t', '\n', '\v', '\f', '\r');
        }

        private static bool AllDigits(string text)
        {
            foreach (char c in text)
                if (c < '0' || c > '9') return false;
            return true;
        }

        // XML written by an earlier version on a server whose culture has U+2212 as its negative sign
        private static string AsciiMinus(string value)
        {
            return value.IndexOf('\u2212') < 0 ? value : value.Replace('\u2212', '-');
        }

        /// <summary>
        /// The item type of a list of a basic type (a Text List: the platform's BasicTypeList&lt;string&gt;), or
        /// null for any other type. Such a list is an OSList&lt;T&gt; but not a RecordList.
        /// </summary>
        public static Type BasicListItemType(Type t)
        {
            if (typeof(RecordList).IsAssignableFrom(t) || !typeof(IOSList).IsAssignableFrom(t))
                return null;
            for (Type b = t; b != null; b = b.BaseType)
            {
                if (b.IsGenericType && b.GetGenericTypeDefinition() == typeof(OSList<>))
                {
                    Type item = b.GetGenericArguments()[0];
                    return IsBasicType(item) ? item : null;
                }
            }
            return null;
        }

        private static bool IsBasicType(Type t)
        {
            return t == typeof(string) || t == typeof(int) || t == typeof(long) || t == typeof(decimal)
                || t == typeof(bool) || t == typeof(DateTime) || t == typeof(byte[]);
        }

        /// <summary>
        /// The value of a list item read blank: what the platform gives a new item of a basic-type list (an
        /// empty Text, the null date 1900-01-01, zero, False), and empty Binary Data.
        /// </summary>
        public static object DefaultItem(Type t)
        {
            if (t == typeof(string)) return string.Empty;
            if (t == typeof(DateTime)) return XmlDateTimeConverter.NullDate;
            if (t == typeof(byte[])) return new byte[0];
            return Activator.CreateInstance(t);
        }

        public IRecord GetEmptyRecord(RecordList rl)
        {
            return GetEmptyRecord(rl.Current.GetType());
        }
        public IRecord GetEmptyRecord(Type recordType)
        {
            ConstructorInfo ci = recordType.GetConstructor(new Type[] { typeof(string[]) });
            string[] argString = new string[] { "" };
            return ci.Invoke(new object[] { argString }) as IRecord;
        }

        // The record names of the entity records seen (EN<Name>EntityRecord: <Name>EntityRecord) with their
        // entity's name (<Name>). An entity record has only basic attributes, so its name is always the last
        // name of a config key.
        private readonly Dictionary<string, string> _entityNames = new Dictionary<string, string>();

        private void RegisterEntityName(string recName, string entityName)
        {
            _entityNames[recName] = entityName;
        }

        /// <summary>
        /// The entity's name (Invoice) of a record named after an entity-typed record (InvoiceEntityRecord, from
        /// ENInvoiceEntityRecord) that GetSimpleRecordInfo has named; null for any other record name. XmlToRecordList
        /// reads the record from an element with either name, and a RecordName with either name applies to it.
        /// </summary>
        public string EntityName(string recName)
        {
            string entityName;
            return recName != null && _entityNames.TryGetValue(recName, out entityName) ? entityName : null;
        }

        public void GetSimpleRecordInfo(IRecord rec, out String recName, out ISimpleRecord structValue) {
            FieldInfo dummy;
            GetSimpleRecordInfo(rec, out recName, out structValue, out dummy);
        }

        public void GetSimpleRecordInfo(IRecord rec, out String recName, out ISimpleRecord structValue, out FieldInfo recordTypeSubfield) {
            recordTypeSubfield = null;

            if (rec is ISimpleRecord) {

                // Try to fix the type names to what they would be without prefixes and suffixes ... but still very dependent of internals
                recName = rec.GetType().Name;
                if (recName.StartsWith("ST", StringComparison.Ordinal)) {
                    recName = recName.LeftCut("ST".Length);
                    if (recName.EndsWith("Structure", StringComparison.Ordinal)) {
                        recName = recName.RightCut("Structure".Length);
                    }
                } else if (recName.StartsWith("EN", StringComparison.Ordinal)) {
                    recName = recName.LeftCut("EN".Length);
                    if (recName.EndsWith("Entity", StringComparison.Ordinal)) {
                        recName = recName.RightCut("Entity".Length);
                    } else if (recName.EndsWith("EntityRecord", StringComparison.Ordinal) && recName.Length > "EntityRecord".Length) {
                        // Service Studio's EN<Name>EntityRecord keeps the name <Name>EntityRecord, which is written
                        // (until 3.0, BRK-01); the entity's name is also read and taken as RecordName
                        RegisterEntityName(recName, recName.RightCut("EntityRecord".Length));
                    }
                }

                structValue = (ISimpleRecord)rec;

            } else {
                recordTypeSubfield = rec.GetType().GetFields().First(f => typeof(ISimpleRecord).IsAssignableFrom(f.FieldType));
                structValue = (ISimpleRecord)recordTypeSubfield.GetValue(rec);

                // Get name and remove platform ssST prefix
                recName = recordTypeSubfield.Name.RemoveIfStartsWith("ssST").RemoveIfStartsWith("ssEN");
            }
        }
    }

    // BEGIN XmlDateTimeConverter
    /// <summary>
    /// Converts OutSystems Date / Time / DateTime values (all System.DateTime) to and from XML text.
    /// Has no dependency on OutSystems assemblies.
    /// </summary>
    internal sealed class XmlDateTimeConverter
    {
        public static readonly DateTime NullDate = new DateTime(1900, 1, 1);

        private const int MaxEchoedValueLength = 100;

        // Built-in parse lists. "ss.FFFFFFF" accepts no fraction (the '.' is then optional) or 1-7 digits;
        // "K" accepts no zone, "Z", or an "+hh:mm"/"-hh:mm" offset.
        private static readonly string[] DefaultDateTimeFormats = new string[]
        {
            "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK",
            "yyyy-MM-dd HH:mm:ss.FFFFFFFK",
            "yyyy-MM-dd'T'HH:mmK",
            "yyyy-MM-dd HH:mmK"
        };
        private static readonly string[] DefaultDateFormats = new string[] { "yyyy-MM-dd", "yyyy-MM-ddK" };
        private static readonly string[] DefaultTimeFormats = new string[] { "HH:mm:ss.FFFFFFF", "HH:mm" };

        // Built-in output formats (backward compatible: no fraction, no zone).
        private const string DefaultDateTimeOutputFormat = "yyyy-MM-ddTHH:mm:ss";
        private const string DefaultDateOutputFormat = "yyyy-MM-dd";
        private const string DefaultTimeOutputFormat = "HH:mm:ss";

        private const string DefaultDateTimeDescription = "ISO 8601 date/time: yyyy-MM-dd(T| )HH:mm[:ss[.fffffff]][Z|±hh:mm]";
        private const string DefaultDateDescription = "ISO 8601 date: yyyy-MM-dd[Z|±hh:mm]";
        private const string DefaultTimeDescription = "ISO 8601 time: HH:mm[:ss[.fffffff]]";

        private readonly FormatList _dateTimeFormats;
        private readonly FormatList _dateFormats;
        private readonly FormatList _timeFormats;

        public XmlDateTimeConverter(string dateTimeFormats, string dateFormats, string timeFormats)
        {
            _dateTimeFormats = FormatList.Create(dateTimeFormats, DefaultDateTimeFormats, DefaultDateTimeOutputFormat, DefaultDateTimeDescription);
            _dateFormats = FormatList.Create(dateFormats, DefaultDateFormats, DefaultDateOutputFormat, DefaultDateDescription);
            _timeFormats = FormatList.Create(timeFormats, DefaultTimeFormats, DefaultTimeOutputFormat, DefaultTimeDescription);
        }

        /// <summary>The value's text in the output format (empty for the null date), not escaped.</summary>
        public string ToText(DateTime value)
        {
            if (value == NullDate || value == DateTime.MinValue)
                return string.Empty;

            string format;
            if (value.Date == NullDate && value.TimeOfDay != TimeSpan.Zero)
                format = _timeFormats.OutputFormat;
            else if (value.TimeOfDay == TimeSpan.Zero)
                format = _dateFormats.OutputFormat;
            else
                format = _dateTimeFormats.OutputFormat;

            return value.ToString(format, CultureInfo.InvariantCulture);
        }

        public DateTime FromXml(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return NullDate;

            string text = value.Trim();
            DateTime clock;
            DateTimeOffset zoned;
            bool hasZone;

            if (TryParseAny(text, _dateTimeFormats.ParseFormats, out clock, out zoned, out hasZone))
            {
                // The null date stays null whatever zone it was written in; converting it would turn it
                // into a real date (1899-12-31 ...) on any server that isn't on UTC.
                if (hasZone && (zoned.DateTime == NullDate || zoned.DateTime == DateTime.MinValue))
                    return NullDate;
                if (hasZone)
                    return DateTime.SpecifyKind(zoned.ToLocalTime().DateTime, DateTimeKind.Unspecified);
                return DateTime.SpecifyKind(clock, DateTimeKind.Unspecified);
            }

            if (TryParseAny(text, _dateFormats.ParseFormats, out clock, out zoned, out hasZone))
            {
                // Zone suffix on a date-only value is ignored: keep the written calendar date.
                DateTime date = hasZone ? zoned.DateTime.Date : clock.Date;
                return DateTime.SpecifyKind(date, DateTimeKind.Unspecified);
            }

            if (TryParseAny(text, _timeFormats.ParseFormats, out clock, out zoned, out hasZone))
            {
                TimeSpan timeOfDay = hasZone ? zoned.DateTime.TimeOfDay : clock.TimeOfDay;
                return DateTime.SpecifyKind(NullDate.Add(timeOfDay), DateTimeKind.Unspecified);
            }

            throw new FormatException(string.Format(CultureInfo.InvariantCulture,
                "Unable to convert '{0}' to a Date/Time/DateTime value. Tried DateTime formats [{1}], Date formats [{2}], Time formats [{3}].",
                EchoValue(value),
                _dateTimeFormats.Description,
                _dateFormats.Description,
                _timeFormats.Description));
        }

        internal static string EchoValue(string value)
        {
            if (value.Length <= MaxEchoedValueLength)
                return value;
            return value.Substring(0, MaxEchoedValueLength) + "… (" + value.Length.ToString(CultureInfo.InvariantCulture) + " chars)";
        }

        // Tries each format in order. 'clock' is the wall-clock value as written; when the input carried a
        // timezone (Z or an offset), 'hasZone' is true and 'zoned' holds the parsed instant with its offset.
        private static bool TryParseAny(string text, string[] formats, out DateTime clock, out DateTimeOffset zoned, out bool hasZone)
        {
            foreach (string format in formats)
            {
                DateTime parsed;
                if (!DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out parsed))
                    continue;

                if (parsed.Kind == DateTimeKind.Unspecified)
                {
                    clock = parsed;
                    zoned = default(DateTimeOffset);
                    hasZone = false;
                    return true;
                }

                // A zone designator was present: re-parse as DateTimeOffset to keep the exact offset.
                DateTimeOffset dto;
                if (DateTimeOffset.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out dto))
                {
                    clock = dto.DateTime;
                    zoned = dto;
                    hasZone = true;
                    return true;
                }
            }

            clock = default(DateTime);
            zoned = default(DateTimeOffset);
            hasZone = false;
            return false;
        }

        private sealed class FormatList
        {
            public string[] ParseFormats;
            public string OutputFormat;
            public string Description;

            // Splits at '|', except inside a quoted literal ('...' or "...") or after a backslash, where
            // a .NET custom format takes the character as text (as 1.6.17 did for the whole setting).
            private static List<string> SplitFormats(string configured)
            {
                List<string> parts = new List<string>();
                StringBuilder current = new StringBuilder();
                char quote = '\0';
                for (int i = 0; i < configured.Length; i++)
                {
                    char c = configured[i];
                    if (quote != '\0')
                    {
                        if (c == '\\' && i + 1 < configured.Length) current.Append(c).Append(configured[++i]);
                        else { if (c == quote) quote = '\0'; current.Append(c); }
                    }
                    else if (c == '\'' || c == '"') { quote = c; current.Append(c); }
                    else if (c == '\\' && i + 1 < configured.Length) { current.Append(c).Append(configured[++i]); }
                    else if (c == '|') { parts.Add(current.ToString()); current.Length = 0; }
                    else current.Append(c);
                }
                parts.Add(current.ToString());
                return parts;
            }

            // A configured value ('|' separated, entries trimmed, empty entries dropped) replaces the defaults;
            // its first entry is the output format and its entries are echoed literally in error messages.
            public static FormatList Create(string configured, string[] defaults, string defaultOutput, string defaultDescription)
            {
                string[] formats = string.IsNullOrWhiteSpace(configured)
                    ? new string[0]
                    : SplitFormats(configured).Select(f => f.Trim()).Where(f => f.Length > 0).ToArray();

                FormatList list = new FormatList();
                if (formats.Length == 0)
                {
                    list.ParseFormats = defaults;
                    list.OutputFormat = defaultOutput;
                    list.Description = defaultDescription;
                }
                else
                {
                    list.ParseFormats = formats;
                    list.OutputFormat = formats[0];
                    list.Description = string.Join(" | ", formats);
                }
                return list;
            }
        }
    }
    // END XmlDateTimeConverter
}