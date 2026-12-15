using AddinManager.Core;
using AddinManager.Core.Manifests;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using AddinManager.Launcher.ViewModels;
using BenchmarkDotNet.Attributes;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Measures list filtering, chip-count reads and bulk-selection work.</summary>
public class ListViewModelBenchmarks
{
    private readonly string[] _queries = ["Plugin", "Plugin2025", "2026", "Plugin2025-0", "zzz"];
    private ListViewModel _list = null!;
    private int _index;

    [GlobalSetup]
    public void Setup()
    {
        var parser = new LinqToXmlAddinManifestParser(BenchmarkLocalization.For<LinqToXmlAddinManifestParser>());
        AddinManifest manifest = parser.Parse(ManifestSamples.CreateXml(entryCount: 2));
        var store = new FakeAddinStore();
        string[] versions = [.. RevitVersionCatalog.SupportedVersions];
        foreach (string version in versions)
        {
            var files = new List<AddinFile>();
            for (var index = 0; index < 20; index++)
            {
                string name = $"Plugin{version}-{index:D2}.addin";
                AddinScope scope = index % 2 == 0 ? AddinScope.User : AddinScope.Machine;
                bool enabled = index % 3 != 0;
                files.Add(ListFixture.CreateFile(version, name, scope, enabled, manifest));
            }

            store.SetFiles(version, [.. files]);
        }

        _list = ListFixture.Create(store, versions);
    }

    [Benchmark]
    public int SearchTextTyping()
    {
        _list.SearchText = _queries[_index++ % _queries.Length];
        return _list.FilesView.Cast<AddinFileRowViewModel>().Count();
    }

    [Benchmark]
    public int ReadChipLabels() =>
        _list.ScopeAllChipLabel.Length
        + _list.ScopeUserChipLabel.Length
        + _list.ScopeMachineChipLabel.Length
        + _list.EnabledAllChipLabel.Length
        + _list.EnabledOnChipLabel.Length
        + _list.EnabledOffChipLabel.Length;

    [Benchmark]
    public string ReadSelectAllToggleLabel() => _list.SelectAllToggleLabel;

    [Benchmark]
    public int ToggleSelectAll()
    {
        _list.ToggleSelectAll();
        return _list.SelectedCount;
    }
}
