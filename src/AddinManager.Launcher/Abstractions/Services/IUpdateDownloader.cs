namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Скачивает и проверяет установочный файл более новой версии.</summary>
public interface IUpdateDownloader
{
    /// <summary>Скачивает доверенный установочный файл для версии и проверяет его подпись.</summary>
    /// <param name="installerUrl">Доверенный URL для скачивания установщика.</param>
    /// <param name="version">Версия релиза без ведущей <c>v</c>.</param>
    /// <param name="progress">Необязательный прогресс в диапазоне 0..1.</param>
    /// <param name="cancellationToken">Отменяет скачивание.</param>
    /// <returns>Путь к проверенному локальному установочному файлу.</returns>
    Task<string> DownloadAsync(
        string installerUrl,
        string version,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}
