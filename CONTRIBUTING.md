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
6. Open a pull request against `main` and paste the two totals lines from step 4. CI (`.github/workflows/tests.yml`) runs the three targets on mono and on the .NET Framework 4.8 with the platform assemblies decrypted from `tests/lib/platform-dlls.tar.gz.gpg`; pull requests from forks get no secrets, so there it is skipped. See [tests/README.md](tests/README.md#ci) for how it works and how to re-encrypt the assemblies when the platform version changes.

## Releasing

1. Set `AssemblyFileVersion` and add `AssemblyInformationalVersion` in `XmlRecords/Source/NET/AssemblyInfo.cs` to the release version `X.Y.Z` (leave `AssemblyVersion` unchanged so consumers don't need reference refreshes), and put `## X.Y.Z (YYYY-MM-DD)` with the actual release date at the top of [CHANGELOG.md](CHANGELOG.md).
2. Build the `.xif` with the `istudio` CLI, in a copy of the repository that no Integration Studio window has open. Integration Studio re-extracts the sources stored in an open `.xif` over the files next to it, so close it first.
   - Copy `XmlRecords.xif` and the `XmlRecords` folder to a scratch folder. Put each changed source file into the copy with `istudio code write XmlRecords.xif <file>.cs --from XmlRecords/Source/NET/<file>.cs`. The files must have CRLF line endings, as git checks them out.
   - Change descriptions with `istudio set XmlRecords.xif <key> description "<text>"`. `istudio find XmlRecords.xif <name>` and `istudio get` give the keys.
   - Run `istudio code compile XmlRecords.xif`. It builds `XmlRecords/Source/NET/Bin/OutSystems.NssXmlRecords.dll` with Integration Studio's engine, but doesn't put it in the `.xif`. Don't use a full `istudio verify` or a publish for this: both rewrite `AssemblyInfo.cs` with the platform version, and a publish also stamps the environment's activation code into the file.
   - Embed the DLL with `python3 scripts/embed-dll.py XmlRecords.xif --dll XmlRecords/Source/NET/Bin/OutSystems.NssXmlRecords.dll --xml XmlRecords/Source/NET/Bin/OutSystems.NssXmlRecords.xml`. It replaces only those two resources, sets their LastModified, marks the extension Valid, and refuses a stamped file.
   - Copy the `.xif` back to the repository.
   - Deleting files from git alone does not remove them from the `.xif`. Remove a dead resource with `istudio resources exclude XmlRecords.xif resource:<key> --answer confirmDelete=Yes` (list the keys with `istudio tree XmlRecords.xif --kind resource`). A full Verify adds back stray files it finds in `Source/NET/Bin` (NUnit, NssCsv and the like), so keep that folder to the platform assemblies and the build output.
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
