#Requires -Version 5.1
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$Root = Resolve-Path (Join-Path $PSScriptRoot "..")
Set-Location $Root

& (Join-Path $PSScriptRoot "build.ps1") -Configuration $Configuration

function Ensure-NuGet {
    $toolsDir = Join-Path $Root "tools"
    $nuget = Join-Path $toolsDir "nuget.exe"
    if (-not (Test-Path $nuget)) {
        New-Item -ItemType Directory -Force -Path $toolsDir | Out-Null
        Invoke-WebRequest -Uri "https://dist.nuget.org/win-x86-commandline/v6.9.1/nuget.exe" -OutFile $nuget
    }
    return $nuget
}

$toolsDir = Join-Path $Root "tools"
$runnerRoot = Join-Path $toolsDir "NUnit.ConsoleRunner.3.16.3"
$nunit = Get-ChildItem -Path $toolsDir -Filter "nunit3-console.exe" -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -match "NUnit\.ConsoleRunner" } |
    Select-Object -First 1 -ExpandProperty FullName

if (-not $nunit) {
    $nuget = Ensure-NuGet
    Write-Host "Installing NUnit.ConsoleRunner via NuGet..."
    & $nuget install NUnit.ConsoleRunner -Version 3.16.3 -OutputDirectory $toolsDir -NonInteractive
    if ($LASTEXITCODE -ne 0) { throw "Failed to install NUnit.ConsoleRunner" }
    $nunit = Get-ChildItem -Path $toolsDir -Filter "nunit3-console.exe" -Recurse |
        Where-Object { $_.FullName -match "NUnit\.ConsoleRunner" } |
        Select-Object -First 1 -ExpandProperty FullName
}

if (-not $nunit -or -not (Test-Path $nunit)) {
    throw "nunit3-console.exe not found after installing NUnit.ConsoleRunner."
}

$testAssembly = Join-Path $Root "tests\SimOverlay.Tests\bin\$Configuration\SimOverlay.Tests.dll"
if (-not (Test-Path $testAssembly)) {
    throw "Test assembly not found: $testAssembly"
}

$resultsDir = Join-Path $Root "artifacts\test-results"
New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null
$resultFile = Join-Path $resultsDir "SimOverlay.Tests.xml"

Write-Host "Running tests with $nunit"
& $nunit $testAssembly --result="$resultFile" --work="$resultsDir"
if ($LASTEXITCODE -ne 0) { throw "Tests failed with exit code $LASTEXITCODE" }

Write-Host "Tests passed."
