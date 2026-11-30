# Contributing

## Getting started

1. Clone the repository. `.gitattributes` checks the extension source out with CRLF; a clone made before that rule existed needs `git rm -r --cached -q . && git reset --hard` once.
2. Open `XmlRecords.xif` in Integration Studio once. It unpacks the source to `XmlRecords/Source/NET`. Run Update Source Code (Extension menu) if `OutSystems.HubEdition.RuntimePlatform.dll` is not in its `Bin` folder: that puts the OutSystems platform assemblies there. The tests build against those assemblies, which are not in the repository.
3. To run the tests, install mono with Roslyn `csc` on macOS or Linux (`brew install mono`), or use Windows with the .NET Framework 4.8 targeting pack.

## Workflow

1. Create a branch from `main`, named after the release or the change, e.g. `fix/2.0.1`.
2. Make the change in the hand-written files: `XmlRecords.cs`, `RecordXmlSerializer.cs`, `RecordXmlDeserializer.cs`, `XmlSerializerConfig.cs`, `XmlSerializerAttributeConfig.cs` or `TypeMapper.cs`.
3. Update the tests in the same branch:
   - a fix makes the checks of its known issue pass: mark its entries `Fixed` in `tests/KnownIssues.cs` and move the issue to "Fixed" in `tests/KNOWN-ISSUES.md`;
   - add checks for any behaviour the existing ones don't cover, and prove they fail on the code before the fix;
   - expected values come from the specification (the action's description, the XML and ISO 8601 standards), never from the code's output. Don't change an expected value to make a failing check pass.
4. Run both targets. Each must end with `Failed: 0`:

       tests/run-tests.sh
       TARGET=source tests/run-tests.sh

5. Add the release to [CHANGELOG.md](CHANGELOG.md). Describe what changed for an app that uses the action, not how the code changed, and list behaviour changes separately.
6. Open a pull request against `main` and paste the two totals lines from step 4. There is no CI, because the platform assemblies can't be published with the repository.

## Releasing

1. Set `AssemblyFileVersion` and add `AssemblyInformationalVersion` in `XmlRecords/Source/NET/AssemblyInfo.cs` to the release version `X.Y.Z` (leave `AssemblyVersion` unchanged so consumers don't need reference refreshes), and put `## X.Y.Z (YYYY-MM-DD)` with the actual release date at the top of [CHANGELOG.md](CHANGELOG.md).
2. Build the `.xif` in Integration Studio from the release commit: open the previous release's `XmlRecords.xif`, put the changed source files in `XmlRecords/Source/NET` (with CRLF line endings), then **compile and save** in Integration Studio **without publishing** so the freshly built DLL is re-embedded.
   - Deleting files from git alone does not remove them from the `.xif`, because Integration Studio re-extracts every resource stored in the package when it opens it. Remove any dead resources inside the `.xif` via Integration Studio's Resources tree or the `istudio` CLI: list the resource keys with `istudio tree XmlRecords.xif --kind resource`, then run `istudio resources exclude XmlRecords.xif resource:<key> --answer confirmDelete=Yes` for each. Removing a resource sets `Valid="No"`, so do it before the compile and save below. For 2.0.1, remove the 11 leftover resources carried from the 1.x `.xif`: `\Source\NET\Test.cs`, `\Source\NET\unittests\XmlTest.cs`, `\Source\NET\Bin\OutSystems.NssCsv.dll`, `\Source\NET\Bin\OutSystems.NssCsv.xml`, `\Source\NET\Bin\nunit.framework.dll`, `\Source\NET\Bin\nunit.framework.xml`, `\Source\NET\Bin\TestResult.xml`, `\Source\NET\Bin\OutSystems.NssXmlRecords.dll.VisualState.xml`, `\Source\NET\Bin\OutSystems.NssXmlRecords.exe`, `\Source\NET\packages\NUnit.3.13.3\LICENSE.txt` and `\Source\NET\packages\NUnit.3.13.3\NOTICES.txt`.
   - Integration Studio must keep `AssemblyFileVersion` and `AssemblyInformationalVersion` in `AssemblyInfo.cs` on save; verify them with `check-xif.py --version X.Y.Z` right after saving. If Integration Studio overwrote `AssemblyInfo.cs`, restore the attributes and recompile. Commit any generated files Integration Studio legitimately rewrote (`Interface.cs`, `Structures.cs`, `XmlRecords.csproj`, etc.) in the same PR so the `.xif` resources stay byte-identical to git.
3. Verify the `.xif` before committing or tagging. First build the extension from source (`TARGET=source` writes `tests/.build/OutSystems.NssXmlRecords.dll`), then run `check-xif.py` with `--compare-dll` and `--version`, then run the test suite against the `.xif` DLL:

   macOS / Linux:

       TARGET=source tests/run-tests.sh
       python3 scripts/check-xif.py XmlRecords.xif --version X.Y.Z --compare-dll tests/.build/OutSystems.NssXmlRecords.dll
       TARGET=xif tests/run-tests.sh

   Windows PowerShell (requires Python 3 on `PATH` for `check-xif.py` and `-Target xif`):

       tests\run-tests.ps1 -Target source
       py -3 scripts\check-xif.py XmlRecords.xif --version X.Y.Z --compare-dll tests\.build\OutSystems.NssXmlRecords.dll
       tests\run-tests.ps1 -Target xif

   Basic `check-xif.py` verifies that every `.cs`/`.csproj`/`.sln` in the `.xif` is byte-identical to the repository, only `OutSystems.NssXmlRecords.dll` is deployed as `Binaries`, `ActivationCode` is empty and `Valid="Yes"` (not IP-protected), the embedded DLL passes basic staleness checks (timestamps, `Interface.cs` metadata symbols, and `AssemblyFileVersion` / `AssemblyInformationalVersion` matching `AssemblyInfo.cs` and `X.Y.Z`), and `CHANGELOG.md` starts with `## X.Y.Z (YYYY-MM-DD)`. Adding `--compare-dll` strengthens the DLL check by comparing the embedded DLL's `#US` user-string literals and metadata type/method/field names against the DLL freshly compiled from the repository sources (catching body-literal and internal symbol drift across mono and Integration Studio builds). Even with `--compare-dll`, `TARGET=xif` (extracting the embedded DLL and running the full test suite against it, ending with `Failed: 0`) remains the behavioural proof that the packaged DLL matches the current sources. Integration Studio stamps an environment's activation code into the file when it saves while connected to an IP-protected environment (a personal environment, for example, and every 1-Click Publish saves first); a stamped `.xif` can't be published to any other environment, so never commit one (`istudio info XmlRecords.xif` also reports `ipProtected: false`).
4. Put the new version at the start of the application's description (`Version X.Y.Z.`), in Service Studio (the application's Edit) and on the Forge, so it's clear which version is installed. The extension's own description has no version.
5. Commit the `.xif` in the pull request, and merge it once `check-xif.py` (with `--version` and `--compare-dll`) and all three test targets (`baseline`, `source`, `xif`) pass.
6. Tag the merge `vX.Y.Z` and create a GitHub release with the `.xif` attached and the CHANGELOG entry as notes.
7. Before publishing, download the version that is on the server and compare its source with the previous release, so nothing published from elsewhere is overwritten. Then publish **a copy** of the `.xif`, so the committed file stays unstamped.
8. Upload the `.xif` to the Forge with the same version as the tag (the Forge already used 1.6.16 and 1.6.17 for the pre-fix DLL, so releases from this repository start at 2.0.0). Once it is there, replace `tests/lib/baseline/OutSystems.NssXmlRecords.dll` with the released DLL (for example with `python3 scripts/check-xif.py XmlRecords.xif --extract-dll tests/lib/baseline/OutSystems.NssXmlRecords.dll`), update the SHA-1 in `tests/lib/README.md`, and remove the `KnownIssues.cs` entries of the issues the release fixed.

## Code conventions

- Target .NET Framework 4.8 with C# 7.3 at most, like the existing code. The tests are C# 5, so they also compile under Windows PowerShell 5.1 `Add-Type`.
- `Interface.cs`, `Structures.cs`, `Records.cs`, `RecordLists.cs` and `Entities.cs` are generated by Integration Studio. Change actions, structures and their descriptions in Integration Studio, then copy the generated files here.
- Integration Studio only carries the files the `.xif` knows about, so a new source file is lost unless it is added to the extension's resources too.
- Convert values with `CultureInfo.InvariantCulture` unless a setting names a culture (TypeDecimalCulture).
- Don't depend on the wording of a .NET exception.

## Reporting issues

Include:

- the extension version;
- the OutSystems 11 platform version;
- the action, the structure, the XmlConfig and DefaultConfig used, and a small XML that shows the problem (with no real data);
- the full error message, or what happened and what you expected.
