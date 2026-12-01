// XmlToRecordList: where each attribute of a record is read from (the table "How XmlToRecordList finds
// values" in tests/README.md): nested records and lists from their own element, the items of a list,
// content (Cont_), records that hold only text, and blank values. C# 5.

using System;
using System.Globalization;
using OutSystems.NssXmlRecords;
using XmlRecordsTestTypes;

public static class ReaderLookupTests
{
    public static void Run()
    {
        ListItems();
        NestedRecords();
        Unwrapping();
        Content();
        TextOnlyRecords();
        BlankValues();
    }

    // KI-70, KI-73: a list's items are the elements named after the item inside its own element; if it
    // has none, the repeated elements named after the list that hold a value of the item; with no own
    // element, the items directly in the record. A wrapper is never an item, and nothing is read from
    // the parent of the record.
    private static void ListItems()
    {
        TestLog.Eq("a list wrapper holding only a comment gives no item", "1:{7|N1|||lines 0}",
            Orders("<Order Id=\"7\"><Number>N1</Number><Lines><!-- none --></Lines></Order>", XR.NoConfig()));
        TestLog.Eq("a list wrapper with only an XML attribute that is not the item's gives no item", "1:{7|N1|||lines 0}",
            Orders("<Order Id=\"7\"><Number>N1</Number><Lines Mark=\"x\"/></Order>", XR.NoConfig()));
        TestLog.Eq("a list wrapper holding elements that are not items gives no item", "1:{7|N1|||lines 0}",
            Orders("<Order Id=\"7\"><Number>N1</Number><Lines><Line><Product>P</Product><Quantity>2</Quantity><Price>3.5</Price></Line></Lines></Order>", XR.NoConfig()));
        TestLog.Eq("repeated list elements: only those holding a value of the item are items", "1:{1||||lines 1[A,0,0.0]}",
            Orders("<Order Id=\"1\"><Lines><Product>A</Product></Lines><Lines><!-- c --></Lines></Order>", XR.NoConfig()));

        // guards: the forms that are read without configuring them
        TestLog.Eq("list items without a wrapper are still read", "1:{7|N1|||lines 1[P,2,3.5]}",
            Orders("<Order Id=\"7\"><Number>N1</Number><OrderLine><Product>P</Product><Quantity>2</Quantity><Price>3.5</Price></OrderLine></Order>", XR.NoConfig()));
        TestLog.Eq("an empty list wrapper gives no item", "1:{7|N1|||lines 0}",
            Orders("<Order Id=\"7\"><Number>N1</Number><Lines></Lines></Order>", XR.NoConfig()));

        // the writer leaves the nested order's empty Lines out (ExcludeIfNull True); the Shop has its own Lines
        RCShopRecord shop = new RCShopRecord(null);
        shop.ssSTShop.ssAttr_Id = 7;
        shop.ssSTShop.ssNumber = "S";
        shop.ssSTShop.ssLines.Append(TD.Line("P", 2, 3.5M));
        shop.ssSTShop.ssOrder.ssSTOrder.ssAttr_Id = 1;
        shop.ssSTShop.ssOrder.ssSTOrder.ssNumber = "N1";
        string shopXml = XR.ToXml(shop, XR.Defaults());
        string shopRead;
        try
        {
            RLShopRecordList shops = new RLShopRecordList();
            XR.FromXml(shopXml, shops, XR.Defaults());
            STShopStructure s = shops[0].ssSTShop;
            shopRead = "Shop lines " + s.ssLines.Length + ", Order " + TD.Show(s.ssOrder.ssSTOrder);
        }
        catch (Exception ex) { shopRead = TestLog.Describe(ex); }
        TestLog.Check("round trip, platform defaults: a nested Order without lines takes none from its parent Shop",
            shopRead == "Shop lines 1, Order 1|N1|||lines 0", shopRead + " from " + TestLog.Lit(shopXml));

        // KI-73: the item's config is looked up under Order/OrderLine, as the writer does, also for
        // repeated elements
        TestLog.Eq("repeated list elements use the item's hierarchical config (key Order/OrderLine)", "1:{0||||lines 2[P,0,0.0][Q,0,0.0]}",
            Orders("<Order><Lines><ItemName>P</ItemName></Lines><Lines><ItemName>Q</ItemName></Lines></Order>",
                XR.Config(XR.Record("Order/OrderLine", null, null, XR.Attr("Product", "ItemName")))));
    }

