using System.IO;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Running;

var benchmarkDirectory = FindBenchmarkDirectory();
var artifactsPath = Path.Combine(benchmarkDirectory, "BenchmarkDotNet.Artifacts");

var configuration = ManualConfig.Create(DefaultConfig.Instance)
    .WithArtifactsPath(artifactsPath)
    .AddDiagnoser(MemoryDiagnoser.Default)
    .AddExporter(CsvExporter.Default)
    .AddExporter(CsvMeasurementsExporter.Default)
    .AddExporter(JsonExporter.Default)
    .AddExporter(MarkdownExporter.GitHub);

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, configuration);

static string FindBenchmarkDirectory()
{
    var directory = new DirectoryInfo(AppContext.BaseDirectory);
    while (directory is not null)
    {
        if (File.Exists(Path.Combine(directory.FullName, "Revit.AddinManager.Benchmark.csproj")))
            return directory.Parent?.FullName
                   ?? throw new DirectoryNotFoundException("benchmark directory was not found.");

        directory = directory.Parent;
    }

    throw new DirectoryNotFoundException("Revit.AddinManager.Benchmark.csproj was not found.");
}
