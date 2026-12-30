namespace AddinManager.Core.Search;

/// <summary>Описывает результат поиска.</summary>
/// <param name="Matches">Найденные вхождения в порядке их появления в тексте; никогда не <see langword="null"/>.</param>
/// <param name="Error">Причина, по которой поиск остановился раньше, чем охватил весь текст, или <see cref="TextSearchError.None"/>.</param>
/// <remarks>
/// Результат с <see cref="TextSearchError.Timeout"/> или с достигнутым пределом совпадений всё равно
/// содержит совпадения, найденные до остановки поиска, чтобы вызывающий код мог показать уже
/// известное.
/// </remarks>
public sealed record TextSearchResult(
    IReadOnlyList<TextSearchMatch> Matches,
    TextSearchError Error = TextSearchError.None);
