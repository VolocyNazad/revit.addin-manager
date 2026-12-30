using AddinManager.Core.Manifests;
using AddinManager.Core.Parsing;
using BenchmarkDotNet.Attributes;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Измеряет структурную проверку манифеста и обнаружение дублирующихся идентификаторов.</summary>
public class ManifestValidationBenchmarks
{
    private readonly LinqToXmlAddinManifestParser _parser =
        new(BenchmarkLocalization.For<LinqToXmlAddinManifestParser>());

    private AddinManifest _manifest = null!;

    [GlobalSetup]
    public void Setup()
    {
        _manifest = _parser.Parse(ManifestSamples.CreateXml(entryCount: 10));
    }

    [Benchmark]
    public int Validate() => AddinManifestValidator.Validate(_manifest).Count;

    [Benchmark]
    public int FindDuplicateAddInIds() =>
        AddinManifestValidator.FindDuplicateAddInIds(_manifest.Entries).Count;
}
