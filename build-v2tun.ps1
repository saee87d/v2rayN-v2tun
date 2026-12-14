[CmdletBinding()]
param(
    [string]$Dotnet = 'dotnet',
    [string]$CoresFrom = ''
)

$ErrorActionPreference = 'Stop'
$repo = $PSScriptRoot

if (-not (Get-Command $Dotnet -ErrorAction SilentlyContinue)) {
    throw "dotnet not found: '$Dotnet'. Install the .NET 10 SDK or pass -Dotnet <path>."
}

$out = Join-Path $repo 'run'
New-Item -ItemType Directory -Force -Path $out | Out-Null

& $Dotnet publish (Join-Path $repo 'v2rayN\v2rayN\v2rayN.csproj') -c Release -r win-x64 -p:SelfContained=true -p:EnableWindowsTargeting=true -o $out
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

if ($CoresFrom) {
    $srcBin = Join-Path $CoresFrom 'bin'
    if (-not (Test-Path -LiteralPath (Join-Path $srcBin 'xray\xray.exe'))) {
        throw "Runtime cores (bin\\xray\\xray.exe) not found under '$CoresFrom'."
    }
    $destBin = Join-Path $out 'bin'
    & robocopy $srcBin $destBin /E /XF 'cache.db' 'configTest*.json' /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) {
        throw "Failed to copy runtime cores (robocopy exit code $LASTEXITCODE)."
    }
    $global:LASTEXITCODE = 0
}

Write-Output "Published v2 Tun style v2rayN to $out"
