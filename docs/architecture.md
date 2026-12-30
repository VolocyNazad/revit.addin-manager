# Architecture decisions

This document records stable architectural rules. Implementation details belong in code and tests.

## MVVM

- Views live in `Views/`, view models in `ViewModels/`; both mirror the UI zones with subfolders once a folder stops being readable (`Views/Dialogs/`, `ViewModels/Dialogs/`, and later List/Entries/Editor). Namespaces follow the folders, and resource files travel with their view model.
- Zone view models are independent. Shared state is exposed through services, not root-model forwarding.
- Zone selection and the file catalog cross zone boundaries through narrow contracts, not concrete neighbors: `IFileSelection`/`IEntrySelection` (single slots with change notifications) and `IAddinFileCatalog` (live rows plus rescan), exposed by the owning zones and resolved from the container; the list zone's catalog is the `FileCatalog` service. Selection flows one way, list → entries; zones never reference each other back.
- Code-behind contains view mechanics only. Prefer bindings, converters and Blend behaviors for state and reusable mechanics. Inline list rename is owned by `InlineRenameBehavior` through the `IInlineRenameRow` contract; `ListView` has no event handlers in code-behind.
- Filtering, sorting and grouping use one `ListCollectionView` over the source collection, owned by `FileListViewState` and driven by a `FileListQuery` snapshot; the zone builds the snapshot and keeps the chip labels/counters. Version chips are data-driven `FilterChipViewModel` collections built from the installed-version probe and `RevitVersionCatalog`, so the version list is not copied into XAML.
- The active chip is a style trigger on `IsActive`, not a per-button opacity binding; chip labels and counters are built by the zone, not hard-coded in XAML.
- View-model diagnostics are available through `ToString()`.

## Dependency injection

- `App.OnStartup` builds the host and delegates registration to `CompositionRoot.AddLauncherServices()`; `App` itself owns logging, the single-instance guard and window lifetime. There is no `StartupUri`.
- UI-independent contracts live in the owning project's `Abstractions/` tree and mirror implementation namespaces.
- Consumers depend on interfaces. Implementations are registered in DI; `new` for implementations is limited to composition and tests.
- Dependency-only types declare a primary constructor (`FileOperations(...)`, `UndoService(...)`); an explicit constructor is reserved for validation, computed or guarded defaults, overloads and `base(...)` calls. Source-generated constructors are not used, so the dependency graph stays visible in the type declaration.
- View and view-model registration is convention-based through `AddModule<TView>()`; `ViewModelLocator` resolves composed views from the container.
- Runtime views expose parameterless design-time constructors and `d:DataContext` over `Design*` stubs; design-time data lives in `AddinManager.Launcher.Design`, and every composed view with bindings carries it (see the development policy).
- Rows and option view models are created through DI factories because their data is runtime-specific.
- UI-specific contracts (dialogs, clipboard, folder opener, editor dirty state) live in the launcher's `Abstractions/Services` tree and may use Core types; Core stays WPF- and Windows-UI-free.
- Product-wide names and destinations (vendor, product directory, GitHub URLs, MSI and Setup asset names, mutex/event names) live in `ProductIdentity` in `AddinManager.Core.Abstractions`. The launcher references Core normally; the build pipeline and installer compile the same file by source link because they are separate build units. Each module composes its own file-system paths from those segments.
- Dialogs are transient and created through `IDialogService`; composition registers them with `AddDialog<TViewModel, TView>()` (transient view model and view plus a `Func<TView>` factory), and views use `DialogResultBehavior` and bindings instead of code-behind state.

## Color schemes and fonts

- `ThemeService` stores the theme mode (`System`/`Light`/`Dark`) in `theme.txt`; `IColorSchemeService` / `ColorSchemeService` stores the selected scheme identifier in `color-scheme.txt`, falling back to a legacy `theme.txt` that holds a known scheme id. A failed write keeps the in-memory choice.
- Each scheme in `ColorSchemeCatalog` has both a light and a dark palette assembled from core colors by one palette builder, so every scheme has the same token set and follows the selected theme mode. Display names are localized resources. `MainWindow` resolves `Current.Resolve(themeService.IsDark)`, applies the palette dictionary and re-applies it when the window reports a system theme change; previews are refreshed for the new mode. Consumers use `DynamicResource`; the palette dictionary is rebuilt as one whole dictionary on change.
- `AddinManager.Fonts` owns `IFontSettingsService` / `FontSettingsService` (interface and code font families persisted in `fonts.json`); `AddinManager.Fonts.Wpf` owns the installed font catalog and applies the `AppFontFamily` and `MonoFontFamily` resources. The font picker lists the installed fonts for the interface or code target. The system mode is read from the registry; missing or invalid settings fall back to Natural and the default fonts.

