using AddinManager.Core.Abstractions.Parsing;
using AddinManager.Core.Manifests;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using AddinManager.Launcher.ViewModels;
using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Logging.Abstractions;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Measures the work performed by the markup editor on every raw XML change.</summary>
public class MarkupViewModelBenchmarks
{
    private string[] _variants = [];
    private MarkupViewModel _emptySearch = null!;
    private MarkupViewModel _regexSearch = null!;
    private int _index;

    [GlobalSetup]
    public void Setup()
    {
        string xml = ManifestSamples.CreateXml(entryCount: 10);
        _variants =
        [
            xml,
            xml.Replace("<VendorId>Vendor0</VendorId>", "<VendorId>VendorX</VendorId>", StringComparison.Ordinal),
        ];
        var parser = new LinqToXmlAddinManifestParser(BenchmarkLocalization.For<LinqToXmlAddinManifestParser>());
        AddinManifest manifest = parser.Parse(xml);
        var store = new FakeAddinStore();
        var files = new List<AddinFile> { ListFixture.CreateFile("2025", "A.addin", AddinScope.User, enabled: true, manifest) };
        for (var index = 1; index < 15; index++)
            files.Add(ListFixture.CreateFile("2025", $"B{index:D2}.addin", AddinScope.User, enabled: true, manifest));

        store.SetFiles("2025", [.. files]);
        ListViewModel list = ListFixture.Create(store, ["2025"]);
        list.SelectedFile = list.Files.Single(row => row.FileName == "A.addin");

        _emptySearch = CreateMarkupViewModel(list, parser, xml);
        _regexSearch = CreateMarkupViewModel(list, parser, xml);
        _regexSearch.Search.Query = @"<AddInId>[^<]+</AddInId>";
        _regexSearch.Search.UseRegex = true;
    }

    [Benchmark]
    public int RawXmlChange_EmptySearch()
    {
        _emptySearch.RawXml = _variants[_index++ & 1];
        return _emptySearch.DiagnosticSpans.Count;
    }

    [Benchmark]
    public int RawXmlChange_RegexSearch()
    {
        _regexSearch.RawXml = _variants[_index++ & 1];
        return _regexSearch.Search.Matches.Count;
    }

    private static MarkupViewModel CreateMarkupViewModel(
        ListViewModel list,
        IAddinManifestParser parser,
        string xml) =>
        new(
            list,
            new MarkupSearchViewModel(
                BenchmarkLocalization.For<MarkupSearchViewModel>(),
                NullLogger<MarkupSearchViewModel>.Instance),
            new FakeMarkupService(parser, xml),
            NullLogger<MarkupViewModel>.Instance,
            new FakeLocalizationService(),
            BenchmarkLocalization.For<MarkupViewModel>(),
            new RecordingUiDispatcher(),
            new FakeRevitProcessGuard(),
            new FakeEntrySelection(),
            list,
            new FakeEditorScaleService());
}
