namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Завершает процесс лаунчера после запуска установщика обновления.</summary>
public interface IApplicationLifetime
{
    /// <summary>Запрашивает завершение работы лаунчера.</summary>
    void Shutdown();
}
