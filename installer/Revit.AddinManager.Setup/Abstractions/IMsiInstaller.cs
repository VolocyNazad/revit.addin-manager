using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Запускает msiexec для MSI-пакета Revit.AddinManager.</summary>
public interface IMsiInstaller
{
    /// <summary>Устанавливает MSI-пакет с указанными параметрами.</summary>
    /// <param name="options">Параметры msiexec.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Сопоставленный результат msiexec.</returns>
    Task<MsiInstallResult> InstallAsync(MsiInstallOptions options, CancellationToken cancellationToken);
}
