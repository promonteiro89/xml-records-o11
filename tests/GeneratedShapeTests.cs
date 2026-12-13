// Record types in the shapes Service Studio generates for an app, which the repository's older test types
// don't have (TestRecordTypes.cs: ENInvoiceEntityRecord, RLInvoiceList, STTaggedStructure):
// - an entity is EN<Name>EntityRecord with private _ss fields behind properties; an aggregate returns it
//   wrapped in RC<Name>Record, and an entity-typed variable or list holds it bare (RL<Name>List);
// - a Text List attribute is a BasicTypeList<string>, a list of a basic type, not a RecordList.
// Expected values: the action descriptions (the element is named after the entity or structure) and the
// backlog's agreed fixes for BUG-24 and BUG-26 (KI-60, KI-61, KI-80, KI-85 to KI-89). C# 5.

using System;
using System.Collections.Generic;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.NssXmlRecords;
using XmlRecordsTestTypes;

public static class GeneratedShapeTests
{
    public static void Run()
    {
        EntityInAggregateRecord();
        EntityVariableAndList();
        EntityInStructure();
        EntityNameWritten();
        TextList();
        OtherBasicLists();
        EmptyBasicList();
        BasicListEscaping();
        BasicListRoundTrips();
        BasicListAttributeName();
    }

    private static ENInvoiceEntityRecord Invoice(long id, string reference)
    {
        ENInvoiceEntityRecord e = new ENInvoiceEntityRecord(null);
        e.ssId = id;
        e.ssRef = reference;
        return e;
    }

    // What an aggregate gives: RCInvoiceRecord wrapping the entity. Works today; pinned.
    private static void EntityInAggregateRecord()
    {
        RCInvoiceRecord r = new RCInvoiceRecord(null);
        r.ssENInvoice = Invoice(10, "INV-1");
        r.ssENInvoice.ssIssuedOn = XR.D(2024, 1, 15);
        TestLog.Eq("an entity with private fields in an aggregate's record is written, named after the entity",
            "<Invoice><Id>10</Id><Ref>INV-1</Ref><IssuedOn>2024-01-15</IssuedOn></Invoice>", XR.ToXml(r, TD.Compact()));
        TestLog.Eq("an entity with private fields in an aggregate's record, platform defaults",
            XR.Lines("<Invoice>", "  <Id>10</Id>", "  <Ref>INV-1</Ref>", "  <IssuedOn>2024-01-15</IssuedOn>", "</Invoice>"), XR.ToXml(r, XR.Defaults()));

        RLInvoiceRecordList l = new RLInvoiceRecordList();
        XR.FromXml("<Invoice><Id>7</Id><Ref>INV-7</Ref><IssuedOn>2024-02-29</IssuedOn></Invoice>", l, XR.Defaults());
        TestLog.Check("an entity with private fields is read into an aggregate's record list",
            l.Length == 1 && l[0].ssENInvoice.ssId == 7 && l[0].ssENInvoice.ssRef == "INV-7" && l[0].ssENInvoice.ssIssuedOn == XR.D(2024, 2, 29),
            l.Length == 1 ? l[0].ssENInvoice.ssId + "|" + l[0].ssENInvoice.ssRef + "|" + TestLog.Show(l[0].ssENInvoice.ssIssuedOn) : "records: " + l.Length);
    }

