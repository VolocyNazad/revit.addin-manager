---
lang: en
---

> [[Documentation|Documentation index]] · Language: **English** · [[Список плагинов|Русский]]

Each row is one `.addin` file. Select a row to open the file in the [[Manifest editor|editor]].

## Search, filters and sorting

- Search by file name.
- Filter by scope (`All`, `User`, `Machine`), Revit version and state (`All`, `Enabled`, `Disabled`).
- Sort by `Name`, `Scope` or `Version`. Click the active field again to flip the direction, or use the arrow button.
- Group by `Scope` or `Version`.

Chips show how many files match; the search box narrows what they count. Version chips show Revit versions installed on this PC; a removed version keeps its chip while `.addin` files remain in its folders. Search, filters, sorting and grouping are restored on the next launch.

A filter never closes the open file: if its row disappears, the editor keeps the file, and the highlight returns when the row is visible again. The open file is always marked; clearing its checkbox closes the file. After a disk reload the selected file stays selected; if it is gone, the first visible file is selected.

## Hover card and refresh

Hover over a row to see its card: full path, version, scope, entry types, vendor and a short list of entries. The refresh button reloads the disk and shows a toast. Changes made in Explorer are picked up automatically.

The toggle moves the file between the version root and its `disabled` folder. Enabled files are loaded by Revit, disabled files are not. The change applies immediately to all entries in the file. If toggling fails, the checkbox rolls back and the reason appears under the row.

```text
%APPDATA%\Autodesk\Revit\Addins\<version>\
%PROGRAMDATA%\Autodesk\Revit\Addins\<version>\
```

## Warnings

A yellow badge next to the name means the file has no entries, `Assembly` or `FullClassName` is empty, an entry type is unknown, or `AddInId` is duplicated in this file or another file of the same Revit version. Hover over the row to see the reasons. Duplicate `AddInId` values are also underlined in red in the markup editor, even when the other copy is in another file.

![Example of a file with a warning: the yellow badge next to the name and the required Assembly field error in the form](assets/conflict-warning-en.png)

## New file, delete and undo

The `+` button creates an empty `.addin` file. In the dialog, enter the name (default "New manifest"), scope, Revit version and the disabled flag. Only installed versions are offered; the newest is selected by default. Empty names and invalid characters are rejected.

![New .addin file dialog: name, Scope, Revit version and Disabled flag](assets/new-file-dialog-en.png)

The cross button moves the file to the Windows Recycle Bin after confirmation. The folder button opens Explorer with the file selected, including files inside `disabled`.

`F2` (or "Rename" in the menu) starts inline renaming: `Enter` saves, `Esc` cancels, losing focus saves. The `.addin` extension is required; invalid names and existing files are rejected with a message in the row. The file stays in its folder, scope and state.

`Ctrl+Z` undoes the last enable/disable move, deletion, copy or rename: a move returns the previous folder and state, a deletion writes the saved manifest back, a copy removes the created copy, a rename returns the old name. If a move or copy replaced an existing file, undo restores that file too.

## Multiple selection

Hover over a row to show its checkbox. Once one file is marked, checkboxes appear on all rows and the bottom bar shows "Selected: N" with "Disable/Enable", "Delete" and "Select all/Clear selection". `Ctrl`, `Shift` and `Ctrl+A` work. A plain click on a row marks only that row, even if the previous mark is scrolled out of view or hidden by a filter; clicking a checkbox adds to the selection. Bulk deletion asks for confirmation once.

## Context menu

Right-click a row for "Show in folder", "Rename", "Move to…", "Copy to…", "Enable/Disable", "Copy path", "Copy file name" and "Delete". Right-clicking an unselected row selects it first; right-clicking a selected row keeps the multiple selection. The empty list area offers "Refresh" and "New file".

## Moving and copying

"Move to…" and "Copy to…" open a dialog with version and scope (installed versions plus the file's own version, even if Revit is gone), the target path, "Enable after the operation" and warnings. Moving between versions does not check `Assembly` and `FullClassName` compatibility automatically; the dialog warns when the target version does not support `ManifestSettings`.

If the editor has unsaved changes, save, discard or cancel the operation before the dialog opens. An existing file in the target is replaced only after checking "Replace the existing target file" and goes to the Recycle Bin. Missing folders are created. If you lack rights for `Machine`, the dialog explains what to do. The folder where the file already lives cannot be selected. Both actions are undone with `Ctrl+Z`; after copying, the source stays selected and a toast appears.

![Move file dialog: version and scope selection, target path, replacing an existing file and warnings](assets/move-dialog-en.png)

List shortcuts are on the [[Keyboard shortcuts]] page.

[[Manifest editor|Continue to Manifest editor →]]

[[Documentation|← Documentation index]]
