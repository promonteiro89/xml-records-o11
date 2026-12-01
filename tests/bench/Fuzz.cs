// Differential check for the XmlRecords extension: thousands of generated calls of the three actions
// (records, lists, XmlConfig, DefaultConfig, XML and thread culture all drawn from a seeded generator),
// one line per call with the exact result: the XML written, a dump of the list read, or the exception.
// Run it against two builds of the extension and compare the two files: any different line is a
// behaviour difference. It does not know what the right answer is; the regression suite does that.
// See tests/bench/README.md. C# 5.
//
//   Fuzz.exe [--seed n] [--cases n] [--from n] [--only write|read|clean|strip] [--threads n] [--out file] [--verbose]
//
// With --threads the same calls run on that many threads at once (each call still with its own data
// and culture) and the lines are written in the same order: compared with a run on one thread, any
// different line means the calls interfered with each other (the extension's caches are shared).
//
// Four kinds of call, in turn: W the two writing actions, R XmlToRecordList, and the two text passes
// the actions run on whole documents, called directly with generated text because they are where a
// rewrite is most likely to differ on unusual input: C the ExcludeIfNull clean-up
// (CssXmlRecords.ClearXmlEmptyElements) and N the IgnoreXmlDeclarationAndNS strip (ClearXmlNamespaces).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.NssXmlRecords;

/// <summary>xorshift64*: the same sequence on every runtime (System.Random is not guaranteed to be).</summary>
public sealed class Rng
{
    private ulong s;
    public Rng(ulong seed) { s = seed * 0x9E3779B97F4A7C15UL + 0xD1B54A32D192ED03UL; if (s == 0) s = 1; Next(); Next(); }
    public ulong Next() { s ^= s >> 12; s ^= s << 25; s ^= s >> 27; return s * 0x2545F4914F6CDD1DUL; }
    public int Int(int n) { return n <= 0 ? 0 : (int)(Next() % (ulong)n); }
    public bool Chance(int percent) { return Int(100) < percent; }
    public T Pick<T>(params T[] items) { return items[Int(items.Length)]; }
}

public static class Fuzz
{
    private static readonly CssXmlRecords Ext = new CssXmlRecords();
    private static readonly Assembly ExtAsm = typeof(CssXmlRecords).Assembly;

    // record types: the extension's own, the tests' and the benchmark's
    private static readonly Type[] RecordTypes =
    {
        typeof(RCTestRecord), typeof(RCTestHierarchicalRecord),
        typeof(XmlRecordsTestTypes.RCAllTypesRecord), typeof(XmlRecordsTestTypes.RCOrderRecord), typeof(XmlRecordsTestTypes.RCNoteRecord),
        typeof(XmlRecordsTestTypes.RCLevel1Record), typeof(XmlRecordsTestTypes.RCProductRecord), typeof(XmlRecordsTestTypes.RCOrderCustomerRecord),
        typeof(XmlRecordsTestTypes.RCCustomerRecord), typeof(XmlRecordsTestTypes.RCOrderLineRecord),
        typeof(XmlRecordsBenchTypes.RCBenchOrderRecord), typeof(XmlRecordsBenchTypes.RCBenchEventRecord), typeof(XmlRecordsBenchTypes.RCBenchCustomerRecord),
        typeof(XmlRecordsBenchTypes.RCBenchLateRecord), typeof(XmlRecordsBenchTypes.RCBenchLateRecord), typeof(XmlRecordsBenchTypes.RCBenchLateItemRecord)
    };

    private static readonly string[] Cultures = { "en-US", "en-US", "en-US", "en-US", "en-US", "en-US", "pt-PT", "pt-PT", "fi-FI", "th-TH", "tr-TR", "de-DE", "hu-HU", "fr-FR", "ja-JP", "", "", "ar-SA" };

    private static readonly string[] Texts =
    {
        "", "", "", "a", "Hello", "N1", " x ", " ", "   ", "\t", "\r\n", "line1\r\nline2\ttab", "a\nb", "a\rb", "\u00a0", "\u00a0 \u2003",
        "<&>\"'", "a&amp;b", "&lt;tag&gt;", "]]>", "x > y", "it's", "say \"hi\"", "Ol\u00e1 \u20ac \u65e5\u672c \ud83d\ude00", "0", "False", "True", "1",
        "1900-01-01", "42", "-5", "3.5", " xmlns=\"urn:q\"", "a>b", "<!-- c -->", "<![CDATA[x]]>", "\u0085", "\u2028", "e\u0301", "\ufeffbom",
        "a\u00adb", "\u200b", "tab\there", "  lead", "trail  ", "System.Byte[]", "0.0", "0.00", "urn:x", "p:q", "a b c", "A_B-C.D",
        " xmlns=", "x xmlns=", "a=b", "\u0301x", "\ud83d\ude00 first", "\u200bz", "\nline", "q xm\u200blns=", "=", "caf\u00e9"
    };

    private static readonly DateTime[] Dates =
    {
        new DateTime(1900, 1, 1), new DateTime(1900, 1, 1), DateTime.MinValue, new DateTime(2024, 1, 15), new DateTime(2024, 1, 15, 13, 45, 30),
        new DateTime(1900, 1, 1, 13, 45, 30), new DateTime(1900, 1, 1, 0, 0, 1), new DateTime(1850, 3, 1), new DateTime(1899, 12, 31, 23, 0, 0),
        new DateTime(1, 1, 2), new DateTime(2024, 7, 1, 0, 0, 0, 123), new DateTime(2024, 12, 31, 23, 59, 59, 999), DateTime.MaxValue,
        new DateTime(2024, 3, 31, 1, 30, 0, DateTimeKind.Utc), new DateTime(2024, 10, 27, 1, 30, 0, DateTimeKind.Local),
        new DateTime(2000, 2, 29), new DateTime(1900, 1, 1, 23, 59, 59), new DateTime(630822816000000001L)
    };

    private static readonly decimal[] Decimals =
    {
        0.0M, 0M, 0.00M, 1M, 3.5M, 1234.50M, -0.001M, 1234567.891M, 79228162514264337593543950335M, -79228162514264337593543950335M,
        0.0000000000000000000000000001M, 1000M, 1e3M, 12.340M, -5M
    };

    private static bool verbose;

