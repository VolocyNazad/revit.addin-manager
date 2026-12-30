namespace AddinManager.Core.Search;

/// <summary>Описывает одно вхождение, найденное в искомом тексте.</summary>
/// <param name="Offset">Индекс первого символа вхождения в исходном тексте, начиная с нуля.</param>
/// <param name="Length">Количество символов во вхождении; ноль для пустого совпадения регулярного выражения.</param>
public readonly record struct TextSearchMatch(int Offset, int Length);
