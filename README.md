# XML Records for OutSystems 11

[![Platform](https://img.shields.io/badge/Platform-OutSystems_11-red.svg)](https://www.outsystems.com/)
[![.NET](https://img.shields.io/badge/.NET_Framework-4.8-blue.svg)](https://dotnet.microsoft.com/download/dotnet-framework/net48)

An Integration Studio extension (.NET Framework 4.8) that converts OutSystems 11 Records and Record Lists to XML and back. It has three server actions, and the XML layout can be configured per record and per attribute: element or attribute, names, namespaces, null handling, and the formats used for numbers and dates.

The extension is published on the OutSystems Forge as [**XML Records**](https://www.outsystems.com/forge/component-overview/153/xml-records-o11). This repository is where changes are made and tested before a release.

**Version numbers:** the Forge's 1.6.16 and 1.6.17 packages are earlier uploads that contain the same DLL, from before this repository. Releases from this repository are 2.0.0 and later, with the same numbers on GitHub and on the Forge. The [changelog](CHANGELOG.md) lists what each one changes.

## Table of Contents

- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Actions](#actions)
- [Configuration](#configuration)
- [Dates and times](#dates-and-times)
- [Cookbook](#cookbook)
- [Limits](#limits)
- [Build and deployment](#build-and-deployment)
- [Testing](#testing)
- [Known issues](#known-issues)
- [Contributing](#contributing)
- [Changelog](#changelog)

---

## Architecture

```
XmlRecords.xif                      # The extension as Integration Studio opens and publishes it
XmlRecords/Source/NET/
├── XmlRecords.csproj / .sln        # Project definition (.NET Framework 4.8)
├── Interface.cs                    # Action signatures and descriptions (IssXmlRecords), generated
├── XmlRecords.cs                   # The actions (CssXmlRecords)
├── RecordXmlSerializer.cs          # Record -> XML
├── RecordXmlDeserializer.cs        # XML -> Record
├── XmlSerializerConfig.cs          # Looks up the RecordXmlConfig of each record
├── XmlSerializerAttributeConfig.cs # Looks up the AttributeXmlConfig of each attribute
├── TypeMapper.cs                   # Converts values to text and back (numbers, booleans, dates)
├── AssemblyInfo.cs
└── Structures.cs / Records.cs / RecordLists.cs / Entities.cs   # Generated OutSystems data types
tests/                              # The regression suite and its known-issues register
```

The serializer walks the record by reflection. It reads the `ss`-prefixed fields that Integration Studio and Service Studio generate, so any structure or entity record works without extra code.

---

## Prerequisites

- OutSystems 11 with Integration Studio (matching your environment's version).
- To run the tests: mono with Roslyn `csc` on macOS or Linux (`brew install mono`), or Windows with the .NET Framework 4.8 targeting pack, plus the OutSystems platform assemblies (see [Testing](#testing)).

---

## Actions

| Action | What it does |
|---|---|
| `RecordToXml(Record, XmlConfig, DefaultConfig, out Xml)` | Writes one record, including its nested records and lists, as XML. |
| `RecordListToXml(RecordList, XmlConfig, DefaultConfig, AddRootNode, out Xml)` | Writes every record of a list. AddRootNode wraps them in `<RecordList>`. Without AddRootNode, two or more records are written side by side, which is not a single XML document, and `XmlToRecordList` can't read it. |
| `XmlToRecordList(Xml, RecordList, XmlConfig, IgnoreXmlDeclarationAndNS, AttributePrefix, DefaultConfig, BypassRootRecordListNode, BypassComments, ShowXmlInLogs)` | Reads XML into the record list passed in. Its record type decides which elements are expected. The records are the root element, or the elements inside a `<RecordList>` root. The XML declaration, comments and processing instructions around them are skipped. |

`Record` and `RecordList` are typed `Object` in the extension. Pass the record or list variable itself with `ToObject()`, and it is read or filled by reflection.

XmlToRecordList's inputs default to IgnoreXmlDeclarationAndNS True, BypassRootRecordListNode True, BypassComments False and ShowXmlInLogs False (True before 2.3.0). AddRootNode defaults to False.

---

## Configuration

`XmlConfig` is a list of `RecordXmlConfig`, one per record type that needs settings:

| Attribute | Meaning |
|---|---|
| RecordName | The structure or entity name. `Parent/Child` applies the settings only to Child inside Parent, and longer keys such as `Level1/Level2/Level3` work too. When several keys fit a record, the one with more names wins. Spaces around the name and a `/` at either end are ignored; case matters. An entity-typed record takes its entity's name (`Invoice`) as well as `InvoiceEntityRecord`. |
| EffectiveName | Element name to use instead of RecordName. |
| Namespace | Default namespace written on the record's element. A nested record in Sequence mode has no element of its own, so its EffectiveName and Namespace aren't used. |
| AttributesConfig | List of `AttributeXmlConfig`: per attribute Name, AttributeName (element or XML attribute name), ExcludeIfNull, NullableValue, RecordMode and RecordListMode. The prefix of the AttributeName decides what is written: `Attr_id` is an XML attribute `id`, while `id` is an element. |

`DefaultConfig` (`DefaultXmlConfig`) holds the defaults for every record: ExcludeIfNull, RecordMode / RecordListMode (`C` or `S`), AttributePrefix (default `Attr_`, attributes with this prefix are written as XML attributes), ContentPrefix (`Cont_`, written as the element's text), XmlDeclaration, Indentation, TypeDecimalCulture (up to 20 characters, such as `en-US` or `zh-Hans-CN`), the three date formats below (up to 500 characters each), and AllStructures (False by default: see [Records with several structures](#records-with-several-structures)).

RecordMode and RecordListMode take `C` (Child) or `S` (Sequence), in `AttributeXmlConfig` and in `DefaultXmlConfig`. Any other value is read as Child, without an error. This includes the word `Sequence`, a lowercase `s` and an empty value. A row in AttributesConfig sets both modes for its attribute: their defaults are RecordMode `S` and RecordListMode `C`, whatever DefaultConfig says.

---

## Dates and times

From 2.0.0 on, every date is written and read in the invariant culture, so the server's regional settings don't change the text. Up to 2.0.0, a server whose calendar covers only some years, such as ar-SA, could still throw on write (fixed in 2.0.1).

| Setting | Written as (default) | Read (default) |
|---|---|---|
| TypeDateTimeFormat | `yyyy-MM-ddTHH:mm:ss` | `yyyy-MM-dd` + `T` or a space + `HH:mm`, optional seconds, optional fraction, optional `Z` / `±hh:mm` |
| TypeDateFormat | `yyyy-MM-dd` | `yyyy-MM-dd`, optional `Z` / `±hh:mm` (ignored) |
| TypeTimeFormat | `HH:mm:ss` | `HH:mm`, optional seconds and fraction |

- Each setting can hold several .NET custom formats separated by `|`, for example `dd/MM/yyyy HH:mm:ss|yyyy-MM-ddTHH:mm:ss`. The first one is used when writing, and all of them are tried when reading. A `|` inside quotes (`dd'|'MM'|'yyyy`) or after `\` is part of the format and doesn't separate two formats.
- When reading, the DateTime, Date and Time lists are tried in that order, whatever the attribute's type. The first list that matches wins, so with `TypeDateFormat=yyMMdd` and `TypeTimeFormat=HHmmss` the text `121110` reads as the date 2012-11-10, not as a time.
- A Date Time value with `Z` or an offset is converted to the server's local time. The value keeps its time even when the attribute is a Date, so `2024-07-01T00:00:00+02:00` read into a Date attribute holds 2024-06-30 23:00:00 on a server in Lisbon, which shows as 2024-06-30.
- In a custom format, any zone specifier (`K`, `z`, `zz`, `zzz` or an unquoted `Z`) converts the value on read. An unquoted `Z` also writes the server's local time followed by a literal `Z`, so `yyyy-MM-ddTHH:mm:ssZ` shifts the value by the server's offset on every round trip. Quote it (`yyyy-MM-dd'T'HH:mm:ss'Z'`) to read and write the value as written. Time values with a zone (`13:45:30Z`) are rejected by the default formats.
- A zoned value on 1900-01-01 with a time is converted like any other, so `1900-01-01T03:00:00Z` reads as 1899-12-31 22:00:00 on a server in New York. `0001-01-01T00:00:00` with a positive offset is rejected.
- Fractions of a second longer than 7 digits are rejected.
- A Time value read is placed on 1900-01-01, the OutSystems convention.
- The null date is 1900-01-01 00:00:00 (and `DateTime.MinValue`). It is always written as empty text, and ExcludeIfNull decides whether the empty element is left out. A null date written with a zone (`1900-01-01T00:00:00Z`) reads as the null date. Dates before 1900 are written like any other.
- Text around a value is trimmed, and a blank value reads as the null date.
- When writing, the format is chosen by the value, not by the attribute's type: see [Limits](#limits).

---

## Cookbook

Each recipe shows the structures, the XmlConfig and DefaultConfig values, and the XML the actions write or read. Settings not mentioned keep their defaults, as when the input is left empty. The XML is what the actions return, character for character. With Indentation True, the default, lines are indented with two spaces.

### XML attributes

An attribute whose name starts with `Attr_` is written as an XML attribute, without the prefix.

Structure `Customer`: `Attr_Code` (Text), `Name` (Text). With Code `C9` and Name `Ann`, RecordToXml writes:

```xml
<Customer Code="C9">
  <Name>Ann</Name>
</Customer>
```

XmlToRecordList reads it back with no XmlConfig. You don't have to rename the structure's attribute: an attribute `Code` with AttributeName `Attr_Code` in XmlConfig is written the same way.

### Element content

An attribute whose name starts with `Cont_` is written as the text of its record's element.

Structure `Note`: `Attr_Lang` (Text), `Cont_Text` (Text). With Lang `en` and Text `Hello`, and DefaultConfig Indentation False:

```xml
<Note Lang="en">Hello</Note>
```

With Indentation True, the text goes on its own line, indented with a tab:

```xml
<Note Lang="en">
	Hello
</Note>
```

Both read back as `Hello`, because content is trimmed when read (see [Limits](#limits)). Set Indentation False when the receiver doesn't trim.

### Renaming

EffectiveName renames the record's element, and AttributeName renames an attribute. An AttributeName for an XML attribute keeps the prefix.

XmlConfig, one RecordXmlConfig:

```
RecordName     Customer
EffectiveName  Client
AttributesConfig:
  Name Attr_Code   AttributeName Attr_id
  Name Name        AttributeName FullName
```

The Customer above is written as:

```xml
<Client id="C9">
  <FullName>Ann</FullName>
</Client>
```

With AttributeName `id`, without the prefix, Code is written as an element, `<id>C9</id>`. Pass the same XmlConfig to XmlToRecordList to read it back.

### Namespaces

**A default namespace.** Set Namespace in the record's RecordXmlConfig:

```
RecordName  Customer
Namespace   urn:example:crm
```

```xml
<Customer Code="C9" xmlns="urn:example:crm">
  <Name>Ann</Name>
</Customer>
```

It is written on the record's own element: the top record, list items, and nested records in Child mode. XmlToRecordList reads it with IgnoreXmlDeclarationAndNS True or False.

**Prefixes.** Put the prefix in the names, and declare it with a Text attribute renamed `Attr_xmlns:p`. OutSystems doesn't allow `:` in an attribute name, so the declaration has to come from an AttributeName.

Structure `Parcel`: `Attr_Xmlns` (Text), `Attr_Id` (Integer), `Reference` (Text).

```
RecordName     Parcel
EffectiveName  p:Parcel
AttributesConfig:
  Name Attr_Xmlns   AttributeName Attr_xmlns:p
  Name Reference    AttributeName p:Reference
```

With Xmlns `urn:example:parcels`, Id 1 and Reference `R-1`:

```xml
<p:Parcel xmlns:p="urn:example:parcels" Id="1">
  <p:Reference>R-1</p:Reference>
</p:Parcel>
```

To read prefixed XML, leave IgnoreXmlDeclarationAndNS True, its default. Elements and XML attributes are then matched by their name without the prefix, whatever prefix the sender used, so this reads into a Parcel List with no XmlConfig, or with the one above:

```xml
<ns2:Parcel xmlns:ns2="urn:example:parcels" Id="1">
  <ns2:Reference>R-1</ns2:Reference>
</ns2:Parcel>
```

The `xmlns` declarations aren't read as values, so Attr_Xmlns stays empty. With IgnoreXmlDeclarationAndNS False, names are compared with their prefix, so they must match the XmlConfig exactly: `<ns2:Parcel>` gives "The current node (ns2:Parcel) does not match the record definition (Parcel)".

### A SOAP envelope

**Wrapping a body you build.** The short way is to write the body with RecordToXml and put it inside the envelope as text. Structure `GetParcel`: `Id` (Integer). With XmlConfig RecordName `GetParcel`, Namespace `urn:example:parcels`, and DefaultConfig Indentation False:

```xml
<GetParcel xmlns="urn:example:parcels"><Id>1</Id></GetParcel>
```

Then, in an Assign:

```
"<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/""><soap:Body>"
+ RecordToXml.Xml + "</soap:Body></soap:Envelope>"
```

You can also model the envelope as structures: `SoapRequest` with `Attr_Soap` (Text) and `Body` (RequestBody), and `RequestBody` with `GetParcel` (GetParcel).

```
RecordName     SoapRequest
EffectiveName  soap:Envelope
AttributesConfig:
  Name Attr_Soap   AttributeName Attr_xmlns:soap
  Name Body        AttributeName soap:Body
```

With Soap `http://schemas.xmlsoap.org/soap/envelope/`, Id 1, and DefaultConfig XmlDeclaration AddDeclaration True and Encoding `utf-8`:

```xml
<?xml version="1.0" encoding="utf-8" standalone="no"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <GetParcel>
      <Id>1</Id>
    </GetParcel>
  </soap:Body>
</soap:Envelope>
```

The body is named by the AttributeName of `Body`, not by an EffectiveName for RequestBody: nested records are in Sequence mode by default, which writes them in the attribute's element. For the same reason a Namespace for GetParcel isn't written here. To put `xmlns="..."` on it, give GetParcel a Text attribute with AttributeName `Attr_xmlns`. Standalone is `no` by default; clear it to leave it out.

**Reading a body out of a response.** Make structures that follow the envelope down to the data: `Envelope` with `Body` (Body), `Body` with `GetParcelResponse` (GetParcelResponse), `GetParcelResponse` with `Parcel` (Parcel, as above). Then call XmlToRecordList with an Envelope List, no XmlConfig and IgnoreXmlDeclarationAndNS True:

```xml
<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <GetParcelResponse xmlns="urn:example:parcels">
      <Parcel Id="1">
        <Reference>R-1</Reference>
      </Parcel>
    </GetParcelResponse>
  </soap:Body>
</soap:Envelope>
```

The parcel is in `Envelopes.Current.Body.GetParcelResponse.Parcel`, with Id 1 and Reference `R-1`. The prefixes and the default namespace don't matter, because names are matched without them.

### Sequence and Child modes

RecordMode applies to a nested record, RecordListMode to a nested list. Their defaults are RecordMode `S` (Sequence) and RecordListMode `C` (Child).

Structures: `Order` with `Attr_Id` (Long Integer), `Number` (Text), `Customer` (Customer, as above) and `Lines` (OrderLine List); `OrderLine` with `Product` (Text), `Quantity` (Integer), `Price` (Decimal). With the defaults:

```xml
<Order Id="7">
  <Number>N1</Number>
  <Customer Code="C9">
    <Name>Ann</Name>
  </Customer>
  <Lines>
    <OrderLine>
      <Product>P</Product>
      <Quantity>2</Quantity>
      <Price>3.5</Price>
    </OrderLine>
    <OrderLine>
      <Product>Q</Product>
      <Quantity>2</Quantity>
      <Price>3.5</Price>
    </OrderLine>
  </Lines>
</Order>
```

The other way round, with RecordMode `C` for Customer and RecordListMode `S` for Lines:

```
RecordName  Order
AttributesConfig:
  Name Customer   RecordMode C
  Name Lines      RecordListMode S
```

```xml
<Order Id="7">
  <Number>N1</Number>
  <Customer>
    <Customer Code="C9">
      <Name>Ann</Name>
    </Customer>
  </Customer>
  <OrderLine>
    <Product>P</Product>
    <Quantity>2</Quantity>
    <Price>3.5</Price>
  </OrderLine>
  <OrderLine>
    <Product>Q</Product>
    <Quantity>2</Quantity>
    <Price>3.5</Price>
  </OrderLine>
</Order>
```

In Child mode a nested record gets its own element inside the attribute's element, named by its EffectiveName and with its Namespace. In Sequence mode a list's items are written straight into the parent, without the `<Lines>` wrapper. DefaultConfig's RecordMode `C` and RecordListMode `S` give the same XML for every record. XmlToRecordList reads each layout back with the same XmlConfig and DefaultConfig.

Use the letters: `Sequence`, `s` or an empty value are read as Child (see [Configuration](#configuration)).

A Text List attribute follows RecordListMode too. Structure `Tagged`: `Title` (Text), `Tags` (Text List). With Tags `alpha` and `beta`, Child mode (the default) writes each item in an `<Item>` element:

```xml
<Tagged>
  <Title>Doc</Title>
  <Tags>
    <Item>alpha</Item>
    <Item>beta</Item>
  </Tags>
</Tagged>
```

and Sequence mode repeats the attribute's element: `<Tags>alpha</Tags><Tags>beta</Tags>`.

### Hierarchical keys (`Parent/Child`)

A RecordName `Parent/Child` applies only to Child inside Parent. Structure `Shop`: `Attr_Id` (Long Integer), `Number` (Text), `Lines` (OrderLine List), `Order` (Order). To rename the order's lines and leave the shop's own lines alone:

```
RecordName     Order/OrderLine
EffectiveName  Item
AttributesConfig:
  Name Product   AttributeName Sku
```

```xml
<Shop Id="1">
  <Number>S1</Number>
  <Lines>
    <OrderLine>
      <Product>P</Product>
      <Quantity>1</Quantity>
      <Price>2</Price>
    </OrderLine>
  </Lines>
  <Order Id="7">
    <Number>N1</Number>
    <Customer Code="C9">
      <Name>Ann</Name>
    </Customer>
    <Lines>
      <Item>
        <Sku>P</Sku>
        <Quantity>2</Quantity>
        <Price>3.5</Price>
      </Item>
      <Item>
        <Sku>Q</Sku>
        <Quantity>2</Quantity>
        <Price>3.5</Price>
      </Item>
    </Lines>
  </Order>
</Shop>
```

`Shop/Order/OrderLine` would work too. XmlToRecordList looks the config up under the same key, so the same XmlConfig reads it back.

### A list of two records

RecordListToXml with two Customers and AddRootNode True:

```xml
<RecordList>
  <Customer Code="C9">
    <Name>Ann</Name>
  </Customer>
  <Customer Code="C10">
    <Name>Bob</Name>
  </Customer>
</RecordList>
```

With AddRootNode False, its default, the records are side by side:

```xml
<Customer Code="C9">
  <Name>Ann</Name>
</Customer>
<Customer Code="C10">
  <Name>Bob</Name>
</Customer>
```

That isn't one XML document, and XmlToRecordList can't read it. Set AddRootNode True when the XML will be read back, or sent as a document.

### Reading XML from a provider

A provider's file often has a declaration, comments, and a root around the records:

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!-- exported 2024-01-15 -->
<RecordList>
  <!-- first customer -->
  <Customer Code="C9"><Name>Ann</Name></Customer>
  <Customer Code="C10"><Name>Bob</Name></Customer>
</RecordList>
```

XmlToRecordList with a Customer List and every input at its default reads two customers, Ann and Bob. The declaration and the comments are skipped whatever BypassComments and IgnoreXmlDeclarationAndNS say. BypassRootRecordListNode True, the default, takes the elements inside `<RecordList>` as the records; with False, `<RecordList>` itself is taken as a record, and the call fails with "The current node (RecordList) does not match the record definition (Customer)".

### Dates in custom formats

Each date setting takes a `|`-separated list: the first format writes, and all of them are tried when reading. Structure `Meeting`: `Title` (Text), `Day` (Date), `Starts` (Date Time).

```
TypeDateTimeFormat  dd/MM/yyyy HH:mm|yyyy-MM-ddTHH:mm:ss
TypeDateFormat      dd/MM/yyyy|yyyy-MM-dd
```

With Day 2024-03-05 and Starts 2024-03-05 09:30:00:

```xml
<Meeting>
  <Title>Kickoff</Title>
  <Day>05/03/2024</Day>
  <Starts>05/03/2024 09:30</Starts>
</Meeting>
```

With the same DefaultConfig, this reads Day as 2024-03-05 and Starts as 2024-03-05 09:30:00:

```xml
<Meeting><Title>Kickoff</Title><Day>2024-03-05</Day><Starts>05/03/2024 09:30</Starts></Meeting>
```

A Starts at midnight is written `05/03/2024`, in the Date format: see [Limits](#limits).

### Binary Data

Binary Data is written as base64. Structure `Attachment`: `FileName` (Text), `Content` (Binary Data). With Content the UTF-8 bytes of `Hello`:

```xml
<Attachment>
  <FileName>hello.txt</FileName>
  <Content>SGVsbG8=</Content>
</Attachment>
```

XmlToRecordList reads it back. Line breaks and spaces inside the base64 are allowed, so `<Content>SGVs` + line break + ` bG8=</Content>` also reads as `Hello`. An empty Binary Data is written as empty text, and left out with ExcludeIfNull True.

### Entity-typed lists

A list whose type is an entity, such as an `Invoice List` (not an aggregate's output), is written and read as `<Invoice>`, the entity's name. With entity `Invoice`: `Id`, `Ref`, `IssuedOn` (Date), RecordListToXml with an Invoice List, no XmlConfig and AddRootNode True writes, and XmlToRecordList reads:

```xml
<RecordList>
  <Invoice>
    <Id>10</Id>
    <Ref>INV-1</Ref>
    <IssuedOn>2024-01-15</IssuedOn>
  </Invoice>
</RecordList>
```

The same goes for a structure attribute of the entity's type (`Invoice`, or `Invoice List`) and its items, and for such a list with DefaultConfig AllStructures True. An aggregate's output was already written and read as `<Invoice>`.

Before 2.3.0, writing used the generated name, `<InvoiceEntityRecord>` (KI-60). XmlToRecordList reads both names, so XML written by an earlier version still reads back. To keep writing the earlier name, for a system that expects it, set it as the EffectiveName:

```
RecordName     Invoice
EffectiveName  InvoiceEntityRecord
```

RecordName `InvoiceEntityRecord` works too, and so does a hierarchical key such as `Ledger/Invoice` for a structure's attribute. With an EffectiveName, XmlToRecordList reads only that name, so read with the same XmlConfig.

### Records with several structures

An aggregate that joins two sources gives records with two structures or entities, such as an `Order` and its `Customer`. With DefaultConfig AllStructures True (from 2.2), such a record is written as one element named after the record, holding one element per structure in the order of the aggregate's sources. Structure `Order`: `Attr_Id` (Integer), `Number` (Text); structure `Customer`: `Name` (Text). RecordListToXml with one record (Id 8, Number `N2`, Name `Zed`), AddRootNode True and DefaultConfig AllStructures True:

```xml
<RecordList>
  <OrderCustomer>
    <Order Id="8">
      <Number>N2</Number>
    </Order>
    <Customer>
      <Name>Zed</Name>
    </Customer>
  </OrderCustomer>
</RecordList>
```

XmlToRecordList with the same DefaultConfig reads it back into the aggregate's record list.

- The record's element is named after the record (`OrderCustomer` for Service Studio's `RCOrderCustomerRecord`). A RecordXmlConfig with RecordName `OrderCustomer` gives it an EffectiveName and a Namespace.
- Each structure is written as it would be on its own: its own element name (an entity's too), its XML attributes, content, nested records and lists, and its own RecordXmlConfig. RecordName `Customer` applies to it, and so does `OrderCustomer/Customer`, which wins when both are there. Its nested records take keys such as `Order/OrderLine` or `OrderCustomer/Order/OrderLine`.
- An empty structure follows the rule of an empty nested record: it is left out when its ExcludeIfNull is True. That is the ExcludeIfNull of an AttributeXmlConfig named after the structure (`Customer`) in the record's RecordXmlConfig (`OrderCustomer`), or without one DefaultConfig's. The record's own element is always written, as `<OrderCustomer />` when everything in it is left out.
- When reading, each record element must be named after the record (or its EffectiveName); otherwise the error is "The current node (Order) does not match the record definition (OrderCustomer): with DefaultConfig AllStructures True, a record with several structures is read from an element named after the record". Each structure is read from the first child element named after it, whatever their order. A structure without its element keeps its default, and other child elements are ignored. Names are matched as IgnoreXmlDeclarationAndNS says, like every other name.
- A record with one structure, and a structure or entity passed on its own, are written and read the same whatever AllStructures says. AllStructures applies to the record or list given to the action, not to records inside a structure (Service Studio doesn't generate structures that hold an aggregate's record).

With AllStructures False, the default, a record with several structures writes and reads only its first structure, as before 2.2 (`<Order Id="8"><Number>N2</Number></Order>` for the record above). That keeps the XML existing integrations receive.

---

## Limits

**Content is trimmed.** A `Cont_` attribute reads all the text directly in its element, without the spaces and line breaks around it. `<Note Lang="en">  Hello  </Note>` reads as `Hello`, so a value that starts or ends with spaces doesn't survive a round trip. Indentation True adds a line break and a tab around the content, which is why it has to be trimmed. Other Text attributes keep their spaces.

**AddRootNode False with two or more records gives a fragment.** The records are written side by side, which isn't one XML document. XmlToRecordList fails on it with "Unable to load xml document" (with ShowXmlInLogs True the inner error is "There are multiple root elements"). One record is a document either way.

**A Date Time at midnight is written as a date.** The writer doesn't know the attribute's type, only the value, and picks the format like this:

| Value | Written with | Default output |
|---|---|---|
| 1900-01-01 00:00:00 (the null date) | nothing | empty text |
| 1900-01-01 with a time | TypeTimeFormat | `09:30:00` |
| any other day at 00:00:00 | TypeDateFormat | `2024-03-05` |
| any other day with a time | TypeDateTimeFormat | `2024-03-05T09:30:00` |

So a Date Time of 2024-03-05 00:00:00 is written `2024-03-05`, a Date Time of 1900-01-01 09:30:00 is written `09:30:00`, and a Date attribute holding a time is written as a Date Time. A TypeDateTimeFormat you set is not used for these values either: with the formats in the recipe above, midnight is `05/03/2024`. Each one reads back as the same value, because every list is tried when reading. A receiver that expects one format for every Date Time gets two.

**A record with several structures writes only the first unless AllStructures is True** (KI-08). An aggregate's output that joins two entities, or a record with two structures, keeps the first one and drops the others, when writing and when reading, with DefaultConfig AllStructures False, the default. Set AllStructures True to write and read every structure inside one element named after the record: see [Records with several structures](#records-with-several-structures).

**A DOCTYPE's entities are refused.** A DOCTYPE is skipped and no external DTD is fetched, so an entity it declares isn't defined: `<!DOCTYPE Test [<!ENTITY x "boom">]><Test><Attribute1>&x;</Attribute1></Test>` fails with "Unable to load xml document", and the inner error is "Reference to undeclared entity 'x'". The five XML entities (`&amp;`, `&lt;`, `&gt;`, `&quot;`, `&apos;`) and character references such as `&#65;` are read.

**What errors show.** ShowXmlInLogs is False by default (from 2.3.0; it was True before), so errors name the element and its type but carry no data from the XML. Set it True on the call to see the XML or the value, for example while you develop, and leave it False when the XML holds personal or secret data. The default is compiled into the module that calls the action, so a module upgraded from an earlier version can keep True for a call that wasn't changed since; set ShowXmlInLogs explicitly where it matters:

| Error | ShowXmlInLogs True | ShowXmlInLogs False |
|---|---|---|
| XML that can't be parsed | `Unable to load xml document: ` + the whole XML, and the parser's error as inner exception | `Unable to load xml document - set the ShowXmlInLogs input to True for more details` |
| A value that can't be converted | `Unable to convert xml value to structure type. Element: Attr_Id; Value: abc; Error:Input string was not in a correct format.` | `Unable to convert xml value to structure type. Element: Attr_Id; Type: Integer - set the ShowXmlInLogs input to True for more details` |
| An element that isn't the record | `The current node (Box) does not match the record definition (Parcel)` | the same |

The converted value is cut after 100 characters. "Element" is the structure's attribute, `Attr_Id` here for the XML attribute `Id`. With ShowXmlInLogs False there is no inner exception.

**The first list wrapper wins.** When a record's element holds two elements with the list's name, only the first one is read. `<Order Id="7"><Lines><OrderLine><Product>P</Product></OrderLine></Lines><Lines><OrderLine><Product>Q</Product></OrderLine></Lines></Order>` gives an order with one line, P. The same goes for two elements of a nested record or of a basic attribute.

**Size.** The actions build the whole XML, or the whole document read, in memory, and there is no limit on its size. Rough numbers, measured with `tests/bench/run-bench.sh` under mono 6.14 on macOS (Apple M4 Max), per 1,000 records:

| Per 1,000 records | XML | RecordListToXml | XmlToRecordList |
|---|---|---|---|
| Flat records: 14 attributes, mostly dates | about 0.45 MB | about 0.006 s | about 0.009 s |
| Orders: 9 attributes, a customer with an address, and 20 lines of 10 attributes | about 7.8 MB | about 0.12 s | about 0.16 s |

For the orders, writing allocates about 165 MB in total along the way, and reading about 65 MB. Time grows in line with the size: 10,000 orders (78 MB of XML) took about 1.3 s to write and 1.6 s to read. The defaults were used, with AddRootNode True; an XmlConfig with renames and a namespace changed little. A server running the .NET Framework will give other numbers, so measure with your own data before you send tens of thousands of records in one call. Splitting a large list into pages of a few thousand keeps each call short.

---

## Build and deployment

1. Open `XmlRecords.xif` in Integration Studio. It unpacks the source to `XmlRecords/Source/NET`.
2. Edit the hand-written files (`XmlRecords.cs`, the serializer files, `TypeMapper.cs`). Keep CRLF line endings, as Integration Studio writes them (`.gitattributes` checks the source out with CRLF).
3. In Integration Studio: Compile, then 1-Click Publish to your environment.

Integration Studio unpacks the `.xif` again every time it opens it, overwriting `XmlRecords/Source/NET`. Copy your edited files somewhere else before you reopen it.

---

## Testing

The suite in `tests/` calls the three actions the way the platform does and checks the exact XML and values. It runs against three targets:

| Target | Runs against |
|---|---|
| `baseline` (default) | `tests/lib/baseline/OutSystems.NssXmlRecords.dll`, the extension as published on the Forge (1.6.17), unchanged |
| `source` | the extension compiled from the files listed in `XmlRecords/Source/NET/XmlRecords.csproj` |
| `xif` | release check: the DLL extracted from `XmlRecords.xif` |

```
tests/run-tests.sh                    # macOS / Linux, published DLL
TARGET=source tests/run-tests.sh      # compiled from the source
TARGET=xif tests/run-tests.sh         # DLL inside XmlRecords.xif
tests\run-tests.ps1 -Target source    # Windows (also supports -Target xif)
```

The tests need OutSystems' platform assemblies, which are not redistributed here. Open `XmlRecords.xif` in Integration Studio and run Update Source Code (Extension menu) if `OutSystems.HubEdition.RuntimePlatform.dll` is not in `XmlRecords/Source/NET/Bin`. The scripts take the assemblies from there. Details are in [tests/README.md](tests/README.md).

---

## Known issues

[tests/KNOWN-ISSUES.md](tests/KNOWN-ISSUES.md) lists the defects found while writing the tests. Each one has the checks that show it, and its status: open, or fixed in the source.

---

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

---

## Changelog

See [CHANGELOG.md](CHANGELOG.md).
