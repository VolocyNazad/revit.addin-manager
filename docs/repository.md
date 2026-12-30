# Repository guide

Paths in this document are relative to the repository root.
Read and follow the [development policy](policies/development.md) alongside this guide.

## About the project

Revit.AddinManager is a pre-launch manager for Autodesk Revit `.addin` manifests (Revit 2021–2027):
browse every installed plugin across versions and scopes, toggle `.addin` files
on/off, and edit their manifests — all before Revit starts.
Detailed behavior is defined in [FEATURES.md](FEATURES.md).

## Solution and structure

- `Revit.AddinManager.slnx` — solution (`src/` + `tests/`; `sandbox/`, `installer/` and
  `build/` each keep their own solution)
- `src/` — projects (`AddinManager.Core`: manifest parsing, disk scanning, the headless text-search engine and Revit process guard, UI-framework-agnostic, plus `Abstractions/ProductIdentity` with the vendor, product, GitHub, MSI and synchronization names shared by the launcher, build pipeline and installer via source link; `AddinManager.Localization`: interface language choice (`System`/`Russian`/`English`) persistence and culture application, UI-framework-agnostic; `AddinManager.Scaling`: interface and markup editor scale ranges and persistence, UI-framework-agnostic; `AddinManager.Theming`: theme mode and color scheme catalog/choice persistence, UI-framework-agnostic; `AddinManager.Theming.Wpf`: WPF palette dictionary construction and the color scheme switcher; `AddinManager.Fonts`: interface and code font choice persistence, UI-framework-agnostic; `AddinManager.Fonts.Wpf`: installed font catalog and WPF font resource applier; `AddinManager.Styling.Wpf`: WPF control styles, icon templates and the `PackIcon` primitive; `AddinManager.Launcher`: WPF shell on the built-in Fluent theme, including the Markup editor and its find bar)
- `tests/` — headless tests (`*.Tests`); `tests/Shared/` holds the helpers linked into the
  test projects that need them (`TestCulture` pinning both UI cultures, `TestLocalization`,
  the structured `RecordingLogger`, `TempDirectorySet`, `TestManifestXml`), so a helper has
  one source
- `benchmark/` — separate local solution (`Revit.AddinManager.Benchmark.slnx`) with its own
  `Directory.Packages.props` and the BenchmarkDotNet project (`Revit.AddinManager.Benchmark`)
  that references the product projects directly to measure hot paths; not part of the root
  solution or CI
- `installer/` — separate solution (`Revit.AddinManager.Installer.slnx`) with the
  WixSharp MSI generator and the WPF setup bootstrapper: builds one per-machine MSI and the
  `RevitAddinManager-Setup-<version>.exe` wrapper that embeds the MSI
- `build/` — separate solution (`Revit.AddinManager.Build.slnx`) with the ModularPipelines
  release pipeline (compile the launcher, pack the MSI and setup bootstrapper, publish the
  GitHub release)
- `docs/` — contributor documentation and policies
- `wiki/` — user documentation published to GitHub Wiki; open this folder as an Obsidian vault
  (`Home.md` is the entry point)
- `scripts/` — maintenance scripts (`Validate-Repository.ps1` checks the repository policy,
  `Prepare-Wiki.ps1` validates the Obsidian wiki sources and prepares the publication copy,
  `Invoke-HeadlessTests.ps1` runs the headless test executables, `Update-Changelog.ps1` verifies and
  composes changelog fragments, `Verify-Release.ps1` checks the changelog structure and the release
  tag, `Clear-BuildOutput.ps1` removes `bin`/`obj` directories without touching sources)
- `.github/` — CI workflows, Dependabot and the pull request template
- `changelog.d/` — one fragment per user-visible change, grouped by Keep a Changelog category; the
  release section is composed from it (see the [changelog policy](policies/changelog.md))
- `sandbox/` — a separate solution (`AddinManager.Sandbox.slnx`) with the markup playground
  (`AddinManager.Playground`: inserts a XAML fragment and previews it live through `XamlReader`);
  it is not part of the main build, but CI compiles it so the playground cannot rot
- `Abstractions/` inside every project in `src/` — interfaces mirroring the implementation layout
  (see the [development policy](policies/development.md))

## Technology stack

- .NET 11 (`net11.0` libraries; WPF launcher on `net11.0-windows`)
- `Microsoft.Extensions.*` (DependencyInjection, Hosting, Localization, Logging.Abstractions) for composition
- `CommunityToolkit.Mvvm` for view models (`MainViewModel`: layout, color scheme and theme mode switching, font selection, language switching, toasts, update check and Revit-guard commands)
- `Microsoft.Xaml.Behaviors.Wpf` for view mechanics shared across views (window drag, dialog-result mirroring)
- `VolocyNazad.Wpf.DependencyPropertyGenerator` for the dependency properties of the launcher's Markup
  editor behaviors and `DialogResultBehavior`, and `PackIcon` in `AddinManager.Styling.Wpf`: the
  registration, the CLR wrapper or the `Get`/`Set` accessors, the XML documentation and the change
  callback wiring are generated from `[GenerateDependencyProperty<T>]` and
  `[GenerateAttachedDependencyProperty<T>]`; both WPF projects reference the package
