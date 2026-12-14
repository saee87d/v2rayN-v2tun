[CmdletBinding()]
param(
    [string]$SourceRun = '',
    [string]$ISCC = '',
    [switch]$TestBuild
)

$ErrorActionPreference = 'Stop'
$OutDir = $PSScriptRoot

if (-not $SourceRun) {
    $SourceRun = Join-Path (Split-Path $PSScriptRoot -Parent) 'run'
}
if (-not $ISCC) {
    $candidates = @(
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 7\ISCC.exe'),
        'C:\Program Files (x86)\Inno Setup 7\ISCC.exe',
        'C:\Program Files\Inno Setup 7\ISCC.exe',
        'C:\Program Files (x86)\Inno Setup 6\ISCC.exe',
        'C:\Program Files\Inno Setup 6\ISCC.exe'
    )
    $ISCC = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}
if (-not $ISCC -or -not (Test-Path -LiteralPath $ISCC)) {
    throw 'ISCC.exe not found. Install Inno Setup 7 or pass -ISCC <path>.'
}
if (-not (Test-Path -LiteralPath (Join-Path $SourceRun 'v2rayN.exe'))) {
    throw "v2rayN.exe not found under: $SourceRun. Run build-v2tun.ps1 first or pass -SourceRun <folder>."
}

$stage = Join-Path $env:TEMP 'v2tun-installer-build\stage'
if (Test-Path -LiteralPath $stage) {
    Remove-Item -LiteralPath $stage -Recurse -Force
}
$payload = Join-Path $stage 'payload'
New-Item -ItemType Directory -Force -Path $payload | Out-Null

# Read-only copy of the published app, excluding personal data, logs and runtime caches.
$roboArgs = @(
    $SourceRun, $payload, '/E', '/COPY:DAT',
    '/XD', 'guiConfigs', 'binConfigs', 'guiLogs', 'guiTemps', 'guiBackups',
    '/XF', 'cache.db', 'configTest*.json',
    '/NFL', '/NDL', '/NJH', '/NJS', '/NP', '/R:2', '/W:1'
)
& robocopy @roboArgs | Out-Null
if ($LASTEXITCODE -ge 8) {
    throw "robocopy failed with exit code $LASTEXITCODE"
}
$global:LASTEXITCODE = 0

# Marker: makes v2rayN store configs/logs/DB in %LOCALAPPDATA%\v2rayN
# even when installed under Program Files.
$marker = @(
    'This file tells v2rayN to store its configs, logs and databases in:',
    '%LOCALAPPDATA%\v2rayN',
    '',
    'Do not remove this file unless you want v2rayN to keep its data in the installation folder.'
)
Set-Content -LiteralPath (Join-Path $payload 'NotStoreConfigHere.txt') -Encoding Ascii -Value $marker
Copy-Item -LiteralPath (Join-Path $OutDir 'LICENSE.txt') -Destination (Join-Path $payload 'LICENSE.txt') -Force

Copy-Item -LiteralPath (Join-Path $OutDir 'installer.iss') -Destination (Join-Path $stage 'installer.iss') -Force
Copy-Item -LiteralPath (Join-Path $OutDir 'v2rayN.ico') -Destination (Join-Path $stage 'v2rayN.ico') -Force
Copy-Item -LiteralPath (Join-Path $OutDir 'LICENSE.txt') -Destination (Join-Path $stage 'LICENSE.txt') -Force

$iss = Join-Path $stage 'installer.iss'
if ($TestBuild) {
    & $ISCC '/DTestBuild=1' $iss
} else {
    & $ISCC $iss
}
if ($LASTEXITCODE -ne 0) {
    throw "ISCC failed with exit code $LASTEXITCODE"
}

$baseName = if ($TestBuild) { 'v2rayN-v2Tun-Setup-7.25.4-TEST' } else { 'v2rayN-v2Tun-Setup-7.25.4' }
$built = Join-Path $stage ($baseName + '.exe')
if (-not (Test-Path -LiteralPath $built)) {
    throw "Compiled installer not found: $built"
}
$final = Join-Path $OutDir ($baseName + '.exe')
Copy-Item -LiteralPath $built -Destination $final -Force

Write-Output "BUILT: $final"
Write-Output ("SIZE_MB: {0:N1}" -f ((Get-Item -LiteralPath $final).Length / 1MB))
Write-Output ("PAYLOAD_FILES: {0}" -f (Get-ChildItem -LiteralPath $payload -Recurse -File).Count)
