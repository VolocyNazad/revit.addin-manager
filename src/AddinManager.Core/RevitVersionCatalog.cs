namespace AddinManager.Core;

/// <summary>
/// Версии Revit, поддерживаемые этим приложением. Единственный владелец списка версий и версии по
/// умолчанию, чтобы список не повторялся в лаунчере.
/// </summary>
public static class RevitVersionCatalog
{
    /// <summary>Идентификаторы поддерживаемых версий, от старой к новой (2021–2027).</summary>
    public static IReadOnlyList<string> SupportedVersions { get; } =
        ["2021", "2022", "2023", "2024", "2025", "2026", "2027"];

    /// <summary>Самая новая поддерживаемая версия, используемая по умолчанию в выборе версии.</summary>
    public static string Latest => SupportedVersions[^1];
}
