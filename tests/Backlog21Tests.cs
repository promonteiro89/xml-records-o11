// Confirmed defects of the 2.1 backlog that the other suites don't check yet, each as a check of the
// agreed behaviour, registered Open in KnownIssues.cs until its fix lands:
//   KI-62 (BUG-10) nested records and lists looked up in the wrong place
//   KI-63 (BUG-11) content (Cont_) and text-only elements
//   KI-64 (BUG-12) a blank but not empty value throws for Integer, Long Integer, Decimal and Boolean
//   KI-65 (BUG-25) NullableValue compared with the .NET text of the value
// Ported from the lead review's probes (R1, R2b, R3, R4, R5, R6, R9, M5, W10, C5). C# 5.

using System;
using System.Globalization;
using System.Text;
using OutSystems.NssXmlRecords;
using XmlRecordsTestTypes;

public static class Backlog21Tests
{
    public static void Run()
    {
        NestedLookup();
        Content();
        BlankValues();
        NullableValue();
    }

    private static string Lit(string s) { return TestLog.Lit(s); }

    /// <summary>Reads Orders, or the exception's description.</summary>
    private static string Orders(string xml, RLRecordXmlConfigRecordList config, bool ignoreNs)
    {
        try
        {
            RLOrderRecordList l = new RLOrderRecordList();
            XR.Ext.MssXmlToRecordList(xml, l, config, ignoreNs, "", XR.Defaults(), true, false, true);
            return TD.Show(l);
        }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static RCPartRecord Part(long id, string label)
    {
        RCPartRecord p = new RCPartRecord(null);
        p.ssSTPart.ssAttr_Id = id;
        p.ssSTPart.ssLabel = label;
        return p;
    }

    private static string Show(STAssemblyStructure a)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Id=" + a.ssAttr_Id + " Label=" + Lit(a.ssLabel) + " Rev=" + Lit(a.ssAttr_Rev)
            + " MainPart{Id=" + a.ssMainPart.ssSTPart.ssAttr_Id + ",Label=" + Lit(a.ssMainPart.ssSTPart.ssLabel) + "} Parts=" + a.ssParts.Length);
        for (int i = 0; i < a.ssParts.Length; i++) sb.Append("[" + a.ssParts[i].ssSTPart.ssAttr_Id + "," + Lit(a.ssParts[i].ssSTPart.ssLabel) + "]");
        return sb.ToString();
    }

    // KI-62 (BUG-10). Agreed rules: a record or list is read only from its own element; list items are the
    // child elements that match the item's name; the Child-mode wrapper is unwrapped by RecordMode, not
    // because an attribute has the structure's name; a hierarchical key applies on every read path.
    private static void NestedLookup()
    {
        RLRecordXmlConfigRecordList none = XR.NoConfig();
        TestLog.Eq("a list wrapper holding only a comment gives no items",
            "1:{7|N1|||lines 0}", Orders("<Order Id=\"7\"><Number>N1</Number><Lines><!-- none --></Lines></Order>", none, false));
        TestLog.Eq("an empty list wrapper with an XML attribute gives no items",
            "1:{7|N1|||lines 0}", Orders("<Order Id=\"7\"><Number>N1</Number><Lines Mark=\"x\"/></Order>", none, false));
        TestLog.Eq("a list wrapper whose children aren't items (<Line>) gives no items",
            "1:{7|N1|||lines 0}", Orders("<Order Id=\"7\"><Number>N1</Number><Lines><Line><Product>P</Product></Line></Lines></Order>", none, false));

        // round trips with the platform defaults and no XmlConfig
        RCShopRecord s = new RCShopRecord(null);
        s.ssSTShop.ssAttr_Id = 7;
        s.ssSTShop.ssNumber = "S";
        s.ssSTShop.ssLines.Append(TD.Line("P", 2, 3.5M));
        s.ssSTShop.ssOrder.ssSTOrder.ssAttr_Id = 1;
        s.ssSTShop.ssOrder.ssSTOrder.ssNumber = "N1";
        string shopXml = XR.ToXml(s, XR.Defaults());
        string shop;
        try
        {
            RLShopRecordList l = new RLShopRecordList();
            XR.FromXml(shopXml, l, XR.Defaults());
            shop = "Shop.Lines=" + l[0].ssSTShop.ssLines.Length + " Shop.Order.Lines=" + l[0].ssSTShop.ssOrder.ssSTOrder.ssLines.Length;
        }
        catch (Exception ex) { shop = TestLog.Describe(ex); }
        TestLog.Eq("round trip: a nested Order without lines doesn't take its parent's line", "Shop.Lines=1 Shop.Order.Lines=0", shop);

        RCPersonRecord p = new RCPersonRecord(null);
        p.ssSTPerson.ssName = "Bob";
        p.ssSTPerson.ssHome.ssSTAddress.ssAttr_Type = "Billing";
        p.ssSTPerson.ssHome.ssSTAddress.ssAddress = "123 Main St";
        string person;
        try
        {
            RLPersonRecordList l = new RLPersonRecordList();
            XR.FromXml(XR.ToXml(p, XR.Defaults()), l, XR.Defaults());
            STAddressStructure h = l[0].ssSTPerson.ssHome.ssSTAddress;
            person = "Type=" + Lit(h.ssAttr_Type) + " Address=" + Lit(h.ssAddress) + " City=" + Lit(h.ssCity);
        }
        catch (Exception ex) { person = TestLog.Describe(ex); }
        TestLog.Eq("round trip: a nested record with an attribute named like its structure (Address) keeps its values",
            "Type=\"Billing\" Address=\"123 Main St\" City=\"\"", person);

        // the Part's Id 0 is its NullableValue, so the empty MainPart is left out; its parent has an Id too
        RCAttributeXmlConfigRecord idZero = XR.Attr("Attr_Id");
        idZero.ssSTAttributeXmlConfig.ssNullableValue = "0";
        RCAttributeXmlConfigRecord child = XR.Attr("MainPart");
        child.ssSTAttributeXmlConfig.ssRecordMode = "C";
        RLRecordXmlConfigRecordList cfg = XR.Config(XR.Record("Part", null, null, idZero), XR.Record("Assembly", null, null, child));
        RCAssemblyRecord a = new RCAssemblyRecord(null);
        a.ssSTAssembly.ssAttr_Id = 1;
        string assembly;
        try
        {
            RLAssemblyRecordList l = new RLAssemblyRecordList();
            XR.FromXml(XR.ToXml(a, cfg, XR.Defaults()), l, cfg, XR.Defaults());
            assembly = Show(l[0].ssSTAssembly);
        }
        catch (Exception ex) { assembly = TestLog.Describe(ex); }
        TestLog.Eq("round trip: a missing nested record (Child mode) doesn't take its parent's XML attribute",
            "Id=1 Label=\"\" Rev=\"\" MainPart{Id=0,Label=\"\"} Parts=0", assembly);

        TestLog.Eq("a comment in a Child-mode wrapper doesn't empty the record",
            "1:{0||C9|Ann|lines 0}", Orders("<Order><Customer><!-- c --><Customer Code=\"C9\"><Name>Ann</Name></Customer></Customer></Order>", none, false));

        RLRecordXmlConfigRecordList prefixed = XR.Config(
            XR.Record("Order", "p:Order", null, XR.Attr("Lines", "p:Lines"), XR.Attr("Number", "p:Number")),
            XR.Record("OrderLine", "p:OrderLine", null, XR.Attr("Product", "p:Product")));
        TestLog.Eq("list items with a prefixed EffectiveName (p:OrderLine) are read",
            "1:{0|N1|||lines 1[P,0,0.0]}",
            Orders("<p:Order xmlns:p=\"urn:po\"><p:Number>N1</p:Number><p:Lines><p:OrderLine><p:Product>P</p:Product></p:OrderLine></p:Lines></p:Order>", prefixed, false));

        RLRecordXmlConfigRecordList hierarchical = XR.Config(XR.Record("Order/OrderLine", null, null, XR.Attr("Product", "ItemName")));
        TestLog.Eq("a hierarchical key (Order/OrderLine) applies to list items repeated under the attribute's name",
            "1:{0||||lines 2[P,0,0.0][Q,0,0.0]}",
            Orders("<Order><Lines><ItemName>P</ItemName></Lines><Lines><ItemName>Q</ItemName></Lines></Order>", hierarchical, false));
    }

    // KI-63 (BUG-11). Agreed: content is all the element's direct text and CDATA; a record with a content
    // attribute gives its text to that attribute only.
    private static void Content()
    {
        RCMixedNoteRecord n = new RCMixedNoteRecord(null);
        n.ssSTMixedNote.ssAttr_Lang = "en";
        n.ssSTMixedNote.ssCont_Text = "hello";
        string roundTrip;
        try
        {
            RLMixedNoteRecordList l = new RLMixedNoteRecordList();
            XR.FromXml(XR.ToXml(n, XR.Defaults()), l, XR.Defaults());
            roundTrip = "Lang=" + Lit(l[0].ssSTMixedNote.ssAttr_Lang) + " Text=" + Lit(l[0].ssSTMixedNote.ssCont_Text)
                + " Author=" + Lit(l[0].ssSTMixedNote.ssAuthor) + " CreatedAt=" + TestLog.Show(l[0].ssSTMixedNote.ssCreatedAt);
        }
        catch (Exception ex) { roundTrip = TestLog.Describe(ex); }
        TestLog.Eq("round trip: a record with content and an empty Date Time attribute",
            "Lang=\"en\" Text=\"hello\" Author=\"\" CreatedAt=" + TestLog.Show(XR.NullDate), roundTrip);

        string text;
        try
        {
            RLMixedNoteRecordList l = new RLMixedNoteRecordList();
            XR.FromXml("<MixedNote Lang=\"en\">hello<CreatedAt>2024-01-15</CreatedAt></MixedNote>", l, XR.Defaults());
            text = "Text=" + Lit(l[0].ssSTMixedNote.ssCont_Text) + " Author=" + Lit(l[0].ssSTMixedNote.ssAuthor);
        }
        catch (Exception ex) { text = TestLog.Describe(ex); }
        TestLog.Eq("the text of a record with a content attribute goes to that attribute only", "Text=\"hello\" Author=\"\"", text);

        string split;
        try
        {
            RLNoteRecordList l = new RLNoteRecordList();
            XR.FromXml("<Note Lang=\"en\">one<!-- c --><![CDATA[two]]></Note>", l, XR.Defaults());
            split = Lit(l[0].ssSTNote.ssCont_Text);
        }
        catch (Exception ex) { split = TestLog.Describe(ex); }
        TestLog.Eq("content is all the element's text and CDATA, not only the first text node", "\"onetwo\"", split);
    }

    // KI-64 (BUG-12). Agreed: a blank value keeps the attribute's default for every type but Text, as an
    // empty element and dates already do.
    private static void BlankValues()
    {
        string[][] cases = {
            new[] { "an XML attribute of only a space keeps an Integer's default", "<AllTypes Number=\" \"/>" },
            new[] { "an XML attribute of only a space keeps a Long Integer's default", "<AllTypes BigNumber=\" \"/>" },
            new[] { "an empty CDATA section keeps an Integer's default", "<AllTypes><Number><![CDATA[]]></Number></AllTypes>" },
            new[] { "a comment alone keeps a Decimal's default", "<AllTypes><Amount><!-- c --></Amount></AllTypes>" },
            new[] { "a CDATA section of a space keeps a Boolean's default", "<AllTypes><Flag><![CDATA[ ]]></Flag></AllTypes>" },
        };
        foreach (string[] c in cases)
        {
            string xml = c[1];
            string got;
            try
            {
                STAllTypesStructure s = TD.ReadAllTypes(xml, XR.Defaults());
                got = "Number=" + s.ssNumber + " BigNumber=" + s.ssBigNumber + " Amount=" + s.ssAmount.ToString(CultureInfo.InvariantCulture) + " Flag=" + s.ssFlag;
            }
            catch (Exception ex) { got = TestLog.Describe(ex); }
            TestLog.Eq(c[0], "Number=0 BigNumber=0 Amount=0.0 Flag=False", got);
        }
    }

    // KI-65 (BUG-25). Agreed: NullableValue is compared with the text written, with the invariant .NET text
    // (so "False" keeps working) and by value for numbers; the thread culture's text no longer matches.
    private static void NullableValue()
    {
        RCAllTypesRecord r = new RCAllTypesRecord(null);
        RCAttributeXmlConfigRecord flag = XR.Attr("Flag");
        flag.ssSTAttributeXmlConfig.ssNullableValue = "false";
        string x = XR.ToXml(r, XR.Config(XR.Record("AllTypes", null, null, flag)), TD.Compact());
        TestLog.Check("NullableValue \"false\" (the text written) leaves out a Boolean false", !x.Contains("<Flag>"), x);

        RCAttributeXmlConfigRecord amount = XR.Attr("Amount");
        amount.ssSTAttributeXmlConfig.ssNullableValue = "0";
        x = XR.ToXml(r, XR.Config(XR.Record("AllTypes", null, null, amount)), TD.Compact());
        TestLog.Check("NullableValue \"0\" leaves out a Decimal 0.0 (compared by value)", !x.Contains("<Amount>"), x);

        string pt = null;
        XR.InCulture("pt-PT", delegate {
            RCAllTypesRecord rec = new RCAllTypesRecord(null);
            rec.ssSTAllTypes.ssAmount = 1.5M;
            RCAttributeXmlConfigRecord a = XR.Attr("Amount");
            a.ssSTAttributeXmlConfig.ssNullableValue = "1,5";
            pt = XR.ToXml(rec, XR.Config(XR.Record("AllTypes", null, null, a)), TD.Compact());
        });
        TestLog.Check("pt-PT thread culture: NullableValue \"1,5\" doesn't leave out a Decimal written 1.5",
            pt.Contains("<Amount>1.5</Amount>"), pt);
    }
}
