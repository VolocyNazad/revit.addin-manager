using AddinManager.Core.Manifests;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using AddinManager.Launcher.ViewModels;
using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Logging.Abstractions;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Измеряет пересчёт предупреждений и построение строк при обновлении списка.</summary>
public class RowViewModelBenchmarks
{
    private static readonly IReadOnlySet<Guid> NoDuplicates = new HashSet<Guid>();

    private FakeAddinStore _store = null!;
    private AddinFile _file = null!;
    private AddinFileRowViewModel _fileRow = null!;

    [GlobalSetup]
    public void Setup()
    {
        string xml = ManifestSamples.CreateCommandXml()
            .Replace(
                "<Assembly>Vendor.Plugin.dll</Assembly>",
                "<Assembly></Assembly>",
                StringComparison.Ordinal);
        var parser = new LinqToXmlAddinManifestParser(BenchmarkLocalization.For<LinqToXmlAddinManifestParser>());
        AddinManifest manifest = parser.Parse(xml);
        _store = new FakeAddinStore();
        _file = ListFixture.CreateFile("2025", "A.addin", AddinScope.User, enabled: true, manifest);
        _store.SetFiles("2025", _file);
        _fileRow = new AddinFileRowViewModel(
            _store,
            _file,
            NullLogger<AddinFileRowViewModel>.Instance,
            BenchmarkLocalization.For<AddinFileRowViewModel>());
    }

    [Benchmark]
    public bool FileRow_UpdateWarnings()
    {
        _fileRow.UpdateWarnings(NoDuplicates);
        return _fileRow.HasWarning;
    }

    [Benchmark]
    public AddinFileRowViewModel FileRow_Create() =>
        new(
            _store,
            _file,
            NullLogger<AddinFileRowViewModel>.Instance,
            BenchmarkLocalization.For<AddinFileRowViewModel>());
}
