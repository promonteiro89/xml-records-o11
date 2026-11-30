# Builds the extension and the benchmark and runs every workload in its own process, on Windows with
# the .NET Framework 4.8 runtime (the one OutSystems 11 uses). run-bench.sh is the mono equivalent.
# NOT YET RUN ON WINDOWS: written from tests\run-tests.ps1; check it on first use.
#
#   tests\bench\run-bench.ps1 [-Label name] [Bench.exe arguments]     e.g.  -Label v2.0.0 --filter RecordToXml
#
# Environment variables (defaults in brackets):
#   EXT_SRC          extension source folder to build [..\..\XmlRecords\Source\NET]
#   EXT_DLL          a built OutSystems.NssXmlRecords.dll to measure instead of building EXT_SRC
#   OS_PLATFORM_BIN  folder with the OutSystems platform assemblies [as tests\run-tests.ps1]
#   NET48_API        .NET Framework 4.8 reference assemblies
param([string]$Label = "source", [Parameter(ValueFromRemainingArguments = $true)][string[]]$BenchArgs)
$ErrorActionPreference = "Stop"

function Default([string]$value, [string]$fallback) { if ($value) { $value } else { $fallback } }
function Fail([string]$message) { Write-Host $message; exit 2 }

function Get-CsprojCompileFiles([string]$srcDir) {
    $csproj = Join-Path $srcDir "XmlRecords.csproj"
    if (-not (Test-Path $csproj)) { Fail "missing $csproj" }
    [xml]$proj = Get-Content -Path $csproj -Raw -Encoding UTF8
    $files = @()
    foreach ($node in $proj.SelectNodes("//*[local-name()='Compile']")) {
        $inc = $node.GetAttribute("Include")
        if ($inc) {
            $full = Join-Path $srcDir $inc
            if (-not (Test-Path $full)) { Fail "missing source file from csproj: $full" }
            $files += $full
        }
    }
    if ($files.Count -eq 0) { Fail "no <Compile> entries found in $csproj" }
    return $files
}

$here = $PSScriptRoot
$tests = Split-Path $here -Parent
$extSrc = Default $env:EXT_SRC (Join-Path $tests "..\XmlRecords\Source\NET")
$platformDefault = Join-Path $tests "lib"
if (-not (Test-Path (Join-Path $platformDefault "OutSystems.HubEdition.RuntimePlatform.dll"))) {
    $platformDefault = Join-Path $tests "..\XmlRecords\Source\NET\Bin"
}
$platform = Default $env:OS_PLATFORM_BIN $platformDefault
$api = Default $env:NET48_API (Join-Path ${env:ProgramFiles(x86)} "Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8")
$out = Join-Path $here (".build\" + $Label)

if (-not (Test-Path $api)) { Fail "missing .NET Framework 4.8 reference assemblies at $api (set NET48_API)" }
$platformFiles = "OutSystems.HubEdition.RuntimePlatform.dll", "OutSystems.RuntimeCommon.dll", "OutSystems.HubEdition.DatabaseAbstractionLayer.dll"
foreach ($f in $platformFiles) {
    if (-not (Test-Path (Join-Path $platform $f))) { Fail "missing $platform\$f (set OS_PLATFORM_BIN)" }
}

$vswhere = Join-Path ${env:ProgramFiles(x86)} "Microsoft Visual Studio\Installer\vswhere.exe"
if (-not (Test-Path $vswhere)) { Fail "vswhere.exe not found: install Visual Studio or its Build Tools" }
$vs = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -property installationPath
$csc = Join-Path $vs "MSBuild\Current\Bin\Roslyn\csc.exe"
if (-not (Test-Path $csc)) { Fail "Roslyn csc not found at $csc" }

if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Path $out | Out-Null
foreach ($f in $platformFiles) { Copy-Item (Join-Path $platform $f) $out }

$fw = "mscorlib.dll", "System.dll", "System.Core.dll", "System.Data.dll", "System.Xml.dll", "System.Xml.Linq.dll",
      "System.Runtime.Serialization.dll", "Facades\netstandard.dll" |
      ForEach-Object { "-r:" + (Join-Path $api $_) }
$os = $platformFiles | ForEach-Object { "-r:" + (Join-Path $out $_) }

$extDll = Join-Path $out "OutSystems.NssXmlRecords.dll"
if ($env:EXT_DLL) { Copy-Item $env:EXT_DLL $extDll }
else {
    # the tests' compiler options plus -optimize+ (a Release build, as Integration Studio publishes)
    $extFiles = @(Get-CsprojCompileFiles $extSrc)
    & $csc -nologo -nowarn:1591,0168,0219,0162 -langversion:7.3 -optimize+ -target:library -nostdlib -noconfig "-out:$extDll" @fw @os @extFiles > (Join-Path $out "build-ext.log")
    if ($LASTEXITCODE -ne 0) { Get-Content (Join-Path $out "build-ext.log") | Where-Object { $_ -notmatch "warning" }; Fail "extension build failed" }
}

$benchExe = Join-Path $out "XmlRecords.Bench.exe"
$benchFiles = "Bench.cs", "Dumper.cs", "BenchTypes.cs" | ForEach-Object { Join-Path $here $_ }
& $csc -nologo -langversion:5 -optimize+ -platform:x64 -target:exe -nostdlib -noconfig "-out:$benchExe" @fw @os "-r:$extDll" @benchFiles > (Join-Path $out "build-bench.log")
if ($LASTEXITCODE -ne 0) { Get-Content (Join-Path $out "build-bench.log") | Where-Object { $_ -notmatch "warning" }; Fail "benchmark build failed" }

# IIS runs the OutSystems applications with the server garbage collector: measure with it too
Set-Content -Path ($benchExe + ".config") -Value '<?xml version="1.0"?><configuration><runtime><gcServer enabled="true"/></runtime></configuration>' -Encoding UTF8

$results = Join-Path $out "results.tsv"
$header = "label`tworkload`tsamples`tbatch`tmedian_ms`tp95_ms`tmin_ms`tmean_ms`talloc_bytes`tgc0`tgc1`tgc2`tresult_chars`tresult_sha256`tstate"
[System.IO.File]::WriteAllText($results, $header + "`n", (New-Object System.Text.UTF8Encoding $false))
Write-Host $header
if (-not $BenchArgs) { $BenchArgs = @() }
Push-Location $out
try {
    # one process per workload: no workload sees the heap or the JIT state another one left
    $workloads = & $benchExe --list @BenchArgs | ForEach-Object { ($_ -split "`t")[0] }
    foreach ($w in $workloads) {
        & $benchExe @BenchArgs --filter $w --label $Label --out $results
    }
}
finally { Pop-Location }