## Interface scale

- `AddinManager.Scaling` owns the UI-framework-agnostic `IAppScaleService` / `AppScaleService` (like `Localization` and `Theming`): it persists the chosen percentage (`scale.txt` in the resolved settings folder), and a missing, invalid or unwritable file falls back to 100 % or keeps the in-memory choice. The same project owns `IEditorScaleService` / `EditorScaleService` for the markup editor's own scale (`editor-scale.txt`, 75–200 %): both services share the one-number `PercentSettingFile` helper. Scale is a multiplier on top of Windows per-monitor DPI, so the system DPI is not disabled or replaced; applying it to WPF stays in the launcher.
- Scaling uses one frozen `ScaleTransform` resource (`AppScaleTransform`): the attached `WindowScaleBehavior` on `MainWindow` replaces it on change and updates the `WindowChrome` caption height; dialog roots, context menus and tooltips bind to it via `DynamicResource`. Separate visual trees (popups, dialogs) therefore follow the same live scale. Scale behaves like zoom: it changes the content inside the current window, not the window size the user chose. The same behavior handles `Ctrl + mouse wheel` in `PreviewMouseWheel` before a pane's scroll viewer sees it, except when the wheel source is inside an AvalonEdit `TextEditor`.
- The markup editor's scale is a separate multiplier on the `FontSize` AvalonEdit binds to `MarkupViewModel.EditorFontSize` (base 10 units at 100 %), so it composes with the window scale instead of replacing it. `AvalonEditMarkupBehavior` handles `Ctrl + mouse wheel` over the editor and steps the same presets as the percentage chip left of the find bar; `WindowScaleBehavior` skips sources inside a `TextEditor` so the wheel reaches the editor instead of scaling the window.
- Dialog `MinWidth`/`MaxWidth` live on the scaled root border rather than the window, so `SizeToContent` grows and shrinks with the scale instead of clamping the unscaled window.
- `WindowScaleBehavior` keeps the root's logical `Width`/`Height` equal to the client size divided by the scale on every `SizeChanged`, so live window resizing repaints the full area instead of leaving stale bands.

## Styles

- `AddinManager.Styling.Wpf` owns the reusable WPF visual layer: control styles in `Styles/` (`Buttons.xaml`, `Toggles.xaml`, `Inputs.xaml`, `Tooltips.xaml`, `Menus.xaml`, `Notifications.xaml`, `Windows.xaml`, `Icons.xaml`, `Lists.xaml`, `ScrollBars.xaml`), icon templates in `Resources/Icons.xaml` and the `PackIcon` control. Launcher `App.xaml` merges those dictionaries once by pack URI; views must not duplicate them. View-specific behavior goes into a small local `BasedOn` style (`OptionToggleStyle`, `OptionButtonStyle`), never into a full copy. Style dictionaries consume color scheme tokens (`Theming.Wpf`), `AppFontFamily`, `MonoFontFamily` (`Fonts.Wpf`) and `AppScaleTransform` via `DynamicResource`; they do not reference launcher types.
- `WarningCardStyle` in `AddinManager.Styling.Wpf/Styles/Notifications.xaml` is the only warning/error card geometry; views set only their local `Margin`/`Padding`/`CornerRadius`/`Visibility`. Colours come from the color scheme tokens (`ErrorBrush`, `WarningIconBrush`, `CaptionCloseHoverBrush`, `WarningBackgroundBrush`, `WarningBorderBrush`).

## Localization

- `LocalizationService` persists `System`, `Russian` or `English` and applies `CurrentUICulture` and `DefaultThreadCurrentUICulture`. The system choice resolves to `ru` for Russian Windows and `en` for every other system language; a failed write keeps the in-memory choice.
- UI strings come from `IStringLocalizer<T>` resources next to their owning types. Neutral resources are English; Russian resources are satellites.
- Language changes are live. View models refresh their displayed values; list rows are recreated when necessary.
- Manifest field and tag names remain English in both languages.

## Plugin list and file changes