    public static int Main(string[] args)
    {
        int seed = 1, cases = 2000, from = 0, threads = 1;
        string only = null, outFile = null;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--seed") seed = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (args[i] == "--cases") cases = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (args[i] == "--from") from = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (args[i] == "--only") only = args[++i];
            else if (args[i] == "--out") outFile = args[++i];
            else if (args[i] == "--threads") threads = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (args[i] == "--verbose") verbose = true;
            else { Console.Error.WriteLine("unknown argument " + args[i]); return 2; }
        }

        string[] lines = new string[cases];
        int next = -1;
        ThreadStart work = delegate
        {
            int k;
            while ((k = Interlocked.Increment(ref next)) < cases)
                lines[k] = Case(seed, from + k, only);
        };
        if (threads <= 1) work();
        else
        {
            Thread[] workers = new Thread[threads];
            for (int t = 0; t < threads; t++) { workers[t] = new Thread(work, 16 * 1024 * 1024); workers[t].Start(); }
            foreach (Thread t in workers) t.Join();
        }

        TextWriter w = outFile == null ? Console.Out : new StreamWriter(outFile, false, new UTF8Encoding(false));
        try
        {
            foreach (string line in lines) w.WriteLine(line);
        }
        finally
        {
            if (outFile != null) w.Dispose();
        }
        return 0;
    }

    private static string Case(int seed, int i, string only)
    {
        Rng r = new Rng((ulong)seed * 1000003UL + (ulong)i);
        char kind = only == "write" ? 'W' : only == "read" ? 'R' : only == "clean" ? 'C' : only == "strip" ? 'N' : "WRWRCWRN"[i % 8];
        string culture = r.Pick(Cultures);
        Thread.CurrentThread.CurrentCulture = culture.Length == 0 ? CultureInfo.InvariantCulture : new CultureInfo(culture);
        string line;
        try { line = kind == 'W' ? WriteCase(r) : kind == 'R' ? ReadCase(r) : kind == 'C' ? CleanCase(r) : StripCase(r); }
        catch (Exception ex) { line = "HARNESS " + ex.GetType().Name + ": " + ex.Message + (verbose ? " " + ex.StackTrace : ""); }
        finally { Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture; }
        return i.ToString(CultureInfo.InvariantCulture) + "\t" + kind + "\t" + culture + "\t" + line.Replace("\r", "\\r").Replace("\n", "\\n");
    }

    // ------------------------------------------------------------------ records

    private static object NewRecord(Type recordType)
    {
        return Activator.CreateInstance(recordType, new object[] { new string[0] });
    }

    private static Type ListTypeOf(Type recordType)
    {
        // RCxRecord -> RLxRecordList
        string name = recordType.Namespace + ".RL" + recordType.Name.Substring(2, recordType.Name.Length - 2 - "Record".Length) + "RecordList";
        return recordType.Assembly.GetType(name, true);
    }

    private static FieldInfo[] SsFields(Type t)
    {
        List<FieldInfo> list = new List<FieldInfo>();
        foreach (FieldInfo f in t.GetFields(BindingFlags.Instance | BindingFlags.Public))
            if (f.Name.StartsWith("ss", StringComparison.Ordinal)) list.Add(f);
        return list.ToArray();
    }

    /// <summary>Fills a record (RC wrapper or bare structure) with generated values, in place (boxed).
    /// A record that goes into a list can't hold a null list: the platform's Append copies it.</summary>
    private static object Fill(object record, Rng r, int depth) { return Fill(record, r, depth, depth > 0); }

    private static object Fill(object record, Rng r, int depth, bool inList)
    {
        Type t = record.GetType();
        foreach (FieldInfo f in SsFields(t))
        {
            Type ft = f.FieldType;
            if (ft == typeof(string)) { if (r.Chance(75)) f.SetValue(record, r.Int(400) == 0 ? null : NastyText(r)); }
            else if (ft == typeof(int)) { if (r.Chance(60)) f.SetValue(record, r.Pick(0, 1, 42, -5, int.MaxValue, int.MinValue, 7)); }
            else if (ft == typeof(long)) { if (r.Chance(60)) f.SetValue(record, r.Pick(0L, 7L, 9876543210L, -7L, long.MinValue, long.MaxValue)); }
            else if (ft == typeof(decimal)) { if (r.Chance(60)) f.SetValue(record, Decimals[r.Int(Decimals.Length)]); }
            else if (ft == typeof(bool)) { if (r.Chance(50)) f.SetValue(record, r.Chance(50)); }
            else if (ft == typeof(DateTime)) { if (r.Chance(70)) f.SetValue(record, Dates[r.Int(Dates.Length)]); }
            else if (ft == typeof(byte[])) { if (r.Chance(30)) f.SetValue(record, r.Chance(50) ? new byte[] { 1, 2, 3 } : null); }
            else if (typeof(RecordList).IsAssignableFrom(ft))
            {
                RecordList list = (RecordList)f.GetValue(record);
                Type itemType = list.GetType().BaseType.GetGenericArguments()[0];
                int n = depth > 2 ? 0 : r.Pick(0, 0, 1, 2, 3);
                for (int i = 0; i < n; i++) list.Append((IRecord)Fill(NewRecord(itemType), r, depth + 1, true));
                if (n > 0 && r.Chance(15)) ((IOSList)list).Advance();
                if (!inList && r.Chance(2)) f.SetValue(record, null);
            }
            else if (typeof(IRecord).IsAssignableFrom(ft) || typeof(ISimpleRecord).IsAssignableFrom(ft))
            {
                f.SetValue(record, Fill(f.GetValue(record), r, depth + 1, inList));
            }
        }
        return record;
    }

    private static string NastyText(Rng r)
    {
        if (r.Int(300) == 0) return r.Pick("a\u0001b", "\u0000", "x\ufffe", "\u001f", "a\u000bb");   // not characters XML 1.0 can hold
        if (r.Int(400) == 0) return r.Pick("\ud800", "a\udc00b", "\ud83d");                          // unpaired surrogates
        if (r.Chance(10)) return Texts[r.Int(Texts.Length)] + Texts[r.Int(Texts.Length)];
        return Texts[r.Int(Texts.Length)];
    }

    /// <summary>Record name the way the extension derives it, and its attribute names, for the config generator.</summary>
    private static void Describe(Type recordType, List<string> recordNames, Dictionary<string, List<string>> attributes, Dictionary<string, List<string>> children, int depth)
    {
        Type st = recordType;
        string name;
        if (typeof(ISimpleRecord).IsAssignableFrom(recordType))
        {
            name = recordType.Name.Substring(2);
            if (name.EndsWith("Structure", StringComparison.Ordinal)) name = name.Substring(0, name.Length - 9);
            else if (name.EndsWith("Entity", StringComparison.Ordinal)) name = name.Substring(0, name.Length - 6);
        }
        else
        {
            FieldInfo first = null;
            foreach (FieldInfo f in recordType.GetFields()) if (typeof(ISimpleRecord).IsAssignableFrom(f.FieldType)) { first = f; break; }
            name = first.Name.Substring(4);
            st = first.FieldType;
        }
        if (attributes.ContainsKey(name) || depth > 4) return;
        recordNames.Add(name);
        attributes[name] = new List<string>();
        children[name] = new List<string>();
        foreach (FieldInfo f in SsFields(st))
        {
            attributes[name].Add(f.Name.Substring(2));
            Type child = null;
            if (typeof(RecordList).IsAssignableFrom(f.FieldType)) child = f.FieldType.BaseType.GetGenericArguments()[0];
            else if (typeof(IRecord).IsAssignableFrom(f.FieldType)) child = f.FieldType;
            if (child != null)
            {
                int before = recordNames.Count;
                Describe(child, recordNames, attributes, children, depth + 1);
                // the child's own name is the first one its Describe added (or was already known)
                foreach (FieldInfo cf in child.GetFields())
                    if (typeof(ISimpleRecord).IsAssignableFrom(cf.FieldType)) { children[name].Add(cf.Name.Substring(4)); break; }
            }
        }
    }

    // ------------------------------------------------------------------ configuration

    private static RCDefaultXmlConfigRecord Defaults(Rng r)
    {
        RCDefaultXmlConfigRecord c = r.Chance(8) ? new RCDefaultXmlConfigRecord() : new RCDefaultXmlConfigRecord(null);
        if (r.Chance(45)) c.ssSTDefaultXmlConfig.ssExcludeIfNull = r.Chance(50);
        if (r.Chance(30)) c.ssSTDefaultXmlConfig.ssRecordListMode = r.Pick("C", "S", "S", "", "s", "X");
        if (r.Chance(30)) c.ssSTDefaultXmlConfig.ssRecordMode = r.Pick("C", "C", "S", "", "c");
        if (r.Chance(15)) c.ssSTDefaultXmlConfig.ssAttributePrefix = r.Pick("", "Attr_", "A", "attr_", "Cont_", "Att", "X_");
        if (r.Chance(15)) c.ssSTDefaultXmlConfig.ssContentPrefix = r.Pick("", "Cont_", "C", "Attr_", "N", "Text");
        if (r.Chance(35)) c.ssSTDefaultXmlConfig.ssIndentation = r.Chance(50);
        if (r.Chance(20))
        {
            c.ssSTDefaultXmlConfig.ssXmlDeclaration.ssSTXmlDeclaration.ssAddDeclaration = true;
            if (r.Chance(30)) c.ssSTDefaultXmlConfig.ssXmlDeclaration.ssSTXmlDeclaration.ssEncoding = r.Pick("UTF-16", "ISO-8859-1", "");
            if (r.Chance(30)) c.ssSTDefaultXmlConfig.ssXmlDeclaration.ssSTXmlDeclaration.ssStandalone = r.Pick("yes", "no", "");
            if (r.Chance(10)) c.ssSTDefaultXmlConfig.ssXmlDeclaration.ssSTXmlDeclaration.ssVersion = r.Pick("1.1", "");
        }
        if (r.Chance(20)) c.ssSTDefaultXmlConfig.ssTypeDecimalCulture = r.Pick("", "en-US", "pt-PT", "de-DE", "fr-FR", "tr-TR", "ar-SA", r.Chance(10) ? "xx-INVALID" : "en-GB");
        if (r.Chance(15)) c.ssSTDefaultXmlConfig.ssTypeDateTimeFormat = r.Pick("", "dd/MM/yyyy HH:mm:ss", "yyyy-MM-ddTHH:mm:ssK|yyyy-MM-dd", "yyyy-MM-dd'T'HH:mm:ss.fff", " | ", "yyyyMMddHHmmss", "s", "o", "dd MMM yyyy h:mm tt", "yyyy-MM-ddTHH:mm:ssZ", "'<'yyyy'&'MM'>'");
        if (r.Chance(15)) c.ssSTDefaultXmlConfig.ssTypeDateFormat = r.Pick("", "dd/MM/yyyy", "yyyyMMdd|yyyy-MM-dd", "dd MMMM yyyy", "d", "yyMMdd");
        if (r.Chance(15)) c.ssSTDefaultXmlConfig.ssTypeTimeFormat = r.Pick("", "HH:mm", "HH.mm", "hh:mm tt", "HHmmss", "t", "HH:mm:ss.fff");
        return c;
    }

    private static string Rename(Rng r, string name)
    {
        return r.Pick(name + "X", "Attr_" + name, "Cont_" + name, name, "", "p:" + name, "Attr_xmlns:p", "Attr_xmlns", "Renamed", "x-" + name, "Attr_" + name,
            "A" + name, r.Chance(10) ? name + " bad" : name.ToLowerInvariant(), r.Chance(10) ? "Attr_xml:space" : "Attr_id", r.Chance(5) ? "a>b" : "N.m", r.Chance(5) ? "\u00e9l\u00e9ment" : "El");
    }

    private static RLRecordXmlConfigRecordList Config(Rng r, List<string> recordNames, Dictionary<string, List<string>> attributes, Dictionary<string, List<string>> children)
    {
        if (r.Chance(3)) return null;
        RLRecordXmlConfigRecordList config = new RLRecordXmlConfigRecordList();
        if (r.Chance(35)) return config;
        int n = r.Pick(1, 1, 2, 3, 4);
        List<string> usedKeys = new List<string>();
        for (int i = 0; i < n; i++)
        {
            string name = recordNames[r.Int(recordNames.Count)];
            string key = name;
            if (r.Chance(35))
            {
                // a hierarchical key: one or two parents, real or not
                string parent = recordNames[r.Int(recordNames.Count)];
                key = parent + "/" + name;
                if (r.Chance(30)) key = recordNames[r.Int(recordNames.Count)] + "/" + key;
                if (r.Chance(5)) key = "/" + key;
            }
            if (r.Chance(4)) key = "Nothing";
            // the same RecordName twice throws ArgumentException: keep it rare
            if (usedKeys.Contains(key) && !r.Chance(3)) continue;
            usedKeys.Add(key);
            List<string> usedAttributes = new List<string>();
            RCRecordXmlConfigRecord rec = new RCRecordXmlConfigRecord(null);
            rec.ssSTRecordXmlConfig.ssRecordName = key;
            if (r.Chance(40)) rec.ssSTRecordXmlConfig.ssEffectiveName = r.Pick(name + "E", "Item", "p:" + name, "x", name, r.Chance(10) ? "bad name" : "E-1", r.Chance(5) ? "E xmlns=\"urn:inj\"" : "E_2");
            if (r.Chance(35)) rec.ssSTRecordXmlConfig.ssNamespace = r.Pick("urn:x", "urn:y", "http://example.com/a?b=1", "urn:x", r.Chance(10) ? "a&b" : "urn:z", r.Chance(10) ? "a\"b" : "u", r.Chance(10) ? "a>b" : "v w", r.Chance(10) ? " " : "\u00e9");
            int attrs = r.Pick(0, 1, 1, 2, 3);
            List<string> names = attributes[name];
            for (int j = 0; j < attrs && names.Count > 0; j++)
            {
                string attribute = r.Chance(4) ? "Zzz" : names[r.Int(names.Count)];
                if (usedAttributes.Contains(attribute) && !r.Chance(3)) continue;
                usedAttributes.Add(attribute);
                RCAttributeXmlConfigRecord a = r.Chance(5) ? new RCAttributeXmlConfigRecord() : new RCAttributeXmlConfigRecord(null);
                a.ssSTAttributeXmlConfig.ssName = attribute;
                if (r.Chance(55)) a.ssSTAttributeXmlConfig.ssAttributeName = Rename(r, attribute);
                if (r.Chance(35)) a.ssSTAttributeXmlConfig.ssExcludeIfNull = r.Chance(50);
                if (r.Chance(30)) a.ssSTAttributeXmlConfig.ssNullableValue = r.Pick("0", "False", "false", "N1", "", "1900-01-01", "0.0", "a", "System.Byte[]", " ", "1/1/1900 12:00:00 AM", "0.00");
                if (r.Chance(30)) a.ssSTAttributeXmlConfig.ssRecordListMode = r.Pick("C", "S", "S", "");
                if (r.Chance(30)) a.ssSTAttributeXmlConfig.ssRecordMode = r.Pick("C", "C", "S", "");
                rec.ssSTRecordXmlConfig.ssAttributesConfig.Append(a);
            }
            config.Append(rec);
        }
        if (r.Chance(10) && config.Length > 1) ((IOSList)config).Advance();
        return config;
    }

    // ------------------------------------------------------------------ writing

    private static string WriteCase(Rng r)
    {
        Type type = RecordTypes[r.Int(RecordTypes.Length)];
        List<string> recordNames = new List<string>();
        Dictionary<string, List<string>> attributes = new Dictionary<string, List<string>>(), children = new Dictionary<string, List<string>>();
        Describe(type, recordNames, attributes, children, 0);
        RLRecordXmlConfigRecordList config = Config(r, recordNames, attributes, children);
        RCDefaultXmlConfigRecord defaults = Defaults(r);

        object input;
        string what;
        bool isList = r.Chance(45);
        bool root = r.Chance(60);
        bool cleanUp = defaults.ssSTDefaultXmlConfig.ssExcludeIfNull;
        if (isList)
        {
            RecordList list = (RecordList)Activator.CreateInstance(ListTypeOf(type));
            int n = r.Int(30) == 0 ? 0 : r.Pick(1, 1, 1, 2, 3, 4);
            // several records without the root node and with ExcludeIfNull always fail (KI-01): keep it rare
            if (n > 1 && cleanUp && !root && !r.Chance(10)) root = true;
            for (int i = 0; i < n; i++) list.Append((IRecord)Fill(NewRecord(type), r, 0, true));
            if (n > 1 && r.Chance(15)) ((IOSList)list).Advance();
            if (n > 0 && r.Int(60) == 0) ((IOSList)list).StartIteration();
            input = list;
            what = "list " + type.Name + " x" + n + " root=" + root;
        }
        else
        {
            object record = Fill(NewRecord(type), r, 0, false);
            if (r.Chance(15))
            {
                // the bare structure or entity instead of its record
                foreach (FieldInfo f in type.GetFields())
                    if (typeof(ISimpleRecord).IsAssignableFrom(f.FieldType)) { record = f.GetValue(record); break; }
            }
            if (r.Int(200) == 0) record = r.Chance(50) ? null : (object)"text";
            input = record;
            what = "record " + (record == null ? "null" : record.GetType().Name);
        }

        string xml = null;
        string outcome;
        try
        {
            if (isList) Ext.MssRecordListToXml(input, config, defaults, root, out xml);
            else Ext.MssRecordToXml(input, config, defaults, out xml);
            outcome = "OK " + Dumper.Literal(xml);
        }
        catch (Exception ex) { outcome = Show(ex); }

        // what the call left behind in the objects passed in (iteration state of every list)
        string state = Dumper.Hash(Dumper.Dump(input) + "|" + Dumper.Dump(config)).Substring(0, 12);
        return what + "\t" + outcome + "\tstate " + state + (verbose ? "\t" + Dumper.Dump(input) + "\t" + Dumper.Dump(config) + "\t" + Dumper.Dump(defaults) : "");
    }

    private static string Show(Exception ex)
    {
        StringBuilder sb = new StringBuilder("EX ");
        for (Exception e = ex; e != null; e = e.InnerException)
        {
            if (e != ex) sb.Append(" <- ");
            sb.Append(e.GetType().FullName).Append(": ").Append(e.Message);
        }
        return sb.ToString();
    }

    // ------------------------------------------------------------------ reading

    private sealed class XmlGen
    {
        public Rng R;
        public StringBuilder Sb = new StringBuilder();
        public Dictionary<string, string> ElementNames = new Dictionary<string, string>();   // record name -> element name
        public Dictionary<string, string> AttributeNames = new Dictionary<string, string>(); // "Record.Attribute" -> name
        public string AttributePrefix = "Attr_", ContentPrefix = "Cont_";
        public bool Pretty;

        private void Indent(int depth)
        {
            if (!Pretty) return;
            if (R.Chance(3)) { Sb.Append(' '); return; }
            Sb.Append("\r\n").Append(' ', depth * 2);
        }

        private string ValueText(Type t)
        {
            Rng r = R;
            string v;
            bool valid = r.Chance(88);
            if (t == typeof(DateTime) && r.Chance(35))
            {
                // the three plain forms with parts at and around the limits of their ranges
                string date = r.Pick("0000", "0001", "1899", "1900", "2000", "2023", "2024", "9999", "2100", "19x0") + "-" + r.Pick("00", "01", "02", "02", "06", "12", "13", "1", "o1")
                    + "-" + r.Pick("00", "01", "15", "28", "29", "30", "31", "32", "2 ");
                string time = r.Pick("00", "07", "12", "23", "24", "99", "1a") + ":" + r.Pick("00", "30", "59", "60") + ":" + r.Pick("00", "30", "59", "60", "61");
                return r.Pick(date, time, date + "T" + time, date + " " + time, date + "t" + time, date + "T" + time + "Z", " " + date, time + " ", date + "T" + time.Substring(0, 5), date.Replace('-', '/'), time.Replace(':', '.'), date + "T" + time + ".5");
            }
            if (t == typeof(string)) v = Texts[r.Int(Texts.Length)];
            else if (valid && t == typeof(int)) v = r.Pick("42", " 42 ", "+7", "-5", "0", "2147483647", "", "7");
            else if (valid && t == typeof(long)) v = r.Pick("9876543210", "-9223372036854775808", "7", " 8", "", "0");
            else if (valid && t == typeof(decimal)) v = r.Pick("1234.5", "0.0", "-0.001", "", "3.50", "12", "7.25");
            else if (valid && t == typeof(bool)) v = r.Pick("true", "false", "True", "False", "TRUE", "1", "0", "");
            else if (valid && t == typeof(DateTime))
                v = r.Pick("2024-01-15", "2024-01-15T13:45:30", "13:45:30", "2024-01-15 13:45:30", "2024-01-15T13:45", "2024-01-15T13:45:30.123", "2024-01-15T13:45:30Z",
                    "2024-07-01T00:00:00+02:00", "2024-01-15Z", "13:45", "1900-01-01", " 2024-01-15 ", "", "1850-03-01", "2024-02-29T23:59:59");
            else if (t == typeof(int)) v = r.Pick("42", " 42 ", "+7", "-5", "0", "2147483647", "99999999999", "4.0", "", "abc", "1,000", "\u0664\u0662", "0x1F", "-", "1e3");
            else if (t == typeof(long)) v = r.Pick("9876543210", "-9223372036854775808", "7", " 8", "", "x", "9223372036854775808", "1 000");
            else if (t == typeof(decimal)) v = r.Pick("1234.5", "1,234,567.5", "1,5", "1.234,5", "0.0", "-0.001", "1E3", "", "abc", " 3.5 ", "3.50", ".5", "5.", "1 234,5", "\u00a03", "(5)", "$5", "+3.5");
            else if (t == typeof(bool)) v = r.Pick("true", "false", "True", "False", "TRUE", "1", "0", "10", "yes", " true ", "", "01", "tRuE", "False0", "1.0");
            else if (t == typeof(DateTime))
                v = r.Pick("2024-01-15", "2024-01-15T13:45:30", "13:45:30", "2024-01-15 13:45:30", "2024-01-15T13:45", "2024-01-15T13:45:30.123", "2024-01-15T13:45:30Z",
                    "2024-07-01T00:00:00+02:00", "2024-01-15Z", "2024-01-15+01:00", "13:45", "13:45:30.5", "1900-01-01", "1900-01-01T00:00:00Z", "0001-01-01T00:00:00",
                    " 2024-01-15 ", "", "15/01/2024", "15/01/2024 13:45:30", "20240115", "2024-13-01", "abc", "2024-01-15T13:45:30.1234567-05:00", "2024-01-15T24:00:00",
                    "1900-01-01T03:00:00Z", "13.45", "01:45 PM", "121110", "15 January 2024", "2024-01-15T13:45:30.12345678", "0001-01-01T00:00:00+01:00", "9999-12-31T23:59:59Z");
            else v = r.Pick("AQID", "", "x");
            return v;
        }

        private string Escape(string v)
        {
            Rng r = R;
            if (v.IndexOf('\u0001') >= 0 || v.IndexOf('\ud800') >= 0) return "bad";
            if (v.Length > 0 && r.Chance(6) && v.IndexOf("]]>", StringComparison.Ordinal) < 0) return "<![CDATA[" + v + "]]>";
            string e = v.Replace("&", "&amp;").Replace("<", "&lt;");
            if (r.Chance(50) || v.IndexOf("]]>", StringComparison.Ordinal) >= 0) e = e.Replace(">", "&gt;");
            if (r.Chance(3)) e = e + "<!-- c -->";
            if (r.Chance(2)) e = e + "&#65;";
            if (r.Chance(2)) e = "<?pi x?>" + e;
            return e;
        }

        private string EscapeAttribute(string v)
        {
            if (v.IndexOf('\u0001') >= 0 || v.IndexOf('\ud800') >= 0) return "bad";
            return v.Replace("&", "&amp;").Replace("<", "&lt;").Replace("\"", "&quot;");
        }

        private string ElementName(string recordName)
        {
            string n;
            return ElementNames.TryGetValue(recordName, out n) && n.Length > 0 ? n : recordName;
        }

        private static string RecordName(Type recordType, out Type st)
        {
            st = recordType;
            if (typeof(ISimpleRecord).IsAssignableFrom(recordType)) return null;
            foreach (FieldInfo f in recordType.GetFields())
                if (typeof(ISimpleRecord).IsAssignableFrom(f.FieldType)) { st = f.FieldType; return f.Name.Substring(4); }
            return null;
        }

        /// <summary>One record element (or, with wrapper false, only its content, for Sequence mode).</summary>
        public void Record(Type recordType, int depth, string elementName, string extraAttributes)
        {
            Rng r = R;
            Type st;
            string recordName = RecordName(recordType, out st);
            string name = elementName ?? ElementName(recordName);
            if (r.Int(150) == 0) name = r.Pick("Other", name.ToLowerInvariant(), "p:" + name);

            // decide the shape of each attribute first: XML attributes go in the start tag
            StringBuilder start = new StringBuilder("<" + name + (extraAttributes ?? ""));
            StringBuilder body = new StringBuilder();
            StringBuilder outer = Sb;
            Sb = body;
            foreach (FieldInfo f in SsFields(st))
            {
                string attribute = f.Name.Substring(2);
                string tag;
                if (!AttributeNames.TryGetValue(recordName + "." + attribute, out tag) || tag.Length == 0) tag = attribute;
                Type ft = f.FieldType;
                if (r.Chance(ft == typeof(byte[]) ? 92 : 12)) continue;      // the attribute is missing (Binary Data can't be read: KI-02)
                if ((typeof(RecordList).IsAssignableFrom(ft) || typeof(IRecord).IsAssignableFrom(ft)) && r.Int(25) == 0)
                {
                    // a nested record or list given as an XML attribute, or as nothing but a processing instruction
                    if (r.Chance(60)) start.Append(' ').Append(tag).Append("=\"").Append(r.Pick("v", "", " ")).Append('"');
                    else Sb.Append('<').Append(tag).Append("><?").Append(tag).Append(" x?></").Append(tag).Append('>');
                    continue;
                }
                if (typeof(RecordList).IsAssignableFrom(ft))
                {
                    Type item = ft.BaseType.GetGenericArguments()[0];
                    int n = depth > 2 ? 0 : r.Pick(0, 1, 2, 2, 3);
                    int shape = r.Int(10);
                    if (shape < 6)
                    {
                        // items in a wrapper named after the attribute
                        Indent(depth + 1);
                        Sb.Append('<').Append(tag).Append(r.Chance(5) ? " n=\"1\">" : ">");
                        for (int i = 0; i < n; i++) { Indent(depth + 2); Record(item, depth + 2, null, null); }
                        if (n > 0) Indent(depth + 1);
                        Sb.Append("</").Append(tag).Append('>');
                    }
                    else if (shape < 8)
                    {
                        // items directly in the record (Sequence)
                        for (int i = 0; i < n; i++) { Indent(depth + 1); Record(item, depth + 1, null, null); }
                    }
                    else
                    {
                        // repeated elements named after the attribute
                        for (int i = 0; i < n; i++) { Indent(depth + 1); Record(item, depth + 1, tag, null); }
                    }
                }
                else if (typeof(IRecord).IsAssignableFrom(ft))
                {
                    Indent(depth + 1);
                    if (r.Chance(60)) Record(ft, depth + 1, tag, null);         // Sequence: the record's attributes in the element
                    else if (r.Int(30) == 0)
                    {
                        // the record's element replaced by a processing instruction with its name
                        Type inner;
                        Sb.Append('<').Append(tag).Append("><?").Append(ElementName(RecordName(ft, out inner))).Append(" x?></").Append(tag).Append('>');
                    }
                    else
                    {
                        Sb.Append('<').Append(tag).Append('>');                 // Child: the record's element inside
                        Indent(depth + 2);
                        Record(ft, depth + 2, null, null);
                        if (r.Chance(10)) { Indent(depth + 2); Record(ft, depth + 2, null, null); }
                        Indent(depth + 1);
                        Sb.Append("</").Append(tag).Append('>');
                    }
                }
                else
                {
                    string v = ValueText(ft);
                    bool isAttr = AttributePrefix.Length > 0 && tag.StartsWith(AttributePrefix, StringComparison.Ordinal);
                    bool isCont = ContentPrefix.Length > 0 && tag.StartsWith(ContentPrefix, StringComparison.Ordinal);
                    int shape = r.Int(100);
                    if (isCont && shape < 80) { if (r.Chance(50)) Indent(depth + 1); Sb.Append(Escape(v)); }
                    else if ((isAttr && shape < 85) || (!isAttr && shape < 8))
                    {
                        string an = isAttr ? tag.Substring(AttributePrefix.Length) : tag;
                        if (an.Length > 0) start.Append(' ').Append(an).Append("=\"").Append(EscapeAttribute(v)).Append('"');
                    }
                    else
                    {
                        Indent(depth + 1);
                        if (v.Length == 0 && r.Chance(50)) Sb.Append('<').Append(tag).Append(r.Chance(50) ? "/>" : " />");
                        else Sb.Append('<').Append(tag).Append(r.Chance(4) ? " a=\"b\">" : ">").Append(Escape(v)).Append("</").Append(tag).Append('>');
                        if (r.Chance(3)) { Indent(depth + 1); Sb.Append('<').Append(tag).Append(">dup</").Append(tag).Append('>'); }
                    }
                }
                if (r.Chance(3)) { Indent(depth + 1); Sb.Append("<Zzz>q</Zzz>"); }
                if (r.Int(80) == 0) { Indent(depth + 1); Sb.Append("<!-- note -->"); }
            }
            Sb = outer;
            if (body.Length == 0 && r.Chance(50)) Sb.Append(start).Append("/>");
            else
            {
                Sb.Append(start).Append('>').Append(body);
                if (body.Length > 0 && body[body.Length - 1] == '>') Indent(depth);
                Sb.Append("</").Append(name).Append('>');
            }
        }
    }

    // ------------------------------------------------------------------ the two text passes

    private static string CallPrivate(string method, string argument)
    {
        MethodInfo m = typeof(CssXmlRecords).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Static);
        // 2.1 writes without the ExcludeIfNull clean-up (ClearXmlEmptyElements)
        if (m == null) return "NONE " + method + " is not in this build";
        try { return "OK " + Dumper.Literal((string)m.Invoke(null, new object[] { argument })); }
        catch (TargetInvocationException ex) { return Show(ex.InnerException); }
    }

    /// <summary>XML like the writer's (and unlike it), for the ExcludeIfNull clean-up.</summary>
    private sealed class CleanGen
    {
        public Rng R;
        public StringBuilder Sb = new StringBuilder();
        public int Style;           // 0 tabs and CRLF like the writer, 1 nothing, 2 spaces and LF, 3 a mix
        public bool Strict;         // only what the writer itself writes

        private void Layout(int depth)
        {
            int style = Style == 3 ? R.Int(3) : Style;
            if (style == 0) Sb.Append("\r\n").Append('\t', depth);
            else if (style == 2) Sb.Append('\n').Append(' ', depth * 2);
        }

        private string Value(bool attribute)
        {
            Rng r = R;
            string v = Texts[r.Int(Texts.Length)];
            if (r.Chance(10)) v += Texts[r.Int(Texts.Length)];
            if (r.Int(150) == 0) v = r.Pick("a\u0001b", "\ufffe", "\ud800", "x\udc00", "\u0000");
            if (!Strict && r.Int(25) == 0) return r.Pick(v, "&#65;", "&nbsp;", "a&b", "<![CDATA[x]]>", "<!-- c -->", "a > b", "]]>", "&amp", "a<b", "<?pi?>");
            string e = System.Security.SecurityElement.Escape(v);
            return e;
        }

        public void Element(int depth, bool first)
        {
            Rng r = R;
            string name = r.Int(40) == 0 && !Strict ? r.Pick("p:q", "1a", "a b", "\u00e9l", "a:b:c", "") : r.Pick("a", "b", "Order", "Line", "x1", "A_B", "a-b", "a.b", "xmlThing", "X", "Customer", "RecordList");
            if (!first) Layout(depth);
            Sb.Append('<').Append(name);
            int attributes = r.Pick(0, 0, 0, 0, 1, 1, 2, 3);
            string used = "|";
            for (int i = 0; i < attributes; i++)
            {
                string an = r.Int(30) == 0 && !Strict ? r.Pick("xml:space", "xmlns:p", "p:a", "xml:lang", "Id") : r.Pick("Id", "Code", "xmlns", "lang", "a", "b" + i, "c" + i, "xmlns", "d" + i);
                // the same attribute twice is not XML: rare
                if (used.IndexOf("|" + an + "|", StringComparison.Ordinal) >= 0 && r.Int(20) != 0) continue;
                used += an + "|";
                string av = an == "xmlns" && r.Chance(80) ? r.Pick("urn:x", "urn:y", "http://example.com/a?b=1", "u v") : Value(true);
                if (!Strict && r.Int(40) == 0) Sb.Append(r.Pick("  ", " \t", "\n")).Append(an).Append(r.Pick("=\"", " = \"", "='")).Append(av).Append(r.Pick("\"", "\" ", "'"));
                else Sb.Append(' ').Append(an).Append("=\"").Append(av).Append('"');
            }
            if (!Strict && r.Int(40) == 0) { Sb.Append(r.Pick("/>", " />", " >", ">")); if (Sb[Sb.Length - 2] == '/') return; }
            else Sb.Append('>');

            int kind = depth > 4 ? r.Int(5) : r.Int(11);
            if (kind < 3) Sb.Append(Value(false));                                  // a value
            else if (kind == 3) { }                                                 // empty
            else if (kind == 4) Sb.Append(r.Pick(" ", "\r\n", "\t", "\r\n\t", "\u00a0", "  \n"));    // only white space
            else
            {
                int children = r.Pick(1, 1, 2, 2, 3, 4);
                for (int i = 0; i < children; i++)
                {
                    if (r.Int(12) == 0) { Layout(depth + 1); Sb.Append(Value(false)); }   // text between elements
                    Element(depth + 1, false);
                }
                if (r.Int(15) == 0) { Layout(depth + 1); Sb.Append(Value(false)); }
                Layout(depth);
            }
            if (!Strict && r.Int(60) == 0) Sb.Append("</").Append(r.Pick("zz", name + " ", name.ToUpperInvariant())).Append('>');
            else Sb.Append("</").Append(name).Append('>');
        }
    }

    private static string CleanCase(Rng r)
    {
        CleanGen g = new CleanGen();
        g.R = r;
        g.Style = r.Int(4);
        g.Strict = r.Chance(70);
        int top = r.Int(40);
        if (top == 0) g.Sb.Append(r.Pick("", " ", "\r\n", "text", "<?xml version=\"1.0\"?><a>b</a>", "<a>b</a><a>c</a>", "<!-- c --><a>b</a>", "<a>b</a>text", "<a>", "</a>", "<a>b</a>\r\n<a>c</a>\r\n"));
        else
        {
            if (r.Int(20) == 0) g.Sb.Append(r.Pick(" ", "\r\n", "\t"));
            g.Element(0, true);
            if (r.Chance(60)) g.Sb.Append(r.Pick("\r\n", "\n", " ", "\r\n\r\n"));
        }
        string xml = g.Sb.ToString();
        return CallPrivate("ClearXmlEmptyElements", xml) + (verbose ? "\t" + Dumper.Literal(xml) : "");
    }

    private static string StripCase(Rng r)
    {
        StringBuilder sb = new StringBuilder();
        if (r.Chance(30))
        {
            // any text over the characters the two regular expressions look at
            string alphabet = "<<>>\"\"'= \n:/xmlnsxsiaw1_-";
            int n = r.Int(60);
            for (int i = 0; i < n; i++)
                if (r.Int(6) == 0) sb.Append(r.Pick("xmlns", "xsi", "xmlns:a", "xsi:b", " xmlns=\"", "=\"", "\">", "<a ", "xmlns=\"u\"", " xsi:t=\"v\""));
                else sb.Append(alphabet[r.Int(alphabet.Length)]);
        }
        else
        {
            // tags, some of them the same text, with namespace and xsi attributes in several spellings
            string[] declarations = { " xmlns=\"urn:x\"", " xmlns:p=\"urn:p\"", " xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"", " xsi:type=\"t\"", " xsi:nil=\"true\"",
                " xmlns = \"urn:x\"", " xmlns='urn:x'", " xsi=\"1\"", " xmlns=\"a>b\"", " xmlns=\"\"", " Xmlns=\"u\"", " axmlns=\"u\"", " xmlns:=\"u\"", " xmlns:a.b=\"u\"", " xmlns\n=\n\"u\"" };
            string[] others = { " id=\"1\"", " a=\"b\"", " t='x'", " v=\"x>y\"", " q=\"xmlns\"", " e=\"a=b\"", "" };
            int tags = r.Pick(1, 2, 3, 5, 8, 12);
            string[] pool = new string[r.Pick(1, 2, 3)];
            for (int i = 0; i < pool.Length; i++)
            {
                StringBuilder t = new StringBuilder("<").Append(r.Pick("a", "Order", "p:b", "RecordList"));
                int parts = r.Pick(0, 1, 1, 2, 3);
                for (int j = 0; j < parts; j++) t.Append(r.Chance(60) ? declarations[r.Int(declarations.Length)] : others[r.Int(others.Length)]);
                t.Append(r.Pick(">", ">", "/>", " >"));
                pool[i] = t.ToString();
            }
            if (r.Chance(15)) sb.Append("<?xml version=\"1.0\"?>");
            for (int i = 0; i < tags; i++)
            {
                string tag = r.Chance(70) ? pool[r.Int(pool.Length)] : pool[r.Int(pool.Length)].Replace("=\"", "=\"" + i);
                sb.Append(tag).Append(r.Pick("text", "", " xmlns=\"in text\" ", "a > b", "\r\n", "<!-- xmlns=\"c\" -->", "<![CDATA[ xsi=\"d\" ]]>"));
                if (r.Chance(50)) sb.Append("</x>");
            }
        }
        string xml = sb.ToString();
        return CallPrivate("ClearXmlNamespaces", xml) + (verbose ? "\t" + Dumper.Literal(xml) : "");
    }

    /// <summary>A name that is an XML name without a prefix.</summary>
    private static bool Plain(string name)
    {
        if (name.Length == 0 || !(char.IsLetter(name[0]) || name[0] == '_')) return false;
        foreach (char c in name) if (!(char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.')) return false;
        return true;
    }

    private static string ReadCase(Rng r)
    {
        Type type = RecordTypes[r.Int(RecordTypes.Length)];
        List<string> recordNames = new List<string>();
        Dictionary<string, List<string>> attributes = new Dictionary<string, List<string>>(), children = new Dictionary<string, List<string>>();
        Describe(type, recordNames, attributes, children, 0);
        RLRecordXmlConfigRecordList config = Config(r, recordNames, attributes, children);
        RCDefaultXmlConfigRecord defaults = Defaults(r);
        bool ignoreNs = r.Chance(50), bypassRoot = r.Chance(97), bypassComments = r.Chance(30), showXml = r.Chance(50);
        string prefixInput = r.Pick("", "", "Attr_", "X_", "A");

        string xml = null;
        int source = r.Int(10);
        if (source < 3)
        {
            // what the extension itself writes for a generated record or list, with the same configuration
            object record = Fill(NewRecord(type), r, 0, true);
            try
            {
                if (r.Chance(50)) Ext.MssRecordToXml(record, config, defaults, out xml);
                else
                {
                    RecordList list = (RecordList)Activator.CreateInstance(ListTypeOf(type));
                    list.Append((IRecord)record);
                    if (r.Chance(50)) list.Append((IRecord)Fill(NewRecord(type), r, 0, true));
                    Ext.MssRecordListToXml(list, config, defaults, true, out xml);
                }
            }
            catch (Exception) { xml = null; source = 9; }
            // a declaration is only skipped with IgnoreXmlDeclarationAndNS
            if (xml != null && xml.StartsWith("<?xml", StringComparison.Ordinal) && !r.Chance(10)) ignoreNs = true;
            if (xml != null && xml.Length == 0) source = 9;
        }
        if (source >= 3)
        {
            XmlGen g = new XmlGen();
            g.R = r;
            g.Pretty = r.Chance(50);
            g.AttributePrefix = defaults.ssSTDefaultXmlConfig.ssAttributePrefix ?? "";
            if (g.AttributePrefix.Length == 0) g.AttributePrefix = prefixInput;
            g.ContentPrefix = defaults.ssSTDefaultXmlConfig.ssContentPrefix ?? "";
            if ((object)config != null && r.Chance(95))
            {
                // follow the config's names most of the time, so that the configured paths are exercised
                for (int i = 0; i < config.Length; i++)
                {
                    STRecordXmlConfigStructure c = config.Data[i].ssSTRecordXmlConfig;
                    string key = c.ssRecordName ?? "";
                    string last = key.Substring(key.LastIndexOf('/') + 1);
                    if (!string.IsNullOrEmpty(c.ssEffectiveName) && (Plain(c.ssEffectiveName) || r.Chance(12))) g.ElementNames[last] = c.ssEffectiveName;
                    for (int j = 0; j < c.ssAttributesConfig.Length; j++)
                    {
                        STAttributeXmlConfigStructure a = c.ssAttributesConfig.Data[j].ssSTAttributeXmlConfig;
                        if (!string.IsNullOrEmpty(a.ssAttributeName) && (Plain(a.ssAttributeName) || r.Chance(12))) g.AttributeNames[last + "." + a.ssName] = a.ssAttributeName;
                    }
                }
            }
            int n = r.Pick(1, 1, 1, 2, 3, 0);
            bool wrap = n != 1 || r.Chance(40);
            if (ignoreNs ? r.Chance(25) : r.Int(40) == 0) g.Sb.Append(r.Pick("<?xml version=\"1.0\"?>", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"no\"?>\r\n", "<?xml version='1.0'?>\n"));
            if (bypassComments ? r.Chance(15) : r.Int(60) == 0) g.Sb.Append("<!-- top -->");
            if (r.Chance(2)) g.Sb.Append("<!DOCTYPE RecordList [<!ENTITY e \"ent\">]>");
            string ns = r.Chance(25) ? r.Pick(" xmlns=\"urn:x\"", " xmlns:p=\"urn:p\"", " xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:noNamespaceSchemaLocation=\"a.xsd\"",
                " xmlns = \"urn:x\"", " xmlns='urn:x'", " xmlns=\"urn:x\" xmlns:q=\"urn:q\"", " xml:space=\"preserve\"", " xsi=\"1\"", " id=\"a>b\" xmlns=\"urn:x\"") : null;
            if (wrap)
            {
                string rootName = r.Chance(96) ? "RecordList" : "Items";
                g.Sb.Append('<').Append(rootName).Append(ns).Append('>');
                for (int i = 0; i < n; i++) g.Record(type, 1, null, r.Chance(10) ? " xmlns=\"urn:i\"" : null);
                if (bypassComments ? r.Chance(10) : r.Int(100) == 0) g.Sb.Append("<!-- end -->");
                g.Sb.Append("</").Append(rootName).Append('>');
            }
            else g.Record(type, 0, null, ns);
            xml = g.Sb.ToString();
            if (r.Int(60) == 0) xml = xml.Substring(0, xml.Length / 2);       // not well formed
            if (r.Int(300) == 0) xml = null;
            if (r.Int(300) == 0) xml = "";
        }

        RecordList target = (RecordList)Activator.CreateInstance(ListTypeOf(type));
        if (r.Chance(10)) target.Append((IRecord)Fill(NewRecord(type), r, 1, true));
        object targetObject = r.Int(300) == 0 ? null : (object)target;

        string outcome;
        try
        {
            Ext.MssXmlToRecordList(xml, targetObject, config, ignoreNs, prefixInput, defaults, bypassRoot, bypassComments, showXml);
            outcome = "OK";
        }
        catch (Exception ex) { outcome = Show(ex); }
        string dump = Dumper.Dump(target);
        return type.Name + " ns=" + ignoreNs + " root=" + bypassRoot + " comments=" + bypassComments + " prefix=" + prefixInput
            + "\t" + outcome + "\t" + Dumper.Hash(dump).Substring(0, 16) + " cfg " + Dumper.Hash(Dumper.Dump(config)).Substring(0, 8)
            + (verbose ? "\t" + Dumper.Literal(xml) + "\t" + dump : "");
    }
}
