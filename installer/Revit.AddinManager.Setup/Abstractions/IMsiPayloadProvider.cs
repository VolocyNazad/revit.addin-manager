using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Предоставляет MSI-файл, который должен установить установщик.</summary>
public interface IMsiPayloadProvider
{
    /// <summary>Возвращает MSI-файл для установки, при необходимости извлекая встроенный пакет.</summary>
    /// <param name="explicitMsiPath">Явный путь к MSI-файлу из командной строки или <see langword="null"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Объект владения MSI-пакетом, который удаляет временные файлы при освобождении.</returns>
    Task<MsiPayload> AcquireAsync(string? explicitMsiPath, CancellationToken cancellationToken);
}
