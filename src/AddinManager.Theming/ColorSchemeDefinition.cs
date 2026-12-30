namespace AddinManager.Theming;

/// <summary>Именованная цветовая схема со светлой и тёмной палитрами.</summary>
/// <param name="Id">Стабильный идентификатор схемы, сохраняемый в настройках.</param>
/// <param name="DisplayName">Каноническое английское имя, используемое в качестве запасного.</param>
/// <param name="Light">Светлая палитра, используемая при светлом режиме темы.</param>
/// <param name="Dark">Тёмная палитра, используемая при тёмном режиме темы.</param>
public sealed record ColorSchemeDefinition(
    string Id,
    string DisplayName,
    ColorSchemePalette Light,
    ColorSchemePalette Dark)
{
    /// <summary>Определяет палитру для запрошенного тёмного или светлого режима.</summary>
    /// <param name="dark">Указывает, требуется ли тёмная палитра.</param>
    /// <returns>Палитра для применения.</returns>
    public ColorSchemePalette Resolve(bool dark) => dark ? Dark : Light;
}
