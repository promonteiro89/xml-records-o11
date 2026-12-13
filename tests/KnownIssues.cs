// Register of checks that fail on the published extension because of a documented defect
// (tests/KNOWN-ISSUES.md). Each check keeps its specified expectation; while it fails it is reported
// as KNOWN <id>.
//
// Status per issue:
//   Open   the defect is in the published DLL and in the source: KNOWN on both targets.
//   Fixed  the source fixes it, the baseline DLL doesn't: KNOWN on TARGET=baseline, must PASS on TARGET=source
//          (a failure there is a regression).
// A registered check that passes where it is expected to fail fails the run (stale entry), and so does
// a registered check that no longer runs (renamed or removed).
//
// To list the exact names of failing checks: XR_LIST_FAILURES=1 tests/run-tests.sh 2>&1 >/dev/null
// C# 5 only.

using System;
using System.Collections.Generic;

public static class KnownIssues
{
    public sealed class Entry
    {
        public string Id;
        public bool FixedInSource;
    }

    private const string Open = "open";
    private const string Fixed = "fixed";

    // { issue id, status (Open or Fixed), suite, exact check name }
    private static readonly string[][] Entries = {
        new[] { "KI-01", Fixed, "RecordListToXmlTests", "two records, platform defaults, no root node: no exception" },
        new[] { "KI-01", Fixed, "RecordListToXmlTests", "two records, platform defaults, no root node: both records written" },

        new[] { "KI-02", Fixed, "RecordToXmlTests", "Binary Data is written as base64 (01 02 03 -> AQID)" },
        new[] { "KI-02", Fixed, "RecordToXmlTests", "empty Binary Data is written as an empty element" },
        new[] { "KI-02", Fixed, "RecordToXmlTests", "empty Binary Data is left out with the platform defaults" },
        new[] { "KI-02", Fixed, "XmlToRecordListTests", "Binary Data is read from base64 (AQID -> 01 02 03)" },
        new[] { "KI-02", Fixed, "ValuesAndConfigTests", "Binary Data 00 FF 10 20 40 is written as base64 AP8QIEA=" },
        new[] { "KI-02", Fixed, "ValuesAndConfigTests", "Binary Data in an XML attribute (Attr_) is written as base64" },
        new[] { "KI-02", Fixed, "ValuesAndConfigTests", "Binary Data base64 with line breaks and spaces is read" },
        new[] { "KI-02", Fixed, "ValuesAndConfigTests", "round trip of Binary Data, platform defaults" },
        new[] { "KI-02", Fixed, "ValuesAndConfigTests", "Binary Data that isn't base64: ApplicationException naming Blob (inner FormatException)" },
        new[] { "KI-02", Fixed, "ValuesAndConfigTests", "ShowXmlInLogs False: a Binary Data error names the element and type, not the value" },

        new[] { "KI-03", Fixed, "RecordToXmlTests", "a record whose values are all empty, platform defaults: an empty record element" },
        new[] { "KI-03", Fixed, "ConfigTests", "attribute ExcludeIfNull False keeps its empty element when DefaultConfig ExcludeIfNull is True" },
        new[] { "KI-03", Fixed, "ConfigTests", "an empty list with attribute ExcludeIfNull False keeps its wrapper (platform defaults)" },
        new[] { "KI-03", Fixed, "ConfigTests", "an empty nested record with attribute ExcludeIfNull False keeps its element (platform defaults)" },
        new[] { "KI-03", Fixed, "RecordListToXmlTests", "records whose values are all empty, platform defaults, root node: an empty element per record" },

        new[] { "KI-04", Fixed, "ConfigTests", "Indentation False with the platform defaults otherwise: not formatted" },
        new[] { "KI-04", Fixed, "RecordListToXmlTests", "root node, Indentation False, ExcludeIfNull False: one line" },
        new[] { "KI-04", Fixed, "RecordListToXmlTests", "root node, Indentation False, platform defaults otherwise: one line" },
        new[] { "KI-04", Fixed, "RecordListToXmlTests", "root node with EffectiveName and Namespace on the records, zero-initialized config: one line" },

        new[] { "KI-05", Fixed, "XmlToRecordListTests", "round trip, Namespace of the order" },
        new[] { "KI-05", Fixed, "XmlToRecordListTests", "round trip, Namespace of the list items" },
        new[] { "KI-05", Fixed, "XmlToRecordListTests", "a single-quoted xmlns='...' on the order: its lines are read, IgnoreXmlDeclarationAndNS False" },
        new[] { "KI-05", Fixed, "XmlToRecordListTests", "a > in an XML attribute before xmlns: the lines are read, IgnoreXmlDeclarationAndNS False" },
        new[] { "KI-05", Fixed, "XmlToRecordListTests", "list items with a prefix (EffectiveName p:OrderLine) are read, IgnoreXmlDeclarationAndNS False" },

        new[] { "KI-06", Fixed, "XmlToRecordListTests", "round trip, EffectiveName of the list items (key Order/OrderLine)" },
        new[] { "KI-06", Fixed, "XmlToRecordListTests", "round trip, EffectiveName of the customer in Child mode (key Order/Customer)" },

        new[] { "KI-07", Fixed, "ConfigTests", "three levels, key \"Level2/Level3\" configures the innermost record" },
        new[] { "KI-07", Fixed, "ValuesAndConfigTests", "keys \"Level2/Level3\" and \"Level1/Level3\": the key with the record's parent wins" },
        new[] { "KI-07", Fixed, "ValuesAndConfigTests", "keys \"Level2/Level3\" and \"Level3\": the longer key wins" },
        new[] { "KI-07", Fixed, "ValuesAndConfigTests", "XmlToRecordList: key \"Level2/Level3\" configures the innermost record" },

        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: two structures in one element named after the record, each written as on its own" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: the example of the README" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, platform defaults (indented)" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, ExcludeIfNull False (indented with tabs)" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: two entities joined (ssENInvoice, ssENProduct)" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: RecordListToXml, AddRootNode True" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: RecordListToXml, AddRootNode False" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: RecordListToXml, AddRootNode True, indented" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: RecordListToXml of two entities joined" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: EffectiveName and Namespace of the record (RecordName OrderCustomer)" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: a structure's own RecordXmlConfig (RecordName Customer) applies inside the record" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: hierarchical key OrderCustomer/Customer applies to the record's structure" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: keys OrderCustomer/Customer and Customer: the longer key wins" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: key Order/Customer configures the order's nested customer, not the record's" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: key OrderCustomer/Order/OrderLine configures the order's lines" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: an EffectiveName of the record that isn't an XML name: ApplicationException" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, ExcludeIfNull True: an empty structure is left out" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, ExcludeIfNull True: a new record: the order keeps its XML attribute Id 0, the empty customer is left out" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, ExcludeIfNull True: a record whose structures are all left out is written empty" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, ExcludeIfNull True: AttributeXmlConfig Customer of record OrderCustomer with ExcludeIfNull False keeps the empty structure" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, ExcludeIfNull False: an empty structure is written" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: RecordListToXml writes a record whose structures are all empty" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: round trip of two structures (RecordToXml, then XmlToRecordList)" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: round trip, ExcludeIfNull False" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: round trip, Indentation False" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: round trip of a list with AddRootNode True" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: round trip of a list of one record with AddRootNode False" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: round trip of two entities joined" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: a structure without its element keeps its default" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: unknown elements in the record's element are not read" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: the structures are read whatever their order" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: an empty record element gives a record with its defaults" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: a record element named after the first structure is an error that names the record" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: a value error names the attribute and its type, not the value" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: written with the record's EffectiveName and the structure's hierarchical key" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: round trip with the record's EffectiveName and Namespace, and key OrderCustomer/Customer" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: round trip with the structure's plain key Customer" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True: with an EffectiveName, the error names the record and its EffectiveName" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, IgnoreXmlDeclarationAndNS True: prefixed record and structure elements are read" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, IgnoreXmlDeclarationAndNS False: a prefixed record element doesn't match" },
        new[] { "KI-08", Fixed, "AllStructuresTests", "AllStructures True, IgnoreXmlDeclarationAndNS True: prefixed RecordList and EffectiveName" },