    // BUG-26: the bare EN<Name>EntityRecord of an entity-typed variable or list was named after the type with
    // only "Entity" removed, so it wrote <InvoiceEntityRecord> (KI-60, fixed in 2.3.0: it writes <Invoice>) and
    // couldn't read <Invoice> or take the config of RecordName Invoice (KI-80, fixed in 2.1: both names apply).
    private static void EntityVariableAndList()
    {
        TestLog.Eq("an entity-typed variable (ENInvoiceEntityRecord) is written named after the entity",
            "<Invoice><Id>10</Id><Ref>INV-1</Ref><IssuedOn></IssuedOn></Invoice>", XR.ToXml(Invoice(10, "INV-1"), TD.Compact()));

        RLInvoiceList list = new RLInvoiceList();
        list.Append(Invoice(10, "INV-1"));
        string written = XR.ListToXml(list, XR.NoConfig(), TD.Compact(), true);
        TestLog.Check("an entity-typed list (Invoice List) is written with <Invoice> elements",
            written.Contains("<Invoice><Id>10</Id><Ref>INV-1</Ref><IssuedOn></IssuedOn></Invoice>") && !written.Contains("EntityRecord"), TestLog.Lit(written));

        RLInvoiceList read = new RLInvoiceList();
        Exception failure = XR.Throws(delegate { XR.FromXml("<Invoice><Id>10</Id><Ref>INV-1</Ref></Invoice>", read, XR.Defaults()); });
        TestLog.Check("<Invoice> is read into an entity-typed list (Invoice List)",
            failure == null && read.Length == 1 && read[0].ssId == 10 && read[0].ssRef == "INV-1",
            failure != null ? TestLog.Describe(failure) : "records: " + read.Length);

        RLRecordXmlConfigRecordList byEntityName = XR.Config(XR.Record("Invoice", null, null, XR.Attr("Ref", "Reference")));
        string configured = XR.ListToXml(list, byEntityName, TD.Compact(), true);
        TestLog.Check("an XmlConfig RecordName with the entity's name (Invoice) applies to an entity-typed list",
            configured.Contains("<Reference>INV-1</Reference>"), TestLog.Lit(configured));

        // what earlier versions wrote has to keep working: the type's own name, read and as RecordName
        RLInvoiceList back = new RLInvoiceList();
        XR.FromXml("<InvoiceEntityRecord><Id>10</Id><Ref>INV-1</Ref></InvoiceEntityRecord>", back, XR.Defaults());
        TestLog.Check("<InvoiceEntityRecord> is read into an entity-typed list",
            back.Length == 1 && back[0].ssId == 10 && back[0].ssRef == "INV-1", "records: " + back.Length);
        string renamed = XR.ListToXml(list, XR.Config(XR.Record("InvoiceEntityRecord", "Invoice", null)), TD.Compact(), true);
        TestLog.Check("RecordName InvoiceEntityRecord with EffectiveName Invoice writes <Invoice> for an entity-typed list",
            renamed.Contains("<Invoice><Id>10</Id>") && !renamed.Contains("EntityRecord"), TestLog.Lit(renamed));

        RLInvoiceList both = new RLInvoiceList();
        failure = XR.Throws(delegate {
            XR.FromXml("<RecordList><InvoiceEntityRecord><Id>1</Id></InvoiceEntityRecord><Invoice><Id>2</Id></Invoice></RecordList>", both, XR.Defaults());
        });
        TestLog.Check("<InvoiceEntityRecord> and <Invoice> in one RecordList are both read into an entity-typed list",
            failure == null && both.Length == 2 && both[0].ssId == 1 && both[1].ssId == 2,
            failure != null ? TestLog.Describe(failure) : "records: " + both.Length);

        RLInvoiceList configuredRead = new RLInvoiceList();
        failure = XR.Throws(delegate {
            XR.FromXml("<Invoice><Id>10</Id><Reference>INV-1</Reference></Invoice>", configuredRead, byEntityName, XR.Defaults());
        });
        TestLog.Check("an XmlConfig RecordName with the entity's name (Invoice) applies when reading an entity-typed list",
            failure == null && configuredRead.Length == 1 && configuredRead[0].ssRef == "INV-1",
            failure != null ? TestLog.Describe(failure)
                : configuredRead.Length == 1 ? TestLog.Lit(configuredRead[0].ssRef) : "records: " + configuredRead.Length);

        RLRecordXmlConfigRecordList bill = XR.Config(XR.Record("Invoice", "Bill", null));
        string billXml = XR.ListToXml(list, bill, TD.Compact(), true);
        RLInvoiceList billRead = new RLInvoiceList();
        failure = XR.Throws(delegate { XR.FromXml(billXml, billRead, bill, XR.Defaults()); });
        TestLog.Check("RecordName Invoice with EffectiveName Bill: an entity-typed list is written and read as <Bill>",
            billXml.Contains("<Bill><Id>10</Id>") && failure == null && billRead.Length == 1 && billRead[0].ssRef == "INV-1",
            TestLog.Lit(billXml) + (failure != null ? " " + TestLog.Describe(failure) : " records: " + billRead.Length));

        // an EffectiveName is the only name read
        RLInvoiceList notBill = new RLInvoiceList();
        TestLog.Throws("RecordName Invoice with EffectiveName Bill: <Invoice> doesn't match an entity-typed list",
            XR.Throws(delegate { XR.FromXml("<Invoice><Id>10</Id></Invoice>", notBill, bill, XR.Defaults()); }),
            typeof(ApplicationException), "does not match the record definition (InvoiceEntityRecord), whose EffectiveName is Bill");

        RLInvoiceList wrong = new RLInvoiceList();
        TestLog.Throws("an element named otherwise: the error names the record and the entity's name",
            XR.Throws(delegate { XR.FromXml("<Order><Id>10</Id></Order>", wrong, XR.Defaults()); }),
            typeof(ApplicationException), "The current node (Order) does not match the record definition (InvoiceEntityRecord), or its entity's name Invoice");

        // both keys: the type's own name is the more exact one
        string twoKeys = XR.ListToXml(list, XR.Config(
            XR.Record("Invoice", null, null, XR.Attr("Ref", "ByEntity")),
            XR.Record("InvoiceEntityRecord", null, null, XR.Attr("Ref", "ByType"))), TD.Compact(), true);
        TestLog.Check("RecordName InvoiceEntityRecord wins over RecordName Invoice for an entity-typed list",
            twoKeys.Contains("<ByType>INV-1</ByType>"), TestLog.Lit(twoKeys));

        // an aggregate's record keeps its name, Invoice, alone
        RLInvoiceRecordList aggregate = new RLInvoiceRecordList();
        TestLog.Throws("<InvoiceEntityRecord> doesn't match an aggregate's record (Invoice)",
            XR.Throws(delegate { XR.FromXml("<InvoiceEntityRecord><Id>10</Id></InvoiceEntityRecord>", aggregate, XR.Defaults()); }),
            typeof(ApplicationException), "does not match the record definition (Invoice)");
        RCInvoiceRecord wrapped = new RCInvoiceRecord(null);
        wrapped.ssENInvoice = Invoice(10, "INV-1");
        string aggregateXml = XR.ToXml(wrapped, XR.Config(XR.Record("InvoiceEntityRecord", null, null, XR.Attr("Ref", "ByType"))), TD.Compact());
        TestLog.Eq("RecordName InvoiceEntityRecord doesn't apply to an aggregate's record (Invoice)",
            "<Invoice><Id>10</Id><Ref>INV-1</Ref><IssuedOn></IssuedOn></Invoice>", aggregateXml);
    }

