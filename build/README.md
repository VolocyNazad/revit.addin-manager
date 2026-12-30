# Build pipeline

The separate `Revit.AddinManager.Build.slnx` solution contains the build pipeline. It compiles
the launcher and creates one MSI plus the setup bootstrapper that embeds it.

Build the pipeline solution itself:

```powershell
dotnet build build/Revit.AddinManager.Build.slnx -c Release
```

Build the launcher:

```powershell
dotnet run --project build/Revit.AddinManager.Build.csproj -c Release
```

The first non-option argument selects the pipeline mode: `compile` (default), `pack`,
`publish` or `version`; an unknown mode fails with exit code 2 instead of silently
compiling. The source directory it hands to the installer contains runtime files only
(no `.pdb`/`.xml`).

Build the launcher and create the installer:

```powershell
dotnet run --project build/Revit.AddinManager.Build.csproj -c Release -- pack
```

The MSI and the setup bootstrapper that embeds it (`RevitAddinManager-<version>.msi` and
`RevitAddinManager-Setup-<version>.exe`) are written to the configured
`Build:OutputDirectory` (`output` by default). The setup executable is the user-facing
download; the MSI stays available for silent and corporate deployment. The product version is
calculated by GitVersion from Git tags: on `dev` it is a pre-release such as
`1.10.0-preview.6` (the label is kept in asset names, the Setup window and the assembly
informational version; the MSI `ProductVersion` is the numeric `1.10.0`), while a tagged commit
resolves to the stable numeric version. Pass `--Publish:Version=<semver>` to override it locally.
Create and checkout an exact stable tag before producing the release installer:

```powershell
git tag v1.4.0
git switch --detach v1.4.0
dotnet run --project build/Revit.AddinManager.Build.csproj -c Release -- pack
```

GitHub releases are created manually by the `Publish release` workflow. Tag the
current commit (for example, `v1.4.0`), push the commit and tag, and run the
workflow for that branch. GitVersion resolves the version from the tag; the
pipeline creates the MSI and setup bootstrapper and publishes both as release assets.

The release description is the `## [version]` section of `CHANGELOG.md`, followed in
GitHub Actions by a link to that section at the release tag. Publishing fails when the
section is missing or empty; the extracted text is also written to
`output/release-notes-<version>.md`.

The workflow delegates the complete release to ModularPipelines. The equivalent
local command (requires authenticated GitHub CLI) is:

```powershell
dotnet run --project build/Revit.AddinManager.Build.csproj -c Release -- publish
```

Inspect the version resolved by GitVersion without compiling the launcher:

```powershell
dotnet run --project build/Revit.AddinManager.Build.csproj -c Release --no-launch-profile -- version
```

The installer generator (`installer/`) produces exactly one MSI per product version
(`RevitAddinManager-<version>.msi`), upgrading previous installs in place via a
stable upgrade code. Its `ProductCode` includes the full SemVer string (pre-release label
included), and same-version upgrades are allowed so a new preview build with the same numeric
`ProductVersion` replaces the previous preview build. The WPF bootstrapper in
`installer/Revit.AddinManager.Setup` embeds that MSI and exposes `--silent`, `--dir <path>`,
`--log <path>`, `--desktop-shortcut`, `--no-desktop-shortcut`, `--start-menu-shortcut`,
`--no-start-menu-shortcut` and `--launch`. The development-only `--msi <path>` argument overrides
the embedded payload so the setup project can be run and debugged against an already built MSI.
