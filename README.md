# Waves

An animated ASCII ocean for Linux and Windows. Press `C` to change the colors or `S` to hide the sky.

![Five layers of turquoise ASCII waves beneath a crescent moon](tide.gif)

[Linux](#linux) · [Windows](#windows) · [Controls](#controls) · [Build from source](#build-from-source)

## Windows

[Download tide.exe](https://github.com/eternalkenopsia/waves/releases/download/windows-v1.0.0/tide.exe) or get the [portable ZIP](https://github.com/eternalkenopsia/waves/releases/tag/windows-v1.0.0). Double-click the executable, or run it from its folder in PowerShell or CMD.

```powershell
.\tide.exe
.\tide.exe violet --plain
```

## Linux

### Install with a package manager

The signed repositories support x86-64 and ARM64. Setup requires `curl` and administrator access. If you already use an earlier Waves repository, rerun setup once to update its address.

The [setup script](packaging/setup.sh) checks the signing key against a pinned SHA-256 checksum. The key fingerprint is `69B5 EA20 F031 768D D04C 5014 D46F 3FCA B980 049C`.

#### Arch Linux and EndeavourOS

The script adds the Waves key to pacman's trusted keyring and appends a signed repository to `/etc/pacman.conf`. Pacman trusts locally signed keys system-wide. Review the script before granting that trust. Refresh and upgrade your system before the first install.

```sh
curl -fsSLo waves-setup.sh https://raw.githubusercontent.com/eternalkenopsia/waves/7e1811abf449e718c1d8157f8806d1ce863d6944/packaging/setup.sh
sh waves-setup.sh pacman
sudo pacman -Syu
sudo pacman -S waves
```

#### Debian, Ubuntu and Mint

The script adds the Waves source, scopes its signing key to that source, and refreshes the package index.

```sh
curl -fsSLo waves-setup.sh https://raw.githubusercontent.com/eternalkenopsia/waves/7e1811abf449e718c1d8157f8806d1ce863d6944/packaging/setup.sh
sh waves-setup.sh apt
sudo apt install waves
```

Run `waves` to start.

### Download a package manually

Run `uname -m` to check your CPU. Choose **amd64 / x86_64** for Intel or AMD PCs, or **arm64 / aarch64** for 64-bit ARM. Download the matching file from the [Linux release](https://github.com/eternalkenopsia/waves/releases/tag/linux-v1.0.0) and open a terminal in its folder.

| Distribution | Download | Install |
| --- | --- | --- |
| Arch, EndeavourOS | `.pkg.tar.zst` | `sudo pacman -U ./waves-1.0.0-1-x86_64.pkg.tar.zst` |
| Debian, Ubuntu, Mint | `.deb` | `sudo apt install ./waves_1.0.0-1_amd64.deb` |
| Fedora | `.rpm` | `sudo dnf install ./waves-1.0.0-1.x86_64.rpm` |
| Other distributions | `waves-amd64` | `sudo install -m 755 ./waves-amd64 /usr/local/bin/waves` |

The examples use x86-64. For ARM, substitute the exact filename you downloaded. Arch users should use `pacman -U` for the local package. The AUR package named `waves` is an unrelated project.

Try a different palette in a true-color terminal.

```sh
waves
waves mint --plain
```

## Controls

| Key | Action |
| --- | --- |
| `C` | Cycle through lagoon, violet, ember, mint, and mono |
| `S` | Show or hide the sky and moonlight |
| `↑` / `↓` | Raise or lower the waves |
| `+` / `-` | Speed up or slow down |
| `Space` | Pause or resume |
| `Q` / `Esc` | Quit |

Pass a palette name at startup. Add `--plain` for waves only, `--still` for one uncolored frame, or `--help` for a quick reference.

## Build from source

Clone the repository with Git.

```sh
git clone https://github.com/eternalkenopsia/waves.git
cd waves
```

**Windows** · Run in PowerShell from the repository root with the .NET Framework compiler installed.

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /out:tide.exe Tide.cs
.\tide.exe --still
.\tide.exe
```

**Linux** · Install Go 1.22 or newer. The renderer uses only the Go standard library.

```sh
cd linux
go test ./...
go build -o waves .
./waves
```

To install your Linux build for all users, run `sudo install -m 755 ./waves /usr/local/bin/waves` from the `linux` directory. You can then type `waves` from any folder.

For maintainers, see the [release guide](release/README.md).
