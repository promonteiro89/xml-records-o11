// Record types in the shapes Service Studio generates for an app, which the repository's older test types
// don't have (TestRecordTypes.cs: ENInvoiceEntityRecord, RLInvoiceList, STTaggedStructure):
// - an entity is EN<Name>EntityRecord with private _ss fields behind properties; an aggregate returns it
//   wrapped in RC<Name>Record, and an entity-typed variable or list holds it bare (RL<Name>List);
// - a Text List attribute is a BasicTypeList<string>, a list of a basic type, not a RecordList.
// Expected values: the action descriptions (the element is named after the entity or structure) and the
// backlog's agreed fixes for BUG-24 and BUG-26 (KI-60, KI-61, KI-80). C# 5.

using System;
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
        TextList();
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

    // BUG-26: the bare EN<Name>EntityRecord of an entity-typed variable or list is named after the type with
    // only "Entity" removed, so it writes <InvoiceEntityRecord> (KI-60, open: writing changes in 3.0) and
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

        // what works today and has to keep working: the type's own name, as written and as RecordName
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

        // what works today: the names as written now
        RLLedgerRecordList back = new RLLedgerRecordList();
        failure = XR.Throws(delegate { XR.FromXml(XR.ToXml(ledger, XR.Raw()), back, childRead); });
        TestLog.Check("round trip of a structure with entity-typed attributes (<InvoiceEntityRecord>), RecordMode Child",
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
}