        new[] { "KI-09", Fixed, "RecordToXmlTests", "a control character gives well-formed XML or a clear error (ExcludeIfNull False)" },
        new[] { "KI-09", Fixed, "RecordToXmlTests", "a control character gives well-formed XML or a clear error (platform defaults)" },
        new[] { "KI-09", Fixed, "RecordToXmlTests", "a control character: the error names the attribute, the record and the character" },
        new[] { "KI-09", Fixed, "RecordToXmlTests", "an unpaired surrogate (half of an emoji): ApplicationException" },

        new[] { "KI-10", Fixed, "DateTimeTests", "the null date written with Z stays the null date" },
        new[] { "KI-10", Fixed, "DateTimeTests", "the null date written with +05:00 stays the null date" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time with milliseconds (.123)" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time with one fractional digit (.5)" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time with a space instead of T" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time without seconds (yyyy-MM-ddTHH:mm)" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date with Z (xs:date zone, ignored)" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date with +01:00 (ignored)" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Time without seconds (HH:mm)" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Time with fractional seconds" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time with Z, winter" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time with Z, summer" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time with +02:00" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time with +01:00 in summer" },
        new[] { "KI-10", Fixed, "DateTimeTests", "Date Time with seven fractional digits and -05:00" },
        new[] { "KI-10", Fixed, "DateTimeTests", "a Date Time read from a value with Z is DateTimeKind.Unspecified" },