    // KI-71: a nested record is read only from its own element; without one it keeps its default.
    private static void NestedRecords()
    {
        string levels;
        try
        {
            RLLevel1RecordList l = new RLLevel1RecordList();
            XR.FromXml("<Level1 Name=\"one\"/>", l, XR.Defaults());
            STLevel1Structure one = l[0].ssSTLevel1;
            levels = one.ssName + "|" + one.ssChild.ssSTLevel2.ssName + "|" + one.ssChild.ssSTLevel2.ssChild.ssSTLevel3.ssName;
        }
        catch (Exception ex) { levels = TestLog.Describe(ex); }
        TestLog.Eq("nested records missing from an attribute-only record get no value from it", "one||", levels);

        TestLog.Eq("an XML attribute of the order is not given to its missing customer (Code)", "1:{7||||lines 0}",
            Orders("<Order Id=\"7\" Code=\"X\"/>", XR.NoConfig()));
        TestLog.Eq("the text of an order holding only text is not given to its missing customer", "1:{7|abc|||lines 0}",
            Orders("<Order Id=\"7\">abc</Order>", XR.NoConfig()));

        // the empty MainPart is left out by the writer; the Assembly's own Id is an XML attribute
        RCAttributeXmlConfigRecord partId = XR.Attr("Attr_Id");
        partId.ssSTAttributeXmlConfig.ssNullableValue = "0";
        RCAttributeXmlConfigRecord mainPart = XR.Attr("MainPart");
        mainPart.ssSTAttributeXmlConfig.ssRecordMode = "C";
        RLRecordXmlConfigRecordList assemblyConfig = XR.Config(XR.Record("Part", null, null, partId), XR.Record("Assembly", null, null, mainPart));
        RCAssemblyRecord assembly = new RCAssemblyRecord(null);
        assembly.ssSTAssembly.ssAttr_Id = 1;
        string assemblyXml = XR.ToXml(assembly, assemblyConfig, XR.Defaults());
        string assemblyRead;
        try
        {
            RLAssemblyRecordList assemblies = new RLAssemblyRecordList();
            XR.FromXml(assemblyXml, assemblies, assemblyConfig, XR.Defaults());
            STAssemblyStructure a = assemblies[0].ssSTAssembly;
            assemblyRead = "Id=" + a.ssAttr_Id + " MainPart.Id=" + a.ssMainPart.ssSTPart.ssAttr_Id + " Parts=" + a.ssParts.Length;
        }
        catch (Exception ex) { assemblyRead = TestLog.Describe(ex); }
        TestLog.Check("round trip, platform defaults: an absent Child-mode MainPart doesn't take the Assembly's Id",
            assemblyRead == "Id=1 MainPart.Id=0 Parts=0", assemblyRead + " from " + TestLog.Lit(assemblyXml));
    }

    // KI-72: a nested record's element is unwrapped (the record read from the element inside) by
    // RecordMode: in Child mode when it holds one element named after the record; in Sequence mode (the
    // default) only when it also has no XML attributes and no text, and the record has no attribute of
    // that name.
    private static void Unwrapping()
    {
        RCPersonRecord person = new RCPersonRecord(null);
        person.ssSTPerson.ssName = "Bob";
        person.ssSTPerson.ssHome.ssSTAddress.ssAttr_Type = "Billing";
        person.ssSTPerson.ssHome.ssSTAddress.ssAddress = "123 Main St";
        TestLog.Eq("round trip, platform defaults: Person.Home keeps its Type and its empty City", "Bob|Billing|123 Main St|",
            PersonRoundTrip(person, XR.NoConfig()));
        RCAttributeXmlConfigRecord homeChild = XR.Attr("Home");
        homeChild.ssSTAttributeXmlConfig.ssRecordMode = "C";
        TestLog.Eq("round trip, Home in Child mode: Person.Home keeps its Type and its empty City", "Bob|Billing|123 Main St|",
            PersonRoundTrip(person, XR.Config(XR.Record("Person", null, null, homeChild))));
        TestLog.Eq("Sequence mode: an element named like an attribute of the record is not unwrapped", "1:{Bob||123 Main St|}",
            People("<Person><Name>Bob</Name><Home><Address>123 Main St</Address></Home></Person>"));

        TestLog.Eq("a comment in a Child-mode wrapper: the customer is still read", "1:{0||C9|Ann|lines 0}",
            Orders("<Order><Customer><!-- c --><Customer Code=\"C9\"><Name>Ann</Name></Customer></Customer></Order>", XR.NoConfig()));
        TestLog.Eq("a Child-mode wrapper without configuring it is still unwrapped", "1:{0||C9|Ann|lines 0}",
            Orders("<Order><Customer><Customer Code=\"C9\"><Name>Ann</Name></Customer></Customer></Order>", XR.NoConfig()));
    }

