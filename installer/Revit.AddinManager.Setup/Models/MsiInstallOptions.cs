namespace Revit.AddinManager.Setup.Models;

/// <summary>Значения, передаваемые в один запуск установки msiexec.</summary>
/// <param name="MsiPath">Путь к MSI-файлу.</param>
/// <param name="LogPath">Путь к подробному журналу msiexec.</param>
/// <param name="InstallDirectory">Целевой каталог.</param>
/// <param name="DesktopShortcut">Создавать ли ярлык на рабочем столе.</param>
/// <param name="StartMenuShortcut">Создавать ли ярлык в меню «Пуск».</param>
public sealed record MsiInstallOptions(
    string MsiPath,
    string LogPath,
    string InstallDirectory,
    bool DesktopShortcut,
    bool StartMenuShortcut);

/// <summary>Необработанный результат одного процесса msiexec.</summary>
/// <param name="Outcome">Сопоставленный результат.</param>
/// <param name="ExitCode">Код выхода процесса.</param>
public sealed record MsiInstallResult(InstallOutcome Outcome, int ExitCode);
