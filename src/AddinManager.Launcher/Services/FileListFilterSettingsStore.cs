using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Services;

/// <summary>
/// Файл осей списка рядом с выбором языка и темы: путь собирает композиция. Битый или недоступный
/// файл даёт <see cref="FileListQuery.Default"/>, а неудачная запись просто не запоминает оси —
/// настройки это удобство, а не данные, поэтому оба случая тихие (см. политику логирования).
/// </summary>
/// <param name="storagePath">Файл осей списка.</param>
public sealed class FileListFilterSettingsStore(string storagePath) : IListFilterSettingsStore, IDisposable
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly DebouncedSettingsWriter _writer = new();

    /// <inheritdoc />
    public FileListQuery Load()
    {
        if (string.IsNullOrWhiteSpace(storagePath)) return FileListQuery.Default;
        try
        {
            if (!File.Exists(storagePath))
                return FileListQuery.Default;

            FileListQuery? saved = JsonSerializer.Deserialize<FileListQuery>(
                File.ReadAllText(storagePath),
                SerializerOptions);
            return saved is null ? FileListQuery.Default : Normalize(saved);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            // Битые настройки — те же умолчания, что при первом запуске.
            return FileListQuery.Default;
        }
    }

    /// <inheritdoc />
    public void Save(FileListQuery query)
    {
        if (string.IsNullOrWhiteSpace(storagePath)) return;
        try
        {
            string? directory = Path.GetDirectoryName(storagePath);
            if (directory is not null)
                Directory.CreateDirectory(directory);

            _writer.Schedule(storagePath, JsonSerializer.Serialize(query, SerializerOptions));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Настройки — удобство, а не данные: без прав на запись оси просто не запомнятся.
        }
    }

    /// <inheritdoc />
    public void Dispose() => _writer.Dispose();

    /// <summary>Приводит прочитанные оси к допустимым: чужие значения и два флага группировки сразу.</summary>
    private static FileListQuery Normalize(FileListQuery saved)
    {
        FileListQuery query = saved with
        {
            Scope = Enum.IsDefined(saved.Scope) ? saved.Scope : ScopeFilter.All,
            Enabled = Enum.IsDefined(saved.Enabled) ? saved.Enabled : EnabledFilter.All,
            SortOrder = Enum.IsDefined(saved.SortOrder) ? saved.SortOrder : ListSortOrder.Name,
            SearchText = string.IsNullOrWhiteSpace(saved.SearchText) ? null : saved.SearchText,
        };

        // Группировка взаимоисключающая: в файле могли оказаться оба флага, оставляем первую ось.
        return query.GroupByScope && query.GroupByVersion ? query with { GroupByVersion = false } : query;
    }
}
