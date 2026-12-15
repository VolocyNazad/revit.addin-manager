using AddinManager.Core.Manifests;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Composition;
using AddinManager.Launcher.ViewModels;
using BenchmarkDotNet.Attributes;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Measures entry filtering and bulk-selection reads of the entries zone.</summary>
public class EntriesViewModelBenchmarks
{
    private readonly string[] _queries = ["Assembly", "Command", "Vendor1", "zzz", "Vendor.Plugin42"];
    private EntriesViewModel _entries = null!;
    private int _index;

    [GlobalSetup]
    public void Setup()
    {
        string xml = ManifestSamples.CreateXml(entryCount: 100);
        var parser = new LinqToXmlAddinManifestParser(BenchmarkLocalization.For<LinqToXmlAddinManifestParser>());
        AddinManifest manifest = parser.Parse(xml);
        var store = new FakeAddinStore();
        AddinFile file = ListFixture.CreateFile("2025", "A.addin", AddinScope.User, enabled: true, manifest);
        store.SetFiles("2025", file);
        ListViewModel list = ListFixture.Create(store, ["2025"]);

        _entries = new EntriesViewModel(
            list,
            list,
            new FakeLocalizationService(),
            BenchmarkLocalization.For<EntriesViewModel>(),
            new AddinEntryRowViewModelFactory(BenchmarkLocalization.For<AddinEntryRowViewModel>()),
            parser,
            new FakeMarkupService(parser, xml),
            new FakeDialogService(),
            new RecordingUiDispatcher(),
            new FakeRevitProcessGuard(),
            new FakeClipboardService(),
            new FakeToastService());
    }

    [Benchmark]
    public int SearchTextTyping()
    {
        _entries.SearchText = _queries[_index++ % _queries.Length];
        return _entries.EntriesView.Cast<AddinEntryRowViewModel>().Count();
    }

    [Benchmark]
    public string ReadSelectAllToggleLabel() => _entries.SelectAllToggleLabel;
}