    // A structure attribute whose type is the entity record (Ledger.Main) or a list of it (Ledger.Invoices):
    // the item is named like an entity-typed list's (KI-60 for writing, KI-80 for reading and XmlConfig).
    private static void EntityInStructure()
    {
        RCLedgerRecord ledger = new RCLedgerRecord(null);
        ledger.ssSTLedger.ssLabel = "L";
        ledger.ssSTLedger.ssMain = Invoice(1, "INV-1");
        ledger.ssSTLedger.ssInvoices.Append(Invoice(2, "INV-2"));
        RCDefaultXmlConfigRecord child = TD.Compact();
        child.ssSTDefaultXmlConfig.ssRecordMode = "C";
        TestLog.Eq("a structure's entity-typed record and list attributes are written named after the entity (RecordMode Child)",
            "<Ledger><Label>L</Label><Main><Invoice><Id>1</Id><Ref>INV-1</Ref><IssuedOn></IssuedOn></Invoice></Main>"
            + "<Invoices><Invoice><Id>2</Id><Ref>INV-2</Ref><IssuedOn></IssuedOn></Invoice></Invoices></Ledger>",
            XR.ToXml(ledger, child));

        RCDefaultXmlConfigRecord childRead = XR.Defaults();
        childRead.ssSTDefaultXmlConfig.ssRecordMode = "C";
        RLLedgerRecordList read = new RLLedgerRecordList();
        Exception failure = XR.Throws(delegate {
            XR.FromXml("<Ledger><Label>L</Label><Main><Invoice><Id>1</Id><Ref>INV-1</Ref></Invoice></Main>"
                + "<Invoices><Invoice><Id>2</Id></Invoice><Invoice><Id>3</Id></Invoice></Invoices></Ledger>", read, childRead);
        });
        TestLog.Check("<Invoice> is read into a structure's entity-typed record (RecordMode Child) and list",
            failure == null && read.Length == 1 && read[0].ssSTLedger.ssMain.ssId == 1 && read[0].ssSTLedger.ssMain.ssRef == "INV-1"
            && read[0].ssSTLedger.ssInvoices.Length == 2 && read[0].ssSTLedger.ssInvoices[0].ssId == 2 && read[0].ssSTLedger.ssInvoices[1].ssId == 3,
            failure != null ? TestLog.Describe(failure) : read.Length != 1 ? "records: " + read.Length
                : "Main.Id " + read[0].ssSTLedger.ssMain.ssId + ", items " + read[0].ssSTLedger.ssInvoices.Length);

        RLLedgerRecordList bare = new RLLedgerRecordList();
        failure = XR.Throws(delegate {
            XR.FromXml("<Ledger><Label>L</Label><Invoice><Id>2</Id></Invoice><Invoice><Id>3</Id></Invoice></Ledger>", bare, XR.Defaults());
        });
        TestLog.Check("<Invoice> items without a wrapper are read into a structure's entity-typed list",
            failure == null && bare.Length == 1 && bare[0].ssSTLedger.ssInvoices.Length == 2 && bare[0].ssSTLedger.ssInvoices[1].ssId == 3,
            failure != null ? TestLog.Describe(failure) : bare.Length == 1 ? "items " + bare[0].ssSTLedger.ssInvoices.Length : "records: " + bare.Length);

        RLLedgerRecordList back = new RLLedgerRecordList();
        failure = XR.Throws(delegate { XR.FromXml(XR.ToXml(ledger, XR.Raw()), back, childRead); });
        TestLog.Check("round trip of a structure with entity-typed attributes, RecordMode Child",
            failure == null && back.Length == 1 && back[0].ssSTLedger.ssMain.ssRef == "INV-1"
            && back[0].ssSTLedger.ssInvoices.Length == 1 && back[0].ssSTLedger.ssInvoices[0].ssRef == "INV-2",
            failure != null ? TestLog.Describe(failure) : "records: " + back.Length);

        RLRecordXmlConfigRecordList byEntityName = XR.Config(XR.Record("Ledger/Invoice", null, null, XR.Attr("Ref", "Reference")));
        string configured = XR.ToXml(ledger, byEntityName, TD.Compact());
        RLLedgerRecordList configuredRead = new RLLedgerRecordList();
        failure = XR.Throws(delegate { XR.FromXml(configured, configuredRead, byEntityName, XR.Defaults()); });
        TestLog.Check("an XmlConfig RecordName Ledger/Invoice applies to a structure's entity-typed record and list items",
            configured.Contains("<Reference>INV-1</Reference>") && configured.Contains("<Reference>INV-2</Reference>")
            && failure == null && configuredRead.Length == 1 && configuredRead[0].ssSTLedger.ssMain.ssRef == "INV-1"
            && configuredRead[0].ssSTLedger.ssInvoices.Length == 1 && configuredRead[0].ssSTLedger.ssInvoices[0].ssRef == "INV-2",
            TestLog.Lit(configured) + (failure != null ? " " + TestLog.Describe(failure) : ""));
    }

    private static string Show(RLInvoiceList l)
    {
        string s = l.Length + ":";
        for (int i = 0; i < l.Length; i++)
            s += "{" + l[i].ssId + "|" + l[i].ssRef + "|" + l[i].ssIssuedOn.ToString("yyyy-MM-dd") + "}";
        return s;
    }

