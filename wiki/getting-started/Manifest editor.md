---
lang: en
---

> [[Documentation|Documentation index]] · Language: **English** · [[Редактор манифеста|Русский]]

Select a file in the list to edit it here. The editor bar has four modes: **Entries** (`Alt+1`), **Form** (`Alt+2`), **Markup** (`Alt+3`) and **Settings** (`Alt+4`). Two combined views, **Entries and form** and **Entries and markup**, sit next to them; they are mouse-only.

All modes share one header: file name, meta line, the "unsaved" badge, "Discard (Esc)", "Save (Ctrl+S)" and the error of the visible pane. The "unsaved" badge disappears when the fields match the saved file. Drag the divider between panes to resize them; the border between the list and editor can also be dragged or changed with the layout buttons (`Ctrl+1`, `Ctrl+2`, `Ctrl+3`). The layout, editor mode, splitter positions, window size and maximized state are restored on the next launch.

## Entries

The list shows every `<AddIn>` entry with its name, type, vendor and `AddInId`. Hover over an entry to see the full card. Search filters live by name, type, vendor, `AddInId`, `Assembly` and `FullClassName`.

Hover over a row to show its checkbox. Delete one entry with its cross, or mark several entries and use "Selected: N" at the bottom — one confirmation and one write for the whole group. The entry you are editing stays selected after a reload, restored by `AddInId`.

The `+` button at the bottom (or `Insert` / `Ctrl+Shift+N`) opens the type dialog. Pick `Application`, `DBApplication` or `Command`; Revit Addin Manager creates a new `AddInId` and the title "New entry" (`Name` for Application/DBApplication, `Text` for Command), writes the entry to the file right away and opens it in the form. Fill the required fields and save the form separately.

Right-click an entry to copy `AddInId` or `FullClassName`, or to delete the marked entries. Right-click the empty area to add an entry. `Delete` and `Ctrl+A` work as in the file list.

![Add entry dialog: choosing Type — Application, DBApplication or Command](assets/add-entry-dialog-en.png)

## Form

The form edits the selected entry field by field: `Type` (read-only), `Name`/`Text`, `Description`, `LongDescription`, `Assembly`, `AddInId` (with the "Generate" button), `FullClassName`, `AvailabilityClassName`, `VendorId`, `VendorDescription`, `VisibilityMode`, `Discipline` and image paths. Only fields valid for the entry type are shown; the rest are hidden.

`Assembly`, `AddInId` and `FullClassName` are required. `AddInId` must be a valid GUID and must not repeat in files of the same Revit version. Empty values and a bad GUID appear under the field and block saving until fixed; other errors appear in the banner above the pane.

## Markup

The markup editor shows the whole file as XML, with line numbers, highlighting, undo and redo, and a find bar. `Ctrl+F` focuses the search box and puts the selected text into it. `Enter`/`Shift+Enter` in the field and `F3`/`Shift+F3` move between matches; `Esc` clears the search. Chips switch match case, whole words and regular expressions. The counter shows the current match and total, or "no matches"/"invalid pattern". Every match is highlighted; the current one is stronger.

Invalid XML blocks saving right away. Empty required fields and duplicate `AddInId` values are underlined in red as you type — these are warnings and do not block saving raw text. Search still works while Revit is running and editing is locked.

The `Aa 100%` button left of the search bar changes the editor text scale (not the interface scale). Presets go from `75%` to `200%`; `Ctrl` + mouse wheel over the code steps through them without scrolling the text. The choice is saved between launches.

![Markup editor searching for Assembly: matches are highlighted, the current one is stronger](assets/markup-search-en.png)

## Settings

This mode edits the file-level `ManifestSettings` block: `UseRevitContext` with chips "Unset"/"Yes"/"No" and `ContextName`. If you clear both fields, the block is removed from the file instead of leaving an empty tag.

`ManifestSettings` is supported in Revit 2026 and newer. On older versions the pane is read-only.

![Settings mode: the ManifestSettings block with UseRevitContext and ContextName fields](assets/settings-en.png)

## Saving and switching files

Saving is atomic and keeps a `.bak` backup next to the manifest. `Ctrl+S` saves the visible pane with the same checks as its button. `Esc` discards edits in the visible pane while focus is inside it; in Markup mode, "Discard (Esc)" restores the last saved text. Deleting entries asks for confirmation; a new entry is written to the file as soon as you choose its `Type`.

If you select another file while the visible pane has unsaved changes, Revit Addin Manager asks whether to save them, discard them or cancel the switch. Cancelling keeps the previous file selected.

[[Keyboard shortcuts|Continue to Keyboard shortcuts →]]

[[Documentation|← Documentation index]]
