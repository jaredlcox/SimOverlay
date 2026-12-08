#Requires -Version 5.1
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [string]$Version = ""
)

$ErrorActionPreference = "Stop"
$Root = Resolve-Path (Join-Path $PSScriptRoot "..")
Set-Location $Root

& (Join-Path $PSScriptRoot "build.ps1") -Configuration $Configuration

if ([string]::IsNullOrWhiteSpace($Version)) {
    $propsPath = Join-Path $Root "Directory.Build.props"
    [xml]$props = Get-Content $propsPath
    $Version = $props.Project.PropertyGroup.Version
    if ($Version -is [array]) { $Version = $Version[0] }
    if ([string]::IsNullOrWhiteSpace($Version)) {
        throw "Unable to read Version from Directory.Build.props"
    }
}

$appOut = Join-Path $Root "src\SimOverlay\bin\$Configuration"
$updaterOut = Join-Path $Root "src\SimOverlay.Updater\bin\$Configuration"
$stage = Join-Path $Root "artifacts\package\SimOverlay-$Version"
$artifacts = Join-Path $Root "artifacts"

if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $stage | Out-Null
New-Item -ItemType Directory -Force -Path $artifacts | Out-Null

$required = @(
    (Join-Path $appOut "SimOverlay.exe"),
    (Join-Path $appOut "SimOverlay.Core.dll"),
    (Join-Path $updaterOut "SimOverlay.Updater.exe"),
    (Join-Path $updaterOut "SimOverlay.Core.dll")
)
foreach ($f in $required) {
    if (-not (Test-Path $f)) { throw "Missing build output: $f" }
}

Copy-Item (Join-Path $appOut "SimOverlay.exe") $stage
Copy-Item (Join-Path $appOut "SimOverlay.Core.dll") $stage
Copy-Item (Join-Path $updaterOut "SimOverlay.Updater.exe") $stage
Copy-Item (Join-Path $Root "LICENSE") $stage -ErrorAction SilentlyContinue
Set-Content -Path (Join-Path $stage "VERSION") -Value $Version -NoNewline
Add-Content -Path (Join-Path $stage "VERSION") -Value ""

# Optional PDBs for troubleshooting (kept out of minimal claim; include for Phase 0 diagnostics)
Copy-Item (Join-Path $appOut "SimOverlay.pdb") $stage -ErrorAction SilentlyContinue
Copy-Item (Join-Path $appOut "SimOverlay.Core.pdb") $stage -ErrorAction SilentlyContinue
Copy-Item (Join-Path $updaterOut "SimOverlay.Updater.pdb") $stage -ErrorAction SilentlyContinue

$zipName = "SimOverlay-$Version-win-anycpu.zip"
$zipPath = Join-Path $artifacts $zipName
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }

Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($stage, $zipPath)

$sha = (Get-FileHash -Algorithm SHA256 -Path $zipPath).Hash.ToLowerInvariant()
$packageUrl = "https://github.com/OWNER/SimOverlay/releases/download/v$Version/$zipName"
$manifest = [ordered]@{
    version          = $Version
    channel          = "stable"
    publishedAt      = (Get-Date).ToUniversalTime().ToString("o")
    url              = $packageUrl
    sha256           = $sha
    minAppVersion    = "0.1.0"
    releaseNotesUrl  = "https://github.com/OWNER/SimOverlay/releases/tag/v$Version"
}
$manifestPath = Join-Path $artifacts "latest.json"
($manifest | ConvertTo-Json -Depth 5) | Set-Content -Path $manifestPath -Encoding UTF8
Set-Content -Path (Join-Path $artifacts "SHA256SUMS.txt") -Value "$sha  $zipName"

Write-Host "Package: $zipPath"
Write-Host "SHA256:  $sha"
Write-Host "Manifest: $manifestPath"
