# Publishing releases

Push the repository to GitHub with `.github/workflows/releases.yml` on the default branch. The workflow runs only when requested.

1. Open **Actions → Prepare release drafts → Run workflow**.
2. Select the branch and choose **both**. Choose a single platform if you only need one draft.
3. When the jobs finish, open **Releases**. Review the assets and notes in each draft, then publish each one separately.

| Draft title | Tag | Uploaded assets |
| --- | --- | --- |
| Windows - Tide v1.0.0 | `windows-v1.0.0` | `tide.exe`, portable ZIP, SHA256SUMS |
| Linux - Waves v1.0.0 | `linux-v1.0.0` | DEB, RPM, Arch packages and binaries for both architectures, SHA256SUMS |

GitHub also displays its own source archives for each tag. Both tags point at the same source tree. Only the uploaded builds are platform-specific.

## Local packaging

Run from the root with PowerShell 7.4 or newer. The Windows build uses the .NET Framework compiler. The Linux build uses Go and nFPM 2.49.2 on PATH and supports cross-compilation.

```powershell
./release/package.ps1 -Platform windows
./release/package.ps1 -Platform linux
```

Local builds write to `artifacts/windows/` and `artifacts/linux/`. These folders are ignored by Git. To upload manually, create each tag in the table, copy the corresponding notes from this folder, and attach the files from the matching output directory.

Before a new version, update the version in the packaging script, Linux package metadata, CLI version, release notes, and documentation. Use a new tag for each published version.
