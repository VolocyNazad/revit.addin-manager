using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Хранилище осей списка в памяти: что прочитано при старте и что записано после правок.</summary>
/// <param name="saved">Сохранённые с прошлого запуска оси; <see langword="null"/> — файла не было.</param>
internal sealed class FakeListFilterSettingsStore(FileListQuery? saved = null) : IListFilterSettingsStore
{
    /// <summary>Текущие сохранённые оси; <see langword="null"/> — файла не было.</summary>
    public FileListQuery? Saved { get; set; } = saved;

    /// <summary>Все записи в порядке вызовов.</summary>
    public List<FileListQuery> Saves { get; } = [];

    /// <inheritdoc />
    public FileListQuery Load() => Saved ?? FileListQuery.Default;

    /// <inheritdoc />
    public void Save(FileListQuery query)
    {
        Saved = query;
        Saves.Add(query);
    }
}
