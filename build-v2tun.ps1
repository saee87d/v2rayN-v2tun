param(
    [string]$Dotnet = ''
)

$repo = $PSScriptRoot
if (-not $Dotnet) {
    $localSdk = 'C:\Users\ASUS\AppData\Local\Temp\opencode\dotnet10\dotnet.exe'
    if (Test-Path $localSdk) {
        $Dotnet = $localSdk
    }
    else {
        $Dotnet = 'dotnet'
    }
}

$out = Join-Path $repo 'run'
New-Item -ItemType Directory -Force -Path $out | Out-Null

& $Dotnet publish (Join-Path $repo 'v2rayN\v2rayN\v2rayN.csproj') -c Release -r win-x64 -p:SelfContained=true -p:EnableWindowsTargeting=true -o $out
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}
Write-Output "Published v2 Tun style v2rayN to $out"
