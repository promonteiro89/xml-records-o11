// DefaultConfig AllStructures (2.2, FEAT-07, fixes KI-08): a record with two or more structures or entities,
// such as an aggregate's record that joins two sources (RCOrderCustomerRecord: ssSTOrder and ssSTCustomer),
// is written and read as one element named after the record (<OrderCustomer>) that holds one element per
// structure, each written as that structure alone would be. With AllStructures False (the default) such a
// record writes and reads its first structure only, as in 2.1. The published DLL has no AllStructures, so
// the wrapper checks are registered under KI-08. C# 5.

using System;
using OutSystems.NssXmlRecords;
using XmlRecordsTestTypes;

public static class AllStructuresTests
{
    public static void Run()
    {
        Writing();
        WritingConfig();
        WritingExcludeIfNull();
        Unaffected();
        Reading();
        ReadingConfigAndNames();
    }

    // ------------------------------------------------------------------ data

    private static RCDefaultXmlConfigRecord On(RCDefaultXmlConfigRecord c) { return XR.AllStructures(c, true); }

    /// <summary>Order 7 "N1" (customer C9 Ann, lines P and Q) joined with customer Z1 Zed.</summary>
    private static RCOrderCustomerRecord OC()
    {
        RCOrderCustomerRecord oc = new RCOrderCustomerRecord(null);
        oc.ssSTOrder = TD.Order().ssSTOrder;
        oc.ssSTCustomer.ssAttr_Code = "Z1";
        oc.ssSTCustomer.ssName = "Zed";
        return oc;
    }

    /// <summary>Order 8 "N2" only: no nested customer, no lines.</summary>
    private static RCOrderCustomerRecord SmallOC(string customer)
    {
        RCOrderCustomerRecord oc = new RCOrderCustomerRecord(null);
        oc.ssSTOrder.ssAttr_Id = 8;
        oc.ssSTOrder.ssNumber = "N2";
        oc.ssSTCustomer.ssName = customer;
        return oc;
    }

    /// <summary>Invoice 3 "F-3" of 2024-02-29 joined with product 5 "Pen" (two entities).</summary>
    private static RCInvoiceProductRecord IP()
    {
        RCInvoiceProductRecord ip = new RCInvoiceProductRecord(null);
        ip.ssENInvoice.ssId = 3;
        ip.ssENInvoice.ssRef = "F-3";
        ip.ssENInvoice.ssIssuedOn = XR.D(2024, 2, 29);
        ip.ssENProduct.ssId = 5;
        ip.ssENProduct.ssName = "Pen";
        return ip;
    }

    private static string Show(RCOrderCustomerRecord r)
    {
        return "{" + TD.Show(r.ssSTOrder) + "}+{" + r.ssSTCustomer.ssAttr_Code + "|" + r.ssSTCustomer.ssName + "}";
    }

    private static string Show(RLOrderCustomerRecordList l)
    {
        string s = l.Length + ":";
        for (int i = 0; i < l.Length; i++) s += Show(l[i]);
        return s;
    }

    private static string Show(RLInvoiceProductRecordList l)
    {
        string s = l.Length + ":";
        for (int i = 0; i < l.Length; i++)
        {
            ENInvoiceEntityRecord inv = l[i].ssENInvoice;
            ENProductEntity p = l[i].ssENProduct;
            s += "{" + inv.ssId + "|" + inv.ssRef + "|" + inv.ssIssuedOn.ToString("yyyy-MM-dd") + "}+{" + p.ssId + "|" + p.ssName + "}";
        }
        return s;
    }

    // The actions, with an exception shown as the result: the published DLL fails some of these calls (KI-01)
    // and every check must still run.
    private static string W(object record, RCDefaultXmlConfigRecord defaults) { return W(record, XR.NoConfig(), defaults); }

