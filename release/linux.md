## Linux · Waves

Use `uname -m` to choose x86_64 (amd64) or aarch64 (arm64). Download one matching asset and run the appropriate command in its directory. Replace the filename for ARM64.

- Arch / EndeavourOS — `sudo pacman -U ./waves-1.0.0-1-x86_64.pkg.tar.zst`
- Debian / Ubuntu / Mint — `sudo apt install ./waves_1.0.0-1_amd64.deb`
- Fedora — `sudo dnf install ./waves-1.0.0-1.x86_64.rpm`
- Portable binary — `sudo install -m 755 ./waves-amd64 /usr/local/bin/waves`

Run `waves` from any directory or try `waves mint --plain`. Press C for colors, S for sky, Up/Down for height, +/- for speed, Space to pause, and Q to exit.
