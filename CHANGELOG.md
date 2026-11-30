# Changelog

Releases of this repository, newest first. The `.xif` of each release is attached to its [GitHub release](https://github.com/promonteiro89/xml-records-o11/releases). KI numbers refer to [tests/KNOWN-ISSUES.md](tests/KNOWN-ISSUES.md).

The Forge's 1.6.16 and 1.6.17 packages are earlier uploads with the same DLL, from before this repository. Release 2.0.0 here is newer than both, and the first one from this repository.

## 2.0.1 (2026-12-XX)

A hotfix for the package and for calls that threw, crashed or lost data.

- The released 2.0.0 package contained a DLL built before the last source change. Its error message for XML that can't be parsed still named `ShowXMLInLogs`. The package is now rebuilt from the tagged source.
- The 2.0.0 package added `nunit.framework.dll` and `OutSystems.NssCsv.dll` to every module that used the extension. The package now deploys only the extension's DLL.
- A date format with a quoted `|`, such as `dd'|'MM'|'yyyy`, threw an error. It worked in 1.6.17 and works again. A `|` inside quotes or after `\` is now part of the format and doesn't separate two formats.
- `XmlToRecordList` could crash the server process with a stack overflow on XML nested about 20,000 levels deep inside one value. Such XML is now read without a crash.
- With ExcludeIfNull True (the default), `RecordToXml` and `RecordListToXml` deleted records and lists whose values were only in XML attributes. A list of such records could come back as empty text. They are now kept.
- `RecordListToXml` with every input at its default threw "There are multiple root elements" for two or more records. It now writes the records one after the other (KI-01).
- Integer and Long Integer values were written and read with the server's culture. A culture with its own minus sign wrote `-5` with that character and couldn't read `-5`. The invariant culture is now used. A number written with the minus sign U+2212 (`−5`) is still read.
- On a server whose culture uses another calendar, such as ar-SA, `RecordToXml` and `RecordListToXml` threw for some dates, including the null date. These dates are now written.
- `RecordToXml` and `RecordListToXml` threw `NullReferenceException` for a null value. It is now treated as empty text.
- A call that failed left the caller's list in an iterating state, so the next use of that list threw. The list can now be used again.
- `XmlToRecordList` threw `NullReferenceException` when an XML attribute had the name of a nested record or list, as in `<Order Customer="x"/>`. The XML attribute is no longer used for that record or list.
- The `RecordListToXml` error message for a parameter that isn't a record list said "deserialize". It now says "serialize".

Behaviour changes: check these before upgrading.

- Results change for calls that threw, crashed or lost data. Records and lists that were deleted from the XML now appear in it.
- On a server whose culture has its own minus sign, negative Integer and Long Integer values are now written with `-`.
- `RecordListToXml` without a root node now returns a fragment for two or more records, with the records side by side, instead of throwing (KI-01). `XmlToRecordList` can't read a fragment back as one document. Set AddRootNode to True for that.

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
