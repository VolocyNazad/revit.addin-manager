using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>
/// Сохранённые оси списка файлов между запусками: поиск, фильтры, сортировка и группировка.
/// Оси — это <see cref="FileListQuery"/>, тот же снимок, по которому вид настраивает себя.
/// </summary>
public interface IListFilterSettingsStore
{
    /// <summary>Читает сохранённые оси; без файла или с битым файлом — <see cref="FileListQuery.Default"/>.</summary>
    /// <returns>Снимок осей для первого показа списка.</returns>
    FileListQuery Load();

    /// <summary>Запоминает оси списка; ошибка записи не мешает работе списка.</summary>
    /// <param name="query">Текущий снимок осей.</param>
    void Save(FileListQuery query);
}
