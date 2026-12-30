namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Запускает скачанный установочный файл в режиме тихого обновления.</summary>
public interface IUpdateLauncher
{
    /// <summary>Запускает установочный файл с параметрами тихой установки и запуска после установки.</summary>
    /// <param name="setupPath">Путь к проверенному установочному файлу.</param>
    void Start(string setupPath);
}