        new[] { "KI-11", Fixed, "CultureTests", "fi-FI: Time is written HH:mm:ss" },
        new[] { "KI-11", Fixed, "CultureTests", "fi-FI: TypeDateTimeFormat dd/MM/yyyy HH:mm:ss keeps / and :" },
        new[] { "KI-11", Fixed, "CultureTests", "fi-FI: TypeTimeFormat HH:mm keeps :" },
        new[] { "KI-11", Fixed, "CultureTests", "th-TH: Date is written yyyy-MM-dd" },
        new[] { "KI-11", Fixed, "CultureTests", "th-TH: TypeDateTimeFormat dd/MM/yyyy HH:mm:ss keeps / and :" },
        new[] { "KI-11", Fixed, "CultureTests", "th-TH: Date is read" },

        new[] { "KI-12", Fixed, "DateTimeTests", "TypeTimeFormat hh:mm tt gives a Time on 1900-01-01" },
        new[] { "KI-12", Fixed, "DateTimeTests", "TypeTimeFormat HH:mm:ss (the default, set explicitly) gives a Time on 1900-01-01" },
        new[] { "KI-12", Fixed, "DateTimeTests", "round trip of a Time with TypeTimeFormat HH:mm (seconds dropped, still on 1900-01-01)" },

        new[] { "KI-13", Fixed, "DateTimeTests", "a date before 1900 is written (1850-03-01)" },
        new[] { "KI-13", Fixed, "DateTimeTests", "a date and time before 1900 is written (1899-12-31T23:00:00)" },
        new[] { "KI-13", Fixed, "DateTimeTests", "0001-01-02 is written" },
        new[] { "KI-13", Fixed, "DateTimeTests", "a Date before 1900 is not left out by the platform defaults' ExcludeIfNull" },
        new[] { "KI-13", Fixed, "DateTimeTests", "round trip of dates before 1900" },

        new[] { "KI-14", Fixed, "DateTimeTests", "TypeDateTimeFormat with two formats: the first is written" },
        new[] { "KI-14", Fixed, "DateTimeTests", "TypeDateFormat longer than 10 characters (dd MMMM yyyy)" },
        new[] { "KI-14", Fixed, "DateTimeTests", "TypeTimeFormat without a colon (HH.mm)" },
        new[] { "KI-14", Fixed, "DateTimeTests", "TypeDateTimeFormat with two formats: the second one reads" },

        new[] { "KI-15", Fixed, "DateTimeTests", "an empty CDATA section is the null date" },
        new[] { "KI-15", Fixed, "DateTimeTests", "a CDATA section of only spaces is the null date" },
        new[] { "KI-15", Fixed, "DateTimeTests", "spaces around a Date Time (CDATA) are ignored" },
        new[] { "KI-15", Fixed, "DateTimeTests", "an XML attribute of only a space is the null date" },

        new[] { "KI-16", Fixed, "DateTimeTests", "a literal & in a custom format is escaped" },

        new[] { "KI-17", Fixed, "DateTimeTests", "an unreadable date's message names the formats tried (default: yyyy-MM-dd)" },
        new[] { "KI-17", Fixed, "DateTimeTests", "an unreadable date's message names the configured format" },

        new[] { "KI-19", Fixed, "Hotfix201Tests", "20,000 nested XML elements in Text do not overflow the process stack" },
        new[] { "KI-20", Fixed, "Hotfix201Tests", "ExcludeIfNull keeps a nested record whose only value is an XML attribute" },
        new[] { "KI-20", Fixed, "Hotfix201Tests", "ExcludeIfNull keeps an attribute-only nested record in a list" },
        new[] { "KI-21", Fixed, "Hotfix201Tests", "Integer and Long Integer write with an invariant minus sign" },
        new[] { "KI-21", Fixed, "Hotfix201Tests", "Integer and Long Integer read the earlier U+2212 minus sign" },
        new[] { "KI-21", Fixed, "Hotfix201Tests", "ar-SA writes records with dates outside its calendar" },
        new[] { "KI-22", Fixed, "Hotfix201Tests", "a null basic value is serialized as an empty string" },
        new[] { "KI-23", Fixed, "Hotfix201Tests", "a RecordXmlConfig list is reusable after a failed iteration" },
        new[] { "KI-23", Fixed, "Hotfix201Tests", "an AttributeXmlConfig list is reusable after a failed iteration" },
        new[] { "KI-23", Fixed, "Hotfix201Tests", "a RecordList is reusable after RecordListToXml failed" },
        new[] { "KI-24", Fixed, "Hotfix201Tests", "an XML attribute named like a nested record is ignored" },
        new[] { "KI-24", Fixed, "Hotfix201Tests", "an XML attribute named like a nested record does not invent data" },
        new[] { "KI-25", Fixed, "Hotfix201Tests", "RecordListToXml invalid input says serialize" },

