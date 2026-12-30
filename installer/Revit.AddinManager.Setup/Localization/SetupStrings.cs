using System.Globalization;
using System.Resources;

namespace Revit.AddinManager.Setup.Localization;

/// <summary>Находит строки интерфейса установщика в локализованных ресурсах для текущей культуры интерфейса.</summary>
public static class SetupStrings
{
    private static readonly ResourceManager Manager =
        new("Revit.AddinManager.Setup.Localization.SetupStrings", typeof(SetupStrings).Assembly);

    /// <summary>Возвращает локализованную строку для ключа.</summary>
    /// <param name="key">Ключ ресурса.</param>
    /// <returns>Локализованный текст или сам ключ, если ресурс отсутствует.</returns>
    public static string Get(string key) =>
        Manager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
