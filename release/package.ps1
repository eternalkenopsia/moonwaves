#requires -Version 7.4
param(
    [Parameter(Mandatory)][ValidateSet('windows','linux')][string]$Platform,
    [switch]$Draft
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$Platform = $Platform.ToLowerInvariant()
Set-Location (Split-Path $PSScriptRoot)
$version = '1.0.0'
$out = New-Item -ItemType Directory -Force "artifacts/$Platform"
$notes = "release/$Platform.md"
if ($Platform -eq 'windows') {
    $title = "Windows - Tide v$version"
    $exe = Join-Path $out 'tide.exe'
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ "/out:$exe" Tide.cs
    if ((& $exe --still).Count -ne 28) {throw 'Unexpected Windows frame size'}
    $zip = Join-Path $out "Tide-Windows-$version.zip"
    Compress-Archive -LiteralPath $exe,$notes -DestinationPath $zip -Force
    $assets = @($exe,$zip)
} else {
    $title = "Linux - Waves v$version"
    # Isolate GOOS, GOARCH and the packaging script's working directory.
    pwsh -NoProfile -File ./linux/build.ps1
    $assets = foreach ($name in @(
        "waves_${version}-1_amd64.deb","waves_${version}-1_arm64.deb",
        "waves-$version-1.x86_64.rpm","waves-$version-1.aarch64.rpm",
        "waves-$version-1-x86_64.pkg.tar.zst","waves-$version-1-aarch64.pkg.tar.zst",
        'waves-amd64','waves-arm64'
    )) {
        (Copy-Item -LiteralPath "dist/$name" -Destination $out -PassThru).FullName
    }
}
$sums = Join-Path $out 'SHA256SUMS'
$lines = foreach ($asset in $assets) {
    if ((Get-Item $asset).Length -eq 0) {throw "Empty asset $asset"}
    (Get-FileHash $asset).Hash.ToLowerInvariant() + '  ' + (Split-Path $asset -Leaf)
}
[IO.File]::WriteAllText($sums, ($lines -join "`n") + "`n")
if ($Draft) {
    $commit = git rev-parse HEAD
    gh release create "$Platform-v$version" --draft --target $commit --title $title --notes-file $notes @assets $sums
}
