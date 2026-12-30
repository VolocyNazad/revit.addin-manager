namespace AddinManager.Core.Search;

/// <summary>Управляет тем, как <see cref="TextSearchEngine.Find"/> истолковывает запрос.</summary>
/// <param name="MatchCase">Учитывает ли поиск регистр букв.</param>
/// <param name="WholeWords">Должно ли совпадение занимать целое слово, то есть не начинаться и не заканчиваться внутри слова.</param>
/// <param name="UseRegex">Является ли запрос регулярным выражением .NET, а не буквальным текстом.</param>
/// <remarks>
/// В буквальном режиме целое слово ограничивается символами, не являющимися буквой, цифрой или
/// подчёркиванием, что сохраняет числовые идентификаторы и идентификаторы в snake_case словами.
/// В режиме регулярного выражения запрос оборачивается в
/// <c>(?&lt;!\w)(?:...)(?!\w)</c>, поэтому проверка границ использует определение слова из регулярных выражений.
/// </remarks>
public sealed record TextSearchOptions(bool MatchCase = false, bool WholeWords = false, bool UseRegex = false);
