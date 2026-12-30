namespace AddinManager.Core.Abstractions.Installations;

/// <summary>
/// Версии Revit, установленные на этой машине. Фильтры UI и выбор версии показывают только их,
/// поэтому неустановленная версия не занимает чип. Проба сообщает только поддерживаемые версии
/// (см. <see cref="RevitVersionCatalog"/>).
/// </summary>
public interface IInstalledRevitVersions
{
    /// <summary>
    /// Возвращает установленные поддерживаемые версии, от старой к новой. Если проба установки
    /// недоступна или ничего не находит, возвращаются все поддерживаемые версии, чтобы UI оставался
    /// рабочим; откат записывается в лог.
    /// </summary>
    IReadOnlyList<string> GetVersions();
}
