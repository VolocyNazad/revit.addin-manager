using System.Windows;
using System.Windows.Media;

namespace AddinManager.Fonts.Wpf;

/// <summary>Применяет семейства шрифтов интерфейса и кода к ресурсам приложения.</summary>
public static class FontResourceApplier
{
    /// <summary>Обновляет динамические ресурсы шрифтов, используемые окном и стилями.</summary>
    /// <param name="interfaceFont">Имя семейства шрифта интерфейса.</param>
    /// <param name="codeFont">Имя семейства шрифта кода.</param>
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
