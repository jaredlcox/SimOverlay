#Requires -Version 5.1
<#
.SYNOPSIS
  Builds SimOverlay (Release by default) and launches the local WinForms EXE.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File .\scripts\run-local.ps1

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File .\scripts\run-local.ps1 -SkipBuild
#>
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",

    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"
$Root = Resolve-Path (Join-Path $PSScriptRoot "..")
Set-Location $Root

if (-not $SkipBuild) {
    & (Join-Path $PSScriptRoot "build.ps1") -Configuration $Configuration
}

$exe = Join-Path $Root "src\SimOverlay\bin\$Configuration\SimOverlay.exe"
if (-not (Test-Path $exe)) {
    throw "Executable not found: $exe. Run without -SkipBuild, or build first."
}

Write-Host "Launching $exe"
Start-Process -FilePath $exe -WorkingDirectory (Split-Path -Parent $exe)
Write-Host "SimOverlay started."
