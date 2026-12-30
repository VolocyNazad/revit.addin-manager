namespace AddinManager.Theming;

/// <summary>Встроенный каталог именованных цветовых схем, каждая из которых имеет светлую и тёмную палитры.</summary>
public static class ColorSchemeCatalog
{
    /// <summary>Возвращает идентификатор цветовой схемы по умолчанию.</summary>
    public const string DefaultId = "natural";

    /// <summary>Возвращает все доступные цветовые схемы в порядке отображения.</summary>
    public static IReadOnlyList<ColorSchemeDefinition> All { get; } =
    [
        new(
            "natural",
            "Natural",
            Light("#F1F4F8", "#1E2836", "#FFFFFF", "#C3CFDD", "#3B6E93", "#566273", "#C9363E", "#D99A00"),
            Dark("#1D2127", "#E6EBF2", "#262C35", "#3F4B5B", "#8AB4D6", "#A9B4C3", "#F07178", "#E6A700")),
        new(
            "alabaster",
            "Alabaster",
            Light("#F7F6F2", "#2A2A27", "#FFFFFF", "#D8D4CA", "#4F7EA8", "#6D6A62", "#C43E3E", "#C9971C"),
            Dark("#1E1D19", "#EAE6DC", "#26241F", "#403B31", "#7EA7C9", "#A8A397", "#E06C6C", "#D9A441")),
        new(
            "amoled",
            "AMOLED",
            Light("#FAFAFA", "#111111", "#FFFFFF", "#D0D0D0", "#7A5CFF", "#55555C", "#C9363E", "#D99A00"),
            Dark("#000000", "#E8E8E8", "#0D0D0F", "#2A2A2E", "#8E7CFF", "#9B9BA3", "#FF6B6B", "#E6A700")),
        new(
            "aura",
            "Aura",
            Light("#F7F5FC", "#2A2438", "#FFFFFF", "#D4CBE6", "#7C5CFF", "#746B8A", "#D94A5A", "#C9971C"),
            Dark("#15131F", "#E8E3F5", "#1F1B2E", "#3A3454", "#A882FF", "#A79FBF", "#F07178", "#E6B450")),
        new(
            "ayu",
            "Ayu",
            Light("#FAFAF7", "#2D2F33", "#FFFFFF", "#D9DCE0", "#2D8F9E", "#6B727B", "#D94A4A", "#E0A020"),
            Dark("#0F1419", "#E6E1CF", "#131A21", "#2A3440", "#39BAE6", "#9AA4B0", "#F07178", "#FFB454")),
        new(
            "carbonfox",
            "Carbonfox",
            Light("#F4F4F4", "#2A2A2A", "#FFFFFF", "#D0D0D0", "#2F6FED", "#6F6F6F", "#D14343", "#C99000"),
            Dark("#161616", "#E6E6E6", "#202020", "#333333", "#5EA1FF", "#9A9A9A", "#FF6B6B", "#F2B84B")),
        new(
            "catppuccin",
            "Catppuccin",
            Light("#EFF1F5", "#4C4F69", "#FFFFFF", "#BCC0CC", "#8839EF", "#6C6F85", "#D20F39", "#DF8E1D"),
            Dark("#1E1E2E", "#CDD6F4", "#181825", "#45475A", "#CBA6F7", "#A6ADC8", "#F38BA8", "#F9E2AF")),
        new(
            "catppuccin-frappe",
            "Catppuccin Frappe",
            Light("#F5F5FA", "#4C4F69", "#FFFFFF", "#C6CAE0", "#8839EF", "#7C7F93", "#D20F39", "#DF8E1D"),
            Dark("#303446", "#C6D0F5", "#292C3C", "#51576D", "#CA9EE6", "#A5ADCE", "#E78284", "#E5C890")),
        new(
            "catppuccin-macchiato",
            "Catppuccin Macchiato",
            Light("#F2F0FA", "#3E4058", "#FFFFFF", "#CBC8DF", "#7E6BC4", "#777A92", "#D20F39", "#DF8E1D"),
            Dark("#24273A", "#CAD3F5", "#1E2030", "#494D64", "#C6A0F6", "#A5ADCB", "#ED8796", "#EED49F")),
        new(
            "cobalt2",
            "Cobalt2",
            Light("#F7FAFC", "#16324A", "#FFFFFF", "#C8D8E6", "#007ACC", "#5A738A", "#D14343", "#C99000"),
            Dark("#193549", "#E1EFFA", "#122738", "#2A4A63", "#4FC1FF", "#9DB7CF", "#FF628C", "#FFC600")),
        new(
            "cursor",
            "Cursor",
            Light("#F5F5F5", "#222222", "#FFFFFF", "#D2D2D2", "#3B82F6", "#6B6B6B", "#D14343", "#C99000"),
            Dark("#1A1A1A", "#E5E5E5", "#232323", "#383838", "#4C9AFF", "#A0A0A0", "#F06A6A", "#E6A700")),
    ];

    private static readonly Dictionary<string, ColorSchemeDefinition> ById =
        All.ToDictionary(scheme => scheme.Id, StringComparer.OrdinalIgnoreCase);

    /// <summary>Находит схему по идентификатору, возвращая схему по умолчанию при отсутствии совпадения.</summary>
    /// <param name="id">Идентификатор схемы или устаревшее имя темы.</param>
    /// <returns>Найденная схема или схема по умолчанию.</returns>
    public static ColorSchemeDefinition GetOrDefault(string? id)
    {
        string normalized = NormalizeId(id);
        return ById.TryGetValue(normalized, out ColorSchemeDefinition? scheme) ? scheme : ById[DefaultId];
    }

    /// <summary>Проверяет, является ли сохранённое значение схемой каталога или старым идентификатором схемы.</summary>
    /// <param name="id">Сохранённое значение.</param>
    /// <returns><see langword="true"/>, если значение идентифицирует цветовую схему.</returns>
    public static bool IsKnownSchemeOrLegacyScheme(string? id)
    {
        string value = id?.Trim() ?? string.Empty;
        return value.Equals("opencode", StringComparison.OrdinalIgnoreCase)
            || ById.ContainsKey(value);
    }

    /// <summary>Нормализует сохранённый идентификатор, включая устаревшие имена тем.</summary>
    /// <param name="id">Сохранённый идентификатор.</param>
    /// <returns>Идентификатор из каталога.</returns>
    public static string NormalizeId(string? id)
    {
        string value = id?.Trim() ?? string.Empty;
        if (value.Length == 0
            || value.Equals("System", StringComparison.OrdinalIgnoreCase)
            || value.Equals("Light", StringComparison.OrdinalIgnoreCase)
            || value.Equals("Dark", StringComparison.OrdinalIgnoreCase)
            || value.Equals("opencode", StringComparison.OrdinalIgnoreCase))
            return DefaultId;
        return ById.TryGetValue(value, out ColorSchemeDefinition? scheme) ? scheme.Id : DefaultId;
    }

    private static ColorSchemePalette Light(
        string background,
        string foreground,
        string surface,
        string border,
        string accent,
        string muted,
        string error,
        string warning) =>
        ColorSchemePaletteBuilder.Create(
            false, background, foreground, surface, border, accent, muted, error, warning);

    private static ColorSchemePalette Dark(
        string background,
        string foreground,
        string surface,
        string border,
        string accent,
        string muted,
        string error,
        string warning) =>
        ColorSchemePaletteBuilder.Create(
            true, background, foreground, surface, border, accent, muted, error, warning);
}
