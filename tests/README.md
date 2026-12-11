# XmlRecords tests

Tests for the three actions the extension exposes to OutSystems apps (`RecordToXml`, `RecordListToXml`,
`XmlToRecordList`, the `Mss*` methods of `CssXmlRecords`). They call the actions the way the platform
does: records and record lists passed as `object`, and the `XmlConfig` / `DefaultConfig` records the
actions take. The expected values are exact XML strings and exact values read back.

## Three targets

| TARGET | Runs against |
|---|---|
| `baseline` (default) | `tests/lib/baseline/OutSystems.NssXmlRecords.dll`, the extension as published on the Forge (1.6.17), unchanged |
| `source` | the extension built from the files listed in `XmlRecords/Source/NET/XmlRecords.csproj` |
| `xif` | release check: the DLL extracted from `XmlRecords.xif` via `scripts/check-xif.py` (uses `source` expectations) |

The checks state the specified behaviour. Where the published extension already behaves correctly the
check simply passes, so the baseline run pins what OutSystems apps rely on today. Where it is wrong the
check is registered as a known issue (below). Run `baseline` and `source` before and after any change to the source, and `xif` before releasing a rebuilt `.xif`.

## Running them

The tests also need three OutSystems platform assemblies (OutSystems.HubEdition.RuntimePlatform.dll,
OutSystems.RuntimeCommon.dll, OutSystems.HubEdition.DatabaseAbstractionLayer.dll). They are OutSystems'
binaries, so they are not in this repository: open `XmlRecords.xif` in Integration Studio and run
Update Source Code once, which puts them in `XmlRecords/Source/NET/Bin`, where the scripts look by
default. `OS_PLATFORM_BIN` points them at another folder. See `tests/lib/README.md`.

Windows, the runtime OutSystems 11 uses (Visual Studio or its Build Tools, .NET Framework 4.8 targeting pack, plus Python 3 for `-Target xif`):

    tests\run-tests.ps1                              # published DLL, every suite
    tests\run-tests.ps1 -Target source               # built from XmlRecords.csproj
    tests\run-tests.ps1 -Target xif                  # DLL extracted from XmlRecords.xif
    tests\run-tests.ps1 -Target source DateTime      # suites whose name contains the text

macOS or Linux with mono, Roslyn `csc`, the .NET Framework 4.8 reference assemblies (`brew install mono`), and Python 3:

    tests/run-tests.sh
    TARGET=source tests/run-tests.sh
    TARGET=xif tests/run-tests.sh
    TARGET=source tests/run-tests.sh DateTime

Exit code 0 means no unexpected result, 1 failures, 2 a build error. Both scripts accept `EXT_SRC`,
`BASELINE_DLL`, `XIF`, `OS_PLATFORM_BIN` and `NET48_API` to point at other files. The test files are C# 5, so
they also compile under Windows PowerShell 5.1 `Add-Type`.

Results don't depend on the machine: the test program sets the thread culture to en-US (CultureTests
switches to pt-PT, fi-FI and th-TH and back), `run-tests.sh` sets `TZ=Europe/Lisbon`, and the checks that
read a value with a time zone compute the expected local time from the machine's zone (Windows ignores
`TZ`). Line breaks written by .NET's XML classes, the XML declaration and AddRootNode are
`Environment.NewLine`; the checks build those with `XR.NL` / `XR.Lines`, so the same expectations hold on
Windows (CRLF) and mono (LF).

## CI

`.github/workflows/tests.yml` runs on every pull request, on every push to `main` and on demand
(workflow_dispatch). It has two jobs, each step on its own so the failing one shows:

- **mono (Linux)**, `ubuntu-latest`: installs `mono-complete` from the mono-project repository (Ubuntu's own
  mono has no Roslyn `csc`), sets `NET48_API=/usr/lib/mono/4.8-api`, then runs `TARGET=source`, `TARGET=xif`
  and `TARGET=baseline` `tests/run-tests.sh` and `python3 scripts/check-xif.py XmlRecords.xif`.
