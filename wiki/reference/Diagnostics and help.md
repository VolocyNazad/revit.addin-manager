---
lang: en
---

> [[Documentation|Documentation index]] · Language: **English** · [[Диагностика и помощь|Русский]]

## Logs

Logs are in `%LOCALAPPDATA%\Volocy\Revit.AddinManager\logs\`. A new file starts daily or when the current one reaches 20 MB; the newest 14 files are kept. The installer writes `setup.log` and `setup.msi.log`, and an in-app update writes `update.log`, to the same folder.

To report a problem, attach the current log and include the app version, Revit version and the path to the problem file. Remove any secrets first.

## Saved settings

Settings are stored in the first folder the app can write to: `%APPDATA%\Volocy\Revit.AddinManager\` first, then `%LOCALAPPDATA%\Volocy\Revit.AddinManager\`, the `settings` folder next to the executable and its `temp\settings` fallback. Existing settings files are copied to the new folder without overwriting newer values.

The files are:

- `theme.txt` (theme mode)
- `color-scheme.txt` (color scheme)
- `fonts.json`
- `language.txt`
- `scale.txt`
- `editor-scale.txt`
- `list-filters.json`
- `window-settings.json`

The launcher remembers the layout, editor mode, splitter positions, window size and maximized state between launches. If a file is missing, corrupt or holds an out-of-range value, the app uses the default value. If a settings file cannot be written, the choice stays active until the app closes.

## Updates

[[Keyboard shortcuts|Ctrl+U]] checks the latest stable GitHub release. If a new version exists, a dialog offers to update. The launcher downloads `RevitAddinManager-Setup-<version>.exe` into `%LOCALAPPDATA%\Volocy\Revit.AddinManager\updates\<version>\` and verifies its Authenticode signature before running it. After confirmation the launcher closes, the setup installs the new version silently (one administrator prompt) and starts the new launcher with the saved settings. If the release has no setup asset or the download is not used, the launcher opens the release page in the browser. When the app is up to date, a toast confirms it; a failed check or update shows a toast with the reason.

The same check runs automatically at startup: a new release opens the same dialog above the main window, while an up-to-date version or offline start stays silent. While releases are not yet code-signed, Windows shows an unknown-publisher warning when the downloaded setup starts; confirm it to continue. Once code signing is configured, an unsigned or damaged download is rejected.

## Support

The support button opens [GitHub Issues](https://github.com/VolocyNazad/revit.addin-manager/issues) for help and bug reports, and Sponsor opens the author's GitHub Sponsors page.

## Not implemented yet

Plugin groups and group-based switching are not implemented yet. There is no Launch Revit button.

Developer docs: [repository guide](https://github.com/VolocyNazad/revit.addin-manager/blob/main/docs/repository.md), [feature list](https://github.com/VolocyNazad/revit.addin-manager/blob/main/docs/FEATURES.md).

[[Русский|← Home]]
