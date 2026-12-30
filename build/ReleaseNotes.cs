using System.Text;

namespace Revit.AddinManager.Build;

/// <summary>Строит описание GitHub-релиза из раздела выпущенной версии в <c>CHANGELOG.md</c>.</summary>
internal static class ReleaseNotes
{
    /// <summary>Извлекает раздел журнала изменений для версии <paramref name="version"/> в виде заметок к релизу в формате Markdown.</summary>
    /// <param name="changelogPath">Путь к <c>CHANGELOG.md</c>.</param>
    /// <param name="version">Выпущенная версия без префикса <c>v</c>.</param>
    /// <param name="repositoryUrl">
    /// Веб-адрес репозитория, используемый для ссылки на полный журнал изменений, или <see langword="null"/>, чтобы не добавлять ссылку.
    /// </param>
    /// <returns>Тело раздела без заголовка версии, за которым следует необязательная ссылка на журнал изменений.</returns>
    /// <exception cref="InvalidOperationException">Версия не имеет раздела, или раздел пуст.</exception>
    /// <remarks>
    /// Раздел простирается от заголовка <c>## [version]</c> до следующего заголовка второго уровня. Ссылка
    /// указывает на якорь заголовка в журнале изменений на теге релиза, поэтому продолжает показывать выпущенный текст.
    /// </remarks>
    public static string Create(string changelogPath, string version, string? repositoryUrl)
    {
        string[] lines = File.ReadAllLines(changelogPath);
        string headingPrefix = $"## [{version}]";
        int start = Array.FindIndex(lines, line => line.StartsWith(headingPrefix, StringComparison.Ordinal));
        if (start < 0)
            throw new InvalidOperationException($"CHANGELOG.md has no '{headingPrefix}' section.");

        int end = Array.FindIndex(lines, start + 1, line => line.StartsWith("## ", StringComparison.Ordinal));
        if (end < 0)
            end = lines.Length;

        string body = string.Join('\n', lines[(start + 1)..end]).Trim();
        if (body.Length == 0)
            throw new InvalidOperationException($"The '{headingPrefix}' section of CHANGELOG.md is empty.");

        if (string.IsNullOrWhiteSpace(repositoryUrl))
            return body + "\n";

        string anchor = CreateHeadingAnchor(lines[start][3..]);
        return $"{body}\n\n**Full changelog:** {repositoryUrl}/blob/v{version}/CHANGELOG.md#{anchor}\n";
    }

    // Mirrors GitHub's heading anchors: lower-case, punctuation removed, each space replaced by a hyphen.
    private static string CreateHeadingAnchor(string heading)
    {
        var anchor = new StringBuilder(heading.Length);
        foreach (char character in heading.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character) || character is '-' or '_')
                anchor.Append(character);
            else if (character == ' ')
                anchor.Append('-');
        }

        return anchor.ToString();
    }
}
