// Benchmark for the XmlRecords extension. Every workload goes through the public Mss* actions of
// CssXmlRecords, the entry points the OutSystems platform calls (records and lists passed as object).
// See tests/bench/README.md. C# 5, like the tests.
//
//   Bench.exe [--list] [--filter text] [--label name] [--out results.tsv] [--dump dir]
//             [--warmup ms] [--budget ms] [--min n] [--max n] [--timeout seconds] [--loop seconds] [--cold]

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.NssXmlRecords;
using XmlRecordsBenchTypes;

/// <summary>Deterministic sample data: the same records on every run and every runtime.</summary>
public static class BenchData
{
    private static readonly string[] Statuses = { "New", "Paid", "Shipped", "Cancelled" };
    private static readonly string[] Cities = { "Lisboa", "Porto", "São Paulo", "Braga", "Faro" };
    private static readonly string[] Products =
    {
        "Organic whole milk 1L", "Dark chocolate 70% cocoa", "Olive oil extra virgin 750ml", "Bread & butter pudding",
        "Sparkling water <natural>", "Coffee beans \"Arabica\" 1kg", "Laundry detergent 40 washes", "Men's cotton T-shirt L"
    };

    public static RCBenchOrderRecord Order(int i, int lines)
    {
        RCBenchOrderRecord o = new RCBenchOrderRecord(null);
        DateTime day = new DateTime(2024, 1, 1).AddDays(i % 365);
        o.ssSTBenchOrder.ssAttr_Id = 1000000L + i;
        o.ssSTBenchOrder.ssNumber = "ORD-2024-" + i.ToString("D6", CultureInfo.InvariantCulture);
        o.ssSTBenchOrder.ssStatus = Statuses[i % Statuses.Length];
        o.ssSTBenchOrder.ssOrderDate = day;
        o.ssSTBenchOrder.ssCreatedOn = day.AddHours(8 + i % 10).AddMinutes(i % 60).AddSeconds((i * 7) % 60);
        o.ssSTBenchOrder.ssCurrency = "EUR";
        o.ssSTBenchOrder.ssIsPaid = i % 3 != 0;
        // three orders in four have no note: an empty element, left out by ExcludeIfNull
        o.ssSTBenchOrder.ssNotes = i % 4 == 0 ? "Fragile & urgent <handle with care>, \"gift\" - it's for no. " + i : "";

        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssAttr_Code = "C" + (i % 500).ToString("D5", CultureInfo.InvariantCulture);
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssName = i % 5 == 0 ? "Silva & Filhos, Lda." : "Customer " + (i % 500);
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssEmail = "customer" + (i % 500) + "@example.com";
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssPhone = i % 2 == 0 ? "+351 21 000 " + (1000 + i % 9000) : "";
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssTaxNumber = (500000000 + i % 500).ToString(CultureInfo.InvariantCulture);
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssIsCompany = i % 5 == 0;
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssAddress.ssSTBenchAddress.ssStreet = "Rua da Sé, " + (1 + i % 200) + " – 3º Esq.";
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssAddress.ssSTBenchAddress.ssCity = Cities[i % Cities.Length];
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssAddress.ssSTBenchAddress.ssPostalCode = (1000 + i % 8000) + "-" + (100 + i % 900);
        o.ssSTBenchOrder.ssCustomer.ssSTBenchCustomer.ssAddress.ssSTBenchAddress.ssCountry = "PT";

        decimal total = 0M;
        for (int j = 0; j < lines; j++)
        {
            RCBenchOrderLineRecord l = new RCBenchOrderLineRecord(null);
            int quantity = 1 + (i + j) % 9;
            decimal price = (199 + ((i * 31 + j * 17) % 9800)) / 100M;
            decimal discount = j % 7 == 3 ? 5.00M : 0.00M;
            l.ssSTBenchOrderLine.ssAttr_LineNo = j + 1;
            l.ssSTBenchOrderLine.ssSku = "SKU-" + ((i * 31 + j * 7) % 10000).ToString("D5", CultureInfo.InvariantCulture);
            l.ssSTBenchOrderLine.ssDescription = Products[(i + j) % Products.Length];
            l.ssSTBenchOrderLine.ssQuantity = quantity;
            l.ssSTBenchOrderLine.ssUnitPrice = price;
            l.ssSTBenchOrderLine.ssDiscount = discount;
            l.ssSTBenchOrderLine.ssTotal = quantity * price - discount;
            // one line in five has no delivery date (the null date, written empty)
            l.ssSTBenchOrderLine.ssDeliveryDate = j % 5 == 4 ? new DateTime(1900, 1, 1) : day.AddDays(1 + j % 14);
            l.ssSTBenchOrderLine.ssIsGift = j % 10 == 0;
            l.ssSTBenchOrderLine.ssNotes = j % 6 == 5 ? "Leave at the door" : "";
            total += l.ssSTBenchOrderLine.ssTotal;
            o.ssSTBenchOrder.ssLines.Append(l);
        }
        o.ssSTBenchOrder.ssTotal = total;
        return o;
    }

