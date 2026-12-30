using System.Text.RegularExpressions;

namespace AddinManager.Core.Search;

/// <summary>Находит вхождения буквального запроса или запроса-регулярного выражения в тексте.</summary>
/// <remarks>
/// Движок не зависит от UI и не хранит состояния: он только сравнивает строки и никогда не обращается
/// к файловой системе, WPF или Revit. Поиск останавливается после <see cref="MatchLimit"/> совпадений,
/// а регулярное выражение ограничено <see cref="RegexTimeout"/>; в обоих случаях возвращаются
/// совпадения, найденные до остановки. Вхождения не перекрываются: следующий поиск начинается после
/// предыдущего совпадения, поэтому <c>aa</c> в <c>aaa</c> находится один раз.
/// </remarks>
public static class TextSearchEngine
{
    /// <summary>Максимальное число совпадений, возвращаемых одним поиском.</summary>
    public const int MatchLimit = 10_000;

    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(250);

    private static readonly TextSearchResult EmptyResult = new([]);

    /// <summary>Находит вхождения <paramref name="query"/> в <paramref name="text"/>.</summary>
    /// <param name="text">Искомый текст; <see langword="null"/> считается пустым.</param>
    /// <param name="query">Буквальный текст или регулярное выражение для поиска; <see langword="null"/> считается пустым.</param>
    /// <param name="options">Как истолковывать запрос.</param>
    /// <returns>Совпадения и причину ранней остановки поиска, если она была.</returns>
    /// <exception cref="ArgumentNullException">Значение <paramref name="options"/> равно <see langword="null"/>.</exception>
    /// <remarks>
    /// Значение <see langword="null"/>, пустой запрос или запрос из одних пробельных символов возвращает
    /// пустой результат без ошибки, чтобы вызывающий код мог запускать движок при каждом нажатии клавиши.
    /// Буквальный запрос сравнивается с <see cref="StringComparison.Ordinal"/> или, если
    /// <see cref="TextSearchOptions.MatchCase"/> не задан, с <see cref="StringComparison.OrdinalIgnoreCase"/>;
    /// регулярное выражение компилируется с <see cref="RegexOptions.CultureInvariant"/> и, если
    /// <see cref="TextSearchOptions.MatchCase"/> не задан, с <see cref="RegexOptions.IgnoreCase"/>.
    /// Недопустимый шаблон возвращает <see cref="TextSearchError.InvalidPattern"/> и ни одного совпадения.
    /// Регулярное выражение, превысившее бюджет времени, возвращает <see cref="TextSearchError.Timeout"/>
    /// вместе с уже найденными совпадениями. Пустое совпадение регулярного выражения сдвигается на один
    /// символ, поэтому шаблон вроде <c>x*</c> не может зациклиться. Смещения и длины индексируют исходный
    /// текст, поэтому совпадение, пересекающее перенос строки, включает перенос строки в свою длину.
    /// </remarks>
    public static TextSearchResult Find(string? text, string? query, TextSearchOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(query) || string.IsNullOrEmpty(text))
        {
            return EmptyResult;
        }

        return options.UseRegex
            ? FindRegex(text, query, options)
            : FindLiteral(text, query, options);
    }

    private static TextSearchResult FindLiteral(string text, string query, TextSearchOptions options)
    {
        StringComparison comparison = options.MatchCase
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;
        List<TextSearchMatch> matches = [];

        int start = 0;
        while (start <= text.Length - query.Length)
        {
            int offset = text.IndexOf(query, start, comparison);
            if (offset < 0)
            {
                break;
            }

            if (options.WholeWords && !IsWholeWord(text, offset, query.Length))
            {
                // The candidate starts inside a longer word; the next candidate may still begin one character later.
                start = offset + 1;
                continue;
            }

            matches.Add(new TextSearchMatch(offset, query.Length));
            if (matches.Count >= MatchLimit)
            {
                break;
            }

            start = offset + query.Length;
        }

        return new TextSearchResult(matches);
    }

    private static TextSearchResult FindRegex(string text, string query, TextSearchOptions options)
    {
        string pattern = options.WholeWords ? $@"(?<!\w)(?:{query})(?!\w)" : query;
        RegexOptions regexOptions = RegexOptions.CultureInvariant;
        if (!options.MatchCase)
        {
            regexOptions |= RegexOptions.IgnoreCase;
        }

        Regex regex;
        try
        {
            regex = new Regex(pattern, regexOptions, RegexTimeout);
        }
        catch (ArgumentException)
        {
            return new TextSearchResult([], TextSearchError.InvalidPattern);
        }

        List<TextSearchMatch> matches = [];
        int start = 0;
        try
        {
            while (start <= text.Length)
            {
                Match match = regex.Match(text, start);
                if (!match.Success)
                {
                    break;
                }

                matches.Add(new TextSearchMatch(match.Index, match.Length));
                if (matches.Count >= MatchLimit)
                {
                    break;
                }

                // An empty match would otherwise be found at the same index forever.
                start = match.Index + Math.Max(match.Length, 1);
            }
        }
        catch (RegexMatchTimeoutException)
        {
            return new TextSearchResult(matches, TextSearchError.Timeout);
        }

        return new TextSearchResult(matches);
    }

    private static bool IsWholeWord(string text, int offset, int length)
    {
        if (offset > 0 && IsWordCharacter(text[offset - 1]))
        {
            return false;
        }

        int end = offset + length;
        return end >= text.Length || !IsWordCharacter(text[end]);
    }

    private static bool IsWordCharacter(char value) => char.IsLetterOrDigit(value) || value == '_';
}
