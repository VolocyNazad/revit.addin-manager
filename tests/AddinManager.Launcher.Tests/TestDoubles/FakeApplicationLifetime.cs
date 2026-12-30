using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Считает запросы на завершение работы, сделанные моделью представления.</summary>
public sealed class FakeApplicationLifetime : IApplicationLifetime
{
    /// <summary>Возвращает количество запросов на завершение работы.</summary>
    public int ShutdownCount { get; private set; }

    /// <inheritdoc />
    public void Shutdown() => ShutdownCount++;
}
