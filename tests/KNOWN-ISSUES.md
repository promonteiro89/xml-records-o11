# Known issues

Defects found while writing the test suite. Each check keeps the expected (specified) behaviour; while
the defect is there, the check is reported as `KNOWN KI-xx` and the run stays green. `KnownIssues.cs`
lists the checks of each issue with a status:

- **Open**: the defect is in the published extension and in the source. KNOWN on both targets.
- **Fixed**: the source fixes it; the baseline DLL (Forge 1.6.17) doesn't have the fix yet. KNOWN on `TARGET=baseline` (the published DLL),
  and it must pass on `TARGET=source`: a failure there is a regression.

A registered check that passes where it should fail fails the run until the entry is updated, and so
does a registered check that no longer runs. When a fix is released, the baseline DLL is replaced by the
new release, its entries are removed from `KnownIssues.cs` and the issue gets its version below.

The baseline is XML Records 1.6.17 as published on the Forge (`tests/lib/baseline`). The Forge's 1.6.16 and 1.6.17 packages are earlier uploads with the same DLL; this repository's 2.0.0 is newer than both. Line numbers
refer to `XmlRecords/Source/NET/` unless another file is named; for the date issues the published code is
the old `TypeMapper` (decompiled from the baseline DLL), which the source replaced.
Severity: **High** loses or corrupts data, or does the wrong thing silently; **Medium** wrong result
or crash in a plausible use; **Low** edge input, unclear error, cosmetic.

## Open

### Writing XML (RecordToXml, RecordListToXml)

