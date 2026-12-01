// Release 2.1 values and configuration: the RecordXmlConfig lookup (KI-07, KI-50, KI-51), Decimal group
// separators (KI-52) and Binary Data as xs:base64Binary (KI-02). C# 5.

using System;
using OutSystems.NssXmlRecords;
using XmlRecordsTestTypes;

public static class ValuesAndConfigTests
{
    private const string LevelsRenamed3 =
        "<Level1><Name>one</Name><Child><Level2><Name>two</Name><Child><Level3><Renamed>three</Renamed></Level3></Child></Level2></Child></Level1>";
    private const string LevelsPlain =
        "<Level1><Name>one</Name><Child><Level2><Name>two</Name><Child><Level3><Name>three</Name></Level3></Child></Level2></Child></Level1>";
    private const string OrderNoXml =
        "<Order Id=\"7\"><OrderNo>N1</OrderNo><Customer Code=\"C9\"><Name>Ann</Name></Customer><Lines>"
        + "<OrderLine><Product>P</Product><Quantity>2</Quantity><Price>3.5</Price></OrderLine>"
        + "<OrderLine><Product>Q</Product><Quantity>2</Quantity><Price>3.5</Price></OrderLine></Lines></Order>";

    public static void Run()
    {
        ConfigLookup();
        ConfigNames();
        DuplicateConfig();
        DecimalGroupSeparators();
        BinaryData();
    }

    // KI-07: the key is matched against the record's path from its end: the longest suffix wins, and the
    // keys earlier versions matched (the root and the record, the record alone) still match.
    private static void ConfigLookup()
    {
        RLRecordXmlConfigRecordList parentOverRoot = XR.Config(
            XR.Record("Level1/Level3", null, null, XR.Attr("Name", "FromRoot")),
            XR.Record("Level2/Level3", null, null, XR.Attr("Name", "Renamed")));
        TestLog.Eq("keys \"Level2/Level3\" and \"Level1/Level3\": the key with the record's parent wins",
            LevelsRenamed3, XR.ToXml(TD.Levels(), parentOverRoot, XR.Zero()));

        RLRecordXmlConfigRecordList suffixOverName = XR.Config(
            XR.Record("Level3", null, null, XR.Attr("Name", "Plain")),
            XR.Record("Level2/Level3", null, null, XR.Attr("Name", "Renamed")));
        TestLog.Eq("keys \"Level2/Level3\" and \"Level3\": the longer key wins",
            LevelsRenamed3, XR.ToXml(TD.Levels(), suffixOverName, XR.Zero()));

        RLRecordXmlConfigRecordList fullOverSuffix = XR.Config(
            XR.Record("Level2/Level3", null, null, XR.Attr("Name", "Suffix")),
            XR.Record("Level1/Level2/Level3", null, null, XR.Attr("Name", "Renamed")));
        TestLog.Eq("keys \"Level1/Level2/Level3\" and \"Level2/Level3\": the full path wins",
            LevelsRenamed3, XR.ToXml(TD.Levels(), fullOverSuffix, XR.Zero()));

        RLRecordXmlConfigRecordList otherParent = XR.Config(XR.Record("Level1/Level2/Level3/Level3", null, null, XR.Attr("Name", "Renamed")),
            XR.Record("Other/Level3", null, null, XR.Attr("Name", "Renamed")));
        TestLog.Eq("a key whose parents are not the record's does not match",
            LevelsPlain, XR.ToXml(TD.Levels(), otherParent, XR.Zero()));

        RLRecordXmlConfigRecordList level2 = XR.Config(XR.Record("Level2/Level3", null, null, XR.Attr("Name", "Renamed")));
        RLLevel1RecordList read = new RLLevel1RecordList();
        XR.FromXml(LevelsRenamed3, read, level2, XR.Zero());
        TestLog.Eq("XmlToRecordList: key \"Level2/Level3\" configures the innermost record", "three",
            read.Length == 1 ? read[0].ssSTLevel1.ssChild.ssSTLevel2.ssChild.ssSTLevel3.ssName : "(" + read.Length + " records)");
    }

    // KI-50: a RecordName or attribute Name with spaces around it, or a RecordName with a '/' at its start
    // or end, names the same record or attribute as without them.
    private static void ConfigNames()
    {
        TestLog.Eq("RecordName with spaces around it (\" Order \") applies",
            OrderNoXml, XR.ToXml(TD.Order(), XR.Config(XR.Record(" Order ", null, null, XR.Attr("Number", "OrderNo"))), TD.Compact()));
        TestLog.Eq("attribute Name with spaces around it (\" Number \") applies",
            OrderNoXml, XR.ToXml(TD.Order(), XR.Config(XR.Record("Order", null, null, XR.Attr(" Number ", "OrderNo"))), TD.Compact()));
        TestLog.Eq("RecordName with a leading / (\"/Order\") applies",
            OrderNoXml, XR.ToXml(TD.Order(), XR.Config(XR.Record("/Order", null, null, XR.Attr("Number", "OrderNo"))), TD.Compact()));
        TestLog.Eq("hierarchical RecordName with spaces around its names (\"Level2 / Level3 \") applies",
            LevelsRenamed3, XR.ToXml(TD.Levels(), XR.Config(XR.Record("Level2 / Level3 ", null, null, XR.Attr("Name", "Renamed"))), XR.Zero()));
        TestLog.Eq("RecordName is still case-sensitive (\"order\" doesn't apply)",
            XR.ToXml(TD.Order(), XR.NoConfig(), TD.Compact()),
            XR.ToXml(TD.Order(), XR.Config(XR.Record("order", null, null, XR.Attr("Number", "OrderNo"))), TD.Compact()));
    }

