---
lang: en
---

> [[Documentation|Documentation index]] · Language: **English** · [[Редактор манифеста|Русский]]

Select a file in the list to edit it here. The title bar has layout buttons: list only ([[Keyboard shortcuts|Ctrl+1]]), split list and editor ([[Keyboard shortcuts|Ctrl+2]]) and editor only ([[Keyboard shortcuts|Ctrl+3]]); the border between the list and editor can also be dragged. The editor bar has four modes: **Entries** ([[Keyboard shortcuts|Alt+1]]), **Form** ([[Keyboard shortcuts|Alt+2]]), **Markup** ([[Keyboard shortcuts|Alt+3]]) and **Settings** ([[Keyboard shortcuts|Alt+4]]). Two combined views, **Entries and form** and **Entries and markup**, sit next to them; they are mouse-only.

All modes share one header: file name, meta line, the "unsaved" badge, "Discard ([[Keyboard shortcuts|Esc]])", "Save ([[Keyboard shortcuts|Ctrl+S]])" and the error of the visible pane. The "unsaved" badge disappears when the fields match the saved file. Combined views share one header instead of repeating it in each pane, and Save and Discard apply to the visible pane. Drag the divider between the entries and form/markup panes to resize them. The layout, editor mode, splitter positions, window size and maximized state are restored on the next launch. Field labels always use the English tag names in both UI languages.

## Entries

The list shows every `<AddIn>` entry with its name, type, vendor and `AddInId`. Hover over an entry to see the full card. The list itself is not editable in place: selecting a row feeds the Form. The search box in the footer next to the add button filters entries live by display name, type, vendor, `AddInId`, `Assembly` and `FullClassName`.

Hover over a row to show its checkbox. Delete one entry with its cross, or mark several entries and use "Selected: N" at the bottom — one confirmation and one write for the whole group. Deletion is refused while Revit runs. [[Keyboard shortcuts|Delete]] and [[Keyboard shortcuts|Ctrl+A]] act on the focused list. The entry you are editing stays selected after a reload, restored by `AddInId`.

The `+` button at the bottom (or [[Keyboard shortcuts|Insert]] / [[Keyboard shortcuts|Ctrl+Shift+N]]) opens the type dialog. Pick `Application`, `DBApplication` or `Command`; Revit Addin Manager creates a new `AddInId` and the default title "New entry" (`Name` for Application/DBApplication, `Text` for Command), writes the entry to the file right away as a separate change and opens it in the form. All other fields start empty; fill the required fields and save the form separately — saving is blocked until `Assembly` and `FullClassName` are set.

Right-click an entry to copy `AddInId` or `FullClassName` of the marked rows, or to delete the marked entries. Right-click the empty area to add an entry.

![Add entry dialog: choosing Type — Application, DBApplication or Command](assets/add-entry-dialog-en.png)

## Form

The form edits the selected entry field by field: `Type` (read-only), `Name`/`Text`, `Description`, `LongDescription`, `Assembly`, `AddInId` (with the "Generate" button), `FullClassName`, `AvailabilityClassName`, `VendorId`, `VendorDescription`, `VisibilityMode`, `Discipline` and image paths (`LargeImage`, `SmallImage`, `ToolTipImage`). Only fields valid for the entry type are shown; the rest are hidden, not disabled. The "Generate" button creates a new `AddInId`.

`Assembly`, `AddInId` and `FullClassName` are required. `AddInId` must be a valid GUID and must not repeat in files of the same Revit version. Empty values and a bad GUID appear under the field and block saving until fixed; other failures appear in the banner above the pane and the form keeps the edits. Saving validates the GUID and the whole file, writes atomically with a `.bak` backup, and refreshes the list, entries and markup views.

![Form validation: the missing required Assembly field is shown under the field and blocks saving](assets/conflict-warning-en.png)

## Markup

The markup editor shows the whole file as XML, with line numbers, syntax highlighting that follows the selected color scheme, undo and redo, and a persistent find bar. [[Keyboard shortcuts|Ctrl+F]] focuses the search box and puts the selected text into it. [[Keyboard shortcuts|Enter]] and [[Keyboard shortcuts|Shift+Enter]] in the field, or [[Keyboard shortcuts|F3]] and [[Keyboard shortcuts|Shift+F3]], move between matches; [[Keyboard shortcuts|Esc]] clears the search. Chips switch match case, whole words and regular expressions. The counter shows the current match and total, or "no matches"/"invalid pattern". Every match is highlighted; the current one is stronger.

Invalid XML blocks saving right away. Empty required fields and duplicate `AddInId` values are underlined in red as you type — these are warnings and do not block saving raw text. Duplicate `AddInId` values are underlined even when the other copy is in another file of the same Revit version. Search still works while Revit is running and editing is locked.

The `Aa 100%` button left of the search bar changes the editor text scale (not the interface scale). Presets are `75%`, `80%`, `90%`, `100%` and 10 % steps up to `200%`; [[Keyboard shortcuts|Ctrl + mouse wheel]] over the code steps through them without scrolling the text. The choice is saved between launches.

![Markup editor searching for Assembly: matches are highlighted, the current one is stronger](assets/markup-search-en.png)

## Settings

This mode edits the file-level `ManifestSettings` block: `UseRevitContext` with chips "Unset"/"Yes"/"No" and `ContextName`. If you clear both fields, the block is removed from the file instead of leaving an empty tag.

`ManifestSettings` is supported in Revit 2026 and newer. On older versions the pane explains that the block is unsupported and disables saving instead of writing something old Revit versions might not understand.

![Settings mode: the ManifestSettings block with UseRevitContext and ContextName fields](assets/settings-en.png)

## Saving, discarding and switching files

Saving is atomic: it writes a temporary file and keeps a `.bak` backup next to the manifest. Comments, unknown tags and attributes, and the order of entries are preserved; new entries are appended at the end (see [[Safety restrictions]]). Saving is refused while Revit runs.

[[Keyboard shortcuts|Ctrl+S]] saves the visible pane with the same checks as its button; the button is inactive when the pane cannot save or editing is locked. [[Keyboard shortcuts|Esc]] discards edits in the visible pane while focus is inside it; in Markup mode, "Discard ([[Keyboard shortcuts|Esc]])" restores the last saved text. Deleting entries asks for confirmation; a new entry is written to the file as soon as you choose its `Type`. Failed saves show the error in the pane and keep the edits.

If you select another file while the visible pane has unsaved changes, Revit Addin Manager asks whether to save them, discard them or cancel the switch. Cancelling keeps the previous file selected. The same save/discard/cancel prompt appears before moving or copying a file with unsaved editor changes (see [[Plugin list]]).

[[Keyboard shortcuts|Continue to Keyboard shortcuts →]]

[[Documentation|← Documentation index]]
