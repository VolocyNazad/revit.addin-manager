namespace Revit.AddinManager.Setup.Models;

/// <summary>Выборы, передаваемые в один запуск установки.</summary>
/// <param name="InstallDirectory">Целевой каталог, передаваемый MSI-пакету.</param>
/// <param name="DesktopShortcut">Создавать ли ярлык на рабочем столе.</param>
/// <param name="StartMenuShortcut">Создавать ли ярлык в меню «Пуск».</param>
/// <param name="LaunchAfterInstall">Запускать ли лаунчер после успешной установки.</param>
/// <param name="MsiPath">Явный путь к MSI-файлу или <see langword="null"/> для встроенного пакета.</param>
public sealed record SetupOptions(
    string InstallDirectory,
    bool DesktopShortcut,
    bool StartMenuShortcut,
    bool LaunchAfterInstall,
    string? MsiPath);
