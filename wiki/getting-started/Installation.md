---
lang: en
---

> [[Documentation|Documentation index]] · Language: **English** · [[Установка|Русский]]

Revit Addin Manager is a Windows app for managing `.addin` manifests. It does not run inside Revit.

## Install

1. Open the [Revit Addin Manager releases](https://github.com/VolocyNazad/revit.addin-manager/releases) page.
2. Download `RevitAddinManager-Setup-<version>.exe` and run it. The setup looks like the app itself; on its first page choose whether to create desktop and Start menu shortcuts.
3. Confirm the elevation prompt. The installer is per-machine, installs a new version over the previous one, and offers to launch Revit Addin Manager when it finishes.
4. Start Revit Addin Manager.

For silent or managed deployment, download `RevitAddinManager-<version>.msi` and install it with
`msiexec /i RevitAddinManager-<version>.msi /qn`; the public `DESKTOPSHORTCUT`, `STARTMENUSHORTCUT`
and `INSTALLDIR` properties control the shortcuts and destination.

## Requirements

- Windows.
- .NET 11 Desktop Runtime for the installed app.
- .NET SDK from `global.json` to build from source.

[[Plugin list|Continue to Plugin list →]]

[[Documentation|← Documentation index]]
