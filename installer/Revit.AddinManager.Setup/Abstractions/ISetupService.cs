using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Выполняет полный рабочий процесс установки.</summary>
public interface ISetupService
{
    /// <summary>Устанавливает MSI-пакет с указанными параметрами.</summary>
    /// <param name="options">Параметры установки.</param>
    /// <param name="progress">Необязательный приёмник текста прогресса.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Результат установки.</returns>
    Task<InstallResult> InstallAsync(SetupOptions options, IProgress<string>? progress, CancellationToken cancellationToken);
}
