using System.IO;
using System.Security;
using AddinManager.Core;
using AddinManager.Core.Abstractions.Installations;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace AddinManager.Launcher.Services;

/// <summary>
/// Читает установленные версии Revit из <c>HKLM\SOFTWARE\Autodesk\Revit</c>: Autodesk создаёт по одному
/// подразделу на установленную версию, и этот ключ не зависит от места установки, поэтому
/// нестандартный путь Program Files не ломает обнаружение.
/// </summary>
public sealed class RegistryInstalledRevitVersions : IInstalledRevitVersions
{
    private const string RevitRegistryKeyPath = @"SOFTWARE\Autodesk\Revit";

    private readonly ILogger<RegistryInstalledRevitVersions> _logger;
    private readonly Func<IReadOnlyCollection<string>?> _readVersionKeys;

    /// <summary>Создаёт пробу по реальному реестру машины.</summary>
    /// <param name="logger">Описывает обнаруженные версии и причину отката к значениям по умолчанию.</param>
    public RegistryInstalledRevitVersions(ILogger<RegistryInstalledRevitVersions> logger)
        : this(logger, ReadRegistryVersionKeys)
    {
    }

    /// <summary>
    /// Создаёт пробу по переданному набору ключей версий вместо реестра — тестовый шов
    /// для правил фильтрации и отката (<see langword="null"/> означает отсутствие ключа реестра).
    /// </summary>
    /// <param name="logger">Описывает обнаруженные версии и причину отката к значениям по умолчанию.</param>
    /// <param name="readVersionKeys">Читает имена подразделов версий; корень композиции передаёт читатель реестра.</param>
    public RegistryInstalledRevitVersions(
        ILogger<RegistryInstalledRevitVersions> logger,
        Func<IReadOnlyCollection<string>?> readVersionKeys)
    {
        _logger = logger;
        _readVersionKeys = readVersionKeys;
    }

    /// <inheritdoc />
    public IReadOnlyList<string> GetVersions()
    {
        try
        {
            if (_readVersionKeys() is { } keys)
            {
                var installedKeys = new HashSet<string>(keys, StringComparer.Ordinal);
                var installed = RevitVersionCatalog.SupportedVersions
                    .Where(installedKeys.Contains)
                    .ToList();
                if (installed.Count > 0)
                {
                    _logger.LogDebug(
                        "Установленные версии Revit: {Versions}",
                        string.Join(", ", installed));
                    return installed;
                }

                _logger.LogWarning(
                    "В реестре нет ни одной поддерживаемой версии Revit — показываю все поддерживаемые версии");
            }
            else
            {
                _logger.LogWarning(
                    "Ключ реестра {RegistryPath} не найден — показываю все поддерживаемые версии Revit",
                    RevitRegistryKeyPath);
            }
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            _logger.LogWarning(
                ex,
                "Не удалось прочитать установленные версии Revit из реестра — показываю все поддерживаемые версии");
        }

        return RevitVersionCatalog.SupportedVersions;
    }

    /// <summary>Читает имена подразделов версий Revit из реестра машины; при отсутствии ключа возвращает <see langword="null"/>.</summary>
    private static IReadOnlyCollection<string>? ReadRegistryVersionKeys()
    {
        using RegistryKey? root = Registry.LocalMachine.OpenSubKey(RevitRegistryKeyPath);
        return root?.GetSubKeyNames();
    }
}