        new[] { "KI-27", Fixed, "XmlToRecordListTests", "an XML declaration with IgnoreXmlDeclarationAndNS False is not a record" },
        new[] { "KI-27", Fixed, "XmlToRecordListTests", "a comment before the record with BypassComments False is not a record" },
        new[] { "KI-27", Fixed, "XmlToRecordListTests", "a comment inside <RecordList> with BypassComments False is not a record" },
        new[] { "KI-27", Fixed, "XmlToRecordListTests", "an XML declaration before <RecordList>, IgnoreXmlDeclarationAndNS False" },
        new[] { "KI-27", Fixed, "XmlToRecordListTests", "a DOCTYPE named like the record is not a record" },
        new[] { "KI-27", Fixed, "XmlToRecordListTests", "a DOCTYPE with an external DTD (cXML style), IgnoreXmlDeclarationAndNS True" },
        new[] { "KI-27", Fixed, "XmlToRecordListTests", "a DOCTYPE before <RecordList>: its records are read" },
        new[] { "KI-27", Fixed, "XmlToRecordListTests", "a processing instruction and text inside <RecordList> are not records" },
        new[] { "KI-27", Fixed, "XmlToRecordListTests", "IgnoreXmlDeclarationAndNS True: ?> in a value without a declaration is text" },
        new[] { "KI-28", Fixed, "XmlToRecordListTests", "an entity declared in a DOCTYPE is not expanded: the XML doesn't load" },
        new[] { "KI-28", Fixed, "XmlToRecordListTests", "nested entity declarations (billion laughs) are not expanded: the XML doesn't load" },
        new[] { "KI-29", Fixed, "XmlToRecordListTests", "ShowXmlInLogs False: a conversion error names the element and type, not the value" },
        new[] { "KI-29", Fixed, "XmlToRecordListTests", "ShowXmlInLogs False: a date error holds neither the value nor an inner exception with it" },
        new[] { "KI-29", Fixed, "XmlToRecordListTests", "ShowXmlInLogs True: a value longer than 100 characters is cut in the message" },
        new[] { "KI-29", Fixed, "XmlToRecordListTests", "EffectiveName set: the \"does not match\" error names the EffectiveName expected" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "prefixed elements with IgnoreXmlDeclarationAndNS: matched by their local name" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "a single-quoted xmlns='...' on the order: its lines are read, IgnoreXmlDeclarationAndNS True" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "a > in an XML attribute before xmlns: the lines are read, IgnoreXmlDeclarationAndNS True" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "xmlns inside a CDATA value is part of the value, IgnoreXmlDeclarationAndNS True" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "xmlns=\"...\" inside a single-quoted XML attribute value is part of the value, IgnoreXmlDeclarationAndNS True" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "an XML attribute named Maxsi is read, IgnoreXmlDeclarationAndNS True" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "an XML attribute named xsi (no prefix) is read, IgnoreXmlDeclarationAndNS True" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "list items with a prefix (EffectiveName p:OrderLine) are read, IgnoreXmlDeclarationAndNS True" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "IgnoreXmlDeclarationAndNS True: EffectiveName p:Test and AttributeName p:Attribute1 match Test and Attribute1" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "IgnoreXmlDeclarationAndNS True: EffectiveName p:Test matches another prefix (q:Test)" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "IgnoreXmlDeclarationAndNS True: an order with prefixed elements is read without XmlConfig" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "IgnoreXmlDeclarationAndNS True: a prefixed XML attribute is read by its local name" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "IgnoreXmlDeclarationAndNS True: a prefixed <RecordList> root is skipped" },
        new[] { "KI-30", Fixed, "XmlToRecordListTests", "IgnoreXmlDeclarationAndNS True: 2,000 records, each with its own xmlns, are read in under a second" },
        new[] { "KI-29", Fixed, "DateTimeTests", "an unreadable date longer than 100 characters is cut after 100 in the error" },

        new[] { "KI-60", Fixed, "GeneratedShapeTests", "an entity-typed variable (ENInvoiceEntityRecord) is written named after the entity" },
        new[] { "KI-60", Fixed, "GeneratedShapeTests", "an entity-typed list (Invoice List) is written with <Invoice> elements" },
        new[] { "KI-60", Fixed, "GeneratedShapeTests", "a structure's entity-typed record and list attributes are written named after the entity (RecordMode Child)" },
        new[] { "KI-60", Fixed, "GeneratedShapeTests", "an entity-typed list, AddRootNode True: a <RecordList> of <Invoice> elements" },
        new[] { "KI-60", Fixed, "GeneratedShapeTests", "an entity-typed list of one record, AddRootNode False, platform defaults: <Invoice>" },
        new[] { "KI-60", Fixed, "GeneratedShapeTests", "AllStructures True: an entity-typed list is written with <Invoice> elements" },
        new[] { "KI-60", Fixed, "GeneratedShapeTests", "a structure's entity-typed list items are written as <Invoice> (RecordMode Sequence)" },

