namespace AddinManager.Core.Manifests;

/// <summary>Виды структурных проблем, найденных в манифесте или в одной из его записей.</summary>
public enum ManifestIssueKind
{
    /// <summary>В файле нет ни одной записи <c>AddIn</c>.</summary>
    NoEntries,

    /// <summary>Обязательное поле пустое; запись — незавершённый черновик.</summary>
    EmptyRequiredValue,

    /// <summary>Значение <c>Type</c> записи не относится к типам, понятным этому приложению.</summary>
    UnknownEntryType,

    /// <summary>Один и тот же <c>AddInId</c> встречается более чем в одной записи одного файла.</summary>
    DuplicateAddInIdInFile,
}

/// <summary>Одна структурная проблема: её вид и запись, к которой она относится, если такая есть.</summary>
/// <param name="Kind">Что именно не так.</param>
/// <param name="AddInId">Идентификатор затронутой записи, если проблема относится к записи.</param>
/// <param name="RawType">Нераспознанное значение <c>Type</c>, если проблема в неизвестном типе.</param>
public sealed record ManifestIssue(
    ManifestIssueKind Kind,
    Guid? AddInId = null,
    string? RawType = null);

/// <summary>
/// Единый набор структурных правил для манифеста <c>.addin</c>. Парсер, строки списка и редактор
/// разметки спрашивают этот класс, а не повторяют проверки; пустые обязательные значения — это
/// предупреждение черновика, а не ошибка загрузки, а дубликат <c>AddInId</c> оставляет файл
/// читаемым, чтобы пользователь мог его исправить.
/// </summary>
public static class AddinManifestValidator
{
    private static readonly IReadOnlyList<ManifestIssue> NoIssues = [];

    /// <summary>Проверяет весь манифест.</summary>
    /// <param name="manifest">Разобранный манифест.</param>
    /// <returns>Найденные проблемы в порядке их показа пользователю.</returns>
    public static IReadOnlyList<ManifestIssue> Validate(AddinManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        if (manifest.Entries.Count == 0)
            return [new ManifestIssue(ManifestIssueKind.NoEntries)];

        var issues = new List<ManifestIssue>();
        foreach (AddinEntry entry in manifest.Entries)
            AddEntryIssues(entry, issues);

        foreach (Guid duplicatedAddInId in FindDuplicateAddInIds(manifest.Entries))
            issues.Add(new ManifestIssue(ManifestIssueKind.DuplicateAddInIdInFile, duplicatedAddInId));

        return issues.Count == 0 ? NoIssues : issues;
    }

    /// <summary>Проверяет собственную запись на её проблемы (не дубликаты с другими записями).</summary>
    /// <param name="entry">Проверяемая запись.</param>
    /// <returns>Проблемы конкретной записи; пусто, если запись заполнена и распознана.</returns>
    public static IReadOnlyList<ManifestIssue> ValidateEntry(AddinEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        var issues = new List<ManifestIssue>(capacity: 2);
        AddEntryIssues(entry, issues);
        return issues.Count == 0 ? NoIssues : issues;
    }

    private static void AddEntryIssues(AddinEntry entry, List<ManifestIssue> issues)
    {
        if (string.IsNullOrWhiteSpace(entry.AssemblyPath) || string.IsNullOrWhiteSpace(entry.FullClassName))
            issues.Add(new ManifestIssue(ManifestIssueKind.EmptyRequiredValue, entry.AddInId));

        if (entry.Type == AddinEntryType.Unknown)
            issues.Add(new ManifestIssue(ManifestIssueKind.UnknownEntryType, entry.AddInId, entry.RawType));
    }

    /// <summary>Находит идентификаторы, встречающиеся более чем в одной записи одного файла.</summary>
    /// <param name="entries">Записи одного файла.</param>
    /// <returns>Продублированные идентификаторы.</returns>
    public static IReadOnlySet<Guid> FindDuplicateAddInIds(IReadOnlyCollection<AddinEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        var seen = new HashSet<Guid>();
        var duplicated = new HashSet<Guid>();
#pragma warning disable S3267 // Цикл без LINQ: GroupBy/Distinct здесь добавляют итераторы и промежуточные коллекции.
        foreach (AddinEntry entry in entries)
        {
            if (!seen.Add(entry.AddInId))
                duplicated.Add(entry.AddInId);
        }
#pragma warning restore S3267

        return duplicated;
    }

    /// <summary>Сопоставляет сырой атрибут <c>Type</c> с типом записи; неизвестное значение становится <see cref="AddinEntryType.Unknown"/>.</summary>
    /// <param name="rawType">Сырое значение атрибута или <see langword="null"/>, если атрибут отсутствует.</param>
    /// <returns>Разобранный тип записи.</returns>
    public static AddinEntryType ParseEntryType(string? rawType)
    {
        if (rawType is null)
            return AddinEntryType.Unknown;

        if (string.Equals(rawType, "Application", StringComparison.OrdinalIgnoreCase))
            return AddinEntryType.Application;

        if (string.Equals(rawType, "DBApplication", StringComparison.OrdinalIgnoreCase))
            return AddinEntryType.DBApplication;

        if (string.Equals(rawType, "Command", StringComparison.OrdinalIgnoreCase))
            return AddinEntryType.Command;

        return AddinEntryType.Unknown;
    }

    /// <summary>Возвращает, является ли сырое значение <c>Type</c> одним из типов, понятных этому приложению.</summary>
    /// <param name="rawType">Сырое значение атрибута.</param>
    /// <returns><see langword="true"/> для распознанного типа.</returns>
    public static bool IsRecognizedEntryType(string? rawType) =>
        ParseEntryType(rawType) != AddinEntryType.Unknown;
}
