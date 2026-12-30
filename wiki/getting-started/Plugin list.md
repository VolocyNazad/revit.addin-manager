---
lang: en
---

> [[Documentation|Documentation index]] · Language: **English** · [[Список плагинов|Русский]]

Each row is one `.addin` file. Select a row to open the file in the [[Manifest editor|editor]].

![Plugin list panel: search, scope, version and state filter chips, sorting and grouping controls above the file rows](assets/plugin-list-en.png)

The plugin list is the left panel of the main window. It scans every `.addin` file on this computer for Revit 2021–2027 in both scopes: `%APPDATA%\Autodesk\Revit\Addins\<version>\` (`User`) and `%PROGRAMDATA%\Autodesk\Revit\Addins\<version>\` (`Machine`).

## Search, filters, sorting and grouping

The top of the panel contains a search box and rows of chip buttons:

- **Search** filters files live by file name.
- **Scope** chips filter `All`, `User` and `Machine`.
- **Version** chips filter by Revit version. They show only versions installed on this computer (read from the Windows registry); a version whose Revit was removed keeps its chip while `.addin` files remain in its folders, so leftovers can still be found and cleaned up.
- **State** chips filter `All`, `Enabled` and `Disabled`.
- **Sorting** chips sort by `Name`, `Scope` or `Version`. Clicking the active field again flips the direction; the arrow button next to the chips flips it directly.
- **Grouping** chips group the list by `Scope` or `Version`.

Chips show how many files match; the search box narrows what they count. Search, filters, sorting and grouping are restored on the next launch. A filter never closes the open file: if its row disappears, the editor keeps the file, and the highlight returns when the row is visible again. The open file is always marked; clearing its checkbox closes the file. After a disk reload the selected file stays selected; if it is gone, the first visible file is selected.

## Rows

Each row has a toggle, the file name, a meta line (version, scope, type) and a vendor subtitle. Rows with problems carry a yellow warning badge next to the name.

The folder button opens Explorer with the file selected, including files inside `disabled`.

## Hover card

Hover over a row to see its card: full path, version, scope, entry types, vendor and a short list of entries. The card is a tooltip; moving the pointer away hides it.

## Enabling and disabling

The toggle moves the file between the version root and its `disabled` folder. Enabled files are loaded by Revit, disabled files are not; the change applies immediately to all entries in the file. If toggling fails, the checkbox rolls back and the reason appears under the row.

```text
%APPDATA%\Autodesk\Revit\Addins\<version>\
%PROGRAMDATA%\Autodesk\Revit\Addins\<version>\
```

## Refreshing the list

The refresh button (or [[Keyboard shortcuts|F5]], [[Keyboard shortcuts|Ctrl+R]]) re-reads the disk and shows a toast. Changes made in Explorer, another program or a second copy of the app are picked up automatically through a file-system watcher, so manual refresh is not needed. After a rescan the selected file stays selected by file identity; if it is gone, the first visible file is selected.

## Warnings

A yellow badge next to the name means the file has no entries, `Assembly` or `FullClassName` is empty, an entry type is unknown, or `AddInId` is duplicated in this file or another file of the same Revit version. Hover over the row to see the reasons. Duplicate `AddInId` values are also underlined in red in the markup editor, even when the other copy is in another file.

![Example of a file with a warning: the yellow badge next to the name and the required Assembly field error in the form](assets/conflict-warning-en.png)

## Machine files

Files under `%PROGRAMDATA%` belong to the `Machine` scope and need administrator rights. When the app runs without administrator rights, these files are read-only: toggling, deleting, renaming, moving and saving are disabled up front, and a banner above the list suggests restarting the app as administrator. Copying a `Machine` file into the `User` scope still works. See [[Safety restrictions]] for details.

## Creating a new manifest

The `+` button (or [[Keyboard shortcuts|Ctrl+N]]) creates an empty `.addin` file. In the dialog, enter the name (default "New manifest"), scope, Revit version and the disabled flag. Only installed versions are offered; the newest is selected by default. Empty names and invalid characters are rejected. The file starts as an empty manifest.

![New .addin file dialog: name, Scope, Revit version and Disabled flag](assets/new-file-dialog-en.png)

## Renaming

[[Keyboard shortcuts|F2]] (or "Rename" in the menu) starts inline renaming: [[Keyboard shortcuts|Enter]] saves, [[Keyboard shortcuts|Esc]] cancels, losing focus saves. The `.addin` extension is required; invalid names and existing files are rejected with a message in the row. The file stays in its folder, scope and state.

## Deleting and undo

The cross button on a row moves the file to the Windows Recycle Bin after confirmation, so Explorer can restore it. [[Keyboard shortcuts|Delete]] deletes the focused list's marked files or entries. Deletion is refused while Revit runs.

[[Keyboard shortcuts|Ctrl+Z]] undoes the last enable/disable move, deletion, copy or rename: a move returns the previous folder and state, a deletion writes the saved manifest back to its original path, a copy removes the created copy, a rename returns the old name. If a move or copy replaced an existing file, undo restores that file too.

## Multiple selection

Hover over a row to show its checkbox. Once one file is marked, checkboxes appear on all rows and the bottom bar shows "Selected: N" with "Disable/Enable", "Delete" and "Select all/Clear selection". [[Keyboard shortcuts|Ctrl]], [[Keyboard shortcuts|Shift]] and [[Keyboard shortcuts|Ctrl+A]] work. A plain click on a row marks only that row, even if the previous mark is scrolled out of view or hidden by a filter; clicking a checkbox adds to the selection. Bulk deletion asks for confirmation once.

## Context menu

Right-click a row for "Show in folder", "Rename", "Move to…", "Copy to…", "Enable/Disable", "Copy path", "Copy file name" and "Delete". Right-clicking an unselected row selects it first; right-clicking a selected row keeps the multiple selection. The empty list area offers "Refresh" and "New file". [[Keyboard shortcuts|Ctrl+E]] toggles the marked files and [[Keyboard shortcuts|Ctrl+O]] shows the selected file in Explorer.

## Moving and copying

"Move to…" and "Copy to…" open a dialog with version and scope (installed versions plus the file's own version, even if Revit is gone), the target path, "Enable after the operation" and warnings. Moving between versions does not check `Assembly` and `FullClassName` compatibility automatically; the dialog warns when the target version does not support `ManifestSettings`.

If the editor has unsaved changes, save, discard or cancel the operation before the dialog opens. If a file with the same name already exists in the target, a separate dialog asks whether to replace it; the old file goes to the Recycle Bin. Missing folders are created. If you lack rights for `Machine`, the dialog explains what to do. The folder where the file already lives cannot be selected. Both actions are undone with [[Keyboard shortcuts|Ctrl+Z]]; after copying, the source stays selected and a toast appears.

![Move file dialog: version and scope selection, target path, replacing an existing file and warnings](assets/move-dialog-en.png)

List shortcuts are on the [[Keyboard shortcuts]] page.

[[Manifest editor|Continue to Manifest editor →]]

[[Documentation|← Documentation index]]
