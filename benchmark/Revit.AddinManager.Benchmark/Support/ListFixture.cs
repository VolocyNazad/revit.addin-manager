using System.IO;
using AddinManager.Core;
using AddinManager.Core.Manifests;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Composition;
using AddinManager.Launcher.Services;
using AddinManager.Launcher.ViewModels;
using Microsoft.Extensions.Logging.Abstractions;

namespace Revit.AddinManager.Benchmark.Support;

/// <summary>Builds the list zone with in-memory services and the production catalog.</summary>
internal static class ListFixture
{
    internal static ListViewModel Create(FakeAddinStore store, IReadOnlyList<string>? installedVersions = null)
    {
        var catalog = new FileCatalog(
            store,
            new AddinFileRowViewModelFactory(
                store,
                NullLoggerFactory.Instance,
                BenchmarkLocalization.For<AddinFileRowViewModel>(),
                new FileMutationPolicy(isElevated: true)),
            NullLogger<FileCatalog>.Instance);
        string[] versions = installedVersions is { Count: > 0 }
            ? [.. installedVersions]
            : [.. RevitVersionCatalog.SupportedVersions];

        return new ListViewModel(
            new FakeFileOperations(),
            new FakeAddinChangeWatcher(),
            new RecordingUiDispatcher(),
            NullLogger<ListViewModel>.Instance,
            new FakeLocalizationService(),
            BenchmarkLocalization.For<ListViewModel>(),
            catalog,
            new FakeInstalledRevitVersions(versions),
            new FakeToastService(),
            new FakeRevitProcessGuard(),
            new FakeDialogService(),
            new FakeFolderOpener(),
            new FakeClipboardService(),
            new FakeUndoService(),
            filterSettings: new FakeListFilterSettingsStore());
    }

    internal static AddinFile CreateFile(
        string version,
        string fileName,
        AddinScope scope,
        bool enabled,
        AddinManifest manifest)
    {
        string root = $@"C:\fake\{version}";
        string fullPath = enabled
            ? Path.Combine(root, fileName)
            : Path.Combine(root, "disabled", fileName);
        return new AddinFile(fileName, scope, version, enabled, fullPath, root, manifest);
    }
}
