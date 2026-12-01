# Changelog

Releases of this repository, newest first. The `.xif` of each release is attached to its [GitHub release](https://github.com/promonteiro89/xml-records-o11/releases). KI numbers refer to [tests/KNOWN-ISSUES.md](tests/KNOWN-ISSUES.md).

The Forge's 1.6.16 and 1.6.17 packages are earlier uploads with the same DLL, from before this repository. Release 2.0.0 here is newer than both, and the first one from this repository.

## 2.1.0 (unreleased)

Reading XML is safe with input from outside, and errors keep values out of the logs.

- `XmlToRecordList` processed a DOCTYPE in the XML. The entities it declared were expanded, nested, up to 10,000,000 characters, so a few hundred bytes of input could use a lot of memory and CPU. A DOCTYPE is now skipped and no external DTD is fetched. A reference to an entity it declares makes the XML fail to load. Character references such as `&#65;` are still read (KI-28).
- The XML declaration, a DOCTYPE, a comment, a processing instruction or text before the records, or between them inside `<RecordList>`, was taken as a record. It threw "The current node (xml) does not match the record definition", or `NullReferenceException` for a DOCTYPE named like the record. `<!DOCTYPE RecordList ...>` before `<RecordList>` gave no records and no error. The records are now the root element, or the elements inside a `<RecordList>` root, and everything else around them is skipped (KI-27).
- With IgnoreXmlDeclarationAndNS True, the XML was cut up to the first `?>` even when it had no declaration, so a value holding `?>` made it fail to load. Only a declaration at the start is now removed (KI-27).
- With ShowXmlInLogs False, a value that couldn't be converted was still put in the error message and in its inner exception. The message now names only the element and its type, for example `Element: Number; Type: Integer`, and has no inner exception. With ShowXmlInLogs True the value is shown as before, cut after 100 characters (KI-29).
- With an EffectiveName set, "does not match the record definition" named only the structure. It now also names the EffectiveName expected (KI-29).
- With IgnoreXmlDeclarationAndNS True, the input's default, `XmlToRecordList` deleted namespace declarations and `xsi` attributes from the XML text before reading it, and got it wrong in several ways. A nested list came back empty, with no error, when the `xmlns` was in single quotes or came after an attribute value holding `>`. `xmlns="..."` was deleted from inside CDATA values and single-quoted attribute values. An XML attribute named `xsi` was lost, and one named like `Maxsi` made the XML fail to load. XML with prefixed elements, such as `<p:Order xmlns:p="...">`, never loaded. The XML is now read as it is, and elements and XML attributes are matched by their name without its prefix (KI-30).
- With IgnoreXmlDeclarationAndNS True, an EffectiveName or AttributeName with a prefix also matches the name without it: `p:Order` reads `<Order>`, `<p:Order>` and `<q:Order>` (KI-30).
- With IgnoreXmlDeclarationAndNS True, the time to read XML whose records each carry their own `xmlns` or `xsi:` attributes grew with the square of their number: 2,000 such records took about 8 seconds. They now take about as long as with IgnoreXmlDeclarationAndNS False, some tens of milliseconds (KI-30).
- The items of a nested list in a default namespace, as `RecordToXml` writes them when a RecordXmlConfig has Namespace, were not read: the list came back empty, with no error. Items with a prefixed name, such as EffectiveName `p:OrderLine`, threw `XPathException`. Both are now read, whatever IgnoreXmlDeclarationAndNS says (KI-05).
- Binary Data attributes were written as the text `System.Byte[]`, so their data was lost, and `XmlToRecordList` couldn't read them. They are now written as base64 (xs:base64Binary) and read from it; line breaks and spaces in the base64 are allowed. An empty Binary Data is written as empty text, so ExcludeIfNull now leaves it out. A NullableValue of `System.Byte[]` still leaves the attribute out (KI-02).
- `XmlToRecordList` read a Decimal with a misplaced group separator as digits: with the default TypeDecimalCulture en-US, `2,5` was read as 25 and `1,2` as 12. Group separators are now accepted only where TypeDecimalCulture puts them, as in `1,234.5` or `1,234,567.5`. Any other is an error that names TypeDecimalCulture (KI-52).
- A RecordXmlConfig with RecordName `Level2/Level3` didn't apply to a Level3 inside Level2 inside Level1; `Level1/Level2/Level3`, `Level1/Level3` and `Level3` did. Every ending of the record's path now applies, the longest first, and the keys that worked before still do. When several keys fit, the one with more names wins, and between two with as many names, the one that holds the record's parent (KI-07).
- A RecordName or an attribute Name with spaces around it, or a RecordName starting or ending with `/`, was silently ignored. Those spaces and slashes are now dropped, so the entry applies. Names are still case-sensitive (KI-50).
- Two RecordXmlConfig entries with the same RecordName, or two AttributeXmlConfig entries with the same Name in one record, threw .NET's "An item with the same key has already been added". The error now names the RecordName, or the attribute and its record (KI-51).
- A list wrapper with no item in it, such as `<Lines><!-- none --></Lines>`, `<Lines Mark="x"/>` or one holding elements with another name, gave one blank item. A nested record without its list took the list of its parent with the same name: with the platform defaults, an `Order` without lines inside a `Shop` came back with a blank line taken from the Shop's own `Lines`. A list is now read only from its own element, and a wrapper with nothing of the item in it gives no item (KI-70).
- A nested record missing from the XML was read from its parent's element: `<Assembly Id="1" />` gave its missing `MainPart` the Id 1, `<Order Id="7" Code="X"/>` gave the order's customer the Code X, and `<Level1 Name="one"/>` gave every nested level the name "one". A nested record is now read only from its own element, and keeps its default without one (KI-71).
- The element of a nested record was unwrapped whenever it held a single node named like the record, whatever its RecordMode. With the platform defaults, `Person.Home` written as `<Home Type="Billing"><Address>123 Main St</Address></Home>` came back without its Type and with the address in City too. A comment, white space under `xml:space="preserve"` or a processing instruction in a Child-mode wrapper emptied the record, or threw `NullReferenceException`. The element is now unwrapped by RecordMode, and never when it has XML attributes or holds an attribute of the record (KI-72).
- An EffectiveName or AttributeName configured with a hierarchical key (`Order/OrderLine`, `Order/Customer`) was used by `RecordToXml` but not by `XmlToRecordList`, so the round trip lost the list items or the nested record. `XmlToRecordList` now looks the config up under the same key as the writer, also for list items written as repeated elements (KI-06, KI-73).
- A content (`Cont_`) attribute got only the first piece of text of its element: `Hello <![CDATA[world]]>` gave `Hello`. It now gets all the text and CDATA directly in the element (KI-74).
- In a record with a content (`Cont_`) attribute, an element holding only text gave that text to every other attribute too, so a record with content and an empty Date attribute threw on its own round trip with the platform defaults. The text now goes to the content attribute only (KI-75).
- A record element holding text with a comment or a CDATA section, such as `<Test><![CDATA[abc]]></Test>`, was read as if it had child elements and came back empty. Only elements count as child elements now (KI-76).
- A blank value threw "Unable to convert xml value" for Integer, Long Integer, Decimal and Boolean: `Number=" "`, `<![CDATA[]]>`, `<![CDATA[ ]]>` or an element holding only a comment. It now keeps the attribute's default, as it already did for `<Number> </Number>` and for dates (KI-77).
- An entity-typed variable or list, such as an `Invoice List` (Service Studio's `ENInvoiceEntityRecord`), couldn't read `<Invoice>`, the entity's name: it threw "The current node (Invoice) does not match the record definition (InvoiceEntityRecord)". A RecordXmlConfig with RecordName `Invoice` didn't apply to it either, only `InvoiceEntityRecord` did. Both names are now read, at the top and inside a structure, and RecordName `Invoice` applies when writing and when reading. An aggregate's record holding the entity, already written and read as `<Invoice>`, is unchanged (KI-80).
- The descriptions of XmlToRecordList's Xml, IgnoreXmlDeclarationAndNS, BypassComments and ShowXmlInLogs inputs say which elements are records, that a DOCTYPE is skipped, how names with a prefix are matched, and what errors show with ShowXmlInLogs True and False.

Behaviour changes: check these before upgrading.

- XML whose content uses an entity declared in its own DOCTYPE no longer loads. The five XML entities (`&amp;`, `&lt;` and the rest) and character references are not affected.
- Comments, the declaration and processing instructions around the records no longer throw, whatever BypassComments and IgnoreXmlDeclarationAndNS say.
- With ShowXmlInLogs False, a conversion error no longer carries the value or an inner exception. Code that read the value from the message needs ShowXmlInLogs True.
- With IgnoreXmlDeclarationAndNS True, the prefix of an element or XML attribute no longer matters, in the XML or in XmlConfig. XML with prefixed elements is read instead of failing to load, a `<p:RecordList>` root is skipped like `<RecordList>`, and an EffectiveName `p:Order` also accepts `<Order>`. When two child elements or XML attributes have the same name with different prefixes, the first one is read.
- With IgnoreXmlDeclarationAndNS True, an XML attribute named `xsi`, without a prefix, is read as a value. Only `xmlns`, `xmlns:` and `xsi:` attributes are skipped. Text such as `xmlns="..."` inside a value is kept.
- With IgnoreXmlDeclarationAndNS True and ShowXmlInLogs True, the XML in a load error keeps its namespace declarations.
- With IgnoreXmlDeclarationAndNS False, the items of a nested list are read also when they are in a namespace or have a prefix. They were left out before (KI-05).
- Binary Data is written as base64 instead of `System.Byte[]`, and an empty one is left out with ExcludeIfNull True. A system that received `System.Byte[]` now receives the data.
- A Decimal with a group separator that TypeDecimalCulture doesn't put there, such as `2,5` with en-US, now fails to read instead of giving a value 10 or 100 times too large. `12,345` with en-US is still read as 12345.
- RecordXmlConfig entries that were ignored now apply: a key that ends the record's path (`Level2/Level3`), a name with spaces around it, a RecordName with `/` at its start or end. Where such an entry and one that applied before both fit a record, the new one can win: `Level2/Level3` wins over `Level1/Level3` and `Level3`.
- `Order` and `/Order`, or `Order` and ` Order`, are now the same RecordName, so a config with both fails as a duplicate. The duplicate errors are `ApplicationException` instead of `ArgumentException`.
- `XmlToRecordList` no longer invents list items or nested-record values from wrappers and parent elements. Code that relied on a blank list item, or on a missing nested record getting its parent's values, gets an empty list or the record's default.
- A nested record with RecordMode Sequence (the default) is no longer unwrapped when its element has XML attributes, text, or an element named like one of the record's attributes; it is read from its own element. With RecordMode Child it is unwrapped also when the wrapper holds comments or white space.
- With an XmlConfig that has a hierarchical key (`Parent/Child`) next to a key with the child's name alone, `XmlToRecordList` now uses the hierarchical one, as `RecordToXml` does. List items it did not find before are now read, and a value in them that can't be converted now throws.
- A record with a content (`Cont_`) attribute no longer gives its element's text to its other attributes.
- A blank Integer, Long Integer, Decimal or Boolean value keeps the default instead of throwing. Text keeps a value of only spaces, as before. When an attribute's element has no value (blank, or only a comment), the record element's XML attribute with the same name is read instead, as it already was for an empty element.
- A record or list attribute whose name or AttributeName starts with the AttributePrefix or the ContentPrefix is never read. It was not read before either, except that it could throw `NullReferenceException`, for example when the record element had an XML attribute with that name.
- An entity-typed variable or list reads `<Invoice>` as well as `<InvoiceEntityRecord>`, unless an EffectiveName is set, and a RecordXmlConfig with RecordName `Invoice` (or `Parent/Invoice`) now applies to it, when writing too. When entries with both names fit, `InvoiceEntityRecord` wins. Its "does not match" error now ends with `, or its entity's name Invoice`.

Known limitation: an entity-typed variable or list is still written as `<InvoiceEntityRecord>`, not `<Invoice>`. Writing the entity's name changes the XML that other systems receive, so it waits for 3.0 (KI-60). Workaround: a RecordXmlConfig with RecordName `Invoice` and EffectiveName `Invoice`, which `XmlToRecordList` reads back with the same XmlConfig.

## 2.0.1 (2026-11-30)

A hotfix for the package and for calls that threw, crashed or lost data.

- The released 2.0.0 package contained a DLL built before the last source change. Its error message for XML that can't be parsed still named `ShowXMLInLogs`. The package is now rebuilt from the tagged source.
- Every package so far, 2.0.0 included, deployed `nunit.framework.dll` and `OutSystems.NssCsv.dll` with every module that used the extension. The package now deploys only the extension's DLL.
- The DLL in the package now has the release number, 2.0.1, as its file version. It was 11.16.0.35766, the platform's version, in every earlier package. Publishing the extension from Integration Studio rebuilds the DLL with the platform's version.
- A date format with a quoted `|`, such as `dd'|'MM'|'yyyy`, threw an error. It worked in 1.6.17 and works again. A `|` inside quotes or after `\` is part of the format and doesn't separate two formats (KI-18).
- `XmlToRecordList` could end the server process with a stack overflow, which can't be caught, on XML nested some thousands of levels deep inside one value. Every app in that process stopped. Such XML is now read without a crash (KI-19).
- With DefaultConfig's ExcludeIfNull True (the default), `RecordToXml` and `RecordListToXml` deleted records and lists whose values were only in XML attributes. The whole result could be empty text, for example a list of such records with AddRootNode True. They are now kept (KI-20).
- `RecordListToXml` with every input at its default threw "There are multiple root elements" for two or more records. It now writes the records side by side (KI-01).
- Integer and Long Integer values were written and read with the server's culture. On a server whose culture has its own minus sign, -5 was written as `−5` (U+2212), and `-5` couldn't be read. The invariant culture is now used. `−5`, as those servers wrote it, is now also read on every server (KI-21).
- On a server whose culture's calendar covers only some years, such as ar-SA (Um Al Qura, 1900-04-30 to 2077-11-16), `RecordToXml` and `RecordListToXml` threw for any date outside that range. That includes the null date and every Time value, so most records with a date attribute threw. These dates are now written (KI-21).
- `RecordToXml` and `RecordListToXml` threw `NullReferenceException` for an attribute holding null, which only C# code can set. It is now treated as empty text (KI-22).
- A call that failed left the caller's list in an iterating state, so the next use of that list threw. The list can now be used again (KI-23).
- `XmlToRecordList` threw `NullReferenceException` when an element without child elements had an XML attribute named like a nested record or list, as in `<Order Customer="x"/>`. The XML attribute is no longer used for that record or list (KI-24).
- The `RecordListToXml` error message for a parameter that isn't a record list said "deserialize". It now says "serialize" (KI-25).
- `RecordXmlConfig`'s AttributesConfig, Namespace and EffectiveName, and `AttributeXmlConfig`'s NullableValue, were mandatory, so Service Studio flagged them as missing when a list literal left them empty. Each of them can be left empty, and they are now optional. RecordName and Name stay mandatory.

Behaviour changes: check these before upgrading.

- Results change for calls that threw, crashed or lost data. Records and lists that were deleted from the XML now appear in it.
- On a server whose culture has its own minus sign, negative Integer and Long Integer values are now written with `-`.
- With ExcludeIfNull True and AddRootNode False, `RecordListToXml` now returns two or more records side by side, separated by a line break, instead of throwing (KI-01). This is a fragment, not one XML document, and `XmlToRecordList` can't read it. Set AddRootNode to True for that.
- When `RecordListToXml` fails on a record, the caller's list is left on that record.

## 2.0.0 (2026-11-30)

Dates and times are read in the formats XML providers actually send, and no longer depend on the server's regional settings.

- `XmlToRecordList` threw "Unable to convert xml value to structure type" for any date/time that wasn't exactly `yyyy-MM-ddTHH:mm:ss`: fractional seconds (`.123`), `Z` or an offset (`+01:00`), a space instead of `T`, or no seconds. These are now read. A value with a zone is converted to the server's local time, and a zone on a date-only value is ignored. A null date written with a zone (`1900-01-01T00:00:00Z`) still reads as the null date (KI-10).
- Dates were written and read with the server's culture. On a fi-FI server the default Time was written `13.45.30`. On th-TH a Date was written with the Buddhist year (`2567-01-15`), and `2024-01-15` was read as year 1481. The invariant culture is now used everywhere (KI-11).
- A value read with a custom TypeTimeFormat got today's date, so the stored value changed from day to day. Times are now placed on 1900-01-01 (KI-12).
- Dates before 1900-01-01 were written empty, losing birth dates and historical data. Only 1900-01-01 00:00:00 is now treated as the null date (KI-13).
- The format used to read a value depended on its length and on whether it contained `:`. A TypeDateFormat like `dd MMMM yyyy` could never be read, and each setting took only one format. Each setting now takes a `|`-separated list: the first format is used to write, and every format is tried to read (KI-14).
- Date text with spaces around it failed to read, and a blank value threw. The text is now trimmed, and a blank value reads as the null date (KI-15).
- A custom date format with a literal `&` or `<` wrote invalid XML. The formatted text is now escaped (KI-16).
- An unreadable date said only "String was not recognized as a valid DateTime." The message now lists the formats that were tried (KI-17).
- The extension's project referenced NUnit and compiled two test files, and the `.xif` didn't contain NUnit's build files. Compiling it in Integration Studio failed with "This project references NuGet package(s) that are missing". The NUnit reference and the test files are now out of the build.
- New descriptions for the extension, its actions and parameters, and the configuration structures and their attributes. Service Studio shows them. Each one says what the item does and its default value.
- XmlToRecordList's inputs `ShowXMLInLogs` and `IgnoreXMLDeclarationAndNS` are renamed `ShowXmlInLogs` and `IgnoreXmlDeclarationAndNS`, to match the other names that use `Xml`. The error message for XML that can't be parsed names `ShowXmlInLogs`.
- Each action has its own icon, in the style of Service Studio's List actions, showing what it converts: XML to a list, a list to XML, a record to XML.

Behaviour changes: check these before upgrading.

- Custom date formats now always use the invariant culture. On a pt-PT server, `dd MMM yyyy` used to write `mar` and now writes `Mar`.
- A Date Time value with an offset read into a **Date** attribute can land on the previous or next day, because it is converted to server time and keeps that time. For example `2024-07-01T00:00:00+02:00` reads as 2024-06-30 23:00:00 on a server in Lisbon, which shows as 2024-06-30.
- Dates before 1900-01-01 used to be written as empty text, and are now written as dates.
- On servers whose culture doesn't write ISO dates (fi-FI, th-TH and others), dates are now written in ISO form.

For dates from 1900-01-01 on, on a server whose culture already wrote ISO dates (en-US, pt-PT and most others), the XML written with the default configuration is unchanged.