    private static string Show(RLLedgerRecordList l)
    {
        string s = l.Length + ":";
        for (int i = 0; i < l.Length; i++)
        {
            RLInvoiceList items = new RLInvoiceList();
            for (int j = 0; j < l[i].ssSTLedger.ssInvoices.Length; j++)
                items.Append(l[i].ssSTLedger.ssInvoices[j]);
            s += "{" + l[i].ssSTLedger.ssLabel + "|" + l[i].ssSTLedger.ssMain.ssId + "|" + l[i].ssSTLedger.ssMain.ssRef + "|" + Show(items) + "}";
        }
        return s;
    }

    // Reads with XmlToRecordList's own input defaults (IgnoreXmlDeclarationAndNS True, BypassComments False,
    // ShowXmlInLogs False), BypassRootRecordListNode as given; the result, or the exception, as text.
    private static string ReadInvoices(string xml, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults, bool bypassRoot)
    {
        try
        {
            RLInvoiceList l = new RLInvoiceList();
            XR.Ext.MssXmlToRecordList(xml, l, config, true, "", defaults, bypassRoot, false, false);
            return Show(l);
        }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string ReadLedgers(string xml, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults)
    {
        try
        {
            RLLedgerRecordList l = new RLLedgerRecordList();
            XR.Ext.MssXmlToRecordList(xml, l, config, true, "", defaults, true, false, false);
            return Show(l);
        }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string WriteList(object list, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults, bool addRootNode)
    {
        try { return XR.ListToXml(list, config, defaults, addRootNode); }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    // KI-60 (BUG-26, fixed in 2.3.0): an entity-typed variable or list (EN<Name>EntityRecord) is written with
    // its entity's name, <Invoice>, at the top, as a nested record, as a list item and with DefaultConfig
    // AllStructures, and reads back. An EffectiveName still wins, so RecordName Invoice (or
    // InvoiceEntityRecord) with EffectiveName InvoiceEntityRecord keeps the name earlier versions wrote.
    private static void EntityNameWritten()
    {
        RLInvoiceList list = new RLInvoiceList();
        ENInvoiceEntityRecord first = Invoice(10, "INV-1");
        first.ssIssuedOn = XR.D(2024, 1, 15);
        list.Append(first);
        list.Append(Invoice(11, "INV-2"));
        const string items = "2:{10|INV-1|2024-01-15}{11|INV-2|1900-01-01}";

        TestLog.Eq("an entity-typed list, AddRootNode True: a <RecordList> of <Invoice> elements",
            "<RecordList><Invoice><Id>10</Id><Ref>INV-1</Ref><IssuedOn>2024-01-15</IssuedOn></Invoice>"
            + "<Invoice><Id>11</Id><Ref>INV-2</Ref><IssuedOn></IssuedOn></Invoice></RecordList>",
            WriteList(list, XR.NoConfig(), TD.Compact(), true));

        RLInvoiceList one = new RLInvoiceList();
        one.Append(first);
        string single = WriteList(one, XR.NoConfig(), XR.Defaults(), false);
        TestLog.Eq("an entity-typed list of one record, AddRootNode False, platform defaults: <Invoice>",
            XR.Lines("<Invoice>", "  <Id>10</Id>", "  <Ref>INV-1</Ref>", "  <IssuedOn>2024-01-15</IssuedOn>", "</Invoice>"), single);

        // round trips with the platform defaults and the XmlToRecordList inputs' defaults
        TestLog.Eq("round trip of an entity-typed list, AddRootNode True, BypassRootRecordListNode True",
            items, ReadInvoices(WriteList(list, XR.NoConfig(), XR.Defaults(), true), XR.NoConfig(), XR.Defaults(), true));
        TestLog.Eq("round trip of an entity-typed list of one record, AddRootNode False, BypassRootRecordListNode False",
            "1:{10|INV-1|2024-01-15}", ReadInvoices(single, XR.NoConfig(), XR.Defaults(), false));
        TestLog.Eq("round trip of an entity-typed list, AddRootNode True, ExcludeIfNull False",
            items, ReadInvoices(WriteList(list, XR.NoConfig(), XR.Raw(), true), XR.NoConfig(), XR.Raw(), true));

        // the name earlier versions wrote, kept with an EffectiveName, under either RecordName
        foreach (string recordName in new string[] { "Invoice", "InvoiceEntityRecord" })
        {
            RLRecordXmlConfigRecordList keep = XR.Config(XR.Record(recordName, "InvoiceEntityRecord", null));
            TestLog.Eq("RecordName " + recordName + " with EffectiveName InvoiceEntityRecord keeps <InvoiceEntityRecord> for an entity-typed variable",
                "<InvoiceEntityRecord><Id>10</Id><Ref>INV-1</Ref><IssuedOn>2024-01-15</IssuedOn></InvoiceEntityRecord>",
                XR.ToXml(first, keep, TD.Compact()));
            TestLog.Eq("RecordName " + recordName + " with EffectiveName InvoiceEntityRecord: round trip of an entity-typed list",
                items, ReadInvoices(WriteList(list, keep, XR.Defaults(), true), keep, XR.Defaults(), true));
        }

        // DefaultConfig AllStructures True: an entity record has one structure, so it is written the same
        RCDefaultXmlConfigRecord all = XR.AllStructures(TD.Compact(), true);
        TestLog.Eq("AllStructures True: an entity-typed list is written with <Invoice> elements",
            "<RecordList><Invoice><Id>10</Id><Ref>INV-1</Ref><IssuedOn>2024-01-15</IssuedOn></Invoice>"
            + "<Invoice><Id>11</Id><Ref>INV-2</Ref><IssuedOn></IssuedOn></Invoice></RecordList>",
            WriteList(list, XR.NoConfig(), all, true));
        TestLog.Eq("AllStructures True: round trip of an entity-typed list",
            items, ReadInvoices(WriteList(list, XR.NoConfig(), all, true), XR.NoConfig(), all, true));

        // a structure's entity-typed record (RecordMode Sequence: the attribute's element is the record)
        // and list items (RecordListMode Child)
        RCLedgerRecord ledger = new RCLedgerRecord(null);
        ledger.ssSTLedger.ssLabel = "L";
        ledger.ssSTLedger.ssMain = Invoice(1, "INV-1");
        ledger.ssSTLedger.ssInvoices.Append(Invoice(2, "INV-2"));
        ledger.ssSTLedger.ssInvoices.Append(Invoice(3, "INV-3"));
        RLLedgerRecordList ledgers = new RLLedgerRecordList();
        ledgers.Append(ledger);
        const string ledgerItems = "1:{L|1|INV-1|2:{2|INV-2|1900-01-01}{3|INV-3|1900-01-01}}";
        TestLog.Eq("a structure's entity-typed list items are written as <Invoice> (RecordMode Sequence)",
            "<Ledger><Label>L</Label><Main><Id>1</Id><Ref>INV-1</Ref><IssuedOn></IssuedOn></Main>"
            + "<Invoices><Invoice><Id>2</Id><Ref>INV-2</Ref><IssuedOn></IssuedOn></Invoice>"
            + "<Invoice><Id>3</Id><Ref>INV-3</Ref><IssuedOn></IssuedOn></Invoice></Invoices></Ledger>",
            XR.ToXml(ledger, TD.Compact()));
        TestLog.Eq("round trip of a structure with entity-typed attributes, platform defaults, AddRootNode True",
            ledgerItems, ReadLedgers(WriteList(ledgers, XR.NoConfig(), XR.Defaults(), true), XR.NoConfig(), XR.Defaults()));

        RLRecordXmlConfigRecordList keepNested = XR.Config(XR.Record("Ledger/Invoice", "InvoiceEntityRecord", null));
        RCDefaultXmlConfigRecord child = TD.Compact();
        child.ssSTDefaultXmlConfig.ssRecordMode = "C";
        TestLog.Eq("RecordName Ledger/Invoice with EffectiveName InvoiceEntityRecord keeps <InvoiceEntityRecord> in a structure (RecordMode Child)",
            "<Ledger><Label>L</Label><Main><InvoiceEntityRecord><Id>1</Id><Ref>INV-1</Ref><IssuedOn></IssuedOn></InvoiceEntityRecord></Main>"
            + "<Invoices><InvoiceEntityRecord><Id>2</Id><Ref>INV-2</Ref><IssuedOn></IssuedOn></InvoiceEntityRecord>"
            + "<InvoiceEntityRecord><Id>3</Id><Ref>INV-3</Ref><IssuedOn></IssuedOn></InvoiceEntityRecord></Invoices></Ledger>",
            XR.ToXml(ledger, keepNested, child));
        TestLog.Eq("RecordName Ledger/Invoice with EffectiveName InvoiceEntityRecord: round trip of a structure (RecordMode Child)",
            ledgerItems, ReadLedgers(WriteList(ledgers, keepNested, child, true), keepNested, child));
    }

    // KI-61 (BUG-24): a Text List attribute is written as the .NET type name of the list, also when it is
    // empty, and reading one throws. Agreed fix: the items are written and read; RecordListMode C (the
    // default) puts <Item> elements inside the attribute's element, S repeats the attribute's element.
    private static void TextList()
    {
        RCTaggedRecord t = new RCTaggedRecord(null);
        t.ssSTTagged.ssTitle = "Doc";
        t.ssSTTagged.ssTags.Append("alpha");
        t.ssSTTagged.ssTags.Append("beta");
        TestLog.Eq("a Text List attribute is written as its items (Child mode: <Item> elements)",
            "<Tagged><Title>Doc</Title><Tags><Item>alpha</Item><Item>beta</Item></Tags></Tagged>", XR.ToXml(t, TD.Compact()));

        RCDefaultXmlConfigRecord sequence = TD.Compact();
        sequence.ssSTDefaultXmlConfig.ssRecordListMode = "S";
        TestLog.Eq("a Text List attribute in Sequence mode repeats the attribute's element",
            "<Tagged><Title>Doc</Title><Tags>alpha</Tags><Tags>beta</Tags></Tagged>", XR.ToXml(t, sequence));

        RCTaggedRecord empty = new RCTaggedRecord(null);
        empty.ssSTTagged.ssTitle = "Doc";
        string none = XR.ToXml(empty, XR.Defaults());
        TestLog.Eq("an empty Text List is left out with the platform defaults",
            XR.Lines("<Tagged>", "  <Title>Doc</Title>", "</Tagged>"), none);

        RLTaggedRecordList read = new RLTaggedRecordList();
        Exception failure = XR.Throws(delegate {
            XR.FromXml("<Tagged><Title>Doc</Title><Tags><Item>alpha</Item><Item>beta</Item></Tags></Tagged>", read, XR.Defaults());
        });
        TestLog.Check("a Text List attribute is read from the child elements of its element",
            failure == null && read.Length == 1 && read[0].ssSTTagged.ssTitle == "Doc" && read[0].ssSTTagged.ssTags.Length == 2
            && read[0].ssSTTagged.ssTags[0] == "alpha" && read[0].ssSTTagged.ssTags[1] == "beta",
            failure != null ? TestLog.Describe(failure) : read.Length == 1 ? "Tags length " + read[0].ssSTTagged.ssTags.Length : "records: " + read.Length);
    }

    private static RCTaggedRecord Tagged(params string[] tags)
    {
        RCTaggedRecord t = new RCTaggedRecord(null);
        t.ssSTTagged.ssTitle = "Doc";
        foreach (string tag in tags)
            t.ssSTTagged.ssTags.Append(tag);
        return t;
    }

    private static RCDefaultXmlConfigRecord Sequence(RCDefaultXmlConfigRecord defaults)
    {
        defaults.ssSTDefaultXmlConfig.ssRecordListMode = "S";
        return defaults;
    }

    private static string Items(BasicTypeList<string> list)
    {
        List<string> shown = new List<string>();
        for (int i = 0; i < list.Length; i++)
            shown.Add(TestLog.Lit(list[i]));
        return "[" + string.Join(", ", shown.ToArray()) + "]";
    }

    private static string Items(BasicTypeList<int> list)
    {
        List<string> shown = new List<string>();
        for (int i = 0; i < list.Length; i++)
            shown.Add(list[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
        return "[" + string.Join(", ", shown.ToArray()) + "]";
    }

    private static string Items(BasicTypeList<decimal> list)
    {
        List<string> shown = new List<string>();
        for (int i = 0; i < list.Length; i++)
            shown.Add(list[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
        return "[" + string.Join(", ", shown.ToArray()) + "]";
    }

    // Reads one Tagged record; the error, if any, or its Tags as [..]
    private static string ReadTags(string xml, RLRecordXmlConfigRecordList config, RCDefaultXmlConfigRecord defaults)
    {
        RLTaggedRecordList read = new RLTaggedRecordList();
        Exception failure = XR.Throws(delegate { XR.FromXml(xml, read, config, defaults); });
        if (failure != null)
            return TestLog.Describe(failure);
        if (read.Length != 1)
            return "records: " + read.Length;
        return "Title " + TestLog.Lit(read[0].ssSTTagged.ssTitle) + " Tags " + Items(read[0].ssSTTagged.ssTags);
    }

    private static string ReadMeasured(string xml, RCDefaultXmlConfigRecord defaults)
    {
        RLMeasuredRecordList read = new RLMeasuredRecordList();
        Exception failure = XR.Throws(delegate { XR.FromXml(xml, read, defaults); });
        if (failure != null)
            return TestLog.Describe(failure);
        if (read.Length != 1)
            return "records: " + read.Length;
        return "Label " + TestLog.Lit(read[0].ssSTMeasured.ssLabel) + " Counts " + Items(read[0].ssSTMeasured.ssCounts)
            + " Amounts " + Items(read[0].ssSTMeasured.ssAmounts);
    }

    // KI-85 (BUG-24): a list of any basic type, here an Integer List and a Decimal List. Each item is written
    // with the text of its value (Decimal with TypeDecimalCulture) and read with the item type's conversion;
    // a blank item keeps the item type's default (an empty Text, 0); a conversion error follows ShowXmlInLogs.
    private static void OtherBasicLists()
    {
        RCMeasuredRecord m = new RCMeasuredRecord(null);
        m.ssSTMeasured.ssLabel = "M";
        m.ssSTMeasured.ssCounts.Append(3);
        m.ssSTMeasured.ssCounts.Append(-7);
        m.ssSTMeasured.ssAmounts.Append(1.5m);
        m.ssSTMeasured.ssAmounts.Append(1234.25m);
        TestLog.Eq("an Integer List and a Decimal List are written as their items (Child mode)",
            "<Measured><Label>M</Label><Counts><Item>3</Item><Item>-7</Item></Counts><Amounts><Item>1.5</Item><Item>1234.25</Item></Amounts></Measured>",
            XR.ToXml(m, TD.Compact()));
        TestLog.Eq("an Integer List and a Decimal List in Sequence mode repeat their elements",
            "<Measured><Label>M</Label><Counts>3</Counts><Counts>-7</Counts><Amounts>1.5</Amounts><Amounts>1234.25</Amounts></Measured>",
            XR.ToXml(m, Sequence(TD.Compact())));
        RCDefaultXmlConfigRecord german = TD.Compact();
        german.ssSTDefaultXmlConfig.ssTypeDecimalCulture = "de-DE";
        TestLog.Eq("the items of a Decimal List are written with TypeDecimalCulture (de-DE)",
            "<Amounts><Item>1,5</Item><Item>1234,25</Item></Amounts>", "<Amounts>" + TD.Element(XR.ToXml(m, german), "Amounts") + "</Amounts>");

        TestLog.Eq("an Integer List and a Decimal List are read from their items",
            "Label \"M\" Counts [3, -7] Amounts [1.5, 1234.25]",
            ReadMeasured("<Measured><Label>M</Label><Counts><Item>3</Item><Item> -7 </Item></Counts>"
                + "<Amounts><Item>1.5</Item><Item>1,234.25</Item></Amounts></Measured>", XR.Defaults()));
        TestLog.Eq("a blank item of an Integer List is read as 0",
            "Label \"\" Counts [5, 0, 0] Amounts []",
            ReadMeasured("<Measured><Counts><Item>5</Item><Item> </Item><Item/></Counts></Measured>", XR.Defaults()));
        TestLog.Eq("a Text List item of only white space is kept, an empty one is empty",
            "Title \"Doc\" Tags [\" \", \"\"]",
            ReadTags("<Tagged><Title>Doc</Title><Tags><Item xml:space=\"preserve\"> </Item><Item/></Tags></Tagged>", XR.NoConfig(), XR.Defaults()));

        string bad = "<Measured><Counts><Item>1</Item><Item>x9</Item></Counts></Measured>";
        Exception hidden = XR.Throws(delegate { XR.FromXml(bad, new RLMeasuredRecordList(), XR.Defaults()); });
        TestLog.Check("ShowXmlInLogs False: an Integer List item that isn't a number names the element, item and type, not the value",
            hidden is ApplicationException && hidden.InnerException == null
            && hidden.Message == "Unable to convert xml value to structure type. Element: Counts, item 2; Type: Integer - set the ShowXmlInLogs input to True for more details",
            TestLog.Describe(hidden));
        TestLog.Throws("ShowXmlInLogs True: an Integer List item that isn't a number names the item and its value",
            XR.Throws(delegate { XR.FromXml(bad, new RLMeasuredRecordList(), XR.Defaults(), true); }),
            typeof(ApplicationException), "Element: Counts, item 2; Value: x9");
    }

    // KI-86 (BUG-24): an empty list of a basic type was written as the list's .NET type name. It follows
    // ExcludeIfNull like an empty record list: left out when True; when False, an empty element in Child
    // mode and nothing in Sequence mode (no item to repeat).
    private static void EmptyBasicList()
    {
        RCTaggedRecord empty = Tagged();
        TestLog.Eq("an empty Text List with ExcludeIfNull False is an empty element (Child mode)",
            "<Tagged><Title>Doc</Title><Tags></Tags></Tagged>", XR.ToXml(empty, TD.Compact()));
        TestLog.Eq("an empty Text List with ExcludeIfNull False writes nothing in Sequence mode",
            "<Tagged><Title>Doc</Title></Tagged>", XR.ToXml(empty, Sequence(TD.Compact())));

        RCAttributeXmlConfigRecord keep = XR.Attr("Tags");
        keep.ssSTAttributeXmlConfig.ssExcludeIfNull = false;
        TestLog.Eq("an empty Text List with attribute ExcludeIfNull False keeps its element (platform defaults)",
            XR.Lines("<Tagged>", "  <Title>Doc</Title>", "  <Tags />", "</Tagged>"),
            XR.ToXml(empty, XR.Config(XR.Record("Tagged", null, null, keep)), XR.Defaults()));
        TestLog.Eq("an empty Text List with attribute ExcludeIfNull True is left out (DefaultConfig ExcludeIfNull False)",
            "<Tagged><Title>Doc</Title></Tagged>",
            XR.ToXml(empty, XR.Config(XR.Record("Tagged", null, null, XR.Attr("Tags"))), TD.Compact()));

        // reading an empty element: no item (unregistered: the published DLL skips the blank element too)
        TestLog.Eq("an empty Text List element is read as an empty list",
            "Title \"Doc\" Tags []", ReadTags("<Tagged><Title>Doc</Title><Tags/></Tagged>", XR.NoConfig(), XR.Defaults()));
    }

    // KI-87 (BUG-24): each item is escaped like any value; a character XML can't hold is an error naming
    // the item.
    private static void BasicListEscaping()
    {
        RCTaggedRecord t = Tagged("a<b & c", "\"q\" 'a'", "x\r\ny");
        TestLog.Eq("Text List items are escaped (ExcludeIfNull False)",
            "<Tagged><Title>Doc</Title><Tags><Item>a&lt;b &amp; c</Item><Item>&quot;q&quot; &apos;a&apos;</Item><Item>x&#13;\ny</Item></Tags></Tagged>",
            XR.ToXml(t, TD.Compact()));
        TestLog.Eq("Text List items are escaped in Sequence mode (ExcludeIfNull False)",
            "<Tagged><Title>Doc</Title><Tags>a&lt;b &amp; c</Tags><Tags>&quot;q&quot; &apos;a&apos;</Tags><Tags>x&#13;\ny</Tags></Tagged>",
            XR.ToXml(t, Sequence(TD.Compact())));
        TestLog.Eq("Text List items are escaped (platform defaults)",
            XR.Lines("<Tagged>", "  <Title>Doc</Title>", "  <Tags>", "    <Item>a&lt;b &amp; c</Item>", "    <Item>\"q\" 'a'</Item>", "  </Tags>", "</Tagged>"),
            XR.ToXml(Tagged("a<b & c", "\"q\" 'a'"), XR.Defaults()));
        TestLog.Throws("a Text List item with a character XML can't hold: ApplicationException naming the item",
            XR.Throws(delegate { XR.ToXml(Tagged("ok", "bad\u0001"), TD.Compact()); }),
            typeof(ApplicationException), "Item 2 of attribute 'Tags' of record 'Tagged' has the character U+0001");
        TestLog.Eq("Text List items with special characters are read back (ExcludeIfNull False)",
            "Title \"Doc\" Tags [\"a<b & c\", \"\\\"q\\\" 'a'\", \"x\\r\\ny\"]",
            ReadTags(XR.ToXml(t, TD.Compact()), XR.NoConfig(), XR.Defaults()));
    }

    // KI-88 (BUG-24): what is written is read back, in both modes. Child mode takes every child element of
    // the attribute's element, whatever its name; Sequence mode every element with the attribute's name.
    private static void BasicListRoundTrips()
    {
        RCTaggedRecord t = Tagged("alpha", "", " b ", "a<b");
        TestLog.Eq("round trip of a Text List, Child mode, platform defaults",
            "Title \"Doc\" Tags [\"alpha\", \"\", \" b \", \"a<b\"]", ReadTags(XR.ToXml(t, XR.Defaults()), XR.NoConfig(), XR.Defaults()));
        TestLog.Eq("round trip of a Text List, Sequence mode, platform defaults",
            "Title \"Doc\" Tags [\"alpha\", \"\", \" b \", \"a<b\"]", ReadTags(XR.ToXml(t, Sequence(XR.Defaults())), XR.NoConfig(), Sequence(XR.Defaults())));
        TestLog.Eq("round trip of a Text List, Sequence mode, ExcludeIfNull False",
            "Title \"Doc\" Tags [\"alpha\", \"\", \" b \", \"a<b\"]", ReadTags(XR.ToXml(t, Sequence(TD.Compact())), XR.NoConfig(), Sequence(XR.Defaults())));

        RCMeasuredRecord m = new RCMeasuredRecord(null);
        m.ssSTMeasured.ssLabel = "M";
        m.ssSTMeasured.ssCounts.Append(0);
        m.ssSTMeasured.ssCounts.Append(int.MinValue);
        m.ssSTMeasured.ssAmounts.Append(-0.001m);
        m.ssSTMeasured.ssAmounts.Append(79228162514264337593543950335m);
        string expected = "Label \"M\" Counts [0, -2147483648] Amounts [-0.001, 79228162514264337593543950335]";
        TestLog.Eq("round trip of an Integer List and a Decimal List, Child mode, platform defaults",
            expected, ReadMeasured(XR.ToXml(m, XR.Defaults()), XR.Defaults()));
        TestLog.Eq("round trip of an Integer List and a Decimal List, Sequence mode, platform defaults",
            expected, ReadMeasured(XR.ToXml(m, Sequence(XR.Defaults())), Sequence(XR.Defaults())));

        TestLog.Eq("Child mode: a Text List takes every child element of its element, whatever its name",
            "Title \"Doc\" Tags [\"a\", \"b\", \"c\"]",
            ReadTags("<Tagged><Title>Doc</Title><Tags><Item>a</Item><!-- c --><Value>b</Value><p:Tag xmlns:p=\"urn:p\">c</p:Tag></Tags></Tagged>", XR.NoConfig(), XR.Defaults()));
        TestLog.Eq("Sequence mode: a Text List takes the repeated elements around the record's other attributes",
            "Title \"Doc\" Tags [\"a\", \"b\"]",
            ReadTags("<Tagged><Tags>a</Tags><Title>Doc</Title><Tags>b</Tags></Tagged>", XR.NoConfig(), Sequence(XR.Defaults())));
    }

    // KI-89 (BUG-24): AttributeName renames the list's element (Child mode) or the repeated element
    // (Sequence mode), when writing and reading; the Child-mode items stay <Item>.
    private static void BasicListAttributeName()
    {
        RLRecordXmlConfigRecordList labels = XR.Config(XR.Record("Tagged", null, null, XR.Attr("Tags", "Labels")));
        RCAttributeXmlConfigRecord sequenceAttr = XR.Attr("Tags", "Label");
        sequenceAttr.ssSTAttributeXmlConfig.ssRecordListMode = "S";
        RLRecordXmlConfigRecordList label = XR.Config(XR.Record("Tagged", null, null, sequenceAttr));
        RCTaggedRecord t = Tagged("alpha", "beta");

        string child = XR.ToXml(t, labels, TD.Compact());
        TestLog.Eq("AttributeName renames a Text List's element (Child mode)",
            "<Tagged><Title>Doc</Title><Labels><Item>alpha</Item><Item>beta</Item></Labels></Tagged>", child);
        string sequence = XR.ToXml(t, label, TD.Compact());
        TestLog.Eq("AttributeName renames a Text List's repeated element (attribute RecordListMode S)",
            "<Tagged><Title>Doc</Title><Label>alpha</Label><Label>beta</Label></Tagged>", sequence);
        TestLog.Eq("AttributeName: a Text List is read from its renamed element (Child mode)",
            "Title \"Doc\" Tags [\"alpha\", \"beta\"]", ReadTags(child, labels, XR.Defaults()));
        TestLog.Eq("AttributeName: a Text List is read from its renamed repeated element (attribute RecordListMode S)",
            "Title \"Doc\" Tags [\"alpha\", \"beta\"]", ReadTags(sequence, label, XR.Defaults()));
    }
}