    public static RLBenchOrderRecordList Orders(int count, int lines)
    {
        RLBenchOrderRecordList list = new RLBenchOrderRecordList();
        for (int i = 0; i < count; i++) list.Append(Order(i, lines));
        return list;
    }

    public static RCBenchEventRecord Event(int i)
    {
        RCBenchEventRecord e = new RCBenchEventRecord(null);
        DateTime day = new DateTime(2020, 1, 1).AddDays(i % 2000);
        DateTime none = new DateTime(1900, 1, 1);
        e.ssSTBenchEvent.ssAttr_Id = i;
        e.ssSTBenchEvent.ssName = "Event " + i;
        e.ssSTBenchEvent.ssDay1 = day;
        e.ssSTBenchEvent.ssDay2 = day.AddDays(7);
        e.ssSTBenchEvent.ssDay3 = i % 3 == 0 ? none : day.AddMonths(1);
        e.ssSTBenchEvent.ssDay4 = new DateTime(1850 + i % 100, 1 + i % 12, 1 + i % 28);
        e.ssSTBenchEvent.ssTime1 = none.AddHours(i % 24).AddMinutes(i % 60).AddSeconds(i % 60);
        e.ssSTBenchEvent.ssTime2 = none.AddHours(9).AddMinutes(30);
        e.ssSTBenchEvent.ssTime3 = i % 4 == 0 ? none : none.AddHours(23).AddMinutes(59).AddSeconds(59);
        e.ssSTBenchEvent.ssStamp1 = day.AddHours(13).AddMinutes(45).AddSeconds(30);
        e.ssSTBenchEvent.ssStamp2 = day.AddDays(1).AddHours(i % 24).AddSeconds(1);
        e.ssSTBenchEvent.ssStamp3 = i % 5 == 0 ? none : day.AddHours(1).AddMinutes(1).AddSeconds(1);
        e.ssSTBenchEvent.ssStamp4 = day.AddYears(1).AddHours(18).AddMinutes(5);
        e.ssSTBenchEvent.ssStamp5 = day.AddMonths(-3).AddHours(6).AddSeconds(59);
        return e;
    }

    public static RLBenchEventRecordList Events(int count)
    {
        RLBenchEventRecordList list = new RLBenchEventRecordList();
        for (int i = 0; i < count; i++) list.Append(Event(i));
        return list;
    }
}

/// <summary>The configurations the workloads use.</summary>
public static class BenchConfig
{
    /// <summary>DefaultConfig as an app passes it when the input is left empty (ExcludeIfNull True,
    /// Indentation True, RecordListMode "C", RecordMode "S", prefixes Attr_ / Cont_, no declaration).</summary>
    public static RCDefaultXmlConfigRecord Defaults()
    {
        return new RCDefaultXmlConfigRecord(null);
    }

