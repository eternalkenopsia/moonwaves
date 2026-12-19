# Requires PowerShell 7.4+, Git for Windows and the dedicated Waves signing key.
$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$true
Set-Location (Split-Path $PSScriptRoot)
$fp='69B5EA20F031768DD04C5014D46F3FCAB980049C'
$bin="$env:ProgramFiles\Git\usr\bin"
$gpg="$bin\gpg.exe"
$dir=Join-Path $env:LOCALAPPDATA 'Waves\signing'
$keyHome=& "$bin\cygpath.exe" -u $dir
$pass=Get-Content "$dir/pass.dpapi" | ConvertTo-SecureString | ConvertFrom-SecureString -AsPlainText
$opts=@('--homedir',$keyHome,'--batch','--yes','--local-user',$fp,'--pinentry-mode','loopback','--passphrase-fd','0')
foreach ($line in Get-Content artifacts/linux/SHA256SUMS) {
    $expected,$file=$line -split '  '
    if ((Get-FileHash "artifacts/linux/$file").Hash -ne $expected) { throw "Invalid checksum for $file" }
}
& ./linux/arch-repo.ps1
$null=New-Item -ItemType Directory -Force artifacts/package-index/apt
foreach($file in Get-ChildItem artifacts/linux/moonwaves_1.0.0-1_*.deb) {Copy-Item $file artifacts/package-index/apt}
Set-Location artifacts/package-index
& $gpg --homedir $keyHome --batch --yes --output moonwaves.gpg --export $fp
$items=Get-ChildItem arch -Recurse -File | Where-Object Extension -in '.db','.files','.zst'
if ($items.Count -ne 6) {throw 'Expected two Arch packages and four databases'}
foreach ($item in $items) {
    $rel='arch/'+$item.Directory.Name+'/'+$item.Name
    $pass | & $gpg @opts --detach-sign $rel
    & $gpg --homedir $keyHome --verify "$rel.sig" $rel
}
Set-Location apt
$paragraphs=foreach($pkg in Get-ChildItem *.deb) {
    $control=tar -xOf $pkg.Name control.tar.gz | tar -xOf - ./control
    ($control -join "`n").TrimEnd()+"`nFilename: $($pkg.Name)`nSize: $($pkg.Length)`nSHA256: $((Get-FileHash $pkg).Hash.ToLowerInvariant())`n"
}
Set-Content Packages ($paragraphs -join "`n") -NoNewline -Encoding ascii
& "$bin\gzip.exe" -cn Packages > Packages.gz
$meta=@("Origin: Moonwaves","Label: Moonwaves","Date: $([datetime]::UtcNow.ToString('r'))","Architectures: amd64 arm64","SHA256:")
foreach ($file in Get-Item Packages,Packages.gz) {
    $meta+=" $((Get-FileHash $file).Hash.ToLowerInvariant()) $($file.Length) $($file.Name)"
}
Set-Content Release (($meta -join "`n")+"`n") -NoNewline -Encoding ascii
$pass | & $gpg @opts --output InRelease --clearsign Release
& $gpg --homedir $keyHome --verify InRelease
