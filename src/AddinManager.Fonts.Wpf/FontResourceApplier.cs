using System.Windows;
using System.Windows.Media;

namespace AddinManager.Fonts.Wpf;

/// <summary>Applies interface and code font families to the application resources.</summary>
public static class FontResourceApplier
{
    /// <summary>Updates the dynamic font resources used by the window and styles.</summary>
    /// <param name="interfaceFont">The interface font family name.</param>
    /// <param name="codeFont">The code font family name.</param>
    public static void Apply(string interfaceFont, string codeFont)
    {
        var app = Application.Current;
        app.Resources["AppFontFamily"] = new FontFamily(BuildStack(interfaceFont, "Segoe UI"));
        app.Resources["MonoFontFamily"] = new FontFamily(BuildStack(codeFont, "Consolas", "Courier New"));
    }

    private static string BuildStack(string? font, params string[] fallbacks)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(font))
        {
            parts.AddRange(font
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase));
        }

        parts.AddRange(fallbacks.Where(fallback => !parts.Contains(fallback, StringComparer.OrdinalIgnoreCase)));

        return string.Join(", ", parts);
    }
}