    // KI-74: content is all the text and CDATA directly in the record element, trimmed.
    private static void Content()
    {
        TestLog.Eq("Cont_ text followed by a CDATA section is read whole", "Hello world", NoteText("<Note Lang=\"en\">Hello <![CDATA[world]]></Note>"));
        TestLog.Eq("Cont_ text split by a comment is read whole", "HelloWorld", NoteText("<Note Lang=\"en\">Hello<!-- c -->World</Note>"));
        TestLog.Eq("Cont_ text split by a child element: the element's text is not content", "Olámundo", NoteText("<Note Lang=\"pt\">Olá<b>x</b>mundo</Note>"));
        TestLog.Eq("Cont_ in a CDATA section only", "a & <b>", NoteText("<Note Lang=\"en\"><![CDATA[ a & <b> ]]></Note>"));

        // KI-75: a record with a content attribute gives the element's text to that attribute only
        RCMixedNoteRecord note = new RCMixedNoteRecord(null);
        note.ssSTMixedNote.ssAttr_Lang = "en";
        note.ssSTMixedNote.ssCont_Text = "hello";
        string noteXml = XR.ToXml(note, XR.Defaults());
        TestLog.Check("round trip, platform defaults: content next to an empty Text and an empty Date Time",
            MixedNotes(noteXml) == "1:{en|hello||1900-01-01T00:00:00}", MixedNotes(noteXml) + " from " + TestLog.Lit(noteXml));
        TestLog.Eq("a record with a content attribute: its text is not given to its other attributes", "1:{en|hello||1900-01-01T00:00:00}",
            MixedNotes("<MixedNote Lang=\"en\">hello</MixedNote>"));
        TestLog.Eq("content next to child elements", "1:{en|hello|Ann|2024-01-15T00:00:00}",
            MixedNotes("<MixedNote Lang=\"en\">hello<Author>Ann</Author><CreatedAt>2024-01-15</CreatedAt></MixedNote>"));
    }

    // KI-76: whether a record element holds child elements is decided by its elements: comments and
    // CDATA sections are not child elements. A record without a content attribute whose element holds
    // only text gives it to every basic attribute (as <Test>abc</Test> does).
    private static void TextOnlyRecords()
    {
        TestLog.Eq("a record element holding only a CDATA section gives its text to every attribute", "1:{abc,abc,abc,abc}",
            Tests("<Test><![CDATA[abc]]></Test>"));
        TestLog.Eq("a record element holding text split by a comment gives its text to every attribute", "1:{ab,ab,ab,ab}",
            Tests("<Test>a<!-- c -->b</Test>"));
        TestLog.Eq("a nested record whose element holds only CDATA is read like plain text", "1:{7|N1||Ann|lines 0}",
            Orders("<Order Id=\"7\"><Number>N1</Number><Customer><![CDATA[Ann]]></Customer></Order>", XR.NoConfig()));
        TestLog.Eq("a nested record whose element holds only text (guard)", "1:{7|N1||Ann|lines 0}",
            Orders("<Order Id=\"7\"><Number>N1</Number><Customer>Ann</Customer></Order>", XR.NoConfig()));
    }