    // KI-51: two entries for the same record or attribute are a configuration error that names it.
    private static void DuplicateConfig()
    {
        TestLog.Throws("RecordName \"Order\" and \"/Order\": ApplicationException naming Order",
            XR.Throws(delegate { XR.ToXml(TD.Order(), XR.Config(XR.Record("Order", null, null), XR.Record("/Order", null, null)), XR.Raw()); }),
            typeof(ApplicationException), "RecordName 'Order'");
        TestLog.Throws("RecordName \"Order\" and \" Order\": ApplicationException naming Order",
            XR.Throws(delegate { XR.ToXml(TD.Order(), XR.Config(XR.Record("Order", null, null), XR.Record(" Order", null, null)), XR.Raw()); }),
            typeof(ApplicationException), "RecordName 'Order'");
        TestLog.Throws("attribute Name \"Number\" and \"Number \": ApplicationException naming Number and its record",
            XR.Throws(delegate { XR.ToXml(TD.Order(), XR.Config(XR.Record("Order", null, null, XR.Attr("Number"), XR.Attr("Number "))), XR.Raw()); }),
            typeof(ApplicationException), "RecordName 'Order' has more than one AttributeXmlConfig with Name 'Number'");
        TestLog.Throws("XmlToRecordList: the same RecordName twice: ApplicationException naming it",
            XR.Throws(delegate { XR.FromXml("<Test><Attribute1>a</Attribute1></Test>", new RLTestRecordList(), XR.Config(XR.Record("Test", null, null), XR.Record("Test", null, null)), XR.Defaults()); }),
            typeof(ApplicationException), "RecordName 'Test'");
    }

    // KI-52: xs:decimal has no group separators; TypeDecimalCulture's are accepted only where its group
    // sizes put them, so a misplaced one (a decimal comma, a typo) is an error, not a value 10 or 100 times larger.
    private static void DecimalGroupSeparators()
    {
        TestLog.Eq("Decimal 1,234.5 (en-US group separator) reads 1234.5", 1234.5M, Amount("1,234.5", XR.Defaults()));
        TestLog.Eq("Decimal -1,234,567.25 reads -1234567.25", -1234567.25M, Amount("-1,234,567.25", XR.Defaults()));
        TestLog.Eq("Decimal 1234.5 without group separators reads 1234.5", 1234.5M, Amount("1234.5", XR.Defaults()));
        RCDefaultXmlConfigRecord de = XR.Defaults();
        de.ssSTDefaultXmlConfig.ssTypeDecimalCulture = "de-DE";
        TestLog.Eq("TypeDecimalCulture de-DE reads 1.234.567,5", 1234567.5M, Amount("1.234.567,5", de));

        GroupError("Decimal 2,5 with en-US is an error naming TypeDecimalCulture, not 25", "2,5", XR.Defaults());
        GroupError("Decimal 1,2 with en-US is an error naming TypeDecimalCulture, not 12", "1,2", XR.Defaults());
        GroupError("Decimal 1,2345 with en-US is an error naming TypeDecimalCulture, not 12345", "1,2345", XR.Defaults());
        GroupError("Decimal 1,23,456 with en-US is an error naming TypeDecimalCulture", "1,23,456", XR.Defaults());
        GroupError("Decimal 1.234,5 with en-US is an error naming TypeDecimalCulture", "1.234,5", XR.Defaults());
        GroupError("TypeDecimalCulture de-DE: 2.5 is an error naming TypeDecimalCulture, not 25", "2.5", de);

        Exception hidden = XR.Throws(delegate { TD.ReadAllTypes("<AllTypes><Amount>2,5</Amount></AllTypes>", XR.Defaults(), false); });
        TestLog.Check("ShowXmlInLogs False: a misplaced Decimal group separator names the element and type, not the value",
            hidden is ApplicationException && hidden.InnerException == null
            && hidden.Message == "Unable to convert xml value to structure type. Element: Amount; Type: Decimal - set the ShowXmlInLogs input to True for more details",
            TestLog.Describe(hidden));
    }

