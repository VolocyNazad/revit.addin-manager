# Features

User-facing capabilities of Revit.AddinManager as implemented. This document describes
what the app does today; technical decisions live
in [architecture.md](architecture.md).

Revit.AddinManager is a pre-launch manager for Autodesk Revit `.addin` manifests
(Revit 2021–2027): it shows every installed plugin, lets you enable/disable `.addin`
files and edit their manifests — everything happens before Revit starts.

## Installation

- The user-facing download is the WPF setup bootstrapper
  `RevitAddinManager-Setup-<version>.exe`: it follows the app's saved language, theme, color
  scheme, fonts and scale, asks for elevation once, lets the user choose desktop and Start
  menu shortcuts, and installs `RevitAddinManager-<version>.msi` silently per-machine. The
  setup closes a running launcher before replacing the previous version and offers to launch
  the installed app when it finishes.
- The MSI stays on the GitHub release for silent and corporate deployment: a per-machine
  Installer with the Apache 2.0 license agreement, Start Menu and Desktop shortcut properties
  (`DESKTOPSHORTCUT`, `STARTMENUSHORTCUT`, `INSTALLDIR`), only runtime files in Program Files
  and in-place major upgrades. The setup bootstrapper also accepts `--silent`, `--dir`,
  `--desktop-shortcut`/`--no-desktop-shortcut`, `--start-menu-shortcut`/
  `--no-start-menu-shortcut`, `--launch`, `--log` and the development-only `--msi <path>`
  override. See `build/README.md` for how the artifacts are produced.
- Preview builds keep the `preview.N` label in the MSI/Setup asset names, the Setup window and
  the assembly informational version; the MSI product version stays numeric and preview builds
  replace each other through their version-derived `ProductCode` with the stable `UpgradeCode`.

## Plugin list