        new[] { "KI-80", Fixed, "GeneratedShapeTests", "<Invoice> is read into an entity-typed list (Invoice List)" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "an XmlConfig RecordName with the entity's name (Invoice) applies to an entity-typed list" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "<InvoiceEntityRecord> and <Invoice> in one RecordList are both read into an entity-typed list" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "an XmlConfig RecordName with the entity's name (Invoice) applies when reading an entity-typed list" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "RecordName Invoice with EffectiveName Bill: an entity-typed list is written and read as <Bill>" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "RecordName Invoice with EffectiveName Bill: <Invoice> doesn't match an entity-typed list" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "an element named otherwise: the error names the record and the entity's name" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "<Invoice> is read into a structure's entity-typed record (RecordMode Child) and list" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "<Invoice> items without a wrapper are read into a structure's entity-typed list" },
        new[] { "KI-80", Fixed, "GeneratedShapeTests", "an XmlConfig RecordName Ledger/Invoice applies to a structure's entity-typed record and list items" },

        new[] { "KI-61", Fixed, "GeneratedShapeTests", "a Text List attribute is written as its items (Child mode: <Item> elements)" },
        new[] { "KI-61", Fixed, "GeneratedShapeTests", "a Text List attribute in Sequence mode repeats the attribute's element" },
        new[] { "KI-61", Fixed, "GeneratedShapeTests", "an empty Text List is left out with the platform defaults" },
        new[] { "KI-61", Fixed, "GeneratedShapeTests", "a Text List attribute is read from the child elements of its element" },

        new[] { "KI-85", Fixed, "GeneratedShapeTests", "an Integer List and a Decimal List are written as their items (Child mode)" },
        new[] { "KI-85", Fixed, "GeneratedShapeTests", "an Integer List and a Decimal List in Sequence mode repeat their elements" },
        new[] { "KI-85", Fixed, "GeneratedShapeTests", "the items of a Decimal List are written with TypeDecimalCulture (de-DE)" },
        new[] { "KI-85", Fixed, "GeneratedShapeTests", "an Integer List and a Decimal List are read from their items" },
        new[] { "KI-85", Fixed, "GeneratedShapeTests", "a blank item of an Integer List is read as 0" },
        new[] { "KI-85", Fixed, "GeneratedShapeTests", "a Text List item of only white space is kept, an empty one is empty" },
        new[] { "KI-85", Fixed, "GeneratedShapeTests", "ShowXmlInLogs False: an Integer List item that isn't a number names the element, item and type, not the value" },
        new[] { "KI-85", Fixed, "GeneratedShapeTests", "ShowXmlInLogs True: an Integer List item that isn't a number names the item and its value" },

        new[] { "KI-86", Fixed, "GeneratedShapeTests", "an empty Text List with ExcludeIfNull False is an empty element (Child mode)" },
        new[] { "KI-86", Fixed, "GeneratedShapeTests", "an empty Text List with ExcludeIfNull False writes nothing in Sequence mode" },
        new[] { "KI-86", Fixed, "GeneratedShapeTests", "an empty Text List with attribute ExcludeIfNull False keeps its element (platform defaults)" },
        new[] { "KI-86", Fixed, "GeneratedShapeTests", "an empty Text List with attribute ExcludeIfNull True is left out (DefaultConfig ExcludeIfNull False)" },

        new[] { "KI-87", Fixed, "GeneratedShapeTests", "Text List items are escaped (ExcludeIfNull False)" },
        new[] { "KI-87", Fixed, "GeneratedShapeTests", "Text List items are escaped in Sequence mode (ExcludeIfNull False)" },
        new[] { "KI-87", Fixed, "GeneratedShapeTests", "Text List items are escaped (platform defaults)" },
        new[] { "KI-87", Fixed, "GeneratedShapeTests", "a Text List item with a character XML can't hold: ApplicationException naming the item" },
        new[] { "KI-87", Fixed, "GeneratedShapeTests", "Text List items with special characters are read back (ExcludeIfNull False)" },

        new[] { "KI-88", Fixed, "GeneratedShapeTests", "round trip of a Text List, Child mode, platform defaults" },
        new[] { "KI-88", Fixed, "GeneratedShapeTests", "round trip of a Text List, Sequence mode, platform defaults" },
        new[] { "KI-88", Fixed, "GeneratedShapeTests", "round trip of a Text List, Sequence mode, ExcludeIfNull False" },
        new[] { "KI-88", Fixed, "GeneratedShapeTests", "round trip of an Integer List and a Decimal List, Child mode, platform defaults" },
        new[] { "KI-88", Fixed, "GeneratedShapeTests", "round trip of an Integer List and a Decimal List, Sequence mode, platform defaults" },
        new[] { "KI-88", Fixed, "GeneratedShapeTests", "Child mode: a Text List takes every child element of its element, whatever its name" },
        new[] { "KI-88", Fixed, "GeneratedShapeTests", "Sequence mode: a Text List takes the repeated elements around the record's other attributes" },