- `FileCatalog` owns the scanned file rows: it scans every supported version, recreates rows through the factory, preserves bulk marks by identity and recalculates cross-file warnings. `ListViewModel` owns the selection, the view state and the row actions, and exposes `IAddinFileCatalog` to other zones. A file's identity is `AddinFileIdentity` (`FileName`, `Scope`, `Version`) in Core: selection restore, bulk marks, undo records and cross-file duplicate rules all use it instead of ad-hoc tuples or paths.
- `IAddinChangeWatcher` debounces file-system notifications and triggers a refresh. Refreshes preserve selection by file identity. A missing add-in folder at startup is not final: the watcher keeps retrying until the folder appears (fresh machine, Revit installed later).
- Installed Revit versions come from `IInstalledRevitVersions` (registry `HKLM\SOFTWARE\Autodesk\Revit`): version chips and the add-file/move-copy pickers offer only installed versions, and the probe is re-read on every list refresh so a Revit installed later shows up. The list still keeps a chip for a version that has no installation but still has `.addin` files (leftovers after an uninstall), so they can be filtered and cleaned up. When the probe finds nothing or fails to read the registry, every supported version is offered and the fallback is logged.
- Disk operations go through `IAddinStore`. Writes are atomic and keep a `.bak` copy where applicable. The `.addin` suffix/trim rule is one Core helper (`AddinFileNames.Normalize`), shared by the real store and test doubles. `Delete` delegates to `IFileRecycler` in the launcher (Windows Recycle Bin); the permanent-delete branch exists only for Core tests, while production composition always supplies a recycler. Undo is single-level and owned by `IUndoService`: enable/disable (single and bulk), deletion, copy, move and rename are undoable; the service keeps the last action and performs its store mutations, while `ListViewModel` only refreshes the list and restores selection.
- `Move`/`Copy` in `IAddinStore` create missing target folders, validate collisions and optionally replace the target via the recycler. `MoveCopyDialogViewModel` shows the version/scope choice and compatibility warnings; an existing target is confirmed by a separate dialog in `FileOperations`; `IEditorDirtyState` lets the list save or explicitly discard unsaved editor changes before moving. The same guard runs when the user selects another file: unsaved changes are saved, explicitly discarded or the switch is cancelled and the previous selection stays.
- File mutations are one `IFileOperations` service (`FileOperations`): it owns the confirmation/target dialogs, the `IAddinStore` mutations and the undo records, and returns a `FileOperationOutcome` (refresh, selection, reveal, banner error, toast). The list zone applies the outcome to the view and never touches the store for these commands.
- File-safety rules: deleting and replacing target files goes through `IFileRecycler` (Windows Recycle Bin); an overwritten target stays recoverable; undo is single-level and restores file content and replaced targets through `IAddinStore.Restore` (atomic write, blocked while Revit runs, never written straight from a view model); all disk mutations stay blocked while Revit runs.
- Machine-scope files (`%PROGRAMDATA%`) are read-only when the launcher runs without administrator rights: `IFileMutationPolicy` marks such rows, and delete, enable/disable, rename, move and every editor save are disabled up front instead of failing with an "access denied" after the attempt. The list shows a banner asking for a restart as administrator; copying a machine file into a user folder stays available. The check is scope plus elevation, not an ACL probe, so an administrator-modified folder ACL is not honoured.

## Editor

