#!/bin/sh
# Runs the XmlRecords test suite under mono (macOS/Linux), against one of three targets:
#   TARGET=baseline (default)  tests/lib/baseline/OutSystems.NssXmlRecords.dll, the published extension
#                              (Forge 1.6.17), unchanged
#   TARGET=source              the extension built from the files listed in XmlRecords.csproj
#   TARGET=xif                 the DLL extracted from XmlRecords.xif with scripts/check-xif.py
# Known issues (KnownIssues.cs) carry a status: an open one is KNOWN on all targets, one fixed in the
# source is KNOWN on baseline and must pass on source and xif.
#
# Needs: mono + Roslyn csc, the .NET Framework 4.8 reference assemblies, and python3. On Windows use run-tests.ps1.
#   OS_PLATFORM_BIN  folder with OutSystems.HubEdition.RuntimePlatform.dll, OutSystems.RuntimeCommon.dll
#                    and OutSystems.HubEdition.DatabaseAbstractionLayer.dll (default: tests/lib if they are
#                    there, else ../XmlRecords/Source/NET/Bin, where Integration Studio puts them)
#   EXT_SRC          extension source folder for TARGET=source (default: ../XmlRecords/Source/NET)
#   BASELINE_DLL     extension DLL for TARGET=baseline (default: tests/lib/baseline/OutSystems.NssXmlRecords.dll)
#   XIF              package path for TARGET=xif (default: ../XmlRecords.xif)
#   NET48_API        reference assemblies (default: /opt/homebrew/lib/mono/4.8-api)
#
# Usage: [TARGET=baseline|source|xif] tests/run-tests.sh [suite-filter]
#        exit code 0 = no unexpected result, 1 = failures, 2 = build error
set -eu

HERE=$(cd "$(dirname "$0")" && pwd)
TARGET=${TARGET:-baseline}
EXT_SRC=${EXT_SRC:-$HERE/../XmlRecords/Source/NET}
BASELINE_DLL=${BASELINE_DLL:-$HERE/lib/baseline/OutSystems.NssXmlRecords.dll}
XIF=${XIF:-$HERE/../XmlRecords.xif}
NET48_API=${NET48_API:-/opt/homebrew/lib/mono/4.8-api}
if [ -z "${OS_PLATFORM_BIN:-}" ]; then
  if [ -f "$HERE/lib/OutSystems.HubEdition.RuntimePlatform.dll" ]; then OS_PLATFORM_BIN=$HERE/lib
  else OS_PLATFORM_BIN=$HERE/../XmlRecords/Source/NET/Bin; fi
fi
OUT=$HERE/.build

case "$TARGET" in baseline|source|xif) ;; *) echo "TARGET must be baseline, source or xif, not '$TARGET'"; exit 2 ;; esac

for f in OutSystems.HubEdition.RuntimePlatform.dll OutSystems.RuntimeCommon.dll OutSystems.HubEdition.DatabaseAbstractionLayer.dll; do
  [ -f "$OS_PLATFORM_BIN/$f" ] || { echo "missing $OS_PLATFORM_BIN/$f (set OS_PLATFORM_BIN)"; exit 2; }
done

rm -rf "$OUT" && mkdir -p "$OUT"
cp "$OS_PLATFORM_BIN"/OutSystems.*.dll "$OUT/"

FW="-r:$NET48_API/mscorlib.dll -r:$NET48_API/System.dll -r:$NET48_API/System.Core.dll -r:$NET48_API/System.Data.dll \
 -r:$NET48_API/System.Xml.dll -r:$NET48_API/System.Xml.Linq.dll -r:$NET48_API/System.Runtime.Serialization.dll \
 -r:$NET48_API/Facades/netstandard.dll"
OS="-r:$OUT/OutSystems.HubEdition.RuntimePlatform.dll -r:$OUT/OutSystems.RuntimeCommon.dll \
 -r:$OUT/OutSystems.HubEdition.DatabaseAbstractionLayer.dll"

