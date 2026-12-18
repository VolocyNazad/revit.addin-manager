# Wiki writing guide

This guide covers the user documentation sources under `wiki/`. The binding rules are in the
[wiki policy](../policies/wiki.md). This guide turns them into a checklist for the work.

## What belongs in the wiki

The wiki explains what a user does in Revit Addin Manager. Keep product internals out: project layout,
types, algorithms, release process and test instructions belong in `docs/`.

Write for a Revit user, not for a contributor. A page answers a task: install the application, find
or disable a plugin, edit a manifest entry, change the markup or settings, understand the safety
limits, or find logs.

## Page names and links

- One page per Markdown file. The file name without `.md` is the page name and the `[[...]]` link
  target. Renaming a page requires updating every link and the solution items in
  `Revit.AddinManager.slnx`.
- English pages live in the task folders under `wiki/`; Russian pages mirror them under `wiki/ru/`.
  Keep the folders and page names localized; keep a page and its counterpart in step in the same
  change.
- Use `[[Page]]` by default. Add `[[Page|Label]]` only when the sentence needs another grammatical
  form, a language name or a task phrase, such as `[[Installation|Install Revit Addin Manager]]`.
- Do not link to a heading with `#`. Obsidian resolves the heading text, while GitHub Wiki generates
  its own anchor slug, so the same link can miss the section after publishing. Link the page instead.
- Inside a Markdown table, escape the alias separator as `\|`.
- `wiki/Home.md` is the language selector. Every localized page and `wiki/Documentation.md` /
  `wiki/ru/Документация.md` declares `lang: en` or `lang: ru` in YAML front matter and links to its
  counterpart.
- Page names must remain unique across both languages.

## Terminology

Use the terms in [GLOSSARY.md](../../GLOSSARY.md). The user-facing terms that most often go wrong:

| Write | Do not write |
| --- | --- |
| plugin | add-in, addin (as a word), extension |
| manifest | config file, settings file |
| entry | row, item, record (inside a manifest) |
| scope | location, area |
| disabled file | off file, turned-off plugin |
| markup | raw view, source code |

The `.addin` extension, `AddInId` element and `Autodesk\Revit\Addins` folder keep their English
names. Interface field names stay English in both languages because they mirror manifest tags.
Keep the exact UI label when a page names a control; Russian pages use the Russian UI label.

## Text and layout

- One paragraph per line. Do not wrap prose by hand.
- Use a list for three or more homogeneous actions, options or steps.
- Use a table when several rows share the same attributes.
- Keep exact UI labels in quotes or bold: "Move to…", «Переместить в…».
- Prefer the active voice.
- Every page starts with a language switch line and ends with links to the next page or the
  documentation index.

## Images

- Store screenshots in `wiki/assets/` with an English and a Russian file when the interface is
  localized: `assets/main-window-en.png` and `assets/main-window-ru.png`.
- Name the file after the place it shows, in lowercase kebab-case: `move-dialog-ru.png`, not
  `image1.png`.
- Reference the image from the page by its path in the vault, `assets/<file>`, so Obsidian shows it.
  `Prepare-Wiki.ps1` replaces that path with the absolute URL on `main` in the published page; do not
  write the absolute URL in the source.
- Show only the window, pane or dialog the page explains. Keep user names, real project names and
  personal paths out of the image.
- When a change alters what an image shows, retake it in every language pair in the same change. A
  published page that shows an outdated control, label or layout is a defect.

## Before you finish

1. `pwsh ./scripts/Prepare-Wiki.ps1` checks unique page names, links, anchors and table pipes, then
   prepares the publication copy in `.wiki-publish/`. Remove that folder after checking when you do
   not publish.
2. `./scripts/Validate-Repository.ps1` checks solution items and repository links.
3. `./scripts/Update-Changelog.ps1 -Verify` when the change adds a fragment.
4. `git diff --check` for whitespace.
5. If the change alters an interface that a screenshot shows, retake the affected language pairs into
   `wiki/assets/` and link them as `assets/<file>`.
6. Open both language versions and compare their structure, not their words.