- Scans all seven Revit versions (2021–2027) in both scopes: `%APPDATA%\Autodesk\Revit\Addins\<version>\`
  (User) and `%PROGRAMDATA%\Autodesk\Revit\Addins\<version>\` (Machine).
- Each `.addin` file is one row with a toggle: on means the file sits in the version root,
  off means it sits in `disabled/`. Toggling moves the file immediately.
- Search by file name; filter chips for scope (`All`/`User`/`Machine`) and version;
  sorting (`Name`/`Scope`/`Version`); grouping by scope or version. Version chips appear only
  for the Revit versions installed on this PC (detected from
  `HKLM\SOFTWARE\Autodesk\Revit`); a version that is no longer installed keeps its chip while
  `.addin` files remain in its folders, so such leftovers can still be filtered and cleaned up.
- Hovering a row shows a card with the full path, version, scope, entry types, vendor
  and one line per manifest entry.
- Refresh button re-reads the disk. External changes (another process, Explorer, a second
  copy of the manager) are also picked up automatically through a file-system watcher —
  no manual refresh needed. After every rescan the previous selection is restored by file
  identity, falling back to the first visible row.
- A toggle that still fails (e.g. the file is locked by another process) rolls the checkbox
  back and shows the reason right under the row instead of crashing.
- Machine-scope rows are read-only when the launcher runs without administrator rights:
  toggling, deleting, renaming, moving and saving edits are disabled up front, and a banner
  above the list explains that a restart as administrator is required. Copying such a file
  into a user scope remains available.
- Rows with problems carry a yellow warning badge next to the name (a card tooltip with a title, a separator and the reasons explains why):
  a file with no entries, empty `Assembly`/`FullClassName`, unknown entry `Type`, or a
  duplicate `AddInId` within the file or in other files of the same Revit version.
  The same duplicates are underlined red in the raw XML editor even when the other
  occurrence lives in a different file.
- The × button on each row moves its file to the Windows Recycle Bin (after confirmation), so
  Explorer can restore it. Like moves and saves, deletion is refused while Revit runs.
  `Ctrl+Z` then undoes the last move (enable/disable), deletion, copy or rename: a move returns
  to its previous folder/state, a deletion writes the saved manifest back to its original path,
  a copy removes the created copy (and restores a replaced target), and a rename returns the old
  name.
- The + button creates a new `.addin` file: name, scope (`User`/`Machine`), version and
  the `disabled` flag are asked in a dialog; only installed Revit versions are offered and
  the newest one is preselected. The file starts as an empty manifest.
- Right-click a row for the Explorer-style context menu: show in folder, rename, enable/disable
  the marked rows, copy path, copy file name and delete. Right-click selects an unselected
  row first (like Explorer) and keeps an existing multi-selection; right-click on the empty
  area offers refresh and new file.
- `F2` renames the selected file in place, like Explorer: Enter saves, Esc cancels, losing
  focus saves. The `.addin` extension is enforced, invalid names and existing files are
  rejected in the row; the file keeps its scope/version and enabled/disabled folder.
- "Move to…" and "Copy to…" in the row menu open a target dialog (version, scope, target path,
  enable-after checkbox) with warnings for cross-version moves, unsupported `ManifestSettings`
  and unsaved editor changes. Only installed Revit versions are offered, plus the file's own
  version even when it is no longer installed. Existing target files must be explicitly replaced
  (they go to the Recycle Bin); missing folders are created, Machine permissions are reported
  clearly, and a successful move is undoable with `Ctrl+Z`.
- Sorting chips behave like Explorer columns: clicking the active field once more flips
  ascending/descending, and the arrow button next to them flips it explicitly. A state row
  filters all/enabled/disabled files, and the scope, version and state chips show counts
  (the search box narrows what they count).
- Keyboard shortcuts: `Ctrl+N` new file, `F5`/`Ctrl+R` refresh, `Ctrl+E` enable/disable
  marked files, `Ctrl+O` show in folder; `F2` rename, `Delete` deletes marked files and
  `Ctrl+A` toggles select-all/clear — both scoped to the focused list (files or entries), so
  search boxes keep their own text editing. Shortcuts are named in the button tooltips.
- `Ctrl+U` runs the same update check as the toolbar button.

## Editor zone

- Layout switcher in the title bar: list only (`Ctrl+1`), list + editor (resizable split,
  `Ctrl+2`), editor only (`Ctrl+3`).
- Four editor modes with toolbar icons: manifest entries (`Alt+1`), structured form (`Alt+2`),
  raw XML markup (`Alt+3`), file settings (`ManifestSettings`, `Alt+4`); the combined
  entries+form and entries+markup views stay mouse-only. Every mode shares one editor header
  (file name, meta line, unsaved badge, Save/Discard and the error of the visible pane), so the
  combined views never repeat it next to each other.
- Selecting another file while the visible pane has unsaved changes asks to save them, discard
  them or cancel the switch; cancelling keeps the previous file selected.

## Manifest entries

- Lists every `<AddIn>` record of the selected file (display name, type, vendor, `AddInId`)
  with a hover card carrying the full details. The list itself is not editable in place;
  selecting a row feeds the form, while entries are added and deleted with the buttons below.
- A search box in the footer, next to the add button, filters entries live by display name, type, vendor,
  `AddInId`, `Assembly` and `FullClassName`.
- The entry being edited stays selected across reloads (restored by `AddInId`).
- The × button on each row deletes the entry from the file for good (after confirmation);
  like moves and saves, deletion is refused while Revit runs.
- The + icon button in the footer adds a new entry: a dialog asks for its `Type`; a fresh
  `AddInId` is generated plus a default title (`Name` for Application/DBApplication, `Text`
  for Command), all other fields are empty. The entry is written to the file at once as a
  separate change and selected for editing; the form fills the rest, and saving is blocked
  until the required `Assembly` and `FullClassName` are set.
- A context menu on entries copies `AddInId` or `FullClassName` of the marked rows and
  deletes them; right-click on the empty area adds a new entry.
- Keyboard shortcuts: `Insert`/`Ctrl+Shift+N` new entry (same contextual `Delete`/`Ctrl+A`
  as the file list).

## Structured form

- Required fields (`Assembly`, `AddInId`, `FullClassName`) validate inline under the field and block saving until fixed; other failures surface in the panel banner.
- Edits one entry field by field: `Type` (read-only display), `Name`/`Text`, `Description`,
  `LongDescription`, `Assembly`, `AddInId` (with a generate button), `FullClassName`,
  `AvailabilityClassName`, vendor fields, `VisibilityMode`/`Discipline` chip toggles,
  image paths. Field labels always use the English tag names in both UI languages.
- Only fields valid for the entry's type are shown; anything else is hidden, not disabled.
- Saving validates the GUID and the whole file, writes atomically (temp file plus `.bak`
  backup) and refreshes the list, entries and markup views. Failures surface in the panel
  banner; the form keeps the edits. Global `Ctrl+S` saves the visible panel, `Esc` discards
  its edits while the focus stays inside the panel.

## Raw XML markup

- Full-file editor with line numbers, undo/redo and XML highlighting that follows the
  selected color scheme. Live validation reuses the same parser as saving, so malformed XML
  blocks the save immediately. Empty required fields and duplicate `AddInId` values are
  additionally underlined red right in the text, as you type; they are warnings, not a
  reason to refuse saving the raw text.
- A persistent find bar above the editor searches the whole file: `Ctrl+F` focuses it
  (the current selection becomes the query), `Enter`/`Shift+Enter` in the field and
  `F3`/`Shift+F3` move to the next/previous match, `Esc` clears the search. Match case,
  whole words and regular expressions are toggled with chips; a live counter reports the
  current position and the number of matches (or "no matches"/an invalid pattern), and
  every match is highlighted, with the current one highlighted stronger. Search keeps
  working while Revit runs and editing is locked.
- Unsaved changes are badged; Discard restores the last saved text. Saving uses the same
  atomic-write-plus-`.bak` path as the form.
- The editor has its own scale, independent of the interface scale: the `Aa 100%` chip left of
  the find bar opens presets from `75%` to `200%` (`75%`, `80%`, `90%`, `100%` and 10 % steps up
  to `200%`), and `Ctrl + mouse wheel` over the code steps through the same presets. Only the
  editor text size changes; the choice is persisted across restarts.

## File settings (`ManifestSettings`)

- Edits the file-level isolation block: `UseRevitContext` (Unset/Yes/No chips) and
  `ContextName`. Clearing both fields removes the block from the file instead of leaving
  an empty tag.
- Below Revit 2026 the panel explains that the block is unsupported and disables saving
  instead of writing something old Revit versions might not understand.

## Appearance

- Theme mode: the toolbar button cycles `System`/`Light`/`Dark`, persisted across restarts.
- Color schemes: the toolbar button opens a searchable list of localized named schemes with
  preview swatches; every scheme has its own light and dark palette, previews follow the current
  mode, and the whole UI including XML highlighting follows the choice.
- Font settings: interface and code fonts are picked from a searchable list of fonts installed
  on this computer, applied live and persisted in `fonts.json`.
- Interface languages `System`/`Russian`/`English` (toolbar globe button cycles them),
  switched live without restart, persisted across restarts. `System` follows the Windows display
  language: Russian for Russian Windows and English otherwise. Field names stay English in
  both languages because they mirror manifest tag names; everything else translates.
- Interface scale: the toolbar percentage button opens a menu from `75%` to `125%` in 5 %
  steps; `Ctrl + mouse wheel` steps the scale in the same 5 % increments over the window
  (outside the markup editor, where the wheel changes the editor scale), intercepting the wheel
  before scrolling the pane under the cursor. The launcher content scales live — title bar,
  zones, dialogs, context menus and tooltips — inside the current window without resizing it,
  as an extra multiplier on top of Windows display scaling; the choice is persisted across
  restarts.
- Short self-dismissing toasts confirm color scheme/font/language/scale switches and manual list refreshes.
- A "Check for updates" toolbar button queries the latest stable GitHub release: if a newer
  version exists it offers to update in place by downloading the release's
  `RevitAddinManager-Setup-<version>.exe`, verifying its Authenticode signature (with a
  temporary build switch allowing an unsigned setup after user confirmation until code
  signing is configured), then closing the launcher so the setup installs silently and
  starts the new version (falling back to the release page when the asset is absent), otherwise it confirms
  "up to date" — and reports check/update failures as a toast.
  The same check runs automatically at startup: a newer release opens the update
  dialog over the just-opened window, up-to-date and offline starts stay silent. Debug
  builds skip the startup dialog; the manual `Ctrl+U` check still works there.
- A "Support" toolbar button opens the repository's issue tracker in the browser for
  help and bug reports.
- A "Sponsor" toolbar button opens the GitHub Sponsors page to support the author.

## Revit process guard

- While any `Revit.exe` runs, a floating top-center banner lists the running versions
  (e.g. `2024, 2025`) and warns that `.addin` changes apply after restart. It can be
  dismissed until Revit exits; the next Revit session shows it again.
- Saving preserves the rest of the file: comments, unknown tags and unknown attributes on
  `RevitAddIns`/`AddIn`/`ManifestSettings` survive the round trip, and the order of
  entries relative to each other and to other root nodes is kept; new entries are appended.
- Editing is locked while Revit lives: list toggles, form/markup/settings fields and all
  save buttons go inert (search, filters, refresh, selection and appearance switching
  keep working — they write nothing). The disk layer refuses on its own too: moves and
  saves throw a localized error before touching any file, so nothing can slip through
  past the UI.

## Diagnostics and settings storage

- Structured log: daily and 20 MB rolling files under `%LOCALAPPDATA%\Volocy\Revit.AddinManager\logs\`, retaining the newest 14 files.
- Choices persist in the first writable settings folder: `%APPDATA%\Volocy\Revit.AddinManager\`
  first, then `%LOCALAPPDATA%`, the executable `settings` folder and its `temp\settings` fallback;
  known files migrate to the chosen folder without overwriting newer values. Files are
  `theme.txt`, `color-scheme.txt`, `fonts.json`, `language.txt`, `scale.txt`, `editor-scale.txt`,
  `list-filters.json` and `window-settings.json`; a missing, corrupt or out-of-range value falls back
  to the default value,
  and a failed write keeps the in-memory choice. Layout, editor mode, split fractions, window bounds
  and maximized state are restored between launches.

## Not yet

Plugin groups and group-based activation are still under development; the `Launch Revit` button is deliberately out of scope for now.
