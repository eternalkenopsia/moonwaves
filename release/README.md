# Publishing releases

The [release workflow](../.github/workflows/releases.yml) creates a separate draft for each platform.

1. Open **Actions → Prepare release drafts → Run workflow**.
2. Select the branch and choose **both**. Choose a single platform if you only need one draft.
3. When the jobs finish, open **Releases**. Review the assets and notes in each draft, then publish each one separately.

| Draft title | Tag | Uploaded assets |
| --- | --- | --- |
| Windows - Moonwaves v1.0.0 | `moonwaves-windows-v1.0.0` | `moonwaves.exe`, portable ZIP, SHA256SUMS |
| Linux - Moonwaves v1.0.0 | `moonwaves-linux-v1.0.0` | DEB, RPM, Arch packages and binaries for both architectures, SHA256SUMS |

Both tags point to the same commit. GitHub attaches a source archive to each release.

## Local packaging

Run from the root with PowerShell 7.4 or newer. The Windows build uses the .NET Framework compiler. The Linux build uses Go and nFPM 2.49.2 on PATH and supports cross-compilation.

```powershell
./release/package.ps1 -Platform windows
./release/package.ps1 -Platform linux
```

Local builds write to `artifacts/windows/` and `artifacts/linux/`. These folders are ignored by Git. To upload manually, create each tag in the table, copy the corresponding notes from this folder, and attach the files from the matching output directory.

Before a new version, update the version in the packaging script, Linux package metadata, CLI version, release notes, and documentation. Use a new tag for each published version.

## Linux repositories

The `package-index` branch serves the signed APT and pacman repositories. Keep the signing key outside Git. To update the indexes, check out that branch in `artifacts/package-index`, put the published Linux assets and checksums in `artifacts/linux`, and run `./release/sign-linux.ps1` on the signing machine. Review the generated files before pushing the package branch.

Run **Verify signed Linux installs** after publishing. It checks installation and migration on Debian and Arch Linux.