    /// <summary>The defaults with ExcludeIfNull False: the serializer's own text, no clean-up pass.</summary>
    public static RCDefaultXmlConfigRecord Raw()
    {
        RCDefaultXmlConfigRecord c = Defaults();
        c.ssSTDefaultXmlConfig.ssExcludeIfNull = false;
        return c;
    }

    /// <summary>The defaults plus an XML declaration, as an integration that sends the XML out would set.</summary>
    public static RCDefaultXmlConfigRecord TypicalDefaults()
    {
        RCDefaultXmlConfigRecord c = Defaults();
        c.ssSTDefaultXmlConfig.ssXmlDeclaration.ssSTXmlDeclaration.ssAddDeclaration = true;
        return c;
    }

    public static RLRecordXmlConfigRecordList None()
    {
        return new RLRecordXmlConfigRecordList();
    }

    private static RCAttributeXmlConfigRecord Attr(string name, string attributeName)
    {
        RCAttributeXmlConfigRecord a = new RCAttributeXmlConfigRecord(null);
        a.ssSTAttributeXmlConfig.ssName = name;
        a.ssSTAttributeXmlConfig.ssAttributeName = attributeName ?? "";
        return a;
    }

    private static RCRecordXmlConfigRecord Record(string recordName, string effectiveName, string ns, params RCAttributeXmlConfigRecord[] attributes)
    {
        RCRecordXmlConfigRecord r = new RCRecordXmlConfigRecord(null);
        r.ssSTRecordXmlConfig.ssRecordName = recordName;
        r.ssSTRecordXmlConfig.ssEffectiveName = effectiveName ?? "";
        r.ssSTRecordXmlConfig.ssNamespace = ns ?? "";
        foreach (RCAttributeXmlConfigRecord a in attributes) r.ssSTRecordXmlConfig.ssAttributesConfig.Append(a);
        return r;
    }

    /// <summary>
    /// A typical XmlConfig: element renames (EffectiveName), a default namespace on the order, attribute
    /// renames, one attribute turned into an XML attribute by renaming it with the Attr_ prefix, a
    /// NullableValue, and a nested record written in Child mode. The structures' own Attr_ attributes
    /// (Order.Id, Customer.Code, Line.LineNo) are XML attributes through the default AttributePrefix.
    /// </summary>
    public static RLRecordXmlConfigRecordList Typical()
    {
        RCAttributeXmlConfigRecord discount = Attr("Discount", "");
        discount.ssSTAttributeXmlConfig.ssNullableValue = "0.00";
        RCAttributeXmlConfigRecord address = Attr("Address", "PostalAddress");
        address.ssSTAttributeXmlConfig.ssRecordMode = "C";

        RLRecordXmlConfigRecordList list = new RLRecordXmlConfigRecordList();
        list.Append(Record("BenchOrder", "Order", "urn:example:orders:v1",
            Attr("Number", "OrderNumber"), Attr("CreatedOn", "Created"), Attr("Lines", "OrderLines")));
        list.Append(Record("BenchOrderLine", "Line", null,
            Attr("Sku", "Attr_Sku"), Attr("UnitPrice", "Price"), discount));
        list.Append(Record("BenchCustomer", null, null,
            Attr("TaxNumber", "VAT"), address));
        list.Append(Record("BenchAddress", "Address", null));
        list.Append(Record("BenchEvent", "Event", "urn:example:events:v1",
            Attr("Name", "Title"), Attr("Stamp1", "Start"), Attr("Stamp2", "End")));
        return list;
    }
}

