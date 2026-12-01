# Benchmark and differential check

Two tools for changes that must be faster without changing a single character of what the actions
return. Both call the extension only through its three public actions (`CssXmlRecords.Mss*`), like the
tests in the folder above, and need the same OutSystems platform assemblies (`OS_PLATFORM_BIN`, see
[../README.md](../README.md)).

| File | What it is |
|---|---|
| `Bench.cs`, `run-bench.sh`, `run-bench.ps1` | The benchmark: time, allocations and garbage collections per call of each workload |
| `Fuzz.cs`, `run-diff.sh`, `run-diff.ps1` | The differential check: the same generated calls against two builds, every result compared |
| `Dumper.cs` | Exact text of any record or list (decimal scale, DateTime ticks and Kind, null vs empty text, the iteration state of every list), used by both |
| `BenchTypes.cs`, `gen-types.py` | Record types written like the platform generates them (order, customer, address, order line, a date-heavy event, and two types with attributes declared after nested ones); the script regenerates the file |

The `.ps1` scripts are the Windows (.NET Framework 4.8) counterparts of the `.sh` ones. They were written
from `tests/run-tests.ps1` without a Windows machine to run them on: check them on first use.

## Benchmark

    tests/bench/run-bench.sh                          # every workload, the working tree
    tests/bench/run-bench.sh --filter XmlToRecordList # workloads whose name contains the text
    LABEL=v2.0.0 EXT_SRC=/path/to/2.0.0/XmlRecords/Source/NET tests/bench/run-bench.sh

It builds the extension with the tests' compiler options plus `-optimize+` (Integration Studio publishes
a Release build), then runs each workload in its own process, so no workload sees the heap or the JIT
state another one left. One tab-separated line per workload goes to stdout and to
`tests/bench/.build/<LABEL>/results.tsv`:

| Column | Meaning |
|---|---|
| samples, batch | Timed samples, and calls per sample (small workloads are timed in batches) |
| median_ms, p95_ms, min_ms, mean_ms | Time of one call, over the samples, after a warm-up |
| alloc_bytes | Bytes allocated by one call (`GC.GetAllocatedBytesForCurrentThread`) |
| gc0, gc1, gc2 | Collections per call, by generation (mono has two generations: gc2 stays 0) |
| result_chars, result_sha256 | Length and hash of what the call returned: the XML, or the dump of the list read |
| state | What the call left in its inputs: the iteration state of the lists passed in |

`result_sha256` and `state` must be the same for two builds; `--dump <folder>` writes the results
themselves so they can be compared with `cmp`. Other options: `--warmup ms`, `--budget ms` (time spent
sampling), `--min n` / `--max n` (samples), `--timeout s` (a workload that takes longer is reported as
`DNF` and its process ends), `--loop s` (run without measuring, for a profiler), `--list`.

Workloads (20 lines per order; `default` is the DefaultConfig an app passes when it leaves the input
empty, with ExcludeIfNull True; `raw` has ExcludeIfNull False; `typical` adds an XmlConfig with
EffectiveNames, a namespace, attribute renames, a rename into an XML attribute, a NullableValue, a
record in Child mode, and the XML declaration):

- `RecordToXml.order20.*`, `RecordToXml.event.default`: one record, the call an app makes in a loop.
- `RecordListToXml.1k.*`, `.10k.*`, `.events5k.*`: lists (with AddRootNode, except `raw`).
- `XmlToRecordList.*`: the XML the matching write workload produces, read with the inputs' defaults
  (IgnoreXmlDeclarationAndNS True); `.keepNS` reads the same XML with it False.

Profiling under mono: `MONO_ARGS=--profile=log:nodefaults,calls,output=/tmp/x.mlpd` with `--loop`, then
`mprof-report --reports=call --method-sort=total /tmp/x.mlpd` (`alloc` instead of `calls` for
allocations). The sampling mode gives no managed call stacks on macOS.

## Differential check

    git worktree add /tmp/xr-2.0.x v2.0.0
    BASE_SRC=/tmp/xr-2.0.x/XmlRecords/Source/NET tests/bench/run-diff.sh --seed 1 --cases 100000

Or compare against a released 2.0.x DLL (extracted from a `.xif` or `tests/lib/baseline`):

    python3 scripts/check-xif.py XmlRecords.xif --extract-dll /tmp/base.dll
    BASE_DLL=/tmp/base.dll tests/bench/run-diff.sh --seed 1 --cases 100000

It builds the reference (`BASE_SRC`, or a DLL in `BASE_DLL`) and the working tree, runs
`Fuzz.exe` with the same arguments against each and compares the two outputs: one line per call with the
XML returned (or a hash of the list read), or the exception with its message, plus a hash of what the
call left in the objects passed in. `Differential check: N calls, 0 differences` and exit code 0 mean
the two builds behaved the same on every call.

The calls are generated from the seed: record types from the extension, the tests and `BenchTypes.cs`,
values chosen to be awkward (empty, white space, the five XML special characters, entities, line
breaks, characters XML can't hold, unpaired surrogates, text that looks like a namespace declaration,
null dates, dates before 1900 and at the limits, every decimal scale), every DefaultConfig setting, an
XmlConfig with plain, prefixed and broken names and hierarchical keys, lists left in the middle of an
iteration, and the thread culture (en-US, pt-PT, fi-FI, th-TH, tr-TR, de-DE, hu-HU, fr-FR, ja-JP,
ar-SA, invariant). Four kinds of call take turns:

| Kind | Call |
|---|---|
| W | RecordToXml / RecordListToXml |
| R | XmlToRecordList, on generated XML (elements, XML attributes, text content, missing, repeated and unknown elements, comments, CDATA, namespaces, a DTD, broken XML) and on what the writer returns |
| C | the ExcludeIfNull clean-up (`ClearXmlEmptyElements`) on generated XML, well formed or not; 2.1 has no clean-up, so its C lines say `NONE` and differ from those of 2.0.x |
| N | the IgnoreXmlDeclarationAndNS strip (`ClearXmlNamespaces`) on generated text |

C and N call the two private methods by reflection, because a whole-document text pass is where a
rewrite is most likely to differ on unusual input; they must keep their names and signatures.
2.1.0 removed `ClearXmlNamespaces` (KI-30: the XML is no longer edited as text), so N calls only work on
earlier builds. To compare a 2.1 build with an earlier one, use `--only read` and expect differences only
in XML with namespaces or prefixes (KI-05, KI-30).

Options: `--only write|read|clean|strip`, `--from n`, `--verbose` (adds the inputs to each line, and for a write the XmlConfig and DefaultConfig), and
`--threads n`: the same calls on n threads at once, written in the same order. Its output must be
identical to a run with one thread, which is how the extension's shared caches are checked:

    cd tests/bench/.build/diff-new
    mono XmlRecords.Fuzz.exe --seed 1 --cases 40000 --out one.txt
    mono XmlRecords.Fuzz.exe --seed 1 --cases 40000 --threads 12 --out many.txt && cmp one.txt many.txt

The check does not know what the right result is; the regression suite does that. It only shows that a
change did not move anything, including the behaviour listed in [../KNOWN-ISSUES.md](../KNOWN-ISSUES.md).
