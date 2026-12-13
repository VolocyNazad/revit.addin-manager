using AddinManager.Launcher.Services;
using Serilog.Events;

namespace AddinManager.Launcher.Tests.Services;

/// <summary>
/// Уровень лога задаётся профилем запуска <c>Development</c>/<c>Production</c>; без окружения
/// остаётся прежнее правило конфигурации сборки.
/// </summary>
public sealed class LoggingLevelTests
{
    [Theory]
    [InlineData("Development", false, LogEventLevel.Debug)]
    [InlineData("development", false, LogEventLevel.Debug)]
    [InlineData("Production", true, LogEventLevel.Information)]
    [InlineData("Staging", true, LogEventLevel.Information)]
    public void Environment_SelectsLevel(string environmentName, bool debugBuild, LogEventLevel expected) =>
        Assert.Equal(expected, LoggingLevel.ForEnvironment(environmentName, debugBuild));

    [Theory]
    [InlineData(true, LogEventLevel.Debug)]
    [InlineData(false, LogEventLevel.Information)]
    public void MissingEnvironment_FallsBackToBuildConfiguration(bool debugBuild, LogEventLevel expected) =>
        Assert.Equal(expected, LoggingLevel.ForEnvironment(null, debugBuild));
}
