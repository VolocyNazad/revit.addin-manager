using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Revit.AddinManager.Benchmark.Support;

/// <summary>Создаёт реальные локализаторы на основе ресурсов для проверяемых рабочих типов.</summary>
internal static class BenchmarkLocalization
{
    private static readonly ServiceProvider Provider = new ServiceCollection()
        .AddLocalization(options => options.ResourcesPath = string.Empty)
        .AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance)
        .BuildServiceProvider();

    internal static IStringLocalizer<T> For<T>() => Provider.GetRequiredService<IStringLocalizer<T>>();
}
