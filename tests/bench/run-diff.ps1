# Differential check on Windows (.NET Framework 4.8): builds two versions of the extension, runs the
# same generated calls against both (Fuzz.cs) and compares every result. run-diff.sh is the mono
# equivalent. Exit code 0 = no difference.
# NOT YET RUN ON WINDOWS: written from tests\run-tests.ps1; check it on first use.
#
#   $env:BASE_SRC = "C:\xr-2.0.0\XmlRecords\Source\NET"       # or $env:BASE_DLL = a built DLL
#   tests\bench\run-diff.ps1 --seed 1 --cases 100000
#
# Environment variables: BASE_SRC / BASE_DLL (the reference), EXT_SRC (the version under test,
# [..\..\XmlRecords\Source\NET]), OS_PLATFORM_BIN and NET48_API as tests\run-tests.ps1.
param([Parameter(ValueFromRemainingArguments = $true)][string[]]$FuzzArgs)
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
if (-not ($env:BASE_SRC -or $env:BASE_DLL)) { Fail "set BASE_SRC (reference source folder) or BASE_DLL" }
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

$fw = "mscorlib.dll", "System.dll", "System.Core.dll", "System.Data.dll", "System.Xml.dll", "System.Xml.Linq.dll",
      "System.Runtime.Serialization.dll", "Facades\netstandard.dll" |
      ForEach-Object { "-r:" + (Join-Path $api $_) }

# Build <name> <source folder or empty> <dll or empty>: the extension and Fuzz.exe against it
function Build([string]$name, [string]$source, [string]$dll) {
    $out = Join-Path $here (".build\diff-" + $name)
    if (Test-Path $out) { Remove-Item $out -Recurse -Force }
    New-Item -ItemType Directory -Path $out | Out-Null
    foreach ($f in $platformFiles) { Copy-Item (Join-Path $platform $f) $out }
    $os = $platformFiles | ForEach-Object { "-r:" + (Join-Path $out $_) }
    $extDll = Join-Path $out "OutSystems.NssXmlRecords.dll"
    if ($dll) { Copy-Item $dll $extDll }
    else {
        $extFiles = @(Get-CsprojCompileFiles $source)
        & $csc -nologo -nowarn:1591,0168,0219,0162 -langversion:7.3 -optimize+ -target:library -nostdlib -noconfig "-out:$extDll" @fw @os @extFiles > (Join-Path $out "build-ext.log")
        if ($LASTEXITCODE -ne 0) { Get-Content (Join-Path $out "build-ext.log") | Where-Object { $_ -notmatch "warning" }; Fail "extension build failed ($name)" }
    }
    $fuzzFiles = (Join-Path $here "Fuzz.cs"), (Join-Path $here "Dumper.cs"), (Join-Path $here "BenchTypes.cs"), (Join-Path $tests "TestRecordTypes.cs")
    & $csc -nologo -langversion:5 -target:exe -nostdlib -noconfig ("-out:" + (Join-Path $out "XmlRecords.Fuzz.exe")) @fw @os "-r:$extDll" @fuzzFiles > (Join-Path $out "build-fuzz.log")
    if ($LASTEXITCODE -ne 0) { Get-Content (Join-Path $out "build-fuzz.log") | Where-Object { $_ -notmatch "warning" }; Fail "fuzz build failed ($name)" }
    return $out
}

$base = Build "base" $env:BASE_SRC $env:BASE_DLL
$new = Build "new" $extSrc ""
if (-not $FuzzArgs) { $FuzzArgs = @() }

foreach ($folder in $base, $new) {
    Push-Location $folder
    try { & (Join-Path $folder "XmlRecords.Fuzz.exe") @FuzzArgs --out (Join-Path $folder "out.txt") }
    finally { Pop-Location }
}

$a = @(Get-Content (Join-Path $base "out.txt"))
$b = @(Get-Content (Join-Path $new "out.txt"))
$different = @()
for ($i = 0; $i -lt [Math]::Max($a.Count, $b.Count); $i++) {
    if ($a[$i] -cne $b[$i]) { $different += $i }
}
if ($different.Count -eq 0) {
    Write-Host ("Differential check: " + $b.Count + " calls, 0 differences")
    exit 0
}
Write-Host ("Differential check: " + $b.Count + " calls, " + $different.Count + " DIFFERENT (first ones below; full outputs in $base\out.txt and $new\out.txt)")
foreach ($i in ($different | Select-Object -First 10)) {
    Write-Host ("< " + $a[$i].Substring(0, [Math]::Min(300, $a[$i].Length)))
    Write-Host ("> " + $b[$i].Substring(0, [Math]::Min(300, $b[$i].Length)))
}
exit 1