- **.NET Framework 4.8 (Windows)**, `windows-latest`: `tests\run-tests.ps1 -Target source`, `-Target xif` and
  `-Target baseline` with Visual Studio's Roslyn `csc`, on the runtime OutSystems 11 uses.

The platform assemblies are OutSystems' binaries and this repository is public, so they are committed only
encrypted: `tests/lib/platform-dlls.tar.gz.gpg` (GnuPG, AES256, passphrase). Each job decrypts it into
`tests/lib` with `scripts/decrypt-platform-dlls.sh` and the passphrase in the Actions secret
**`PLATFORM_DLLS_PASSPHRASE`**; the run scripts use `tests/lib` when the DLLs are there, and
`.gitignore` keeps them (`tests/lib/*.dll`) out of commits. Pull requests from forks (and Dependabot) get
no secrets: there the test jobs are skipped with a notice, not failed, so run the tests locally and paste
the totals lines into the pull request.

When the platform assemblies change (a new OutSystems 11 version, a new Integration Studio), re-encrypt
them from the folder Integration Studio filled:

    read -rs PLATFORM_DLLS_PASSPHRASE && export PLATFORM_DLLS_PASSPHRASE
    scripts/encrypt-platform-dlls.sh                 # OS_PLATFORM_BIN defaults to XmlRecords/Source/NET/Bin
    git add tests/lib/platform-dlls.tar.gz.gpg

It prints the SHA-256 of each DLL it packed. Use the passphrase the secret holds; with a new passphrase,
update the secret too (`gh secret set PLATFORM_DLLS_PASSPHRASE`), or every run fails to decrypt. To use the
encrypted DLLs locally: `PLATFORM_DLLS_PASSPHRASE=... scripts/decrypt-platform-dlls.sh` (into `tests/lib`).

## Suites

| File | Covers |
|---|---|
| AllStructuresTests | DefaultConfig AllStructures (2.2, KI-08): records with two structures or two entities written as one element named after the record and read back, RecordListToXml with and without AddRootNode, EffectiveName and Namespace of the record, config of the structures inside it (plain and hierarchical keys), ExcludeIfNull, Indentation, prefixed names, errors; records with one structure, and AllStructures False, unchanged |
| RecordToXmlTests | every basic type (Text, Integer, Long Integer, Decimal, Boolean, Date, Time, Date Time, Binary Data), platform defaults vs ExcludeIfNull False vs a zero-initialized config, escaping, nested record and list, Attr_ / Cont_ prefixes, structures, entities, a record with two structures, invalid inputs |
| RecordListToXmlTests | lists with the platform defaults, AddRootNode, XML declaration, Indentation, empty list and invalid inputs |
| ConfigTests | AttributeName, EffectiveName, Namespace, hierarchical keys (`Parent/Child`, three levels), RecordMode / RecordListMode Child and Sequence, ExcludeIfNull and NullableValue, XML declaration options, Indentation, duplicate config |
| XmlToRecordListTests | reading every type, decimal culture, value errors, IgnoreXmlDeclarationAndNS, BypassRootRecordListNode, BypassComments, ShowXmlInLogs, the AttributePrefix input, invalid XML, round trips with each configuration |
| ReaderLookupTests | where XmlToRecordList reads each attribute from (the table below): nested records and lists from their own element, list items, unwrapping by RecordMode, content (Cont_), records that hold only text, blank values |
| DateTimeTests | Date, Time and Date Time written and read: defaults, null date, before 1900, milliseconds, `Z` and offsets, whitespace, TypeDateTimeFormat / TypeDateFormat / TypeTimeFormat, the README's rules (DateTime, Date, Time lists tried in that order; at most 7 fraction digits; a value cut after 100 characters in an error), error messages |
| CultureTests | the same date and number checks with the thread culture pt-PT, fi-FI and th-TH |
| GeneratedShapeTests | record types in the shapes Service Studio generates: an entity with private `_ss` fields in an aggregate's record, an entity-typed variable and list (written as the entity's name, read and configured by either name, the earlier name kept with EffectiveName), structure attributes of the entity's type, lists of a basic type (Text, Integer, Decimal) written and read in both RecordListModes, empty, escaped and renamed |
| Hotfix201Tests | the 2.0.1 fixes: quoted `\|` in date formats, deep XML, attribute-only records, cultures and nulls, lists left iterating, XML attributes named like a nested record |
| Backlog21Tests | confirmed defects of the 2.1 backlog that no other suite checks: nested lookups, content, blank values, NullableValue (all registered Open) |
| ValuesAndConfigTests | the RecordXmlConfig lookup (longest-suffix keys, names with spaces or `/`, duplicate entries), Decimal group separators per TypeDecimalCulture, Binary Data as base64 |