| ID | Sev | Action(s) | Symptom | Cause |
|---|---|---|---|---|
| KI-03 | Medium | RecordToXml, RecordListToXml | With DefaultConfig ExcludeIfNull True every empty element is removed after writing, so an attribute configured with ExcludeIfNull False loses its empty element anyway, and a record whose values are all empty comes back as `""` (not even `<Test />`). | `ClearXmlEmptyElements` (XmlRecords.cs:217-232) removes every element whose value is blank, including the record's root element, regardless of the attribute config. |
| KI-04 | Low | RecordToXml, RecordListToXml | Indentation False is ignored when ExcludeIfNull is True (the clean-up's `XDocument.ToString()` indents again with two spaces), and AddRootNode always writes a line break after `<RecordList>` and `</RecordList>`. | XmlRecords.cs:228 (`ToString()` without `SaveOptions.DisableFormatting`); XmlRecords.cs:49 and :89 use `AppendLine`. |
| KI-08 | High | RecordToXml, RecordListToXml, XmlToRecordList | A record with more than one structure or entity (an aggregate's record joining two sources) writes and reads only the first one; the others are silently dropped. | `GetSimpleRecordInfo` takes the first `ISimpleRecord` field (TypeMapper.cs:132). |
| KI-09 | Low | RecordToXml, RecordListToXml | Text with a character XML 1.0 can't hold (e.g. U+0001) is written raw, which gives XML that no parser accepts; with ExcludeIfNull True the clean-up throws a bare `XmlException` instead. | `SecurityElement.Escape` only escapes `< > & " '` (TypeMapper.cs:51). |
| KI-60 (BUG-26) | Medium | RecordToXml, RecordListToXml, XmlToRecordList | An entity-typed variable or list (Service Studio's `EN<Name>EntityRecord`, e.g. an `Invoice List`) is written as `<InvoiceEntityRecord>`, can't read `<Invoice>` ("does not match the record definition (InvoiceEntityRecord)"), and an XmlConfig RecordName `Invoice` doesn't apply to it. An aggregate's record (`RC<Name>Record`) is not affected. Workaround: RecordName `InvoiceEntityRecord` with EffectiveName `Invoice`. | `GetSimpleRecordInfo` removes `EN` and a trailing `Entity` (TypeMapper.cs:122-126); the generated suffix is `EntityRecord`. Agreed for 2.1: reading accepts both names and RecordName accepts the entity name; writing `<Invoice>` waits for 3.0 (BRK-01), so the write checks stay Open until then. |
| KI-61 (BUG-24) | High | RecordToXml, RecordListToXml, XmlToRecordList | A Text List attribute (any list of a basic type) is written as the .NET type name, `<Tags>OutSystems.HubEdition.RuntimePlatform.Db.BasicTypeList`1[System.String]</Tags>`, also when it is empty (so ExcludeIfNull never leaves it out), and reading one throws "Unable to convert xml value". | `BasicTypeList<T>` is not a `RecordList`, so the serializer takes it as a basic value (RecordXmlSerializer.cs:85) and writes `value.ToString()` (TypeMapper.cs:51); `StringToType` has no list case. Agreed: write the items (Child mode `<Item>` elements in the attribute's element, Sequence mode the attribute's element repeated) and read every child element. |
| KI-65 (BUG-25) | Low | RecordToXml, RecordListToXml | NullableValue is compared with the .NET text of the value in the thread culture: `false` doesn't match a Boolean (only `False` does), `0` doesn't match a Decimal 0.0, and under pt-PT `1,5` matches a Decimal written `1.5`. | RecordXmlSerializer.cs:156-164 compare `val.ToString()` and the written text. Agreed: compare with the written text, with the invariant .NET text (keeps `False` and `System.Byte[]`) and by value for numbers. |

### Reading XML (XmlToRecordList)

| ID | Sev | Action(s) | Symptom | Cause |
|---|---|---|---|---|
| KI-06 | High | XmlToRecordList | An EffectiveName configured with a hierarchical key (`Order/OrderLine`, `Order/Customer`) is used when writing but not when reading: a list's items come back as one blank item, a Child-mode record comes back empty, no error. | The reader looks the child's config up without the parent's name (`GetConfig(parentHierarchy + "/" + childRecName)`, RecordXmlDeserializer.cs:175 and :194) while the writer includes it. |
| KI-62 (BUG-10) | High | XmlToRecordList | Nested records and lists are looked up in the wrong place, silently: a list wrapper with no matching item (only a comment, only an XML attribute, other children) gives one blank item; a nested Order without lines takes its parent's line on a round trip with the platform defaults; a nested record whose structure has an attribute named like the structure (`Address`) is unwrapped as if it were a Child-mode wrapper and loses its values; a missing Child-mode record takes its parent's XML attribute; a comment in a Child-mode wrapper empties the record; a a hierarchical key is ignored for items repeated under the attribute's name. | A record or list is read from its parent's element when its own isn't found (RecordXmlDeserializer.cs:131-147), the Child-mode wrapper is unwrapped by name and node count (:183-184), and a list falls back to `elem.ParentNode.SelectNodes` with the parent's key (:202-206). |
| KI-63 (BUG-11) | Medium | XmlToRecordList | Content (`Cont_`) is read from the first text node only (`one<!-- c --><![CDATA[two]]>` reads `one`), and a record with content whose other elements are empty gives its text to every attribute: a Date Time attribute then throws, so a record written with the platform defaults can't be read back. | `SelectSingleNode("./text()")` (RecordXmlDeserializer.cs:120); "has child elements" counts nodes, not elements (:131), so the record element itself is the value of every attribute (:142). |
| KI-64 (BUG-12) | Medium | XmlToRecordList | A blank value that isn't empty throws for Integer, Long Integer, Decimal and Boolean: `Number=" "`, `<![CDATA[]]>`, `<![CDATA[ ]]>`, a comment alone. An empty element keeps the default, and dates already treat blank as the null date. | RecordXmlDeserializer.cs:145, :154 and :164 test `InnerXml`, not the text. Agreed: blank keeps the default for every type but Text. |

### Without a failing check

These are documented behaviour of the published extension that the tests pin as they are; they are
listed because they surprise users.

| Note |
|---|
| The XmlToRecordList input AttributePrefix is used only when DefaultConfig.AttributePrefix is empty, and the structure's default is `Attr_`, so with the platform defaults the input has no effect. |
| A record element that holds only text (`<Test>abc</Test>`) gives that text to every attribute of the record. |
| With the platform defaults the output is re-formatted by the ExcludeIfNull clean-up: two-space indentation and Environment.NewLine; with ExcludeIfNull False it is tab-indented with CRLF. The XML declaration and the `<RecordList>` lines always end with Environment.NewLine. |
| A Decimal keeps its scale (`1234.50`, default `0.0`), and TypeDecimalCulture also accepts that culture's thousands separators when reading, where its group sizes put them (en-US `1,234,567.5`). |

### Confirmed backlog defects, not fixed yet


BUG-20 — the writer's text insertion can place XML attributes on a nested element and clean-up overrides per-attribute null and layout rules.

BUG-21 — tabs and line endings are not preserved when written in XML values.

BUG-22 — namespace and XML declaration values are not validated or safely escaped.

## Fixed in 2.0.0 (not in the Forge 1.6.17 baseline)

The date/time converter (`XmlDateTimeConverter` in TypeMapper.cs) replaces the published code's
date handling (KI-10 to KI-17); KI-26 is the renamed XmlToRecordList input. Their checks are KNOWN on
the published DLL and pass on the source.

| ID | Sev | Action(s) | Defect in the published extension | Fix |
|---|---|---|---|---|
| KI-10 | High | XmlToRecordList | ISO 8601 / xs:dateTime values other than exactly `yyyy-MM-ddTHH:mm:ss` failed: fractional seconds (`.123`), `Z` or an offset, a space instead of `T`, no seconds; also `yyyy-MM-ddZ` dates and `HH:mm` / fractional times. Cause: `ParseExact` with the single pattern `s` / `HH:mm:ss` / `yyyy-MM-dd`. | Default format lists accept them; a value with a zone is converted to the server's local time (Kind Unspecified), a zone on a date-only value is ignored. |
| KI-11 | High | RecordToXml, RecordListToXml, XmlToRecordList | Dates were formatted and parsed with the server's culture: on fi-FI the default Time was written `13.45.30` and a custom `dd/MM/yyyy HH:mm:ss` as `15.01.2024 13.45.30`; on th-TH a Date was written with the Buddhist year (`2567-01-15`) and `2024-01-15` was read as year 1481. | InvariantCulture everywhere. |
| KI-12 | Medium | XmlToRecordList | A value read with TypeTimeFormat kept today's date instead of 1900-01-01 (the OutSystems Time convention), so the value changed every day. | A Time match is anchored on 1900-01-01, also for custom formats. |
| KI-13 | High | RecordToXml, RecordListToXml | Every value up to 1900-01-01 was written empty, so real dates before 1900 (birth dates, historical data) were lost; they were read correctly. | Only 1900-01-01 00:00:00 and DateTime.MinValue are the null date. |
| KI-14 | Medium | XmlToRecordList, RecordToXml | Which format was used to read depended on the text (longer than 10 characters: DateTime format; has `:`: Time format; else Date format), so a TypeDateFormat like `dd MMMM yyyy` or a TypeTimeFormat like `HH.mm` could never read; only one format per setting. | Each setting is a `|`-separated list; every list is tried in order (DateTime, Date, Time), the first entry is the output format. |
| KI-15 | Low | XmlToRecordList | Date text with surrounding spaces (CDATA, an XML attribute) failed, and a blank value (`<![CDATA[ ]]>`, `Day=" "`) threw instead of giving the null date. | The text is trimmed; blank is 1900-01-01. |
| KI-16 | Low | RecordToXml, RecordListToXml | A custom date format with a literal `&` or `<` wrote unescaped text (invalid XML). | The formatted text is escaped like every other value. |
| KI-17 | Low | XmlToRecordList | An unreadable date said only "String was not recognized as a valid DateTime." | The message lists the formats that were tried. |
| KI-26 (REL-04) | Low | XmlToRecordList | The load-error message names the input `ShowXMLInLogs`. | It names `ShowXmlInLogs`. |

## Fixed in 2.0.1

| ID | Sev | Action(s) | Defect | Fix |
|---|---|---|---|---|
| KI-01 | High | RecordListToXml | Two default-config records without a root node throw because the clean-up tries to parse an XML fragment as one document. | Clean each record separately and join the non-empty records with `Environment.NewLine`. |
| KI-18 (BUG-01) | Medium | RecordToXml, XmlToRecordList | A regression of 2.0.0 (the Forge 1.6.17 baseline is correct): a `\|` inside a quoted or escaped part of a date format is taken as a format-list separator. | Format lists are split only at a `\|` that is neither quoted nor escaped; inside quotes a backslash keeps the next character as text. Its checks pass on both targets, so none is registered. |
| KI-19 (SEC-01) | High | XmlToRecordList | `XmlNode.InnerText` overflows a request thread stack on deeply nested XML. | Collect element text with an iterative DOM walk. |
| KI-20 (BUG-02) | High | RecordToXml, RecordListToXml | ExcludeIfNull removes elements whose descendants hold data only in XML attributes. | Preserve an empty-text subtree when it has a non-namespace descendant attribute. |
| KI-21 (BUG-04) | Medium | RecordToXml, XmlToRecordList | Integer values and date null detection depend on the request culture; ar-SA can throw. | Integers are written and read in the invariant culture (U+2212 accepted on read); the NullableValue comparison no longer throws for a date the thread culture's calendar can't represent (ar-SA). |
| KI-22 (BUG-05) | Low | RecordToXml | A null basic value throws `NullReferenceException`. | `TypeToString(null)` returns the empty string. |
| KI-23 (BUG-06) | Medium | All actions | A failed call leaves the RecordXmlConfig and AttributeXmlConfig lists it was given, and the RecordList it was writing, marked as iterating, so their next use throws RecursiveIterationException. | Every StartIteration has an EndIteration finally block. |
| KI-24 (BUG-07) | Low | XmlToRecordList | An XML attribute named like a nested record/list can throw. | Attribute lookup is limited to basic attributes. |
| KI-25 (DOC-01) | Low | RecordListToXml | RecordListToXml's error for an invalid RecordList said 'deserialize' (also in 1.6.17). | It says 'serialize'. |

## Fixed in 2.1.0 (unreleased)

| ID | Sev | Action(s) | Defect | Fix |
|---|---|---|---|---|
| KI-27 (BUG-09) | Medium | XmlToRecordList | The XML declaration, a DOCTYPE, a comment, a processing instruction or text at the top level, or inside a `<RecordList>` root, was taken as a record: "The current node (xml) does not match", a `NullReferenceException` for a DOCTYPE named like the record, or no records and no error for `<!DOCTYPE RecordList ...>`. With IgnoreXmlDeclarationAndNS True, the text up to the first `?>` was cut even without a declaration, so `?>` in a value broke the XML. | The records are the root element, or the element children of a `<RecordList>` root. Only a declaration at the start is cut. |
| KI-28 (BUG-09) | High | XmlToRecordList | A DOCTYPE was processed: the entities it declared were expanded (up to 10,000,000 characters, nested), so a small input could use a lot of memory and CPU. | The XML is loaded with DtdProcessing Ignore and no resolver. A reference to an entity a DOCTYPE declares is a load error; character references are still read. |
| KI-29 (BUG-15) | Medium | XmlToRecordList | A value that couldn't be converted was put in the error message, and in the inner exception's, even with ShowXmlInLogs False. With EffectiveName set, the "does not match" error named only the structure. | With ShowXmlInLogs False the message names the element and its type, and has no inner exception. With True the value is cut after 100 characters. The "does not match" error names the EffectiveName expected. |
| KI-30 (BUG-08) | High | XmlToRecordList | With IgnoreXmlDeclarationAndNS True (the input's default), `xmlns`, `xmlns:*` and `xsi*` attributes were deleted from the XML text with a regular expression before it was loaded. A single-quoted `xmlns='...'`, or a `>` in an earlier attribute value, was not deleted, so a nested list came back empty with no error. `xmlns="..."` inside a CDATA value or a single-quoted attribute value was deleted from the value. An XML attribute named `xsi` was lost, and one named like `Maxsi` made the XML fail to load. Prefixed elements (`<p:Order xmlns:p="...">`) never loaded: the prefix declaration was deleted and the prefixes stayed. Each deletion searched the whole text again: 2,000 records, each with its own `xmlns`, took about 8 s. | The XML is loaded unchanged, except that a declaration at the start is still cut. Elements and XML attributes are matched by their local name, and a configured name with a prefix (EffectiveName or AttributeName `p:Order`) by its local part. `xmlns`, `xmlns:*` and `xsi:*` attributes are not values. With IgnoreXmlDeclarationAndNS False names are matched as written, as before. |
| KI-05 | High | XmlToRecordList | XML with a default namespace, as RecordToXml writes it when a RecordXmlConfig has Namespace, was read without its nested list items: the list came back empty, no error. A prefixed item name (EffectiveName `p:OrderLine`) threw `XPathException`. Cause: the items were looked up with an XPath without namespace (`SelectNodes("./" + name)`). | The items are the child elements with the item's name, matched by the same rule as every other element (KI-30). |
| KI-02 (BUG-23) | High | RecordToXml, RecordListToXml, XmlToRecordList | A Binary Data attribute was written as the text `System.Byte[]` (also when empty, so ExcludeIfNull never left it out), and reading one threw `NotSupportedException` wrapped in "Unable to convert xml value". The data was lost without an error on write. | Written and read as xs:base64Binary (TypeMapper.cs `TypeToString`, `StringToType`); an empty Binary Data is empty text. NullableValue `System.Byte[]` still leaves the attribute out. |
| KI-07 (BUG-13) | Medium | RecordToXml, RecordListToXml, XmlToRecordList | A RecordXmlConfig for the third level of nesting under the key `Level2/Level3` was never used; `Level1/Level2/Level3`, `Level1/Level3` and `Level3` were. The lookup fallback dropped the parents nearest the record first. | The key is matched against the record's path from its end: its suffixes, longest first (`Level1/Level2/Level3`, `Level2/Level3`), then the root with the record (`Level1/Level3`), then the record alone. A key with more names wins; between two with as many, the one with the record's parent. |
| KI-50 (BUG-13) | Medium | RecordToXml, RecordListToXml, XmlToRecordList | A RecordName or an attribute Name with spaces around it (`" Order "`, `"Number "`), or a RecordName with a `/` at its start or end (`/Order`), was stored as written and never matched: the entry was silently ignored. | Names are trimmed when the config is read, and so is each name of a hierarchical RecordName; a leading, trailing or doubled `/` is dropped (XmlSerializerConfig.cs `NormalizeRecordName`, XmlSerializerAttributeConfig.cs). Matching stays case-sensitive. |
| KI-51 (BUG-13) | Low | RecordToXml, RecordListToXml, XmlToRecordList | Two RecordXmlConfig entries with the same RecordName, or two AttributeXmlConfig entries with the same Name in one record, threw .NET's `ArgumentException` "An item with the same key has already been added". `Order` and `/Order` (the same record) were both accepted and the second was dead. | An `ApplicationException` that names the RecordName ("XmlConfig has more than one RecordXmlConfig with RecordName 'Order'") or the attribute and its record. Names are compared after trimming. |
| KI-52 (BUG-14) | High | XmlToRecordList | A misplaced group separator in a Decimal was read as digits: with the default TypeDecimalCulture en-US, `2,5` read as 25, `1,2` as 12, `1,2345` as 12345; with de-DE, `2.5` as 25. `Decimal.Parse` with `NumberStyles.Number` accepts group separators anywhere. | Group separators are accepted only where the culture's group sizes put them (`1,234.5`, `1,234,567.5`). Otherwise a `FormatException` naming TypeDecimalCulture, wrapped in "Unable to convert xml value" like other conversion errors (without the value when ShowXmlInLogs is False). |
