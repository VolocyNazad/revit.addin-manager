using AddinManager.Core.Manifests;

namespace AddinManager.Core.Storage;

/// <summary>
/// Межфайловые правила <c>AddInId</c>, общие для списка плагинов, зоны записей и редактора разметки.
/// Дубликаты учитываются только внутри одной версии Revit, а файл определяется по
/// <see cref="AddinFileIdentity"/>, а не по пути, потому что строки обновляются и пересоздаются.
/// </summary>
public static class AddinFileDuplicates
{
    /// <summary>
    /// Находит идентификаторы, встречающиеся в другом файле той же версии Revit. Сам файл исключается
    /// по идентичности, поэтому его собственные записи никогда не делают идентификатор межфайловым
    /// дубликатом.
    /// </summary>
    /// <param name="file">Файл, который проверяет вызывающий код.</param>
    /// <param name="files">Все просканированные файлы всех версий и областей.</param>
    /// <returns>Идентификаторы, найденные в других файлах той же версии; пусто, если таких нет.</returns>
    public static HashSet<Guid> FindInOtherFiles(AddinFile file, IEnumerable<AddinFile> files)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(files);

        var otherIds = new HashSet<Guid>();
        foreach (AddinFile candidate in files)
        {
            if (candidate.Version != file.Version)
                continue;
            if (candidate.Identity == file.Identity)
                continue;
            foreach (AddinEntry entry in candidate.Manifest.Entries)
                otherIds.Add(entry.AddInId);
        }

        return otherIds;
    }

    /// <summary>
    /// Находит идентификаторы, встречающиеся как минимум в двух разных файлах одной версии Revit.
    /// Идентификатор, повторяющийся внутри одного файла, не является межфайловым дубликатом.
    /// </summary>
    /// <param name="files">Все просканированные файлы всех версий и областей.</param>
    /// <returns>
    /// Продублированные идентификаторы, сгруппированные по версии Revit; версии без межфайловых дубликатов опускаются.
    /// </returns>
    public static Dictionary<string, HashSet<Guid>> FindDuplicatedByVersion(IEnumerable<AddinFile> files)
    {
        ArgumentNullException.ThrowIfNull(files);

        var filesByIdentity = new Dictionary<(string Version, Guid AddInId), HashSet<AddinFileIdentity>>();
        foreach (AddinFile file in files)
        {
            var seenIds = new HashSet<Guid>();
#pragma warning disable S3267 // Цикл без LINQ: Select/Distinct на каждый файл дают лишние итераторы.
            foreach (AddinEntry entry in file.Manifest.Entries)
            {
                Guid addInId = entry.AddInId;
                if (!seenIds.Add(addInId))
                    continue;

                (string Version, Guid AddInId) key = (file.Version, addInId);
                if (!filesByIdentity.TryGetValue(key, out HashSet<AddinFileIdentity>? identities))
                    filesByIdentity[key] = identities = [];
                identities.Add(file.Identity);
            }
#pragma warning restore S3267
        }

        var duplicatedByVersion = new Dictionary<string, HashSet<Guid>>(StringComparer.Ordinal);
        foreach (KeyValuePair<(string Version, Guid AddInId), HashSet<AddinFileIdentity>> pair in filesByIdentity)
        {
            if (pair.Value.Count < 2)
                continue;
            if (!duplicatedByVersion.TryGetValue(pair.Key.Version, out HashSet<Guid>? duplicatedIds))
                duplicatedByVersion[pair.Key.Version] = duplicatedIds = [];
            duplicatedIds.Add(pair.Key.AddInId);
        }

        return duplicatedByVersion;
    }
}