public sealed class Workload
{
    public string Name;
    public string What;
    /// <summary>Calls per timed sample; the sample time is divided by it.</summary>
    public int Batch = 1;
    /// <summary>Builds the inputs once (not timed).</summary>
    public Action Prepare;
    /// <summary>Runs before every timed sample (not timed), e.g. a new empty list to fill.</summary>
    public Action Before;
    /// <summary>The call that is measured.</summary>
    public Action Run;
    /// <summary>The result of the last Run as text (the XML written, or a dump of the list read).</summary>
    public Func<string> Result;
    /// <summary>What the last Run left in its inputs (the iteration state of the lists passed in).</summary>
    public Func<string> State;
}

public static class Bench
{
    private static readonly CssXmlRecords Ext = new CssXmlRecords();

    // XmlToRecordList inputs as an app leaves them: IgnoreXmlDeclarationAndNS True, AttributePrefix "",
    // BypassRootRecordListNode True, BypassComments False, ShowXmlInLogs False (its default from 2.3.0)
    private static void Read(string xml, object list, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults, bool ignoreNs)
    {
        Ext.MssXmlToRecordList(xml, list, config, ignoreNs, "", defaults, true, false, false);
    }

    private static string ListToXml(object list, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults, bool root)
    {
        string xml;
        Ext.MssRecordListToXml(list, config, defaults, root, out xml);
        return xml;
    }

    private static string ToXml(object record, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults)
    {
        string xml;
        Ext.MssRecordToXml(record, config, defaults, out xml);
        return xml;
    }

    private enum Cfg { Default, Raw, Typical }

    private static RLRecordXmlConfigRecordList ConfigOf(Cfg c) { return c == Cfg.Typical ? BenchConfig.Typical() : BenchConfig.None(); }

    private static RCDefaultXmlConfigRecord DefaultsOf(Cfg c)
    {
        return c == Cfg.Typical ? BenchConfig.TypicalDefaults() : c == Cfg.Raw ? BenchConfig.Raw() : BenchConfig.Defaults();
    }

    private static string Tag(Cfg c) { return c == Cfg.Typical ? "typical" : c == Cfg.Raw ? "raw" : "default"; }

    private static string Describe(Cfg c)
    {
        return c == Cfg.Typical ? "typical XmlConfig (renames, namespace, Attr_) + XML declaration, platform DefaultConfig"
            : c == Cfg.Raw ? "no XmlConfig, DefaultConfig with ExcludeIfNull False"
            : "no XmlConfig, platform DefaultConfig (ExcludeIfNull True)";
    }

    // ------------------------------------------------------------------ workloads

    private static Workload WriteOrder(Cfg c)
    {
        RCBenchOrderRecord order = default(RCBenchOrderRecord);
        RLRecordXmlConfigRecordList config = null;
        RCDefaultXmlConfigRecord defaults = default(RCDefaultXmlConfigRecord);
        string xml = null;
        Workload w = new Workload();
        w.Name = "RecordToXml.order20." + Tag(c);
        w.What = "RecordToXml, one order (header + customer + address + 20 lines); " + Describe(c);
        w.Batch = 20;
        w.Prepare = delegate { order = BenchData.Order(42, 20); config = ConfigOf(c); defaults = DefaultsOf(c); };
        w.Run = delegate { xml = ToXml(order, config, defaults); };
        w.Result = delegate { return xml; };
        w.State = delegate { return "Lines " + ListState(order.ssSTBenchOrder.ssLines); };
        return w;
    }

    private static Workload WriteOrders(int count, Cfg c)
    {
        RLBenchOrderRecordList orders = null;
        RLRecordXmlConfigRecordList config = null;
        RCDefaultXmlConfigRecord defaults = default(RCDefaultXmlConfigRecord);
        string xml = null;
        // with ExcludeIfNull True a list of two or more records needs AddRootNode (see KI-01)
        bool root = c != Cfg.Raw;
        Workload w = new Workload();
        w.Name = "RecordListToXml." + Count(count) + "." + Tag(c);
        w.What = "RecordListToXml, " + count + " orders of 20 lines, AddRootNode " + (root ? "True" : "False") + "; " + Describe(c);
        w.Prepare = delegate { orders = BenchData.Orders(count, 20); config = ConfigOf(c); defaults = DefaultsOf(c); };
        w.Run = delegate { xml = ListToXml(orders, config, defaults, root); };
        w.Result = delegate { return xml; };
        w.State = delegate { return ListState(orders) + " first.Lines " + ListState(orders[0].ssSTBenchOrder.ssLines); };
        return w;
    }

