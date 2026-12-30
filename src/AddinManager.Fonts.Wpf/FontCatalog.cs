using System.Windows.Media;

namespace AddinManager.Fonts.Wpf;

/// <summary>Lists installed Windows font families for the font picker.</summary>
public static class FontCatalog
{
    private static readonly Lazy<IReadOnlyList<string>> Names = new(Load, LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>Gets the installed font family names in display order.</summary>
    public static IReadOnlyList<string> InstalledFontNames => Names.Value;

    private static IReadOnlyList<string> Load()
    {
        try
        {
            return System.Windows.Media.Fonts.SystemFontFamilies
                .Select(family => family.Source)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception exception) when (exception is InvalidOperationException or NotSupportedException)
        {
            return ["Segoe UI", "Arial", "Cascadia Code", "Consolas", "Courier New"];
        }
    }
}