if [ "$TARGET" = baseline ]; then
  [ -f "$BASELINE_DLL" ] || { echo "missing $BASELINE_DLL (set BASELINE_DLL)"; exit 2; }
  cp "$BASELINE_DLL" "$OUT/OutSystems.NssXmlRecords.dll"
elif [ "$TARGET" = xif ]; then
  [ -f "$XIF" ] || { echo "missing $XIF (set XIF)"; exit 2; }
  python3 "$HERE/../scripts/check-xif.py" "$XIF" --extract-dll "$OUT/OutSystems.NssXmlRecords.dll" \
    || { echo "failed to extract DLL from $XIF"; exit 2; }
else
  # the extension: compile the exact <Compile Include="..."> list from XmlRecords.csproj
  CSPROJ="$EXT_SRC/XmlRecords.csproj"
  if [ -f "$CSPROJ" ]; then
    python3 - "$EXT_SRC" "$CSPROJ" "$OUT/ext-files.rsp" <<'PY' || { echo "failed to read $CSPROJ"; exit 2; }
import os, sys, xml.etree.ElementTree as ET
src, csproj, rsp = sys.argv[1], sys.argv[2], sys.argv[3]
root = ET.parse(csproj).getroot()
files = []
for el in root.iter():
    if el.tag.endswith("}Compile") or el.tag == "Compile":
        inc = el.get("Include")
        if inc:
            full = os.path.join(src, inc.replace("\\", os.sep))
            if not os.path.isfile(full):
                sys.stderr.write("missing source file from csproj: %s\n" % full)
                sys.exit(1)
            files.append(full)
if not files:
    sys.stderr.write("no <Compile> entries found in %s\n" % csproj)
    sys.exit(1)
with open(rsp, "w") as f:
    for p in files:
        f.write('"%s"\n' % p)
PY
    # shellcheck disable=SC2086
    csc -nologo -nowarn:1591,0168,0219,0162 -langversion:7.3 -target:library -nostdlib -noconfig \
      -out:"$OUT/OutSystems.NssXmlRecords.dll" $FW $OS @"$OUT/ext-files.rsp" >"$OUT/build-ext.log" 2>&1 \
      || { grep -v warning "$OUT/build-ext.log"; echo "extension build failed"; exit 2; }
  else
    EXT_FILES=$(find "$EXT_SRC" -maxdepth 1 -name '*.cs' ! -name '%Name%*' ! -name 'Test.cs')
    # shellcheck disable=SC2086
    csc -nologo -nowarn:1591,0168,0219,0162 -langversion:7.3 -target:library -nostdlib -noconfig \
      -out:"$OUT/OutSystems.NssXmlRecords.dll" $FW $OS $EXT_FILES >"$OUT/build-ext.log" 2>&1 \
      || { grep -v warning "$OUT/build-ext.log"; echo "extension build failed"; exit 2; }
  fi
fi

# the tests: C# 5 only, so they can also run under Windows PowerShell 5.1 Add-Type
# shellcheck disable=SC2086
csc -nologo -langversion:5 -target:exe -nostdlib -noconfig -out:"$OUT/XmlRecords.Tests.exe" \
  $FW $OS -r:"$OUT/OutSystems.NssXmlRecords.dll" "$HERE"/*.cs >"$OUT/build-tests.log" 2>&1 \
  || { grep -v warning "$OUT/build-tests.log"; echo "test build failed"; exit 2; }

# fixed time zone (dates with Z or an offset convert to server local time) and target for KnownIssues.cs;
# the culture is pinned to en-US inside the test program. TARGET=xif uses source expectations so every
# issue fixed in source must pass on the packaged DLL.
export TZ=Europe/Lisbon
if [ "$TARGET" = xif ]; then
  export XR_TARGET=source
else
  export XR_TARGET="$TARGET"
fi
cd "$OUT"
set +e
mono XmlRecords.Tests.exe "$@" >"$OUT/test-output.txt"
code=$?
cat "$OUT/test-output.txt"
exit $code
