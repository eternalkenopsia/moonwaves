#!/bin/sh
# Configure only the selected Waves repository. Run as a normal user.
set -eu
base=https://raw.githubusercontent.com/eternalkenopsia/waves/packages
fingerprint=69B5EA20F031768DD04C5014D46F3FCAB980049C
checksum=86fe532c3eeb5ef66cc827b0063908ae3a0c8a4e79be82457d0eec4e5dfb0694

as_root() {
    if [ "$(id -u)" = 0 ]; then "$@"; else sudo "$@"; fi
}

case "${1:-}" in
    apt) command -v apt-get >/dev/null
         case "$(dpkg --print-architecture)" in amd64|arm64) ;; *) echo "Unsupported CPU" >&2; exit 1 ;; esac ;;
    pacman) command -v pacman-key >/dev/null
            case "$(uname -m)" in x86_64|aarch64) ;; *) echo "Unsupported CPU" >&2; exit 1 ;; esac ;;
    *) echo "Usage: sh setup.sh apt|pacman" >&2; exit 2 ;;
esac
tmp=$(mktemp -d)
trap 'rm -f "$tmp/waves.gpg" "$tmp/source" "$tmp/migrated"; rmdir "$tmp"' EXIT
curl -fsSL "$base/waves.gpg" -o "$tmp/waves.gpg"
printf '%s  %s\n' "$checksum" "$tmp/waves.gpg" | sha256sum -c -

if [ "$1" = apt ]; then
    dest=/etc/apt/sources.list.d/waves-terminal.list
    echo "deb [signed-by=/etc/apt/keyrings/waves-terminal.gpg] $base/apt/ ./" > "$tmp/source"
    if [ -e "$dest" ] && ! cmp -s "$tmp/source" "$dest"; then
        # Migrate only the single-line source created by older releases.
        sed -E 's|/eternalkenopsia/waves/[^/ ]+/packages/apt/ |/eternalkenopsia/waves/packages/apt/ |' "$dest" > "$tmp/migrated"
        if ! cmp -s "$tmp/source" "$tmp/migrated"; then
            echo "Existing source differs at $dest" >&2; exit 1
        fi
    fi
    as_root install -d -m 755 /etc/apt/keyrings
    as_root install -m 644 "$tmp/waves.gpg" /etc/apt/keyrings/waves-terminal.gpg
    as_root install -m 644 "$tmp/source" "$dest"
    as_root apt-get update
    echo "Ready. Run sudo apt install waves"
else
    if grep -Fqx '[waves-terminal]' /etc/pacman.conf; then
        server="Server = $base/arch/\$arch"
        if ! grep -Fxq "$server" /etc/pacman.conf; then
            old='^Server = https://raw\.githubusercontent\.com/eternalkenopsia/waves/[^/ ]+/packages/arch/\$arch$'
            if [ "$(grep -Ec "$old" /etc/pacman.conf)" != 1 ]; then
                echo "Check the custom waves-terminal server in /etc/pacman.conf" >&2; exit 1
            fi
            as_root sed -E -i "s|$old|$server|" /etc/pacman.conf
        fi
        echo "Waves configured. Run sudo pacman -Syu to refresh."
        exit 0
    fi
    as_root pacman-key --add "$tmp/waves.gpg"
    as_root pacman-key --lsign-key "$fingerprint"
    printf '\n[waves-terminal]\nSigLevel = Required\nServer = %s/arch/$arch\n' "$base" | as_root tee -a /etc/pacman.conf >/dev/null
    echo "Refresh and upgrade with sudo pacman -Syu, then run sudo pacman -S waves"
fi