`TestHarness.cs` holds the reporter (`TestLog`), the action helpers (`XR`) and `Main`; `TestData.cs` the
sample records and readers; `TestRecordTypes.cs` test-only record types written like Integration
Studio's generated code (an `ISimpleRecord` structure with `ss` fields, an `RC...Record` wrapper with an
`ssST...`/`ssEN...` field, an `RL...RecordList`, `OptimizedAttributes`, `Duplicate`, the `string[]`
constructor): AllTypes, Customer, OrderLine, Order (nested record and list, `Attr_Id`), Kit (Order's attributes with `Attr_Id` declared last), Note (`Attr_` and
`Cont_`), Level1-3, the entity Product, OrderCustomer (a record with two structures) and InvoiceProduct (a record with two entities, the generated-shape Invoice and Product); Part and Assembly,
Address and Person, Shop and MixedNote for the read-path checks. Product has public fields, which Service
Studio doesn't generate; the entity Invoice is in the generated shape (`ENInvoiceEntityRecord` with private
`_ss` fields behind properties, `RCInvoiceRecord`, `RLInvoiceRecordList` and the entity-typed `RLInvoiceList`),
Ledger has attributes of the entity's type (`ENInvoiceEntityRecord`, `RLInvoiceList`), Tagged has a Text List
attribute (`BasicTypeList<string>`), and Measured an Integer List and a Decimal List. The extension's own `Test` and
`TestHierarchical` structures are used too.

## How XmlToRecordList finds values

The rules `RecordXmlDeserializer.LoadRecord` follows for each attribute of a record read from an element
(`ReaderLookupTests` checks them). Names are compared as IgnoreXmlDeclarationAndNS says (by qualified or
by local name); the config of a record is looked up under the same key the writer uses, `Parent/Record`.

| Attribute | Read from |
|---|---|
| Content (name starts with the ContentPrefix, `Cont_`) | all the text and CDATA directly in the element, trimmed (not the text of its child elements) |
| XML attribute (name starts with the AttributePrefix, `Attr_`) | the element's XML attribute, named without the prefix |
| Basic, the element has child elements or the record has a content attribute | the first child element with the name; if it has no value, the element's XML attribute with the name |
| Basic, the element holds only text (comments and processing instructions aside) and the record has no content attribute | the element's XML attribute with the name if it has a value, otherwise the element's text: every basic attribute gets it (a single-value record) |
| Record | only its own element, the first child element with the name; without one the record keeps its default. The element is unwrapped (the record is read from the element inside it) when RecordMode is Child and it holds one child element named after the record (its EffectiveName); in Sequence mode only if it also has no XML attributes and no text and the record has no attribute with that name |
| List | 1. its own element, the first child element with the name: the items are its child elements named after the item. 2. If its own element holds no item: each child element with the list's name that holds a value of the item (an element or XML attribute the item reads, or text) is an item, so a wrapper with only a comment or unknown elements gives no item. 3. With no own element: the child elements named after the item (items without a wrapper), except in Child mode when that name is the element of another attribute of the record |
| List of a basic type (a Text List, Integer List and so on: `BasicTypeList<T>`) | RecordListMode Child: every child element of its own element (the first child element with the name), whatever the child's name. Sequence: every child element with the list's name. Each item is the element's text; a blank item is the item type's default (empty Text, 0, False, 1900-01-01, empty Binary Data). Without an item the list keeps its default (empty) |
| Record or list whose name starts with the AttributePrefix or the ContentPrefix | not read |

