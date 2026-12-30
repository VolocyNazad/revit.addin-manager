using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Записывает пути установщиков, переданные в <see cref="IUpdateLauncher.Start"/>.</summary>
public sealed class FakeUpdateLauncher : IUpdateLauncher
{
    /// <summary>Возвращает пути установщиков, которые были запущены.</summary>
    public List<string> StartedPaths { get; } = [];

    /// <summary>Получает или задаёт необязательное исключение, выбрасываемое при запуске.</summary>
    public Exception? Exception { get; set; }

    /// <inheritdoc />
    public void Start(string setupPath)
    {
        if (Exception is not null)
            throw Exception;

        StartedPaths.Add(setupPath);
    }
}
