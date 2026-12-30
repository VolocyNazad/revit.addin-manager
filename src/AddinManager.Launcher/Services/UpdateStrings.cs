using System.Globalization;
using System.Resources;

namespace AddinManager.Launcher.Services;

/// <summary>Находит локализованные сообщения об ошибках обновления в ресурсах спутниковой сборки для текущей культуры интерфейса.</summary>
internal static class UpdateStrings
{
    private static readonly ResourceManager Manager =
        new("AddinManager.Launcher.Services.UpdateStrings", typeof(UpdateStrings).Assembly);

    internal static string Get(string key) =>
        Manager.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    internal static string Format(string key, params object[] args) =>
        string.Format(CultureInfo.CurrentUICulture, Get(key), args);
}
