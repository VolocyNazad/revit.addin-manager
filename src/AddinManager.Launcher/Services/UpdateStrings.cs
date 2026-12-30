using System.Globalization;
using System.Resources;

namespace AddinManager.Launcher.Services;

/// <summary>Looks up localized update error strings in the satellite resources for the current UI culture.</summary>
internal static class UpdateStrings
{
    private static readonly ResourceManager Manager =
        new("AddinManager.Launcher.Services.UpdateStrings", typeof(UpdateStrings).Assembly);

    internal static string Get(string key) =>
        Manager.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    internal static string Format(string key, params object[] args) =>
        string.Format(CultureInfo.CurrentUICulture, Get(key), args);
}