    // KI-02: Binary Data is xs:base64Binary both ways; an empty one is empty text.
    private static void BinaryData()
    {
        RCAllTypesRecord blob = new RCAllTypesRecord(null);
        blob.ssSTAllTypes.ssBlob = new byte[] { 0, 255, 16, 32, 64 };
        TestLog.Eq("Binary Data 00 FF 10 20 40 is written as base64 AP8QIEA=", "AP8QIEA=", TD.Element(XR.ToXml(blob, TD.Compact()), "Blob"));

        RLRecordXmlConfigRecordList asAttribute = XR.Config(XR.Record("AllTypes", null, null, XR.Attr("Blob", "Attr_Blob")));
        TestLog.Check("Binary Data in an XML attribute (Attr_) is written as base64",
            XR.ToXml(TD.AllTypes(), asAttribute, TD.Compact()).StartsWith("<AllTypes Blob=\"AQID\">", StringComparison.Ordinal),
            XR.ToXml(TD.AllTypes(), asAttribute, TD.Compact()));

        RCAttributeXmlConfigRecord nullable = XR.Attr("Blob");
        nullable.ssSTAttributeXmlConfig.ssNullableValue = "System.Byte[]";
        RLRecordXmlConfigRecordList byteArrayNull = XR.Config(XR.Record("AllTypes", null, null, nullable));
        TestLog.Check("NullableValue System.Byte[] still leaves out a Binary Data attribute with data",
            !XR.ToXml(TD.AllTypes(), byteArrayNull, XR.Raw()).Contains("Blob"), XR.ToXml(TD.AllTypes(), byteArrayNull, XR.Raw()));
        TestLog.Check("NullableValue System.Byte[] still leaves out an empty Binary Data attribute",
            !XR.ToXml(new RCAllTypesRecord(null), byteArrayNull, XR.Raw()).Contains("Blob"), XR.ToXml(new RCAllTypesRecord(null), byteArrayNull, XR.Raw()));

        TestLog.Eq("Binary Data base64 with line breaks and spaces is read", "AP8QIEA=", ReadBlob("AP8Q\r\n IEA=", true));
        TestLog.Eq("Binary Data from an empty element is empty", "", ReadBlob("", true));

        string roundTrip;
        try
        {
            RLAllTypesRecordList all = new RLAllTypesRecordList();
            XR.FromXml(XR.ToXml(blob, XR.Defaults()), all, XR.Defaults());
            roundTrip = all.Length == 1 ? Convert.ToBase64String(all[0].ssSTAllTypes.ssBlob) : "(" + all.Length + " records)";
        }
        catch (Exception ex) { roundTrip = TestLog.Describe(ex); }
        TestLog.Eq("round trip of Binary Data, platform defaults", "AP8QIEA=", roundTrip);

        Exception shown = XR.Throws(delegate { TD.ReadAllTypes("<AllTypes><Blob>not base64!</Blob></AllTypes>", XR.Defaults(), true); });
        TestLog.Check("Binary Data that isn't base64: ApplicationException naming Blob (inner FormatException)",
            shown is ApplicationException && shown.Message.StartsWith("Unable to convert xml value to structure type. Element: Blob; Value: ", StringComparison.Ordinal)
            && shown.InnerException != null && shown.InnerException.GetType() == typeof(FormatException),
            TestLog.Describe(shown));
        Exception hidden = XR.Throws(delegate { TD.ReadAllTypes("<AllTypes><Blob>not base64!</Blob></AllTypes>", XR.Defaults(), false); });
        TestLog.Check("ShowXmlInLogs False: a Binary Data error names the element and type, not the value",
            hidden is ApplicationException && hidden.InnerException == null
            && hidden.Message == "Unable to convert xml value to structure type. Element: Blob; Type: Binary Data - set the ShowXmlInLogs input to True for more details",
            TestLog.Describe(hidden));
    }

    private static object Amount(string text, RCDefaultXmlConfigRecord defaults)
    {
        try { return TD.ReadAllTypes("<AllTypes><Amount>" + text + "</Amount></AllTypes>", defaults, true).ssAmount; }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string ReadBlob(string text, bool showXmlInLogs)
    {
        try
        {
            byte[] b = TD.ReadAllTypes("<AllTypes><Blob>" + text + "</Blob></AllTypes>", XR.Defaults(), showXmlInLogs).ssBlob;
            return b == null ? "(null)" : Convert.ToBase64String(b);
        }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    /// <summary>The read fails with "Unable to convert xml value ... Element: Amount; Value: ..." and an inner
    /// FormatException whose message names TypeDecimalCulture.</summary>
    private static void GroupError(string name, string text, RCDefaultXmlConfigRecord defaults)
    {
        Exception ex = XR.Throws(delegate { TD.ReadAllTypes("<AllTypes><Amount>" + text + "</Amount></AllTypes>", defaults, true); });
        TestLog.Check(name, ex is ApplicationException
            && ex.Message.StartsWith("Unable to convert xml value to structure type. Element: Amount; Value: " + text + "; ", StringComparison.Ordinal)
            && ex.InnerException != null && ex.InnerException.GetType() == typeof(FormatException)
            && ex.InnerException.Message.Contains("TypeDecimalCulture"),
            TestLog.Describe(ex));
    }
}
