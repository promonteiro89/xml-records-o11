using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.Concurrent;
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
        // TypeDecimalCulture, made on the first Decimal of the call and used for every other one (PERF-01). A
        // culture that doesn't exist is an error at each Decimal, as before, and not when there is none.
        private CultureInfo _culture;

        private CultureInfo DecimalCulture
        {
            get
            {
                if (_culture == null)
                    _culture = new CultureInfo(_decimalCulture);
                return _culture;
            }
        }

        // DefaultConfig AllStructures: a record with several structures or entities is written and read as
        // a wrapper element holding one element per structure (FEAT-07)
        private readonly bool _allStructures;

        public TypeMapper(STDefaultXmlConfigStructure defaultConfig)
        {
            this._allStructures = defaultConfig.ssAllStructures;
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
                return ((Decimal)value).ToString(DecimalCulture);
            if (value is byte[])
                return Convert.ToBase64String((byte[])value); // xs:base64Binary; an empty Binary Data is empty text
            return value.ToString();
        }

        /// <summary>
        /// ValueText of an Integer, a Long Integer, or a Date, Time or Date Time written with a default
        /// format, into buffer (at least 20 characters) without making a string (PERF-02): the same
        /// characters, none of which XML escapes. Returns their count; 0 when the value isn't one of those,
        /// or is the null date (whose text is empty).
        /// </summary>
        public int ValueChars(object value, char[] buffer)
        {
            if (value is int)
                return IntegerChars((int)value, buffer);
            if (value is long)
                return IntegerChars((long)value, buffer);
            if (value is DateTime)
                return _dateTimeConverter.ToChars((DateTime)value, buffer);
            return 0;
        }

        // the number's invariant text, as long.ToString(CultureInfo.InvariantCulture) writes it
        private static int IntegerChars(long value, char[] buffer)
        {
            ulong magnitude = value < 0 ? (ulong)(-(value + 1)) + 1 : (ulong)value;
            int at = buffer.Length;
            do
            {
                buffer[--at] = (char)('0' + (int)(magnitude % 10));
                magnitude /= 10;
            } while (magnitude != 0);
            if (value < 0)
                buffer[--at] = '-';
            int length = buffer.Length - at;
            if (at > 0)
                Array.Copy(buffer, at, buffer, 0, length);
            return length;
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
            CultureInfo culture = DecimalCulture;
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
            ConstructorInfo ci = RecordMaps.EmptyConstructor(recordType);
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

        /// <summary>DefaultConfig AllStructures (FEAT-07).</summary>
        public bool AllStructures
        {
            get { return _allStructures; }
        }

        /// <summary>
        /// The map of a record of this type when it is written and read as a wrapper of its structures:
        /// DefaultConfig AllStructures is True and the record holds two or more structures or entities.
        /// Null otherwise, so a record with one structure, or a structure passed directly, is unchanged.
        /// </summary>
        public RecordMap Wrapper(Type recordType)
        {
            if (!_allStructures)
                return null;
            RecordMap map = RecordMaps.Record(recordType);
            return map.Structures != null && map.Structures.Length > 1 ? map : null;
        }

        public void GetSimpleRecordInfo(IRecord rec, out String recName, out ISimpleRecord structValue) {
            FieldInfo dummy;
            GetSimpleRecordInfo(rec, out recName, out structValue, out dummy);
        }

        public void GetSimpleRecordInfo(IRecord rec, out String recName, out ISimpleRecord structValue, out FieldInfo recordTypeSubfield) {
            RecordMap map = RecordMaps.Record(rec.GetType());
            recName = map.Name;
            if (map.EntityName != null)
                RegisterEntityName(recName, map.EntityName);
            recordTypeSubfield = map.StructureField;
            structValue = map.IsStructure ? (ISimpleRecord)rec : (ISimpleRecord)map.StructureField.GetValue(rec);
        }
    }

    // BEGIN record maps (PERF-01)
    /// <summary>An attribute of a structure or entity: an "ss" field of the generated type.</summary>
    internal sealed class FieldMap
    {
        public readonly FieldInfo Field;
        public readonly Type FieldType;
        /// <summary>The attribute's name: the field's without leading underscores and the platform's ss prefix.</summary>
        public readonly string Name;
        public readonly bool IsRecordList;
        public readonly bool IsRecord;
        /// <summary>The item type of a list of a basic type (TypeMapper.BasicListItemType), or null.</summary>
        public readonly Type BasicItemType;

        public FieldMap(FieldInfo field)
        {
            Field = field;
            FieldType = field.FieldType;
            string name = field.Name.TrimStart('_');
            Name = name.StartsWith("ss", StringComparison.Ordinal) ? name.Substring(2) : name;
            IsRecordList = typeof(RecordList).IsAssignableFrom(FieldType);
            IsRecord = FieldType.GetInterface("IRecord") != null;
            BasicItemType = TypeMapper.BasicListItemType(FieldType);
        }

        /// <summary>A record, a record list or a list of a basic type: not a basic attribute.</summary>
        public bool IsNested
        {
            get { return IsRecordList || IsRecord || BasicItemType != null; }
        }
    }

    /// <summary>The attributes of a structure or entity type, in the order reflection gives its fields.</summary>
    internal sealed class StructureMap
    {
        public readonly Type Type;
        public readonly FieldMap[] Fields;

        public StructureMap(Type type)
        {
            Type = type;
            List<FieldMap> fields = new List<FieldMap>();
            foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (field.FieldType.IsSerializable && field.Name.TrimStart('_').StartsWith("ss", StringComparison.Ordinal))
                    fields.Add(new FieldMap(field));
            }
            Fields = fields.ToArray();
        }
    }

    /// <summary>A structure or entity held by a record: its field, and its name (ssSTOrder, ssENOrder: Order).</summary>
    internal sealed class StructureMember
    {
        public readonly FieldInfo Field;
        public readonly string Name;

        public StructureMember(FieldInfo field)
        {
            Field = field;
            // remove the platform's ssST or ssEN prefix
            Name = field.Name.RemoveIfStartsWith("ssST").RemoveIfStartsWith("ssEN");
        }
    }

    /// <summary>A record type as the actions see it: a structure or entity itself, or a record that holds one.</summary>
    internal sealed class RecordMap
    {
        public readonly Type Type;
        /// <summary>The record is the structure or entity itself (ISimpleRecord), not a record that holds one.</summary>
        public readonly bool IsStructure;
        /// <summary>The field of a record that holds its structure or entity; null when IsStructure.</summary>
        public readonly FieldInfo StructureField;
        /// <summary>The structure's or entity's name.</summary>
        public readonly string Name;
        /// <summary>
        /// The entity's name (Invoice) of Service Studio's EN&lt;Name&gt;EntityRecord, whose record name is
        /// InvoiceEntityRecord; null for any other type. TypeMapper.EntityName knows it once a record of the
        /// type is seen in the call.
        /// </summary>
        public readonly string EntityName;
        /// <summary>
        /// Every structure or entity a record holds, in the order of its fields (an aggregate's record that
        /// joins two sources has two); the first is StructureField. Null when IsStructure.
        /// </summary>
        public readonly StructureMember[] Structures;
        /// <summary>
        /// The record's own name, of the wrapper element of a record with several structures (DefaultConfig
        /// AllStructures): RCOrderCustomerRecord gives OrderCustomer. Null when IsStructure.
        /// </summary>
        public readonly string RecordName;

        public RecordMap(Type type)
        {
            Type = type;
            IsStructure = typeof(ISimpleRecord).IsAssignableFrom(type);
            if (IsStructure)
            {
                // Try to fix the type names to what they would be without prefixes and suffixes ... but still very dependent of internals
                string recName = type.Name;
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
                        // Service Studio's EN<Name>EntityRecord keeps the name <Name>EntityRecord, under which its
                        // config is looked up; it is written with the entity's name (KI-60, 2.3.0), and both names
                        // are read and taken as RecordName (KI-80)
                        EntityName = recName.RightCut("EntityRecord".Length);
                    }
                }
                Name = recName;
            }
            else
            {
                StructureField = type.GetFields().First(f => typeof(ISimpleRecord).IsAssignableFrom(f.FieldType));
                // Get name and remove platform ssST prefix
                Name = StructureField.Name.RemoveIfStartsWith("ssST").RemoveIfStartsWith("ssEN");

                List<StructureMember> structures = new List<StructureMember>();
                foreach (FieldInfo field in type.GetFields())
                {
                    if (typeof(ISimpleRecord).IsAssignableFrom(field.FieldType))
                        structures.Add(new StructureMember(field));
                }
                Structures = structures.ToArray();

                // Service Studio's RC<Name>Record
                string recordName = type.Name;
                if (recordName.StartsWith("RC", StringComparison.Ordinal) && recordName.EndsWith("Record", StringComparison.Ordinal)
                    && recordName.Length > "RCRecord".Length)
                    recordName = recordName.Substring(2, recordName.Length - "RCRecord".Length);
                RecordName = recordName;
            }
        }
    }

    /// <summary>
    /// What reflection says about each record and structure type, asked once per type and shared by every
    /// call, reader and writer, on every thread. A map depends only on its type (names are compared
    /// ordinally), and never on a call's XmlConfig, DefaultConfig or culture: what depends on those is kept
    /// per call (XmlSerializerAttributeConfig.Layout). Thread safe: two threads that map a type at once
    /// build equal maps and one is kept. A type that fails to map is not kept, so it fails the same way on
    /// the next call. Bounded by the number of types: past MaxTypes (more than any application has; the
    /// types of a republished module are new types) a cache starts again rather than growing.
    /// </summary>
    internal static class RecordMaps
    {
        private const int MaxTypes = 4096;

        private static readonly ConcurrentDictionary<Type, RecordMap> Records = new ConcurrentDictionary<Type, RecordMap>();
        private static readonly ConcurrentDictionary<Type, StructureMap> Structures = new ConcurrentDictionary<Type, StructureMap>();
        // the constructor (string[]) that makes an empty record; null when the type has none
        private static readonly ConcurrentDictionary<Type, ConstructorInfo> Constructors = new ConcurrentDictionary<Type, ConstructorInfo>();

        public static RecordMap Record(Type type)
        {
            RecordMap map;
            if (Records.TryGetValue(type, out map))
                return map;
            map = new RecordMap(type);
            return Keep(Records, type, map);
        }

        public static StructureMap Structure(Type type)
        {
            StructureMap map;
            if (Structures.TryGetValue(type, out map))
                return map;
            map = new StructureMap(type);
            return Keep(Structures, type, map);
        }

        public static ConstructorInfo EmptyConstructor(Type type)
        {
            ConstructorInfo constructor;
            if (Constructors.TryGetValue(type, out constructor))
                return constructor;
            constructor = type.GetConstructor(new Type[] { typeof(string[]) });
            return Keep(Constructors, type, constructor);
        }

        private static T Keep<T>(ConcurrentDictionary<Type, T> cache, Type type, T value)
        {
            if (cache.Count >= MaxTypes)
                cache.Clear();
            return cache.GetOrAdd(type, value);
        }
    }
    // END record maps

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
        // none of the three settings has formats of its own: the plain ISO forms are read directly
        private readonly bool _defaultParseFormats;

        public XmlDateTimeConverter(string dateTimeFormats, string dateFormats, string timeFormats)
        {
            _dateTimeFormats = FormatList.Create(dateTimeFormats, DefaultDateTimeFormats, DefaultDateTimeOutputFormat, DefaultDateTimeDescription);
            _dateFormats = FormatList.Create(dateFormats, DefaultDateFormats, DefaultDateOutputFormat, DefaultDateDescription);
            _timeFormats = FormatList.Create(timeFormats, DefaultTimeFormats, DefaultTimeOutputFormat, DefaultTimeDescription);
            _defaultParseFormats = _dateTimeFormats.ParseFormats == DefaultDateTimeFormats
                && _dateFormats.ParseFormats == DefaultDateFormats
                && _timeFormats.ParseFormats == DefaultTimeFormats;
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

        /// <summary>
        /// ToText into a buffer of at least 19 characters, for a value written with a default output format
        /// ("yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd" or "HH:mm:ss"): the same characters, without the format
        /// being interpreted (PERF-02). Returns their count; 0 for the null date, whose text is empty, and
        /// for a value whose format is a configured one.
        /// </summary>
        public int ToChars(DateTime value, char[] buffer)
        {
            if (value == NullDate || value == DateTime.MinValue)
                return 0;

            bool date, time;
            if (value.Date == NullDate && value.TimeOfDay != TimeSpan.Zero)
            {
                if ((object)_timeFormats.OutputFormat != (object)DefaultTimeOutputFormat) return 0;
                date = false; time = true;
            }
            else if (value.TimeOfDay == TimeSpan.Zero)
            {
                if ((object)_dateFormats.OutputFormat != (object)DefaultDateOutputFormat) return 0;
                date = true; time = false;
            }
            else
            {
                if ((object)_dateTimeFormats.OutputFormat != (object)DefaultDateTimeOutputFormat) return 0;
                date = true; time = true;
            }

            int n = 0;
            if (date)
            {
                int year = value.Year;
                TwoDigits(buffer, 0, year / 100);
                TwoDigits(buffer, 2, year % 100);
                buffer[4] = '-';
                TwoDigits(buffer, 5, value.Month);
                buffer[7] = '-';
                TwoDigits(buffer, 8, value.Day);
                n = 10;
                if (time)
                    buffer[n++] = 'T';
            }
            if (time)
            {
                TwoDigits(buffer, n, value.Hour);
                buffer[n + 2] = ':';
                TwoDigits(buffer, n + 3, value.Minute);
                buffer[n + 5] = ':';
                TwoDigits(buffer, n + 6, value.Second);
                n += 8;
            }
            return n;
        }

        private static void TwoDigits(char[] buffer, int index, int value)
        {
            buffer[index] = (char)('0' + value / 10);
            buffer[index + 1] = (char)('0' + value % 10);
        }

        public DateTime FromXml(string value)
        {
            // the plain ISO forms, as the default formats read them, without trying each format (PERF-02)
            DateTime plain;
            if (_defaultParseFormats && TryParsePlain(value, out plain))
                return plain;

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

        /// <summary>
        /// Reads "yyyy-MM-ddTHH:mm:ss" (or with a space for the T), "yyyy-MM-dd" and "HH:mm:ss" when every
        /// part is two ASCII digits in range, with the result the default formats give: the date and time as
        /// written, the date alone, or the time on 1900-01-01, of Kind Unspecified. Anything else (a
        /// fraction, a zone, white space, a value out of range) is left to the formats.
        /// </summary>
        private static bool TryParsePlain(string value, out DateTime result)
        {
            result = default(DateTime);
            if (value == null)
                return false;
            int year = 1900, month = 1, day = 1, hour = 0, minute = 0, second = 0;
            int time = -1;
            if (value.Length == 19)
            {
                if (value[10] != 'T' && value[10] != ' ') return false;
                time = 11;
            }
            else if (value.Length == 8)
                time = 0;
            else if (value.Length != 10)
                return false;

            if (value.Length != 8)
            {
                if (value[4] != '-' || value[7] != '-') return false;
                int century = Digits(value, 0), years = Digits(value, 2);
                month = Digits(value, 5);
                day = Digits(value, 8);
                if (century < 0 || years < 0 || month < 1 || month > 12 || day < 1) return false;
                year = century * 100 + years;
                if (year < 1 || day > DateTime.DaysInMonth(year, month)) return false;
            }
            if (time >= 0)
            {
                if (value[time + 2] != ':' || value[time + 5] != ':') return false;
                hour = Digits(value, time);
                minute = Digits(value, time + 3);
                second = Digits(value, time + 6);
                if (hour < 0 || hour > 23 || minute < 0 || minute > 59 || second < 0 || second > 59) return false;
            }
            result = new DateTime(year, month, day, hour, minute, second);
            return true;
        }

        // the number in the two ASCII digits at value[index], or -1
        private static int Digits(string value, int index)
        {
            int a = value[index] - '0', b = value[index + 1] - '0';
            return a < 0 || a > 9 || b < 0 || b > 9 ? -1 : a * 10 + b;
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