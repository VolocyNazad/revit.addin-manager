namespace AddinManager.Core.Storage;

/// <summary>
/// Файловая структура папок плагинов Revit и правило папки отключённых, общие для хранилища,
/// наблюдателя изменений и нормализации имён, чтобы пути определялись в одном месте.
/// </summary>
internal static class AddinFolderLayout
{
    internal const string DisabledFolderName = "disabled";
    internal const string AddinFilePattern = "*.addin";
    internal const string AddinFileExtension = ".addin";

    /// <summary>Строит не зависящий от версии корень плагинов внутри пользовательского или машинного базового каталога.</summary>
    internal static string GetAddinsRoot(string baseDirectory) =>
        Path.Combine(baseDirectory, "Autodesk", "Revit", "Addins");

    /// <summary>Строит папку версии Revit внутри пользовательского или машинного базового каталога.</summary>
    internal static string GetVersionRoot(string baseDirectory, string version) =>
        Path.Combine(GetAddinsRoot(baseDirectory), version);

    /// <summary>
    /// Возвращает папку, содержащую файл для запрошенного состояния: саму папку версии для
    /// включённого файла, в противном случае её дочернюю <c>disabled/</c>.
    /// </summary>
    internal static string GetFileFolder(string versionRoot, bool enabled) =>
        enabled ? versionRoot : Path.Combine(versionRoot, DisabledFolderName);
}