        new[] { "KI-89", Fixed, "GeneratedShapeTests", "AttributeName renames a Text List's element (Child mode)" },
        new[] { "KI-89", Fixed, "GeneratedShapeTests", "AttributeName renames a Text List's repeated element (attribute RecordListMode S)" },
        new[] { "KI-89", Fixed, "GeneratedShapeTests", "AttributeName: a Text List is read from its renamed element (Child mode)" },
        new[] { "KI-89", Fixed, "GeneratedShapeTests", "AttributeName: a Text List is read from its renamed repeated element (attribute RecordListMode S)" },

        new[] { "KI-70", Fixed, "Backlog21Tests", "a list wrapper holding only a comment gives no items" },
        new[] { "KI-70", Fixed, "Backlog21Tests", "an empty list wrapper with an XML attribute gives no items" },
        new[] { "KI-70", Fixed, "Backlog21Tests", "a list wrapper whose children aren't items (<Line>) gives no items" },
        new[] { "KI-70", Fixed, "Backlog21Tests", "round trip: a nested Order without lines doesn't take its parent's line" },
        new[] { "KI-72", Fixed, "Backlog21Tests", "round trip: a nested record with an attribute named like its structure (Address) keeps its values" },
        new[] { "KI-71", Fixed, "Backlog21Tests", "round trip: a missing nested record (Child mode) doesn't take its parent's XML attribute" },
        new[] { "KI-72", Fixed, "Backlog21Tests", "a comment in a Child-mode wrapper doesn't empty the record" },
        new[] { "KI-05", Fixed, "Backlog21Tests", "list items with a prefixed EffectiveName (p:OrderLine) are read" },
        new[] { "KI-73", Fixed, "Backlog21Tests", "a hierarchical key (Order/OrderLine) applies to list items repeated under the attribute's name" },

        new[] { "KI-75", Fixed, "Backlog21Tests", "round trip: a record with content and an empty Date Time attribute" },
        new[] { "KI-74", Fixed, "Backlog21Tests", "content is all the element's text and CDATA, not only the first text node" },

        new[] { "KI-77", Fixed, "Backlog21Tests", "an XML attribute of only a space keeps an Integer's default" },
        new[] { "KI-77", Fixed, "Backlog21Tests", "an XML attribute of only a space keeps a Long Integer's default" },
        new[] { "KI-77", Fixed, "Backlog21Tests", "an empty CDATA section keeps an Integer's default" },
        new[] { "KI-77", Fixed, "Backlog21Tests", "a comment alone keeps a Decimal's default" },
        new[] { "KI-77", Fixed, "Backlog21Tests", "a CDATA section of a space keeps a Boolean's default" },

        new[] { "KI-44", Fixed, "Backlog21Tests", "NullableValue \"false\" (the text written) leaves out a Boolean false" },
        new[] { "KI-44", Fixed, "Backlog21Tests", "NullableValue \"0\" leaves out a Decimal 0.0 (compared by value)" },
        new[] { "KI-44", Fixed, "Backlog21Tests", "pt-PT thread culture: NullableValue \"1,5\" doesn't leave out a Decimal written 1.5" },


        new[] { "KI-50", Fixed, "ValuesAndConfigTests", "RecordName with spaces around it (\" Order \") applies" },
        new[] { "KI-50", Fixed, "ValuesAndConfigTests", "attribute Name with spaces around it (\" Number \") applies" },
        new[] { "KI-50", Fixed, "ValuesAndConfigTests", "RecordName with a leading / (\"/Order\") applies" },
        new[] { "KI-50", Fixed, "ValuesAndConfigTests", "hierarchical RecordName with spaces around its names (\"Level2 / Level3 \") applies" },

        new[] { "KI-51", Fixed, "ConfigTests", "the same RecordName twice: ApplicationException naming the RecordName" },
        new[] { "KI-51", Fixed, "ConfigTests", "the same attribute Name twice in a record: ApplicationException naming the attribute" },
        new[] { "KI-51", Fixed, "ValuesAndConfigTests", "RecordName \"Order\" and \"/Order\": ApplicationException naming Order" },
        new[] { "KI-51", Fixed, "ValuesAndConfigTests", "RecordName \"Order\" and \" Order\": ApplicationException naming Order" },
        new[] { "KI-51", Fixed, "ValuesAndConfigTests", "attribute Name \"Number\" and \"Number \": ApplicationException naming Number and its record" },
        new[] { "KI-51", Fixed, "ValuesAndConfigTests", "XmlToRecordList: the same RecordName twice: ApplicationException naming it" },

        new[] { "KI-52", Fixed, "ValuesAndConfigTests", "Decimal 2,5 with en-US is an error naming TypeDecimalCulture, not 25" },
        new[] { "KI-52", Fixed, "ValuesAndConfigTests", "Decimal 1,2 with en-US is an error naming TypeDecimalCulture, not 12" },
        new[] { "KI-52", Fixed, "ValuesAndConfigTests", "Decimal 1,2345 with en-US is an error naming TypeDecimalCulture, not 12345" },
        new[] { "KI-52", Fixed, "ValuesAndConfigTests", "Decimal 1,23,456 with en-US is an error naming TypeDecimalCulture" },
        new[] { "KI-52", Fixed, "ValuesAndConfigTests", "Decimal 1.234,5 with en-US is an error naming TypeDecimalCulture" },
        new[] { "KI-52", Fixed, "ValuesAndConfigTests", "TypeDecimalCulture de-DE: 2.5 is an error naming TypeDecimalCulture, not 25" },
        new[] { "KI-52", Fixed, "ValuesAndConfigTests", "ShowXmlInLogs False: a misplaced Decimal group separator names the element and type, not the value" },