- Serilog (`Serilog.Extensions.Hosting`, `Serilog.Sinks.File`) for structured logging to size- and
  day-rolled files under `%LOCALAPPDATA%\Volocy\Revit.AddinManager\logs\`, retaining at most
  14 files of up to 20 MB each
- AvalonEdit for the Markup zone's raw-XML editor (line numbers, undo/redo, XML syntax
  highlighting)
- Windows Recycle Bin deletion via the framework `Microsoft.VisualBasic.FileIO` API (no NuGet
  package)
- Tests: **xunit.v3** in-process runner (test projects are `OutputType: Exe` executables, run
  through `scripts/Invoke-HeadlessTests.ps1`)
- Benchmarks: **BenchmarkDotNet** in `benchmark/Revit.AddinManager.Benchmark` (its own
  `benchmark/Directory.Packages.props`, pinned to the .NET 11-capable 0.16 preview line), run
  locally in Release with `--filter`; results and `BenchmarkDotNet.Artifacts/` are not committed
- `SonarAnalyzer.CSharp` wired globally; Central Package Management via `Directory.Packages.props`
  (`benchmark/`, `installer/` and `build/` manage their own package versions separately)
- `GenerateDocumentationFile` with `CS1591` as error (tests exempt)
- Installer: **WixSharp** (`WixSharp.Core`/`WixSharp.Msi.Core`, `WixToolset.UI.wixext`)
  over the WiX 6 toolset (`dotnet tool install --global wix`); one MSI per product version, wrapped
  by a WPF setup bootstrapper (`CommunityToolkit.Mvvm`, `Microsoft.Extensions.DependencyInjection`)
  that source-links the launcher's theming, fonts, settings locator and control styles, follows
  the saved language/palette/theme/font/scale, and calls `msiexec` silently
- Release pipeline: **ModularPipelines** (+`ModularPipelines.DotNet/Git`, `Shouldly`);
  details in `build/README.md`

## Running locally

`src/AddinManager.Launcher/Properties/launchSettings.json` holds two launch profiles. `Development`
sets `DOTNET_ENVIRONMENT=Development` and writes the log at Debug; `Production` writes it at
Information. Pick the profile in Visual Studio, or run it from the command line:

```powershell
dotnet run --project src/AddinManager.Launcher --launch-profile Development
```

An executable started by double-click has no environment: a Debug build logs at Debug, a Release
build at Information.

## Documentation layout

- `AGENTS.md` routes a change to the documents it must read.
- `docs/policies/README.md` is the policy index: what each policy owns and what checks it.
- `docs/policies/development.md` is the entry point; the other policies own one subject each.
- `docs/repository.md` describes the project, repository structure, and technology stack.
- `docs/FEATURES.md` describes the implemented user-facing features and current scope.
- `docs/wiki/README.md` is the wiki writing guide: page names, links, images and the finishing checklist.
- `wiki/Home.md` is the entry point for user documentation: the language selector for
  `wiki/English.md` and `wiki/ru/Русский.md`. Wiki pages use Obsidian-compatible links and are
  published to GitHub Wiki by `.github/workflows/publish-wiki.yml`.
- `wiki/getting-started/` (and `wiki/ru/Начало работы/`) contains installation, the plugin list and
  the manifest editor.
- `wiki/reference/` (and `wiki/ru/Справочник/`) contains keyboard shortcuts, safety restrictions,
  appearance and diagnostics pages.
- `wiki/assets/` contains wiki screenshots, with an English and a Russian file when the interface is
  localized. Pages link them as `assets/<file>`, and `scripts/Prepare-Wiki.ps1` writes the absolute
  URL into the published page; the [wiki policy](policies/wiki.md) defines the names and the rule
  to retake them when the interface changes.
- `docs/architecture.md` records the fundamental decisions (MVVM, DI, color schemes and fonts, parser).
- `GLOSSARY.md` fixes the shared product vocabulary.
- `TODO.md` lists agreed future work.
- `changelog.d/<category>/<slug>.md` holds one changelog fragment per user-visible change; the
  pending fragments are verified by `scripts/Update-Changelog.ps1 -Verify`.

Local Obsidian settings under `wiki/.obsidian/` are ignored; keep shared content and navigation in
Markdown.

The root solution exposes contributor documentation under `docs`, user documentation under `wiki`
and maintenance files under matching subfolders, preserving their directory hierarchy. When adding
documentation files, add them as solution items; solution folders do not automatically include new
files.

The root `global.json` selects stable .NET SDK 11.0 (minimum `11.0.100`, `rollForward: latestFeature`).
See the [SDK selection policy](policies/build.md#sdk-selection).

## Solution items

The root solution exposes repository-level documents and configuration under `solutionItems`, GitHub files and maintenance scripts in matching subfolders, contributor documentation under `docs/`, and user documentation under `wiki/`. The list is explicit, not a filesystem glob; keep links up to date when files change. See the [solution items policy](policies/repository-maintenance.md#solution-items).

## Repository validation

`scripts/Validate-Repository.ps1` enforces the required repository documents, the navigation links
between them, every relative Markdown link and its anchor, complete and valid Solution Items,
workflow actions pinned to a full version tag, no tracked `bin`/`obj` content, valid UTF-8 in tracked
text files, and neutral/Russian resource-key parity. `scripts/Prepare-Wiki.ps1` validates the
Obsidian wiki sources under `wiki/` (unique page names, `[[...]]` links, image paths and table
escapes). The `.github/workflows/repository-policy.yml` workflow runs both together with
`scripts/Update-Changelog.ps1 -Verify` and `scripts/Verify-Release.ps1` for pushes to `main` and `dev`
and for pull requests. See the
[repository maintenance policy](policies/repository-maintenance.md#repository-validation).

## Formatting

The root `.editorconfig` defines the portable formatting baseline. See the
[repository maintenance policy](policies/repository-maintenance.md#formatting-baseline).

## Testing

Headless test projects (`*.Tests`) are xUnit v3 in-process runner executables. CI builds the
solution and runs them through `scripts/Invoke-HeadlessTests.ps1`, which writes a TRX report and
fails on a run without tests. See the [testing policy](policies/testing.md#test-infrastructure).

## Continuous integration

The CI workflow builds Debug and Release on push to `main` and `dev` and on pull requests with
`-warnaserror`, so compiler/analyzer warnings fail the build, then runs the headless tests through
the repository script. It also builds the release pipeline, the installer solution (MSI generator,
WPF setup bootstrapper and setup tests), runs the installer tests in Release and builds the sandbox
solution. A `CI gate` job aggregates those jobs and is the required check: a pull
request that only touches `docs/`, `wiki/`, `changelog.d/` or Markdown files skips the Windows jobs,
since it cannot change the compiled product. The repository-policy workflow validates the documents,
wiki sources, links, Solution Items, action pins, tracked generated files, encoding and resource-key
parity, verifies the pending changelog fragments and checks the `CHANGELOG.md` structure. Dependabot opens grouped weekly
updates against `dev`; CodeQL (`build-mode: none`) and dependency review report findings but are not
required checks. The publish-release workflow (manual dispatch) verifies the stable tag, the changelog
and that `HEAD` is an ancestor of `main`, then delegates the whole release to the `build/` pipeline.

## Wiki publication

`.github/workflows/publish-wiki.yml` publishes `wiki/` to the repository's GitHub Wiki after changes
reach `main` - through a release, a main-based `chore` branch for immediate documentation
publication, or a back-merge - or on manual dispatch from `main`. It runs `scripts/Prepare-Wiki.ps1`, which validates
the Obsidian links and images, copies `wiki/` to `.wiki-publish/`, converts `[[Label|Target]]` links
to GitHub Wiki's order and replaces `assets/<file>` paths with absolute URLs on `main`. The
`Andrew-Chen-Wang/github-wiki-action` action then mirrors `.wiki-publish/` to the `.wiki.git`
repository, committing only when content changes.

The workflow needs the job permission `contents: write` so the default `github.token` can push to
the wiki repository; no personal access token is required for this repository. One-time setup:
enable Wiki in repository settings and save an initial page in the GitHub interface so the
`.wiki.git` repository exists.

Edit the pages under `wiki/` rather than the generated GitHub Wiki pages, and open `wiki/` as an
Obsidian vault when editing locally. Commit and push the workflow and sources, then run **Publish
wiki** from Actions for the initial publication. If cloning fails, check the initial page creation
and the job's `contents: write` permission. The [wiki writing guide](wiki/README.md) is the checklist
for page conventions, links and screenshots.

## Versioning and release tags

GitVersion in Continuous Delivery mode with patch increments. Stable releases are tagged
manually; binaries and installers use the corresponding version. The release flow is:
tag the commit (`v1.4.0`), push the commit and tag, run the `Publish release` workflow —
GitVersion resolves the version from the tag, the pipeline builds the launcher with
`-p:Version`, packs `RevitAddinManager-<version>.msi` and the embedding
`RevitAddinManager-Setup-<version>.exe`, and publishes both as release assets (see
`build/README.md`). Local and pre-release builds use the `preview.N` label in asset names; the
publish workflow still requires a stable tag. The tagged commit must already contain the
release section in `CHANGELOG.md` with an empty `Unreleased` section above it; the
release section is composed from the `changelog.d/` fragments with
`./scripts/Update-Changelog.ps1` and mirrors the changes since the previous stable tag.
`./scripts/Verify-Release.ps1 -FromHeadTag -AncestorOf main` stops the workflow otherwise,
and the pipeline publishes that section, followed by a link to the full changelog, as the GitHub
release description. See the
[changelog policy](policies/changelog.md).
