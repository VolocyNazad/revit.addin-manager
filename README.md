# revit.addin-manager

Pre-launch manager for Autodesk Revit `.addin` manifests (Revit 2021–2027):
browse every installed plugin across versions and scopes, toggle `.addin` files
on/off, and edit their manifests (structured form or raw XML) — all before Revit starts.

![Revit.AddinManager main window: plugin list on the left and the structured manifest form on the right](wiki/assets/main-window-en.png)

## Highlights

- **Plugin list** — every `.addin` file of Revit 2021–2027 in the `User` and `Machine`
  scopes, with search, version/scope/state chips, sorting, grouping, hover details and
  warning badges for broken entries or duplicate `AddInId`. Toggling moves the file to
  `disabled/`; external changes on disk are picked up automatically.
- **Safe file operations** — bulk selection, inline rename, move/copy between versions and
  scopes, Windows Recycle Bin deletion with confirmation, and `Ctrl+Z` undo for the last
  move, copy, delete or rename.
- **Manifest editor** — manifest entries, a structured form with inline validation, raw
  XML with syntax highlighting and find bar, and `ManifestSettings` (Revit 2026+). Saves are
  atomic and keep a `.bak` backup.
- **Guard rails** — all edits are blocked while any `Revit.exe` runs; `Machine`-scope files
  are read-only without administrator rights; duplicate `AddInId`, empty required fields and
  invalid XML are highlighted before saving.
- **Looks and language** — `System`/`Light`/`Dark` theme modes, selectable color schemes with
  light and dark palettes, interface and code fonts, `System`/`Russian`/`English` interface
  language, separate interface and markup editor scale.

![Raw XML markup editor with search highlighting Assembly matches](wiki/assets/markup-search-en.png)

![Dark theme with the Ayu color scheme and the open color scheme picker](wiki/assets/dark-theme-en.png)

## Installation

Download the latest `RevitAddinManager-Setup-<version>.exe` from the
[GitHub Releases](https://github.com/VolocyNazad/revit.addin-manager/releases) page and run
the setup. The MSI stays available on the release page for silent and managed deployment. The
app requires Windows and the .NET 11 Desktop Runtime. The complete user
guide is in [English](wiki/English.md) and [Russian](wiki/ru/Русский.md); the `wiki/` folder is an
Obsidian vault and the source of the published GitHub Wiki.

## Quick start

Prerequisites: Windows and the .NET SDK from `global.json` (11.0.100+, `latestFeature` roll-forward).

```powershell
dotnet build Revit.AddinManager.slnx -c Release
./scripts/Invoke-HeadlessTests.ps1 -Configuration Release
dotnet run --project src/AddinManager.Launcher -c Release
```

Installer, setup bootstrapper and releases: [build/README.md](build/README.md).

## Documentation

- [Features and current scope](docs/FEATURES.md)
- [User guide (English)](wiki/English.md) · [(Russian)](wiki/ru/Русский.md)
- [Wiki writing guide](docs/wiki/README.md)
- [Repository policies](docs/policies/README.md) — the index of the policies a change must follow
- [Repository guide and technology stack](docs/repository.md)
- [Architecture decisions](docs/architecture.md)
- [Glossary](GLOSSARY.md)
- [Plan and future work](TODO.md)

## Contributing

Read [CONTRIBUTING.md](CONTRIBUTING.md) before submitting changes.

## License

Distributed under the [Apache License 2.0](LICENSE).
