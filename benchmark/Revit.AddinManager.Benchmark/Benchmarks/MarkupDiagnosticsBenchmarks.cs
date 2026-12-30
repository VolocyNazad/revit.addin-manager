using AddinManager.Core.Diagnostics;
using BenchmarkDotNet.Attributes;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Измеряет поиск диагностических диапазонов в манифесте с ошибками.</summary>
public class MarkupDiagnosticsBenchmarks
{
    private string _xml = string.Empty;
    private HashSet<Guid> _externalIds = [];

    [GlobalSetup]
    public void Setup()
    {
        _xml = ManifestSamples.CreateDiagnosticXml(entryCount: 10);
        _externalIds = [Guid.Parse(ManifestSamples.SharedAddInId)];
    }

    [Benchmark]
    public int FindDiagnosticSpans() => MarkupDiagnostics.FindDiagnosticSpans(_xml).Count;

    [Benchmark]
    public int FindDiagnosticSpans_WithExternalIds() =>
        MarkupDiagnostics.FindDiagnosticSpans(_xml, _externalIds).Count;
}