A record or list item is named after its EffectiveName, or without one after its structure or entity. The
record of an entity-typed variable or list (`ENInvoiceEntityRecord`) has two names: the entity's `Invoice`,
which `RecordToXml` writes from 2.3.0 (KI-60), and `InvoiceEntityRecord`, which earlier versions wrote. Both are
read, and a RecordName with either applies (`InvoiceEntityRecord` when both fit equally).

A value is blank when it is empty or, for any type but Text, only white space; a blank value keeps the
attribute's default. Nothing is read from the parent of a record's element.

## Adding a test

1. Add a check to the suite that covers the action, or a new file `<Name>Tests.cs` with a
   `public static class <Name>Tests` and a `public static void Run()`; it is found by reflection, no
   registration needed.
2. Call the actions through `XR` (`XR.ToXml`, `XR.ListToXml`, `XR.FromXml`, `XR.Ext.Mss...`) with
   `XR.Defaults()` (what the platform passes for an empty DefaultConfig), `XR.Raw()` (ExcludeIfNull False,
   the serializer's text unchanged), `TD.Compact()` (also Indentation False) or `XR.Zero()`.
3. Assert with `TestLog.Eq` (exact strings show as C# literals on failure, ready to paste),
   `TestLog.Check`, `TestLog.Throws` (exception type and a part of the message) or `TestLog.NoThrow`.
   Assert the extension's own messages; for a .NET exception assert its type, not its wording.
4. The expected value is the specified behaviour (the action's and the structures' descriptions, the
   XML and XML Schema specifications, the OutSystems date conventions). Run it on both targets: if the
   published DLL already does it, the check passes; if not, register a known issue. Check names must be
   unique within a suite (they are the key of the register).
5. A new record type goes in `TestRecordTypes.cs`, written like the generated code next to it.

## Known issues

Defects are listed in `KNOWN-ISSUES.md`. Their checks keep the specified behaviour and are registered in
`KnownIssues.cs` as `{ id, status, suite, check name }`:

- **Open**: still in the source. The check is `KNOWN KI-xx` on both targets.
- **Fixed**: fixed in the source and not yet in the baseline DLL. `KNOWN` on baseline; on source it must pass, and a
  failure is reported as a regression.

A registered check that passes where it is expected to fail fails the run (the entry is stale), and so
does a registered check that no longer runs (renamed or removed).

To register an issue or an intended change of behaviour:

1. Get the exact names of the failing checks:

       XR_LIST_FAILURES=1 tests/run-tests.sh 2>&1 >/dev/null
       XR_LIST_FAILURES=1 TARGET=source tests/run-tests.sh 2>&1 >/dev/null

2. Add one line per check to `KnownIssues.cs` with the next free id and its status, and describe the
   issue in `KNOWN-ISSUES.md` (symptom, cause with file:line, impact).
3. A change to the source that fixes an issue: mark its entries `Fixed` and move it to "Fixed" in
   `KNOWN-ISSUES.md`. Any other check that starts failing on `TARGET=source` is a regression; don't
   register it.
4. When a new version is published, replace `tests/lib/baseline/` with its DLL and remove the entries of
   the issues it fixed (they now pass on both targets); note the version in `KNOWN-ISSUES.md`.

Don't change an expected value to make a failing check pass.
