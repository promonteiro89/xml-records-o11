// Record types in the shapes Service Studio generates for an app, which the repository's older test types
// don't have (TestRecordTypes.cs: ENInvoiceEntityRecord, RLInvoiceList, STTaggedStructure):
// - an entity is EN<Name>EntityRecord with private _ss fields behind properties; an aggregate returns it
//   wrapped in RC<Name>Record, and an entity-typed variable or list holds it bare (RL<Name>List);
// - a Text List attribute is a BasicTypeList<string>, a list of a basic type, not a RecordList.
// Expected values: the action descriptions (the element is named after the entity or structure) and the
// backlog's agreed fixes for BUG-24 and BUG-26 (KI-60, KI-61). C# 5.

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

    // KI-60 (BUG-26): the bare EN<Name>EntityRecord of an entity-typed variable or list is named after the
    // type with only "Entity" removed, so it writes <InvoiceEntityRecord> and can't read <Invoice>.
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
