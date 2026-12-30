using AddinManager.Core.Search;
using BenchmarkDotNet.Attributes;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Измеряет буквальный поиск и поиск по регулярному выражению в большом тексте манифеста.</summary>
public class TextSearchEngineBenchmarks
{
    private const string LiteralQuery = "Assembly";
    private const string RegexPattern = "<AddInId>[^<]*</AddInId>";

    private static readonly TextSearchOptions LiteralOptions = new();
    private static readonly TextSearchOptions RegexOptions = new(UseRegex: true);

    private string _text = string.Empty;

    [GlobalSetup]
    public void Setup()
    {
        _text = ManifestSamples.CreateSearchText(repeats: 20);
    }

    [Benchmark]
    public int Find_Literal() => TextSearchEngine.Find(_text, LiteralQuery, LiteralOptions).Matches.Count;

    [Benchmark]
    public int Find_Regex() => TextSearchEngine.Find(_text, RegexPattern, RegexOptions).Matches.Count;
}
