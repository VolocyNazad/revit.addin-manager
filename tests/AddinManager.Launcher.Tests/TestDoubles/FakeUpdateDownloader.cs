using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Записывает запросы на загрузку обновлений и возвращает заданный результат без обращения к сети.</summary>
public sealed class FakeUpdateDownloader : IUpdateDownloader
{
    /// <summary>Возвращает запрошенные URL-адреса установщиков.</summary>
    public List<string> Urls { get; } = [];

    /// <summary>Возвращает запрошенные версии.</summary>
    public List<string> Versions { get; } = [];

    /// <summary>Получает или задаёт путь, возвращаемый при успешной загрузке.</summary>
    public string Result { get; set; } = @"C:\updates\RevitAddinManager-Setup-1.2.3.exe";

    /// <summary>Получает или задаёт необязательное исключение, выбрасываемое при загрузке.</summary>
    public Exception? Exception { get; set; }

    /// <inheritdoc />
    public Task<string> DownloadAsync(
        string installerUrl,
        string version,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        Urls.Add(installerUrl);
        Versions.Add(version);
        if (Exception is not null)
            return Task.FromException<string>(Exception);

        progress?.Report(1);
        return Task.FromResult(Result);
    }
}
