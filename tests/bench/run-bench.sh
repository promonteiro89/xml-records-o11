#!/bin/sh
# Builds the extension and the benchmark and runs every workload in its own process (mono, macOS/Linux).
# Results: one tab-separated line per workload on stdout and in tests/bench/.build/<label>/results.tsv.
#
#   tests/bench/run-bench.sh [Bench.exe arguments]      e.g.  --filter RecordToXml  --budget 8000
#
#   LABEL            name of this run, first column of the results (default: source)
#   EXT_SRC          extension source folder to build (default: ../../XmlRecords/Source/NET)
#   EXT_DLL          a built OutSystems.NssXmlRecords.dll to measure instead of building EXT_SRC
#   OS_PLATFORM_BIN  folder with the OutSystems platform assemblies (as tests/run-tests.sh)
#   NET48_API        reference assemblies (default: /opt/homebrew/lib/mono/4.8-api)
#   MONO_ARGS        extra arguments for mono (e.g. a --profile=... option)
#   BUILD_ONLY=1     build and print the folder, don't run
set -eu

HERE=$(cd "$(dirname "$0")" && pwd)
TESTS=$(cd "$HERE/.." && pwd)
LABEL=${LABEL:-source}
EXT_SRC=${EXT_SRC:-$TESTS/../XmlRecords/Source/NET}
NET48_API=${NET48_API:-/opt/homebrew/lib/mono/4.8-api}
if [ -z "${OS_PLATFORM_BIN:-}" ]; then
  if [ -f "$TESTS/lib/OutSystems.HubEdition.RuntimePlatform.dll" ]; then OS_PLATFORM_BIN=$TESTS/lib
  else OS_PLATFORM_BIN=$TESTS/../XmlRecords/Source/NET/Bin; fi
fi
OUT=$HERE/.build/$LABEL

for f in OutSystems.HubEdition.RuntimePlatform.dll OutSystems.RuntimeCommon.dll OutSystems.HubEdition.DatabaseAbstractionLayer.dll; do
  [ -f "$OS_PLATFORM_BIN/$f" ] || { echo "missing $OS_PLATFORM_BIN/$f (set OS_PLATFORM_BIN)"; exit 2; }
done

rm -rf "$OUT" && mkdir -p "$OUT"
cp "$OS_PLATFORM_BIN"/OutSystems.HubEdition.RuntimePlatform.dll "$OS_PLATFORM_BIN"/OutSystems.RuntimeCommon.dll \
   "$OS_PLATFORM_BIN"/OutSystems.HubEdition.DatabaseAbstractionLayer.dll "$OUT/"

FW="-r:$NET48_API/mscorlib.dll -r:$NET48_API/System.dll -r:$NET48_API/System.Core.dll -r:$NET48_API/System.Data.dll \
 -r:$NET48_API/System.Xml.dll -r:$NET48_API/System.Xml.Linq.dll -r:$NET48_API/System.Runtime.Serialization.dll \
 -r:$NET48_API/Facades/netstandard.dll"
OS="-r:$OUT/OutSystems.HubEdition.RuntimePlatform.dll -r:$OUT/OutSystems.RuntimeCommon.dll \
 -r:$OUT/OutSystems.HubEdition.DatabaseAbstractionLayer.dll"

if [ -n "${EXT_DLL:-}" ]; then
  cp "$EXT_DLL" "$OUT/OutSystems.NssXmlRecords.dll"
else
  # same compiler options as tests/run-tests.sh, plus -optimize+ (a release build, as Integration Studio publishes)
  CSPROJ="$EXT_SRC/XmlRecords.csproj"
  [ -f "$CSPROJ" ] || { echo "missing $CSPROJ"; exit 2; }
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
  csc -nologo -nowarn:1591,0168,0219,0162 -langversion:7.3 -optimize+ -target:library -nostdlib -noconfig \
    -out:"$OUT/OutSystems.NssXmlRecords.dll" $FW $OS @"$OUT/ext-files.rsp" >"$OUT/build-ext.log" 2>&1 \
    || { grep -v warning "$OUT/build-ext.log"; echo "extension build failed"; exit 2; }
fi

# shellcheck disable=SC2086
csc -nologo -langversion:5 -optimize+ -target:exe -nostdlib -noconfig -out:"$OUT/XmlRecords.Bench.exe" \
  $FW $OS -r:"$OUT/OutSystems.NssXmlRecords.dll" "$HERE/Bench.cs" "$HERE/Dumper.cs" "$HERE/BenchTypes.cs" >"$OUT/build-bench.log" 2>&1 \
  || { grep -v warning "$OUT/build-bench.log"; echo "benchmark build failed"; exit 2; }

if [ "${BUILD_ONLY:-}" = 1 ]; then echo "$OUT"; exit 0; fi

# like the tests: a fixed time zone (the culture is pinned to en-US inside the program)
export TZ=Europe/Lisbon
cd "$OUT"
RESULTS=$OUT/results.tsv
printf 'label\tworkload\tsamples\tbatch\tmedian_ms\tp95_ms\tmin_ms\tmean_ms\talloc_bytes\tgc0\tgc1\tgc2\tresult_chars\tresult_sha256\tstate\n' | tee "$RESULTS"
# one process per workload: no workload sees the heap or the JIT state another one left
# shellcheck disable=SC2086
for w in $(mono XmlRecords.Bench.exe --list "$@" | cut -f1); do
  mono ${MONO_ARGS:-} XmlRecords.Bench.exe "$@" --filter "$w" --label "$LABEL" --out "$RESULTS" || true
done
