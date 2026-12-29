---
lang: en
---

> [[Documentation|Documentation index]] · Language: **English** · [[Ограничения безопасности|Русский]]

## While Revit is running

If any `Revit.exe` is running, a warning appears at the top of the window with the running versions (for example, `2024, 2025`). Changes to `.addin` files will apply after Revit restarts. Dismiss it with the cross if it gets in the way; it comes back on the next Revit session.

![Revit running warning: version 2025 and a reminder to restart Revit after changes](assets/revit-running-en.png)

While Revit is running, the app blocks toggling, creating, deleting, renaming, moving, copying and saving files, including bulk actions and edits in the form, markup and settings. Search, filters, list refresh, selection and appearance settings still work because they write nothing to disk.

After Revit closes, changes are allowed again. Restart Revit to load the updated manifests.

## What saving preserves

Saving keeps comments, unknown tags and attributes, and the order of entries. New entries are appended at the end of the file.

## Machine scope

Files under `%PROGRAMDATA%` belong to the `Machine` scope and need administrator rights. When the app runs normally, these files are read-only: you cannot toggle, delete, rename, move or save them, and a hint above the list suggests restarting as administrator. Copying a `Machine` file into the `User` scope still works.

[[Appearance and language|Continue to Appearance and language →]]

[[Documentation|← Documentation index]]