    private static Workload ReadOrders(int count, Cfg c, bool ignoreNs)
    {
        string xml = null;
        RLBenchOrderRecordList target = null;
        RLRecordXmlConfigRecordList config = null;
        RCDefaultXmlConfigRecord defaults = default(RCDefaultXmlConfigRecord);
        Workload w = new Workload();
        w.Name = "XmlToRecordList." + (count == 1 ? "order20" : Count(count)) + "." + Tag(c) + (ignoreNs ? "" : ".keepNS");
        w.What = "XmlToRecordList, the XML written by RecordListToXml." + Count(count) + "." + Tag(c)
            + " (AddRootNode True), IgnoreXmlDeclarationAndNS " + (ignoreNs ? "True (the input's default)" : "False") + "; " + Describe(c);
        w.Batch = count == 1 ? 20 : 1;
        w.Prepare = delegate
        {
            config = ConfigOf(c);
            defaults = DefaultsOf(c);
            xml = ListToXml(BenchData.Orders(count, 20), config, defaults, true);
        };
        w.Before = delegate { target = new RLBenchOrderRecordList(); };
        w.Run = delegate
        {
            // a batch reads into a new list each time, like separate calls of the action
            if (w.Batch > 1) target = new RLBenchOrderRecordList();
            Read(xml, target, config, defaults, ignoreNs);
        };
        w.Result = delegate { return Dumper.Dump(target); };
        w.State = delegate { return ListState(target); };
        return w;
    }

    private static Workload WriteEvent()
    {
        RCBenchEventRecord ev = default(RCBenchEventRecord);
        RLRecordXmlConfigRecordList config = null;
        RCDefaultXmlConfigRecord defaults = default(RCDefaultXmlConfigRecord);
        string xml = null;
        Workload w = new Workload();
        w.Name = "RecordToXml.event.default";
        w.What = "RecordToXml, one date-heavy record (12 Date / Time / Date Time attributes); " + Describe(Cfg.Default);
        w.Batch = 200;
        w.Prepare = delegate { ev = BenchData.Event(7); config = BenchConfig.None(); defaults = BenchConfig.Defaults(); };
        w.Run = delegate { xml = ToXml(ev, config, defaults); };
        w.Result = delegate { return xml; };
        w.State = delegate { return ""; };
        return w;
    }

    private static Workload WriteEvents(int count, Cfg c)
    {
        RLBenchEventRecordList events = null;
        RLRecordXmlConfigRecordList config = null;
        RCDefaultXmlConfigRecord defaults = default(RCDefaultXmlConfigRecord);
        string xml = null;
        bool root = c != Cfg.Raw;
        Workload w = new Workload();
        w.Name = "RecordListToXml.events" + Count(count) + "." + Tag(c);
        w.What = "RecordListToXml, " + count + " date-heavy records, AddRootNode " + (root ? "True" : "False") + "; " + Describe(c);
        w.Prepare = delegate { events = BenchData.Events(count); config = ConfigOf(c); defaults = DefaultsOf(c); };
        w.Run = delegate { xml = ListToXml(events, config, defaults, root); };
        w.Result = delegate { return xml; };
        w.State = delegate { return ListState(events); };
        return w;
    }

