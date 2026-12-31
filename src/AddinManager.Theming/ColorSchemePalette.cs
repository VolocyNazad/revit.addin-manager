using System.Globalization;

namespace AddinManager.Theming;

/// <summary>Все цветовые токены, составляющие палитру одной цветовой схемы.</summary>
public sealed record ColorSchemePalette(
    bool IsDark,
    string AppBackground,
    string AppForeground,
    string AppBorder,
    string DialogSurface,
    string DialogBorder,
    string DialogShadowColor,
    double DialogShadowOpacity,
    string EditorAccent,
    string CaptionHover,
    string CaptionCloseHover,
    string SectionSurface,
    string SectionBorder,
    string NestedCard,
    string NestedCardBorder,
    string NestedRow,
    string NestedRowBorder,
    string ChipSurface,
    string ChipBorder,
    string ChipActiveSurface,
    string ChipActiveBorder,
    string TooltipLabel,
    string WarningBackground,
    string WarningBorder,
    string WarningTitle,
    string Accent,
    string Error,
    string WarningIcon,
    string MarkupTag,
    string MarkupAttributeName,
    string MarkupAttributeValue,
    string MarkupMeta)
{
    /// <summary>Возвращает цвет фона плитки предпросмотра.</summary>
    public string PreviewBackground => AppBackground;

    /// <summary>Возвращает цвет акцентной полосы предпросмотра.</summary>
    public string PreviewAccent => Accent;
}

/// <summary>Строит согласованные палитры из компактного набора основных цветов.</summary>
internal static class ColorSchemePaletteBuilder
{
    internal static ColorSchemePalette Create(
        bool isDark,
        string background,
        string foreground,
        string surface,
        string border,
        string accent,
        string muted,
        string error,
        string warning,
        string? hover = null,
        string? markupTag = null,
        string? markupAttributeName = null,
        string? markupAttributeValue = null,
        string? markupMeta = null)
    {
        string bg = Normalize(background);
        string fg = Normalize(foreground);
        string dialogSurface = Normalize(surface);
        string edge = Normalize(border);
        string accentColor = Normalize(accent);
        string mutedColor = Normalize(muted);
        string errorColor = Normalize(error);
        string warningColor = Normalize(warning);

        string hoverColor;
        if (hover is not null)
            hoverColor = Normalize(hover);
        else if (isDark)
            hoverColor = Mix(bg, fg, 0.13);
        else
            hoverColor = Mix(dialogSurface, edge, 0.55);
        string nestedCard = isDark ? Mix(dialogSurface, fg, 0.07) : Mix(dialogSurface, edge, 0.35);
        string nestedRow = isDark ? Mix(dialogSurface, fg, 0.10) : dialogSurface;

        return new ColorSchemePalette(
            IsDark: isDark,
            AppBackground: bg,
            AppForeground: fg,
            AppBorder: edge,
            DialogSurface: dialogSurface,
            DialogBorder: isDark ? Mix(edge, fg, 0.12) : Mix(edge, fg, 0.08),
            DialogShadowColor: isDark ? "#000000" : "#0B1220",
            DialogShadowOpacity: isDark ? 0.50 : 0.18,
            EditorAccent: isDark ? Mix(bg, fg, 0.12) : dialogSurface,
            CaptionHover: hoverColor,
            CaptionCloseHover: "#C42B1C",
            SectionSurface: Mix(bg, dialogSurface, isDark ? 0.40 : 0.45),
            SectionBorder: Mix(edge, bg, isDark ? 0.55 : 0.35),
            NestedCard: nestedCard,
            NestedCardBorder: isDark ? Mix(edge, fg, 0.10) : Mix(edge, bg, 0.15),
            NestedRow: nestedRow,
            NestedRowBorder: isDark ? Mix(edge, fg, 0.18) : Mix(edge, bg, 0.30),
            ChipSurface: isDark ? Mix(dialogSurface, fg, 0.05) : Mix(bg, edge, 0.50),
            ChipBorder: isDark ? Mix(edge, fg, 0.10) : Mix(edge, bg, 0.15),
            ChipActiveSurface: isDark ? Mix(dialogSurface, accentColor, 0.20) : Mix(bg, accentColor, 0.18),
            ChipActiveBorder: accentColor,
            TooltipLabel: mutedColor,
            WarningBackground: "#33" + warningColor[1..],
            WarningBorder: warningColor,
            WarningTitle: isDark ? Mix(warningColor, "#FFFFFF", 0.70) : Mix(warningColor, "#000000", 0.55),
            Accent: accentColor,
            Error: errorColor,
            WarningIcon: warningColor,
            MarkupTag: Normalize(markupTag ?? accentColor),
            MarkupAttributeName: Normalize(markupAttributeName
                ?? (isDark ? Mix(warningColor, "#FFFFFF", 0.35) : Mix(warningColor, "#000000", 0.25))),
            MarkupAttributeValue: Normalize(markupAttributeValue ?? (isDark ? "#8FBF9F" : "#3F7A55")),
            MarkupMeta: Normalize(markupMeta ?? mutedColor));
    }

    internal static string Mix(string first, string second, double secondWeight)
    {
        string a = Normalize(first);
        string b = Normalize(second);
        double weight = Math.Clamp(secondWeight, 0.0, 1.0);
        Span<char> result = stackalloc char[7];
        result[0] = '#';
        for (int channel = 0; channel < 3; channel++)
        {
            int offset = 1 + channel * 2;
            int left = int.Parse(a.AsSpan(offset, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            int right = int.Parse(b.AsSpan(offset, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            int value = (int)Math.Round(left + (right - left) * weight, MidpointRounding.AwayFromZero);
            value.ToString("X2", CultureInfo.InvariantCulture).AsSpan().CopyTo(result[(offset)..]);
        }

        return new string(result);
    }

    internal static string Normalize(string color)
    {
        string value = color.Trim();
        if (!value.StartsWith('#'))
            value = "#" + value;
        if (value.Length != 7)
            throw new FormatException($"Color '{color}' must use the #RRGGBB form.");
        return value.ToUpperInvariant();
    }
}