        new[] { "KI-70", Fixed, "ReaderLookupTests", "a list wrapper holding only a comment gives no item" },
        new[] { "KI-70", Fixed, "ReaderLookupTests", "a list wrapper with only an XML attribute that is not the item's gives no item" },
        new[] { "KI-70", Fixed, "ReaderLookupTests", "a list wrapper holding elements that are not items gives no item" },
        new[] { "KI-70", Fixed, "ReaderLookupTests", "repeated list elements: only those holding a value of the item are items" },
        new[] { "KI-70", Fixed, "ReaderLookupTests", "round trip, platform defaults: a nested Order without lines takes none from its parent Shop" },

        new[] { "KI-71", Fixed, "ReaderLookupTests", "nested records missing from an attribute-only record get no value from it" },
        new[] { "KI-71", Fixed, "ReaderLookupTests", "an XML attribute of the order is not given to its missing customer (Code)" },
        new[] { "KI-71", Fixed, "ReaderLookupTests", "the text of an order holding only text is not given to its missing customer" },
        new[] { "KI-71", Fixed, "ReaderLookupTests", "round trip, platform defaults: an absent Child-mode MainPart doesn't take the Assembly's Id" },

        new[] { "KI-72", Fixed, "ReaderLookupTests", "round trip, platform defaults: Person.Home keeps its Type and its empty City" },
        new[] { "KI-72", Fixed, "ReaderLookupTests", "Sequence mode: an element named like an attribute of the record is not unwrapped" },
        new[] { "KI-72", Fixed, "ReaderLookupTests", "a comment in a Child-mode wrapper: the customer is still read" },

        new[] { "KI-73", Fixed, "ReaderLookupTests", "repeated list elements use the item's hierarchical config (key Order/OrderLine)" },

        new[] { "KI-74", Fixed, "ReaderLookupTests", "Cont_ text followed by a CDATA section is read whole" },
        new[] { "KI-74", Fixed, "ReaderLookupTests", "Cont_ text split by a comment is read whole" },
        new[] { "KI-74", Fixed, "ReaderLookupTests", "Cont_ text split by a child element: the element's text is not content" },

        new[] { "KI-75", Fixed, "ReaderLookupTests", "round trip, platform defaults: content next to an empty Text and an empty Date Time" },
        new[] { "KI-75", Fixed, "ReaderLookupTests", "a record with a content attribute: its text is not given to its other attributes" },

        new[] { "KI-76", Fixed, "ReaderLookupTests", "a record element holding only a CDATA section gives its text to every attribute" },
        new[] { "KI-76", Fixed, "ReaderLookupTests", "a record element holding text split by a comment gives its text to every attribute" },
        new[] { "KI-76", Fixed, "ReaderLookupTests", "a nested record whose element holds only CDATA is read like plain text" },

        new[] { "KI-77", Fixed, "ReaderLookupTests", "an Integer XML attribute of one space keeps the default" },
        new[] { "KI-77", Fixed, "ReaderLookupTests", "an Integer in an empty CDATA section keeps the default" },
        new[] { "KI-77", Fixed, "ReaderLookupTests", "an Integer in a CDATA section of spaces keeps the default" },
        new[] { "KI-77", Fixed, "ReaderLookupTests", "a Long Integer XML attribute of one space keeps the default" },
        new[] { "KI-77", Fixed, "ReaderLookupTests", "a Decimal element holding only a comment keeps the default" },
        new[] { "KI-77", Fixed, "ReaderLookupTests", "a Boolean in a CDATA section of one space keeps the default" },
        new[] { "KI-77", Fixed, "ReaderLookupTests", "a Boolean XML attribute of spaces keeps the default" },

        new[] { "KI-40", Fixed, "RecordToXmlTests", "an XML attribute declared after a list whose items have a Namespace goes on its own element (ExcludeIfNull False)" },
        new[] { "KI-40", Fixed, "RecordToXmlTests", "an XML attribute declared after a list whose items have a Namespace goes on its own element (platform defaults)" },
        new[] { "KI-40", Fixed, "RecordToXmlTests", "an XML attribute declared after a value ending in ' xmlns=': well-formed XML" },
        new[] { "KI-40", Fixed, "XmlToRecordListTests", "round trip, an XML attribute declared after a list whose items have a Namespace, ExcludeIfNull False" },
        new[] { "KI-40", Fixed, "XmlToRecordListTests", "round trip, an XML attribute declared after a list whose items have a Namespace, platform defaults" },

