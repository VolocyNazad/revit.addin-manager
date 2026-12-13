using Microsoft.Extensions.Hosting;
using Serilog.Events;

namespace AddinManager.Launcher.Services;

/// <summary>
/// Минимальный уровень записи в файл лога по окружению хоста: профиль <c>Development</c>
/// (см. <c>Properties/launchSettings.json</c>) пишет <see cref="LogEventLevel.Debug"/>, остальные —
/// <see cref="LogEventLevel.Information"/>. Без окружения действует прежнее правило сборки:
/// сборка Debug пишет Debug, Release — Information.
/// </summary>
public static class LoggingLevel
{
    /// <summary>Уровень для текущего запуска: окружение <c>DOTNET_ENVIRONMENT</c>, иначе конфигурация сборки.</summary>
    public static LogEventLevel Current =>
        ForEnvironment(Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT"), DebugBuild);

    /// <summary>Уровень для имени окружения; без окружения — по конфигурации сборки.</summary>
    /// <param name="environmentName">Значение <c>DOTNET_ENVIRONMENT</c>; <see langword="null"/>, если его нет.</param>
    /// <param name="debugBuild">Собрано в конфигурации Debug.</param>
    internal static LogEventLevel ForEnvironment(string? environmentName, bool debugBuild)
    {
        if (environmentName is null)
            return debugBuild ? LogEventLevel.Debug : LogEventLevel.Information;

        return string.Equals(environmentName, Environments.Development, StringComparison.OrdinalIgnoreCase)
            ? LogEventLevel.Debug
            : LogEventLevel.Information;
    }

#if DEBUG
    private const bool DebugBuild = true;
#else
    private const bool DebugBuild = false;
#endif
}