    // KI-77: a blank value (empty, or only white space) keeps the attribute's default for every type but
    // Text, whatever holds it: an XML attribute, a CDATA section, an element with only a comment.
    private static void BlankValues()
    {
        TestLog.Eq("an Integer XML attribute of one space keeps the default", "Number=0", AllTypes("<AllTypes Number=\" \"/>"));
        TestLog.Eq("an Integer in an empty CDATA section keeps the default", "Number=0", AllTypes("<AllTypes><Number><![CDATA[]]></Number></AllTypes>"));
        TestLog.Eq("an Integer in a CDATA section of spaces keeps the default", "Number=0", AllTypes("<AllTypes><Number><![CDATA[  ]]></Number></AllTypes>"));
        TestLog.Eq("a Long Integer XML attribute of one space keeps the default", "BigNumber=0", AllTypes("<AllTypes BigNumber=\" \"><Text>t</Text></AllTypes>"));
        TestLog.Eq("a Decimal element holding only a comment keeps the default", "Amount=0.0", AllTypes("<AllTypes><Amount><!-- c --></Amount></AllTypes>"));
        TestLog.Eq("a Boolean in a CDATA section of one space keeps the default", "Flag=False", AllTypes("<AllTypes><Flag><![CDATA[ ]]></Flag></AllTypes>"));
        TestLog.Eq("a Boolean XML attribute of spaces keeps the default", "Flag=False", AllTypes("<AllTypes Flag=\"  \"/>"));

        // guards: Text keeps a blank value that isn't empty; an empty value keeps the default
        STAllTypesStructure text = TD.ReadAllTypes("<AllTypes Text=\" \"/>", XR.Defaults());
        TestLog.Eq("a Text XML attribute of one space is read as it is", " ", text.ssText);
        TestLog.Eq("a Text in a CDATA section of one space is read as it is", " ", TD.ReadAllTypes("<AllTypes><Text><![CDATA[ ]]></Text><Number>1</Number></AllTypes>", XR.Defaults()).ssText);
        TestLog.Eq("an empty Integer XML attribute keeps the default", "Number=0", AllTypes("<AllTypes Number=\"\"/>"));
    }

    // ------------------------------------------------------------------ helpers

    private static string Orders(string xml, RLRecordXmlConfigRecordList config)
    {
        try { return TD.Show(TD.ReadOrders(xml, config, XR.Defaults())); }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string Tests(string xml)
    {
        try { return TD.Show(TD.ReadTests(xml, XR.NoConfig(), XR.Defaults())); }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string People(string xml)
    {
        try
        {
            RLPersonRecordList l = new RLPersonRecordList();
            XR.FromXml(xml, l, XR.Defaults());
            string s = l.Length + ":";
            for (int i = 0; i < l.Length; i++)
                s += "{" + Show(l[i].ssSTPerson) + "}";
            return s;
        }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string PersonRoundTrip(RCPersonRecord person, RLRecordXmlConfigRecordList config)
    {
        string xml = XR.ToXml(person, config, XR.Defaults());
        try
        {
            RLPersonRecordList l = new RLPersonRecordList();
            XR.FromXml(xml, l, config, XR.Defaults());
            return Show(l[0].ssSTPerson);
        }
        catch (Exception ex) { return TestLog.Describe(ex) + " from " + TestLog.Lit(xml); }
    }

    private static string Show(STPersonStructure p)
    {
        STAddressStructure a = p.ssHome.ssSTAddress;
        return p.ssName + "|" + a.ssAttr_Type + "|" + a.ssAddress + "|" + a.ssCity;
    }

    private static string NoteText(string xml)
    {
        try
        {
            RLNoteRecordList l = new RLNoteRecordList();
            XR.FromXml(xml, l, XR.Defaults());
            return l[0].ssSTNote.ssCont_Text;
        }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    private static string MixedNotes(string xml)
    {
        try
        {
            RLMixedNoteRecordList l = new RLMixedNoteRecordList();
            XR.FromXml(xml, l, XR.Defaults());
            string s = l.Length + ":";
            for (int i = 0; i < l.Length; i++)
            {
                STMixedNoteStructure n = l[i].ssSTMixedNote;
                s += "{" + n.ssAttr_Lang + "|" + n.ssCont_Text + "|" + n.ssAuthor + "|" + n.ssCreatedAt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) + "}";
            }
            return s;
        }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }

    /// <summary>The value of the one attribute the XML names, as Name=value.</summary>
    private static string AllTypes(string xml)
    {
        try
        {
            STAllTypesStructure s = TD.ReadAllTypes(xml, XR.Defaults());
            if (xml.Contains("BigNumber")) return "BigNumber=" + s.ssBigNumber;
            if (xml.Contains("Number")) return "Number=" + s.ssNumber;
            if (xml.Contains("Amount")) return "Amount=" + s.ssAmount.ToString(CultureInfo.InvariantCulture);
            return "Flag=" + s.ssFlag;
        }
        catch (Exception ex) { return TestLog.Describe(ex); }
    }
}