        new[] { "KI-41", Fixed, "RecordToXmlTests", "non-ASCII text, tab and LF are written as is, CR as &#13; (ExcludeIfNull False)" },
        new[] { "KI-41", Fixed, "RecordToXmlTests", "a CRLF inside Text is written as &#13; and an LF with the platform defaults (not NewLineChars)" },
        new[] { "KI-41", Fixed, "RecordToXmlTests", "tab, CR and LF in an XML attribute are character references (ExcludeIfNull False)" },
        new[] { "KI-41", Fixed, "RecordToXmlTests", "tab, CR and LF in an XML attribute are character references (platform defaults)" },
        new[] { "KI-41", Fixed, "RecordToXmlTests", "a lone CR in text is a character reference (ExcludeIfNull False)" },
        new[] { "KI-41", Fixed, "XmlToRecordListTests", "round trip, tab, CR and LF in an XML attribute, platform defaults" },
        new[] { "KI-41", Fixed, "XmlToRecordListTests", "round trip, CR LF, a lone CR and LF in text, platform defaults" },

        new[] { "KI-42", Fixed, "ConfigTests", "a Namespace with & is escaped (ExcludeIfNull False)" },
        new[] { "KI-42", Fixed, "ConfigTests", "a Namespace with & is escaped (platform defaults)" },
        new[] { "KI-42", Fixed, "ConfigTests", "a quote in a Namespace is escaped: no XML attribute is added" },
        new[] { "KI-42", Fixed, "ConfigTests", "AddDeclaration on a zero-initialized config: version 1.0, blank encoding and standalone left out" },
        new[] { "KI-42", Fixed, "ConfigTests", "AddDeclaration with a blank Standalone: left out" },
        new[] { "KI-42", Fixed, "ConfigTests", "an XML declaration Encoding that isn't an encoding name: ApplicationException that names it" },

        new[] { "KI-43", Fixed, "ConfigTests", "an EffectiveName that isn't an XML name: ApplicationException that names it (ExcludeIfNull False)" },
        new[] { "KI-43", Fixed, "ConfigTests", "an EffectiveName that isn't an XML name: ApplicationException that names it (platform defaults)" },
        new[] { "KI-43", Fixed, "ConfigTests", "an AttributeName that isn't an XML name: ApplicationException that names it" },
        new[] { "KI-43", Fixed, "ConfigTests", "two attributes written as the same XML attribute: ApplicationException" },

        new[] { "KI-44", Fixed, "ConfigTests", "NullableValue \"false\" (the text written) leaves out a Boolean false" },
        new[] { "KI-44", Fixed, "ConfigTests", "NullableValue \"0\" leaves out a Decimal 0.0 (compared by value)" },
        new[] { "KI-44", Fixed, "ConfigTests", "NullableValue \"0.00\" leaves out an Integer 0 (compared by value)" },
        new[] { "KI-44", Fixed, "ConfigTests", "NullableValue with the en-US text of a date doesn't match it (the thread culture isn't used)" },
        new[] { "KI-44", Fixed, "ConfigTests", "pt-PT thread culture: NullableValue \"1,5\" doesn't match an Amount written 1.5" },

        new[] { "KI-26", Fixed, "XmlToRecordListTests", "malformed XML, ShowXmlInLogs False: generic message without the XML" },
        new[] { "KI-26", Fixed, "XmlToRecordListTests", "empty XML: ApplicationException" },
    };

    private static Dictionary<string, Entry> index;
    private static readonly HashSet<string> Hit = new HashSet<string>();

    private static string Key(string suite, string name) { return suite + "\n" + name; }

    /// <summary>The issue registered for this check, or null.</summary>
    public static Entry Lookup(string suite, string name)
    {
        if (index == null)
        {
            index = new Dictionary<string, Entry>();
            foreach (string[] e in Entries)
            {
                if (e[1] != Open && e[1] != Fixed) throw new InvalidOperationException("KnownIssues: bad status '" + e[1] + "' for " + e[0]);
                if (index.ContainsKey(Key(e[2], e[3]))) throw new InvalidOperationException("KnownIssues: check registered twice: " + e[2] + ": " + e[3]);
                index[Key(e[2], e[3])] = new Entry { Id = e[0], FixedInSource = e[1] == Fixed };
            }
        }
        Entry entry;
        if (suite == null || !index.TryGetValue(Key(suite, name), out entry)) return null;
        Hit.Add(Key(suite, name));
        return entry;
    }

    /// <summary>Registered checks of the suites that ran which no check matched.</summary>
    public static List<string> Unmatched(List<string> suitesRan)
    {
        var missing = new List<string>();
        foreach (string[] e in Entries)
            if (suitesRan.Contains(e[2]) && !Hit.Contains(Key(e[2], e[3])))
                missing.Add(e[0] + " " + e[2] + ": " + e[3]);
        return missing;
    }
}
