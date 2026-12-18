$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
Set-Location $PSScriptRoot
New-Item -Type Directory -Force ../dist,build | Out-Null
$env:GOOS = 'linux'
$env:CGO_ENABLED = '0'
foreach ($arch in @('amd64', 'arm64')) {
    $env:GOARCH = $arch
    go build -trimpath -ldflags="-s -w" -o build/waves .
    go vet ./...
    Copy-Item build/waves "../dist/waves-$env:GOARCH"
    foreach ($kind in 'deb','rpm','archlinux') {
        nfpm package -p $kind -t ../dist/
    }
}