    private static Workload ReadEvents(int count, Cfg c)
    {
        string xml = null;
        RLBenchEventRecordList target = null;
        RLRecordXmlConfigRecordList config = null;
        RCDefaultXmlConfigRecord defaults = default(RCDefaultXmlConfigRecord);
        Workload w = new Workload();
        w.Name = "XmlToRecordList.events" + Count(count) + "." + Tag(c);
        w.What = "XmlToRecordList, the XML written by RecordListToXml.events" + Count(count) + "." + Tag(c)
            + " (AddRootNode True), IgnoreXmlDeclarationAndNS True; " + Describe(c);
        w.Prepare = delegate
        {
            config = ConfigOf(c);
            defaults = DefaultsOf(c);
            xml = ListToXml(BenchData.Events(count), config, defaults, true);
        };
        w.Before = delegate { target = new RLBenchEventRecordList(); };
        w.Run = delegate { Read(xml, target, config, defaults, true); };
        w.Result = delegate { return Dumper.Dump(target); };
        w.State = delegate { return ListState(target); };
        return w;
    }

    private static string Count(int n) { return n >= 1000 && n % 1000 == 0 ? (n / 1000) + "k" : n.ToString(CultureInfo.InvariantCulture); }

    private static string ListState(IOSList l)
    {
        return "len=" + l.Length + " row=" + l.CurrentRowNumber + " bof=" + l.Bof + " eof=" + l.Eof + " empty=" + l.Empty + " iter=" + l.Iterating;
    }

    public static List<Workload> All()
    {
        List<Workload> all = new List<Workload>();
        all.Add(WriteOrder(Cfg.Default));
        all.Add(WriteOrder(Cfg.Raw));
        all.Add(WriteOrder(Cfg.Typical));
        all.Add(WriteOrders(1000, Cfg.Default));
        all.Add(WriteOrders(1000, Cfg.Raw));
        all.Add(WriteOrders(1000, Cfg.Typical));
        all.Add(WriteOrders(10000, Cfg.Default));
        all.Add(WriteOrders(10000, Cfg.Raw));
        all.Add(WriteOrders(10000, Cfg.Typical));
        all.Add(ReadOrders(1, Cfg.Default, true));
        all.Add(ReadOrders(1, Cfg.Typical, true));
        all.Add(ReadOrders(1000, Cfg.Default, true));
        all.Add(ReadOrders(1000, Cfg.Default, false));
        all.Add(ReadOrders(1000, Cfg.Typical, true));
        all.Add(ReadOrders(10000, Cfg.Default, true));
        all.Add(ReadOrders(10000, Cfg.Typical, true));
        all.Add(WriteEvent());
        all.Add(WriteEvents(5000, Cfg.Default));
        all.Add(WriteEvents(5000, Cfg.Typical));
        all.Add(ReadEvents(5000, Cfg.Default));
        all.Add(ReadEvents(5000, Cfg.Typical));
        return all;
    }

    // ------------------------------------------------------------------ measuring

    private sealed class Options
    {
        public string Filter;
        public string Label = "run";
        public string Out;
        public string Dump;
        public int WarmupMs = 1500;
        public int BudgetMs = 4000;
        public int Min = 5;
        public int Max = 400;
        public int LoopSeconds;
        public int TimeoutSeconds;
        public bool List;
        public bool Cold;
    }

    public static int Main(string[] args)
    {
        // like the tests: results must not depend on the machine's culture
        Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
        Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");

        Options o = new Options();
        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            if (a == "--list") o.List = true;
            else if (a == "--filter") o.Filter = args[++i];
            else if (a == "--label") o.Label = args[++i];
            else if (a == "--out") o.Out = args[++i];
            else if (a == "--dump") o.Dump = args[++i];
            else if (a == "--warmup") o.WarmupMs = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (a == "--budget") o.BudgetMs = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (a == "--min") o.Min = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (a == "--max") o.Max = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (a == "--loop") o.LoopSeconds = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (a == "--timeout") o.TimeoutSeconds = int.Parse(args[++i], CultureInfo.InvariantCulture);
            else if (a == "--cold") o.Cold = true;
            else { Console.Error.WriteLine("unknown argument " + a); return 2; }
        }

