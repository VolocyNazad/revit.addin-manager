using System.Globalization;
using System.Resources;

namespace Revit.AddinManager.Setup.Localization;

/// <summary>Looks up setup UI strings in the satellite resources for the current UI culture.</summary>
public static class SetupStrings
{
    private static readonly ResourceManager Manager =
        new("Revit.AddinManager.Setup.Localization.SetupStrings", typeof(SetupStrings).Assembly);

    /// <summary>Returns the localized string for the key.</summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The localized text, or the key itself when the resource is missing.</returns>
    public static string Get(string key) =>
        Manager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
