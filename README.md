# Moonwaves

A moonlit ASCII ocean for Linux and Windows. Change colors, adjust the swell, and pause the animation from the terminal.

![Moonwaves in the lagoon palette](moonwaves.gif)

## Linux

### Arch Linux and EndeavourOS

After the [AUR package](https://aur.archlinux.org/packages/moonwaves) is published, install it with an AUR helper such as yay.

```sh
yay -S moonwaves
moonwaves
```

The AUR builds from source. Review the PKGBUILD before installing.

### Debian, Ubuntu and Mint

Add the signed Moonwaves repository once. The script requires curl and administrator access. It checks the public key against a pinned SHA-256 checksum and scopes trust to the Moonwaves repository.

```sh
curl -fsSLo moonwaves-setup.sh https://raw.githubusercontent.com/eternalkenopsia/moonwaves/master/packaging/setup.sh
sh moonwaves-setup.sh apt
sudo apt install moonwaves
moonwaves
```

### Other Linux installations

The [Linux release](https://github.com/eternalkenopsia/moonwaves/releases/tag/moonwaves-linux-v1.0.0) includes DEB, RPM, Arch packages and standalone binaries for x86-64 and ARM64. Download the matching file for your CPU, then install it from its directory.

```sh
sudo install -m 755 ./moonwaves-amd64 /usr/local/bin/moonwaves
moonwaves
```

Use `moonwaves-arm64` on 64-bit ARM. Fedora users can install the matching RPM with `sudo dnf install ./moonwaves-1.0.0-1.x86_64.rpm`. Arch users can install the downloaded package with `sudo pacman -U ./moonwaves-1.0.0-1-x86_64.pkg.tar.zst`.

### Signed pacman repository

Alternatively, add the signed Moonwaves repository once.

```sh
curl -fsSLo moonwaves-setup.sh https://raw.githubusercontent.com/eternalkenopsia/moonwaves/master/packaging/setup.sh
sh moonwaves-setup.sh pacman
sudo pacman -Syu
sudo pacman -S moonwaves
```

This setup locally signs the package key in pacman's system-wide keyring. Review the [setup script](packaging/setup.sh) before granting trust. The key fingerprint is `69B5 EA20 F031 768D D04C 5014 D46F 3FCA B980 049C`.

## Windows

Download [moonwaves.exe](https://github.com/eternalkenopsia/moonwaves/releases/download/moonwaves-windows-v1.0.0/moonwaves.exe) from the Windows release and double-click it, or run it from its folder in PowerShell.

```powershell
.\moonwaves.exe
.\moonwaves.exe violet --plain
```

## Controls

| Key | Action |
| --- | --- |
| `C` | Cycle lagoon, violet, ember, mint and mono |
| `S` | Show or hide the sky and moonlight |
| `↑` / `↓` | Adjust wave height |
| `+` / `-` | Adjust speed |
| `Space` | Pause or resume |
| `Q` / `Esc` | Quit |

Pass a palette name at startup. Use `--plain` for waves only, `--still` for one uncolored frame or `--help` for usage.

## Build from source

Clone the repository with Git.

```sh
git clone https://github.com/eternalkenopsia/moonwaves.git
cd waves
```

On Linux, install Go 1.22 or newer and run

```sh
cd linux
go test ./...
go build -o moonwaves .
./moonwaves
```

On Windows, run PowerShell from the repository root with the .NET Framework compiler installed.

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /out:moonwaves.exe Moonwaves.cs
.\moonwaves.exe
```

See the [release guide](release/README.md) for packaging.