        List<Workload> selected = new List<Workload>();
        foreach (Workload w in All())
            if (o.Filter == null || w.Name.IndexOf(o.Filter, StringComparison.OrdinalIgnoreCase) >= 0 || MatchesExactly(o.Filter, w.Name))
                selected.Add(w);
        // an exact name wins over the names that merely contain it (order20.default vs order20.default.x)
        foreach (Workload w in selected)
            if (o.Filter != null && string.Equals(w.Name, o.Filter, StringComparison.OrdinalIgnoreCase)) { selected = new List<Workload>(); selected.Add(w); break; }

        if (o.List)
        {
            foreach (Workload w in selected) Console.WriteLine(w.Name + "\t" + w.What);
            return 0;
        }

        Console.Error.WriteLine("# runtime: " + RuntimeName() + "; " + (Environment.Is64BitProcess ? "64-bit" : "32-bit")
            + "; processors: " + Environment.ProcessorCount + "; server GC: " + System.Runtime.GCSettings.IsServerGC
            + "; GC generations: " + (GC.MaxGeneration + 1) + "; stopwatch high resolution: " + Stopwatch.IsHighResolution);

        foreach (Workload w in selected)
        {
            if (o.LoopSeconds > 0) { Loop(w, o.LoopSeconds); continue; }
            if (o.Cold) { Console.WriteLine(Cold(w, o)); continue; }
            Watchdog(w, o);
            string line = Measure(w, o);
            current = null;
            Console.WriteLine(line);
            if (o.Out != null) File.AppendAllText(o.Out, line + "\n");
        }
        return 0;
    }

    private static volatile Workload current;

    /// <summary>A workload that runs longer than --timeout is reported as DNF and the process ends:
    /// a call of the action can't be stopped from outside.</summary>
    private static void Watchdog(Workload w, Options o)
    {
        current = w;
        if (o.TimeoutSeconds <= 0) return;
        Thread t = new Thread(delegate()
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (current == w && sw.Elapsed.TotalSeconds < o.TimeoutSeconds) Thread.Sleep(200);
            if (current != w) return;
            string line = o.Label + "\t" + w.Name + "\tDNF: no result after " + o.TimeoutSeconds + " s (prepare + warm-up + samples)";
            Console.WriteLine(line);
            if (o.Out != null) File.AppendAllText(o.Out, line + "\n");
            Environment.Exit(3);
        });
        t.IsBackground = true;
        t.Start();
    }

    private static bool MatchesExactly(string filter, string name) { return string.Equals(filter, name, StringComparison.OrdinalIgnoreCase); }

    public static string RuntimeName()
    {
        Type mono = Type.GetType("Mono.Runtime");
        if (mono != null)
        {
            System.Reflection.MethodInfo m = mono.GetMethod("GetDisplayName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return "Mono " + (m == null ? "" : (string)m.Invoke(null, null)) + " (CLR " + Environment.Version + ")";
        }
        return ".NET CLR " + Environment.Version;
    }

    /// <summary>Runs the workload for a fixed time without measuring: what the profiler attaches to.</summary>
    private static void Loop(Workload w, int seconds)
    {
        w.Prepare();
        Stopwatch sw = Stopwatch.StartNew();
        int n = 0;
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            if (w.Before != null) w.Before();
            for (int k = 0; k < w.Batch; k++) w.Run();
            n += w.Batch;
        }
        Console.Error.WriteLine("# " + w.Name + ": " + n + " calls in " + sw.Elapsed.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture) + " s");
    }

    /// <summary>The first calls of the action in this process (nothing compiled or cached yet), one by
    /// one: what a request pays after the application starts. Run one workload per process.</summary>
    private static string Cold(Workload w, Options o)
    {
        w.Prepare();
        StringBuilder line = new StringBuilder(o.Label + "\t" + w.Name + "\tcold calls (ms):");
        for (int call = 1; call <= 5; call++)
        {
            if (w.Before != null) w.Before();
            long t0 = Stopwatch.GetTimestamp();
            w.Run();
            long t1 = Stopwatch.GetTimestamp();
            line.Append('\t').Append(((t1 - t0) * 1000.0 / Stopwatch.Frequency).ToString("F3", CultureInfo.InvariantCulture));
        }
        return line.ToString();
    }

    public const string Header = "label\tworkload\tsamples\tbatch\tmedian_ms\tp95_ms\tmin_ms\tmean_ms\talloc_bytes\tgc0\tgc1\tgc2\tresult_chars\tresult_sha256\tstate";

    private static string Measure(Workload w, Options o)
    {
        w.Prepare();

        // warm-up: JIT, caches, the heap at its working size
        Stopwatch warm = Stopwatch.StartNew();
        int warmed = 0;
        do
        {
            if (w.Before != null) w.Before();
            for (int k = 0; k < w.Batch; k++) w.Run();
            warmed++;
        } while (warm.ElapsedMilliseconds < o.WarmupMs && warmed < o.Max);

        List<double> samples = new List<double>();
        long allocated = 0;
        int gc0 = 0, gc1 = 0, gc2 = 0;
        int maxGen = GC.MaxGeneration;
        Stopwatch total = Stopwatch.StartNew();
        while ((samples.Count < o.Min || total.ElapsedMilliseconds < o.BudgetMs) && samples.Count < o.Max)
        {
            if (w.Before != null) w.Before();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            int c0 = GC.CollectionCount(0), c1 = GC.CollectionCount(Math.Min(1, maxGen)), c2 = maxGen >= 2 ? GC.CollectionCount(2) : 0;
            long a0 = GC.GetAllocatedBytesForCurrentThread();
            long t0 = Stopwatch.GetTimestamp();
            for (int k = 0; k < w.Batch; k++) w.Run();
            long t1 = Stopwatch.GetTimestamp();
            long a1 = GC.GetAllocatedBytesForCurrentThread();
            gc0 += GC.CollectionCount(0) - c0;
            gc1 += GC.CollectionCount(Math.Min(1, maxGen)) - c1;
            gc2 += (maxGen >= 2 ? GC.CollectionCount(2) : 0) - c2;
            allocated += a1 - a0;
            samples.Add((t1 - t0) * 1000.0 / Stopwatch.Frequency / w.Batch);
        }

        samples.Sort();
        int n = samples.Count;
        double median = n % 2 == 1 ? samples[n / 2] : (samples[n / 2 - 1] + samples[n / 2]) / 2;
        double p95 = samples[Math.Min(n - 1, (int)Math.Ceiling(0.95 * n) - 1)];
        double mean = 0;
        foreach (double s in samples) mean += s;
        mean /= n;
        double calls = (double)n * w.Batch;

        string result = w.Result();
        if (o.Dump != null)
        {
            Directory.CreateDirectory(o.Dump);
            File.WriteAllText(Path.Combine(o.Dump, w.Name + ".txt"), result, new UTF8Encoding(false));
        }

        return string.Join("\t", new string[]
        {
            o.Label, w.Name, n.ToString(CultureInfo.InvariantCulture), w.Batch.ToString(CultureInfo.InvariantCulture),
            F(median), F(p95), F(samples[0]), F(mean),
            (allocated / calls).ToString("F0", CultureInfo.InvariantCulture),
            (gc0 / calls).ToString("F3", CultureInfo.InvariantCulture),
            (gc1 / calls).ToString("F3", CultureInfo.InvariantCulture),
            (gc2 / calls).ToString("F3", CultureInfo.InvariantCulture),
            result.Length.ToString(CultureInfo.InvariantCulture), Dumper.Hash(result).Substring(0, 16), w.State()
        });
    }

    private static string F(double ms)
    {
        return ms.ToString(ms >= 100 ? "F1" : ms >= 1 ? "F3" : "F5", CultureInfo.InvariantCulture);
    }
}
