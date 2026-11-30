#!/bin/sh
# Differential check: builds two versions of the extension, runs the same generated calls against
# both (tests/bench/Fuzz.cs) and compares every result. Exit code 0 = no difference.
#
#   BASE_SRC=/path/to/reference/XmlRecords/Source/NET tests/bench/run-diff.sh [Fuzz.exe arguments]
#   e.g.  git worktree add /tmp/xr-2.0.0 v2.0.0
#         BASE_SRC=/tmp/xr-2.0.0/XmlRecords/Source/NET tests/bench/run-diff.sh --seed 1 --cases 20000
#
#   BASE_SRC / BASE_DLL   the reference: a source folder to build, or a built OutSystems.NssXmlRecords.dll
#   EXT_SRC               the version under test (default: ../../XmlRecords/Source/NET)
#   OS_PLATFORM_BIN, NET48_API   as tests/run-tests.sh
set -eu

HERE=$(cd "$(dirname "$0")" && pwd)
TESTS=$(cd "$HERE/.." && pwd)
EXT_SRC=${EXT_SRC:-$TESTS/../XmlRecords/Source/NET}
NET48_API=${NET48_API:-/opt/homebrew/lib/mono/4.8-api}
if [ -z "${OS_PLATFORM_BIN:-}" ]; then
  if [ -f "$TESTS/lib/OutSystems.HubEdition.RuntimePlatform.dll" ]; then OS_PLATFORM_BIN=$TESTS/lib
  else OS_PLATFORM_BIN=$TESTS/../XmlRecords/Source/NET/Bin; fi
fi
[ -n "${BASE_SRC:-}${BASE_DLL:-}" ] || { echo "set BASE_SRC (reference source folder) or BASE_DLL"; exit 2; }

FW="-r:$NET48_API/mscorlib.dll -r:$NET48_API/System.dll -r:$NET48_API/System.Core.dll -r:$NET48_API/System.Data.dll \
 -r:$NET48_API/System.Xml.dll -r:$NET48_API/System.Xml.Linq.dll -r:$NET48_API/System.Runtime.Serialization.dll \
 -r:$NET48_API/Facades/netstandard.dll"

# build <name> <source folder or empty> <dll or empty>
build() {
  OUT=$HERE/.build/diff-$1
  rm -rf "$OUT" && mkdir -p "$OUT"
  cp "$OS_PLATFORM_BIN"/OutSystems.HubEdition.RuntimePlatform.dll "$OS_PLATFORM_BIN"/OutSystems.RuntimeCommon.dll \
     "$OS_PLATFORM_BIN"/OutSystems.HubEdition.DatabaseAbstractionLayer.dll "$OUT/"
  OS="-r:$OUT/OutSystems.HubEdition.RuntimePlatform.dll -r:$OUT/OutSystems.RuntimeCommon.dll \
   -r:$OUT/OutSystems.HubEdition.DatabaseAbstractionLayer.dll"
  if [ -n "$3" ]; then cp "$3" "$OUT/OutSystems.NssXmlRecords.dll"
  else
    CSPROJ="$2/XmlRecords.csproj"
    [ -f "$CSPROJ" ] || { echo "missing $CSPROJ ($1)"; exit 2; }
    python3 - "$2" "$CSPROJ" "$OUT/ext-files.rsp" <<'PY' || { echo "failed to read $CSPROJ ($1)"; exit 2; }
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
    csc -nologo -nowarn:1591,0168,0219,0162 -langversion:7.3 -optimize+ -target:library -nostdlib -noconfig \
      -out:"$OUT/OutSystems.NssXmlRecords.dll" $FW $OS @"$OUT/ext-files.rsp" >"$OUT/build-ext.log" 2>&1 \
      || { grep -v warning "$OUT/build-ext.log"; echo "extension build failed ($1)"; exit 2; }
  fi
  # shellcheck disable=SC2086
  csc -nologo -langversion:5 -target:exe -nostdlib -noconfig -out:"$OUT/XmlRecords.Fuzz.exe" \
    $FW $OS -r:"$OUT/OutSystems.NssXmlRecords.dll" "$HERE/Fuzz.cs" "$HERE/Dumper.cs" "$HERE/BenchTypes.cs" "$TESTS/TestRecordTypes.cs" >"$OUT/build-fuzz.log" 2>&1 \
    || { grep -v warning "$OUT/build-fuzz.log"; echo "fuzz build failed ($1)"; exit 2; }
}

build base "${BASE_SRC:-}" "${BASE_DLL:-}"
build new "$EXT_SRC" ""

export TZ=Europe/Lisbon
(cd "$HERE/.build/diff-base" && mono XmlRecords.Fuzz.exe "$@" --out "$HERE/.build/diff-base/out.txt")
(cd "$HERE/.build/diff-new" && mono XmlRecords.Fuzz.exe "$@" --out "$HERE/.build/diff-new/out.txt")

TOTAL=$(wc -l < "$HERE/.build/diff-new/out.txt" | tr -d ' ')
if cmp -s "$HERE/.build/diff-base/out.txt" "$HERE/.build/diff-new/out.txt"; then
  echo "Differential check: $TOTAL calls, 0 differences"
  exit 0
fi
DIFFS=$(diff -a "$HERE/.build/diff-base/out.txt" "$HERE/.build/diff-new/out.txt" | grep -c '^<' || true)
echo "Differential check: $TOTAL calls, $DIFFS DIFFERENT (first ones below; full outputs in $HERE/.build/diff-base/out.txt and diff-new/out.txt)"
diff -a "$HERE/.build/diff-base/out.txt" "$HERE/.build/diff-new/out.txt" | head -20 | cut -c1-600
exit 1