- `EditorView` exposes independent Form, Markup and Settings modes.
- The editor zone renders one shared header for every mode, including the combined entries+form and entries+markup modes: file name, meta line, unsaved badge, Save/Discard routed to the visible pane and that pane's error. Sub-panes do not repeat the header; `EditorViewModel` receives the pane state through `ISavablePane` and the file through `IFileSelection`.
- Layout, editor mode and split fractions are persisted through `IWindowSettings` (`WindowSettingsService`, `window-settings.json`) injected into the view models; `WindowSettingsBehavior` restores and saves window bounds and maximized state. Values are normalized and invalid files fall back to defaults; the view's code-behind only attaches the behavior.
- The Markup mode uses AvalonEdit and reparses text for diagnostics. Saves go through the same parser and atomic markup service as structured editing.
- AvalonEdit mechanics live in attached behaviors (`AvalonEditMarkupBehavior` for text/selection/diagnostic sync and the syntax palette, `AvalonEditSearchBehavior` for the find bar and its keyboard bindings); the view's code-behind only composes view and model.
- Markup diagnostic spans (empty required fields, unknown entry type, duplicate `AddInId` inside the file or across files of one version, the selected entry's block) come from the headless `MarkupDiagnostics` in Core (`MarkupSpan`); the view model only hands them to AvalonEdit rendering.
- The Markup mode's persistent find bar searches the whole file through the headless `TextSearchEngine` (`AddinManager.Core.Search`). `MarkupSearchViewModel` owns the query, options, match list and current position; the view only selects and highlights the matches and never changes the document or the save path.
- The Form mode edits one entry. The Settings mode edits file-level `ManifestSettings` and is available only for supported Revit versions.
- Entry creation and deletion are whole-manifest saves; cancelled dialogs leave the file unchanged.

## Revit process guard

- `IRevitProcessGuard` polls `Revit.exe`, reports changes in the set of running versions, and exposes `CheckNow()` for activation checks.
- Editing commands and disk writes are disabled or rejected while Revit is running. Read-only navigation remains available.
- Guard events may arrive off the UI thread; consumers marshal updates through `IUiDispatcher`.

## Manifest parser

- `IAddinManifestParser` maps XML to one model for all entry types and back.
- Parsing preserves the declaration, root child order (entries, settings and unknown nodes/comments may interleave), entry-level element order, comments, unknown nodes and unknown attributes on `RevitAddIns`, `AddIn` and `ManifestSettings`. Entries added after parsing are appended at the end; replaced entries keep their position.
- Unknown entry types are represented as `Unknown` and are not rejected solely for that reason.
- Structural validation is owned by one Core rule set, `AddinManifestValidator`, and shared by the parser consumers, the live diagnostics and the save path.

## Diagnostics

- Empty required values are an unfinished draft: they are warned about everywhere and block only the form's own save, so a new entry can still be created.
- Unknown entry types and duplicate `AddInId` values are warnings: the file stays readable and editable so the user can fix it. File rows, entry rows and the Markup editor report the same issues.
- Cross-file duplicates are scoped to a Revit version.

## Logging

- Serilog is configured once in `App.OnStartup`; application code uses `ILogger<T>`.
- Log lifecycle events, user-visible disk mutations and failures once. Use structured placeholders and keep benign probes silent.

## Updates

- `UpdateService` wraps `IUpdateChecker` with a 15-second timeout and an overlap guard; `UpdateResultEvaluator` classifies the result for manual and startup checks and accepts only trusted HTTPS release-page and Setup-asset URLs of this repository. Startup checks stay silent unless a trusted update is available; manual checks report up-to-date, busy and error outcomes as toasts.
- An in-app update downloads `RevitAddinManager-Setup-<version>.exe` into `%LOCALAPPDATA%\Volocy\Revit.AddinManager\updates\<version>\`, verifies Authenticode through `IUpdatePackageVerifier` (staged as `.partial` until verification succeeds), asks the user to confirm the restart, starts the downloaded setup with `--silent --launch --log ...` and shuts the launcher down through `IApplicationLifetime`. Without a trusted setup asset the launcher opens the trusted release page instead.
- The temporary `ALLOW_UNSIGNED_UPDATES` build switch allows an unsigned downloaded setup after confirmation until the release pipeline signs the artifacts; strict verification remains the default.

## Installer and release

- `installer/Revit.AddinManager.Installer` builds one per-machine WixSharp MSI for the launcher
  with an Apache 2.0 license agreement page and Start Menu and Desktop shortcuts; only runtime
  files are installed (symbols and XML documentation are filtered out). `UpgradeCode` stays
  stable, while `ProductCode` is derived from the full SemVer string and same-version upgrades
  are allowed so preview builds replace each other; the MSI `ProductVersion` is the numeric
  `MAJOR.MINOR.PATCH` part.
- `installer/Revit.AddinManager.Setup` is the WPF setup bootstrapper embedding that MSI. It
  requests elevation once, mirrors the saved language/theme/color scheme/fonts/scale, offers
  shortcut choices, closes running launcher copies, runs `msiexec` silently and can launch the
  installed app; command-line switches support silent and managed deployment.
- `build/` resolves GitVersion, builds the launcher without symbol/documentation files, packs
  the MSI and setup executable and publishes both release assets. The pipeline mode is an
  explicit first argument (`compile` default, `pack`, `publish`, `version`); an unknown mode
  fails instead of silently compiling. Local and pre-release versions carry the `preview.N`
  label in asset names while the release publish workflow still requires a stable tag.
- A release is described by its `CHANGELOG.md` version section: the tagged commit carries that
  section with an empty `Unreleased`, and the pipeline publishes it, plus a link to the full
  changelog, as the GitHub release notes.
- Installer and build areas keep their own solutions and package configuration.
