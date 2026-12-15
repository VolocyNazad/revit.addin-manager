using AddinManager.Core.Manifests;
using AddinManager.Core.Parsing;
using BenchmarkDotNet.Attributes;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Measures parsing and serialization of a realistic manifest.</summary>
public class ManifestParsingBenchmarks
{
    private readonly LinqToXmlAddinManifestParser _parser =
        new(BenchmarkLocalization.For<LinqToXmlAddinManifestParser>());

    private string _xml = string.Empty;
    private AddinManifest _manifest = null!;

    [Params(1, 10)]
    public int EntryCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _xml = ManifestSamples.CreateXml(EntryCount);
        _manifest = _parser.Parse(_xml);
    }

    [Benchmark]
    public int Parse() => _parser.Parse(_xml).Entries.Count;

    [Benchmark]
    public string ToXml() => _parser.ToXml(_manifest);
}
