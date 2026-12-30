namespace AddinManager.Core.Search;

/// <summary>Описывает причину, по которой поиск остановился раньше, чем охватил весь текст.</summary>
public enum TextSearchError
{
    /// <summary>Поиск завершён; <see cref="TextSearchResult.Matches"/> содержит все вхождения до предела совпадений.</summary>
    None,

    /// <summary>Шаблон регулярного выражения недопустим, поэтому поиск не выполнялся.</summary>
    InvalidPattern,

    /// <summary>Регулярное выражение превысило бюджет времени; совпадения, найденные до этого, возвращаются.</summary>
    Timeout,
}