    private static string W(object record, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults)
    {
        try { return XR.ToXml(record, config, defaults); }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string WL(object list, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults, bool addRootNode)
    {
        try { return XR.ListToXml(list, config, defaults, addRootNode); }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string R(string xml, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults)
    {
        try { return Show(ReadOC(xml, config, defaults)); }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static RLOrderCustomerRecordList ReadOC(string xml, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults)
    {
        RLOrderCustomerRecordList l = new RLOrderCustomerRecordList();
        XR.FromXml(xml, l, config, defaults);
        return l;
    }

    private static RLOrderCustomerRecordList List(params RCOrderCustomerRecord[] records)
    {
        RLOrderCustomerRecordList l = new RLOrderCustomerRecordList();
        foreach (RCOrderCustomerRecord r in records) l.Append(r);
        return l;
    }

    private static string CustomerXml(RCDefaultXmlConfigRecord defaults)
    {
        RCCustomerRecord c = new RCCustomerRecord(null);
        c.ssSTCustomer.ssAttr_Code = "Z1";
        c.ssSTCustomer.ssName = "Zed";
        return W(c, defaults);
    }

    // ------------------------------------------------------------------ RecordToXml, RecordListToXml

    private static void Writing()
    {
        string order = W(TD.Order(), TD.Compact());
        TestLog.Eq("AllStructures True: two structures in one element named after the record, each written as on its own",
            "<OrderCustomer>" + order + CustomerXml(TD.Compact()) + "</OrderCustomer>", W(OC(), On(TD.Compact())));
        TestLog.Eq("AllStructures True: the example of the README",
            "<OrderCustomer><Order Id=\"8\"><Number>N2</Number></Order><Customer><Name>Zed</Name></Customer></OrderCustomer>",
            W(SmallOC("Zed"), On(NoIndent(XR.Defaults()))));

        TestLog.Eq("AllStructures True, platform defaults (indented)",
            XR.Lines("<OrderCustomer>", "  <Order Id=\"8\">", "    <Number>N2</Number>", "  </Order>",
                "  <Customer>", "    <Name>Zed</Name>", "  </Customer>", "</OrderCustomer>"),
            W(SmallOC("Zed"), On(XR.Defaults())));
        TestLog.Eq("AllStructures True, ExcludeIfNull False (indented with tabs)",
            "<OrderCustomer>\r\n\t<Order Id=\"8\">\r\n\t\t<Number>N2</Number>\r\n\t\t<Customer Code=\"\">\r\n\t\t\t<Name></Name>\r\n\t\t</Customer>\r\n\t\t<Lines>\r\n\t\t</Lines>\r\n\t</Order>\r\n"
                + "\t<Customer Code=\"\">\r\n\t\t<Name>Zed</Name>\r\n\t</Customer>\r\n</OrderCustomer>\r\n",
            W(SmallOC("Zed"), On(XR.Raw())));

        TestLog.Eq("AllStructures True: two entities joined (ssENInvoice, ssENProduct)",
            "<InvoiceProduct><Invoice><Id>3</Id><Ref>F-3</Ref><IssuedOn>2024-02-29</IssuedOn></Invoice><Product><Id>5</Id><Name>Pen</Name></Product></InvoiceProduct>",
            W(IP(), On(TD.Compact())));

        RLOrderCustomerRecordList two = List(SmallOC("Zed"), SmallOC("Amy"));
        string zed = "<OrderCustomer><Order Id=\"8\"><Number>N2</Number></Order><Customer><Name>Zed</Name></Customer></OrderCustomer>";
        string amy = "<OrderCustomer><Order Id=\"8\"><Number>N2</Number></Order><Customer><Name>Amy</Name></Customer></OrderCustomer>";
        TestLog.Eq("AllStructures True: RecordListToXml, AddRootNode True",
            "<RecordList>" + zed + amy + "</RecordList>", WL(two, XR.NoConfig(), On(NoIndent(XR.Defaults())), true));
        TestLog.Eq("AllStructures True: RecordListToXml, AddRootNode False",
            zed + amy, WL(two, XR.NoConfig(), On(NoIndent(XR.Defaults())), false));
        TestLog.Eq("AllStructures True: RecordListToXml, AddRootNode True, indented",
            XR.Lines("<RecordList>", "  <OrderCustomer>", "    <Order Id=\"8\">", "      <Number>N2</Number>", "    </Order>",
                "    <Customer>", "      <Name>Zed</Name>", "    </Customer>", "  </OrderCustomer>", "</RecordList>"),
            WL(List(SmallOC("Zed")), XR.NoConfig(), On(XR.Defaults()), true));
        TestLog.Eq("AllStructures True: RecordListToXml of two entities joined",
            "<RecordList><InvoiceProduct><Invoice><Id>3</Id><Ref>F-3</Ref><IssuedOn>2024-02-29</IssuedOn></Invoice><Product><Id>5</Id><Name>Pen</Name></Product></InvoiceProduct></RecordList>",
            WL(IPList(IP()), XR.NoConfig(), On(NoIndent(XR.Defaults())), true));
    }

    private static RLInvoiceProductRecordList IPList(params RCInvoiceProductRecord[] records)
    {
        RLInvoiceProductRecordList l = new RLInvoiceProductRecordList();
        foreach (RCInvoiceProductRecord r in records) l.Append(r);
        return l;
    }

    private static RCDefaultXmlConfigRecord NoIndent(RCDefaultXmlConfigRecord c)
    {
        c.ssSTDefaultXmlConfig.ssIndentation = false;
        return c;
    }

    private static void WritingConfig()
    {
        RCDefaultXmlConfigRecord d = On(NoIndent(XR.Defaults()));
        TestLog.Eq("AllStructures True: EffectiveName and Namespace of the record (RecordName OrderCustomer)",
            "<Joined xmlns=\"urn:j\"><Order Id=\"8\"><Number>N2</Number></Order><Customer><Name>Zed</Name></Customer></Joined>",
            W(SmallOC("Zed"), XR.Config(XR.Record("OrderCustomer", "Joined", "urn:j")), d));
        TestLog.Eq("AllStructures True: a structure's own RecordXmlConfig (RecordName Customer) applies inside the record",
            "<OrderCustomer><Order Id=\"8\"><Number>N2</Number></Order><Client xmlns=\"urn:c\"><FullName>Zed</FullName></Client></OrderCustomer>",
            W(SmallOC("Zed"), XR.Config(XR.Record("Customer", "Client", "urn:c", XR.Attr("Name", "FullName"))), d));
        TestLog.Eq("AllStructures True: hierarchical key OrderCustomer/Customer applies to the record's structure",
            "<OrderCustomer><Order Id=\"8\"><Number>N2</Number></Order><Buyer><Name>Zed</Name></Buyer></OrderCustomer>",
            W(SmallOC("Zed"), XR.Config(XR.Record("OrderCustomer/Customer", "Buyer", null)), d));
        TestLog.Eq("AllStructures True: keys OrderCustomer/Customer and Customer: the longer key wins",
            "<OrderCustomer><Order Id=\"8\"><Number>N2</Number></Order><Buyer><Name>Zed</Name></Buyer></OrderCustomer>",
            W(SmallOC("Zed"), XR.Config(XR.Record("Customer", "Client", null), XR.Record("OrderCustomer/Customer", "Buyer", null)), d));
        TestLog.Eq("AllStructures True: key Order/Customer configures the order's nested customer, not the record's",
            "<OrderCustomer><Order Id=\"7\"><Number>N1</Number><Customer Code=\"C9\"><Who>Ann</Who></Customer><Lines>"
                + "<OrderLine><Product>P</Product><Quantity>2</Quantity><Price>3.5</Price></OrderLine>"
                + "<OrderLine><Product>Q</Product><Quantity>2</Quantity><Price>3.5</Price></OrderLine></Lines></Order>"
                + "<Customer Code=\"Z1\"><Name>Zed</Name></Customer></OrderCustomer>",
            W(OC(), XR.Config(XR.Record("Order/Customer", null, null, XR.Attr("Name", "Who"))), d));
        TestLog.Eq("AllStructures True: key OrderCustomer/Order/OrderLine configures the order's lines",
            "<OrderCustomer><Order Id=\"7\"><Number>N1</Number><Customer Code=\"C9\"><Name>Ann</Name></Customer><Lines>"
                + "<Line><Product>P</Product><Quantity>2</Quantity><Price>3.5</Price></Line>"
                + "<Line><Product>Q</Product><Quantity>2</Quantity><Price>3.5</Price></Line></Lines></Order>"
                + "<Customer Code=\"Z1\"><Name>Zed</Name></Customer></OrderCustomer>",
            W(OC(), XR.Config(XR.Record("OrderCustomer/Order/OrderLine", "Line", null)), d));
        TestLog.Throws("AllStructures True: an EffectiveName of the record that isn't an XML name: ApplicationException",
            XR.Throws(delegate { XR.ToXml(SmallOC("Zed"), XR.Config(XR.Record("OrderCustomer", "1bad", null)), d); }),
            typeof(ApplicationException), "'1bad' is not an XML name, so it can't be the element of record 'OrderCustomer'");
    }

    // An empty structure follows the rule of an empty nested record: left out when its ExcludeIfNull (the
    // wrapper's AttributeXmlConfig named after the structure, else DefaultConfig's) is True. The record given
    // to the action is always written (KI-03).
    private static void WritingExcludeIfNull()
    {
        RCDefaultXmlConfigRecord d = On(NoIndent(XR.Defaults()));
        TestLog.Eq("AllStructures True, ExcludeIfNull True: an empty structure is left out",
            "<OrderCustomer><Order Id=\"8\"><Number>N2</Number></Order></OrderCustomer>", W(SmallOC(""), d));
        TestLog.Eq("AllStructures True, ExcludeIfNull True: a new record: the order keeps its XML attribute Id 0, the empty customer is left out",
            "<OrderCustomer><Order Id=\"0\" /></OrderCustomer>", W(new RCOrderCustomerRecord(null), d));
        TestLog.Eq("AllStructures True, ExcludeIfNull True: a record whose structures are all left out is written empty",
            "<OrderCustomer />", W(new RCOrderCustomerRecord(null), XR.Config(XR.Record("Order", null, null, NullValue("Attr_Id", "0"))), d));
        TestLog.Eq("AllStructures True, ExcludeIfNull True: AttributeXmlConfig Customer of record OrderCustomer with ExcludeIfNull False keeps the empty structure",
            "<OrderCustomer><Order Id=\"8\"><Number>N2</Number></Order><Customer /></OrderCustomer>",
            W(SmallOC(""), XR.Config(XR.Record("OrderCustomer", null, null, NotExcluded("Customer"))), d));
        TestLog.Eq("AllStructures True, ExcludeIfNull False: an empty structure is written",
            "<OrderCustomer><Order Id=\"8\"><Number>N2</Number><Customer Code=\"\"><Name></Name></Customer><Lines></Lines></Order><Customer Code=\"\"><Name></Name></Customer></OrderCustomer>",
            W(SmallOC(""), On(TD.Compact())));
        TestLog.Eq("AllStructures True: RecordListToXml writes a record whose structures are all empty",
            "<RecordList><OrderCustomer /></RecordList>",
            WL(List(new RCOrderCustomerRecord(null)), XR.Config(XR.Record("Order", null, null, NullValue("Attr_Id", "0"))), d, true));
    }

    private static RCAttributeXmlConfigRecord NullValue(string name, string nullValue)
    {
        RCAttributeXmlConfigRecord a = XR.Attr(name);
        a.ssSTAttributeXmlConfig.ssNullableValue = nullValue;
        return a;
    }

    private static RCAttributeXmlConfigRecord NotExcluded(string name)
    {
        RCAttributeXmlConfigRecord a = XR.Attr(name);
        a.ssSTAttributeXmlConfig.ssExcludeIfNull = false;
        return a;
    }

    // A record with one structure, and a structure passed directly, are written and read as before
    // whatever AllStructures says; with AllStructures False a record with two writes its first one only.
    private static void Unaffected()
    {
        TestLog.Eq("AllStructures True: a record with one structure is written as before",
            W(TD.Order(), XR.Defaults()), W(TD.Order(), On(XR.Defaults())));
        TestLog.Eq("AllStructures True: a structure passed directly is written as before",
            W(TD.Order().ssSTOrder, TD.Compact()), W(TD.Order().ssSTOrder, On(TD.Compact())));
        RLOrderRecordList orders = new RLOrderRecordList();
        orders.Append(TD.Order());
        TestLog.Eq("AllStructures True: a list of records with one structure is written as before",
            WL(orders, XR.NoConfig(), XR.Defaults(), true), WL(orders, XR.NoConfig(), On(XR.Defaults()), true));
        string xml = W(TD.Order(), XR.Defaults());
        TestLog.Eq("AllStructures True: a record with one structure is read as before",
            TD.Show(TD.ReadOrders(xml, XR.NoConfig(), XR.Defaults())), TD.Show(TD.ReadOrders(xml, XR.NoConfig(), On(XR.Defaults()))));

        string first = W(SmallOC("Zed"), XR.AllStructures(TD.Compact(), false));
        TestLog.Eq("AllStructures False (the default): a record with two structures writes only the first one",
            "<Order Id=\"8\"><Number>N2</Number><Customer Code=\"\"><Name></Name></Customer><Lines></Lines></Order>", first);
        TestLog.Eq("AllStructures False is the default", W(SmallOC("Zed"), TD.Compact()), first);
        TestLog.Eq("AllStructures False (the default): a record with two structures reads only the first one",
            "1:{8|N2|||lines 0}+{|}", R("<Order Id=\"8\"><Number>N2</Number></Order>", XR.NoConfig(), XR.Defaults()));
    }

    // ------------------------------------------------------------------ XmlToRecordList

    private static void Reading()
    {
        RCDefaultXmlConfigRecord d = On(XR.Defaults());
        TestLog.Eq("AllStructures True: round trip of two structures (RecordToXml, then XmlToRecordList)",
            "1:" + Show(OC()), R(W(OC(), d), XR.NoConfig(), d));
        TestLog.Eq("AllStructures True: round trip, ExcludeIfNull False",
            "1:" + Show(OC()), R(W(OC(), On(XR.Raw())), XR.NoConfig(), On(XR.Raw())));
        TestLog.Eq("AllStructures True: round trip, Indentation False",
            "1:" + Show(OC()), R(W(OC(), On(NoIndent(XR.Defaults()))), XR.NoConfig(), d));
        TestLog.Eq("AllStructures True: round trip of a list with AddRootNode True",
            "2:" + Show(OC()) + Show(SmallOC("Amy")),
            R(WL(List(OC(), SmallOC("Amy")), XR.NoConfig(), d, true), XR.NoConfig(), d));
        TestLog.Eq("AllStructures True: round trip of a list of one record with AddRootNode False",
            "1:" + Show(OC()), R(WL(List(OC()), XR.NoConfig(), d, false), XR.NoConfig(), d));

        RLInvoiceProductRecordList ips = new RLInvoiceProductRecordList();
        Exception failed = XR.Throws(delegate { XR.FromXml(WL(IPList(IP(), new RCInvoiceProductRecord(null)), XR.NoConfig(), d, true), ips, d); });
        TestLog.Eq("AllStructures True: round trip of two entities joined",
            "2:{3|F-3|2024-02-29}+{5|Pen}{0||1900-01-01}+{0|}", failed == null ? Show(ips) : TestLog.Describe(failed));

        TestLog.Eq("AllStructures True: a structure without its element keeps its default",
            "1:{0||||lines 0}+{Z1|Zed}", R("<OrderCustomer><Customer Code=\"Z1\"><Name>Zed</Name></Customer></OrderCustomer>", XR.NoConfig(), d));
        TestLog.Eq("AllStructures True: unknown elements in the record's element are not read",
            "1:{8|N2|||lines 0}+{|Zed}",
            R("<OrderCustomer><Note>x</Note><Order Id=\"8\"><Number>N2</Number></Order><Name>No</Name><Customer><Name>Zed</Name></Customer></OrderCustomer>", XR.NoConfig(), d));
        TestLog.Eq("AllStructures True: the structures are read whatever their order",
            "1:{8|N2|||lines 0}+{|Zed}",
            R("<OrderCustomer><Customer><Name>Zed</Name></Customer><Order Id=\"8\"><Number>N2</Number></Order></OrderCustomer>", XR.NoConfig(), d));
        TestLog.Eq("AllStructures True: an empty record element gives a record with its defaults",
            "1:{0||||lines 0}+{|}", R("<OrderCustomer />", XR.NoConfig(), d));

        TestLog.Throws("AllStructures True: a record element named after the first structure is an error that names the record",
            XR.Throws(delegate { ReadOC("<Order Id=\"8\"><Number>N2</Number></Order>", XR.NoConfig(), d); }),
            typeof(ApplicationException), "The current node (Order) does not match the record definition (OrderCustomer)");
        Exception ex = XR.Throws(delegate { ReadOC("<OrderCustomer><Order Id=\"x\" /></OrderCustomer>", XR.NoConfig(), d); });
        TestLog.Throws("AllStructures True: a value error names the attribute and its type, not the value",
            ex, typeof(ApplicationException), "Element: Attr_Id; Type: Long Integer - set the ShowXmlInLogs input to True for more details");
    }

    private static void ReadingConfigAndNames()
    {
        RCDefaultXmlConfigRecord d = On(XR.Defaults());
        RLRecordXmlConfigRecordList named = XR.Config(XR.Record("OrderCustomer", "Joined", "urn:j"), XR.Record("OrderCustomer/Customer", "Buyer", null, XR.Attr("Name", "FullName")));
        string xml = W(OC(), named, d);
        TestLog.Check("AllStructures True: written with the record's EffectiveName and the structure's hierarchical key",
            xml.StartsWith("<Joined xmlns=\"urn:j\">", StringComparison.Ordinal) && xml.Contains("<Buyer Code=\"Z1\">") && xml.Contains("<FullName>Zed</FullName>"), TestLog.Lit(xml));
        TestLog.Eq("AllStructures True: round trip with the record's EffectiveName and Namespace, and key OrderCustomer/Customer",
            "1:" + Show(OC()), R(xml, named, d));
        RLRecordXmlConfigRecordList plain = XR.Config(XR.Record("Customer", "Client", null));
        TestLog.Eq("AllStructures True: round trip with the structure's plain key Customer",
            "1:" + Show(OC()), R(W(OC(), plain, d), plain, d));
        TestLog.Throws("AllStructures True: with an EffectiveName, the error names the record and its EffectiveName",
            XR.Throws(delegate { ReadOC("<OrderCustomer />", named, d); }),
            typeof(ApplicationException), "The current node (OrderCustomer) does not match the record definition (OrderCustomer), whose EffectiveName is Joined");

        RLOrderCustomerRecordList prefixed = new RLOrderCustomerRecordList();
        Exception failed = XR.Throws(delegate
        {
            XR.Ext.MssXmlToRecordList("<?xml version=\"1.0\"?><p:OrderCustomer xmlns:p=\"urn:p\"><p:Order Id=\"8\"><p:Number>N2</p:Number></p:Order>"
                + "<q:Customer xmlns:q=\"urn:q\"><q:Name>Zed</q:Name></q:Customer></p:OrderCustomer>", prefixed, XR.NoConfig(), true, "", d, true, false, false);
        });
        TestLog.Eq("AllStructures True, IgnoreXmlDeclarationAndNS True: prefixed record and structure elements are read",
            "1:{8|N2|||lines 0}+{|Zed}", failed == null ? Show(prefixed) : TestLog.Describe(failed));
        Exception ex = XR.Throws(delegate
        {
            XR.Ext.MssXmlToRecordList("<p:OrderCustomer xmlns:p=\"urn:p\"><p:Order Id=\"8\" /></p:OrderCustomer>",
                new RLOrderCustomerRecordList(), XR.NoConfig(), false, "", d, true, false, false);
        });
        TestLog.Throws("AllStructures True, IgnoreXmlDeclarationAndNS False: a prefixed record element doesn't match",
            ex, typeof(ApplicationException), "The current node (p:OrderCustomer) does not match the record definition (OrderCustomer)");
        RLOrderCustomerRecordList inRoot = new RLOrderCustomerRecordList();
        failed = XR.Throws(delegate
        {
            XR.Ext.MssXmlToRecordList("<p:RecordList xmlns:p=\"urn:p\"><p:Joined><p:Order Id=\"8\" /></p:Joined></p:RecordList>",
                inRoot, XR.Config(XR.Record("OrderCustomer", "Joined", null)), true, "", d, true, false, false);
        });
        TestLog.Eq("AllStructures True, IgnoreXmlDeclarationAndNS True: prefixed RecordList and EffectiveName",
            "1:{8||||lines 0}+{|}", failed == null ? Show(inRoot) : TestLog.Describe(failed));
    }
}
