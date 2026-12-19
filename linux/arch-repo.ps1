$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
foreach ($arch in 'x86_64','aarch64') {
    $out = Join-Path $PSScriptRoot "../artifacts/package-index/arch/$arch"
    $null = New-Item -ItemType Directory -Force $out
    $pkg = Get-Item "$PSScriptRoot/../artifacts/linux/moonwaves-1.0.0-1-$arch.pkg.tar.zst"
    $info = @{}
    tar -xOf $pkg.FullName .PKGINFO | ForEach-Object {
        if ($_ -match '^([a-z]+) = (.*)$') { $info[$Matches[1]] = $Matches[2] }
    }
    if ($info.arch -ne $arch -or $info.pkgname -ne 'moonwaves') {throw 'Unexpected package'}
    $entry = "$($info.pkgname)-$($info.pkgver)"
    $stage = Join-Path $PSScriptRoot "build/db-$arch"
    $null = New-Item -ItemType Directory -Force "$stage/$entry"
    $fields = [ordered]@{
        FILENAME=$pkg.Name; NAME=$info.pkgname; BASE=$info.pkgbase; VERSION=$info.pkgver
        DESC=$info.pkgdesc; CSIZE=$pkg.Length; ISIZE=$info.size
        SHA256SUM=(Get-FileHash $pkg.FullName).Hash.ToLowerInvariant()
        ARCH=$arch; BUILDDATE=$info.builddate; PACKAGER=$info.packager
    }
    $desc = foreach ($key in $fields.Keys) { "%$key%`n$($fields[$key])`n`n" }
    Set-Content "$stage/$entry/desc" ($desc -join '') -NoNewline -Encoding ascii
    Copy-Item $pkg.FullName $out
    tar -czf "$out/moonwaves-terminal.db" -C $stage "$entry/desc"
    $files = tar -tf $pkg.FullName | Where-Object { $_ -like 'usr/*' }
    Set-Content "$stage/$entry/files" ("%FILES%`n" + ($files -join "`n") + "`n`n") -NoNewline -Encoding ascii
    tar -czf "$out/moonwaves-terminal.files" -C $stage $entry
    $readback = tar -xOf "$out/moonwaves-terminal.db" "$entry/desc"
    if ($readback -notcontains $fields.SHA256SUM) { throw 'Checksum mismatch' }
    tar -tf "$out/moonwaves-terminal.files"
}
