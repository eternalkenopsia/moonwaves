# Waves

Five layers of ASCII waves roll beneath a crescent moon. Change the palette, raise the swell, or hide the sky while the animation runs.

![Animated ASCII waves in the lagoon palette](tide.gif)

## Downloads

Open [**Releases**](https://github.com/eternalkenopsia/waves/releases) on the GitHub repository and choose the entry for your operating system. Expand **Assets** to find the files below.

| Release | Download | Run |
| --- | --- | --- |
| [Windows · Tide](#windows) | `tide.exe` or the portable ZIP | `.\tide.exe` |
| [Linux · Waves](#linux) | A distro package or standalone binary | `waves` |

Both versions support the same controls and palettes. Use a true-color terminal for the full gradient.

## Windows

The [WinGet submission](https://github.com/microsoft/winget-pkgs/pull/510348) is pending. Until the package appears in the catalog, use the [Windows release](https://github.com/eternalkenopsia/waves/releases/tag/windows-v1.0.0).

Download `tide.exe` and double-click it. If you chose the ZIP, extract it first.

To choose a palette, open PowerShell or CMD **in the folder containing the executable** and run one of these commands.

```powershell
.\tide.exe
.\tide.exe violet --plain
```

If you saved it directly to Downloads, you can start it from anywhere in PowerShell with `& "$HOME\Downloads\tide.exe"`.

## Linux

### Install with a package manager

Waves provides signed repositories for x86-64 and ARM64. Set up your distribution once with `curl` and administrator access. The [setup script](packaging/setup.sh) checks the signing key against a pinned SHA-256 checksum. The fingerprint is `69B5 EA20 F031 768D D04C 5014 D46F 3FCA B980 049C`.

#### Arch Linux and EndeavourOS

The script adds the Waves key to pacman's trusted keyring and appends a signed repository to `/etc/pacman.conf`. Pacman trusts locally signed keys system-wide. Review the script before granting that trust. Refresh and upgrade your system before the first install.

```sh
curl -fsSLo waves-setup.sh https://raw.githubusercontent.com/eternalkenopsia/waves/ddd0380c9c881ff343194f77a839a74e2930e811/packaging/setup.sh
sh waves-setup.sh pacman
sudo pacman -Syu
sudo pacman -S waves
```

#### Debian, Ubuntu and Mint

The script adds the Waves source, scopes its signing key to that source, and refreshes the package index.

```sh
curl -fsSLo waves-setup.sh https://raw.githubusercontent.com/eternalkenopsia/waves/ddd0380c9c881ff343194f77a839a74e2930e811/packaging/setup.sh
sh waves-setup.sh apt
sudo apt install waves
```

Run `waves` to start. Future installs can use the install command alone while the repository remains configured.

### Download a package manually

Run `uname -m` to check your CPU. Choose **amd64 / x86_64** for Intel or AMD PCs, or **arm64 / aarch64** for 64-bit ARM. Download one matching asset from the Linux release and open a terminal in its folder.

| Distribution | Download | Install |
| --- | --- | --- |
| Arch, EndeavourOS | `.pkg.tar.zst` | `sudo pacman -U ./waves-1.0.0-1-x86_64.pkg.tar.zst` |
| Debian, Ubuntu, Mint | `.deb` | `sudo apt install ./waves_1.0.0-1_amd64.deb` |
| Fedora | `.rpm` | `sudo dnf install ./waves-1.0.0-1.x86_64.rpm` |
| Other distributions | `waves-amd64` | `sudo install -m 755 ./waves-amd64 /usr/local/bin/waves` |

The examples use x86-64. For ARM, substitute the exact filename you downloaded. Arch users should use `pacman -U` for the local package. The AUR package named `waves` is an unrelated project.

After installation, run from any directory.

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

Install Git and sign in to a GitHub account with access to this repository. Clone the source on the platform you want to build for.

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
