using Revit.AddinManager.Setup.ViewModels;

namespace Revit.AddinManager.Setup.Design;

/// <summary>Данные времени разработки для предпросмотра окна установщика.</summary>
public sealed class DesignSetupViewModel
{
    /// <summary>Получает шаг, отображаемый в конструкторе.</summary>
    public SetupStep Step { get; } = SetupStep.Welcome;

    /// <summary>Получает подзаголовок страницы приветствия.</summary>
    public string Subtitle { get; } = "Version 1.0.0 · Pre-launch manager for Autodesk Revit .addin manifests.";

    /// <summary>Получает каталог установки.</summary>
    public string InstallDirectory { get; } = @"C:\Program Files\VolocyNazad\Revit.AddinManager";

    /// <summary>Получает выбор ярлыка на рабочем столе.</summary>
    public bool DesktopShortcut { get; set; } = true;

    /// <summary>Получает выбор ярлыка в меню «Пуск».</summary>
    public bool StartMenuShortcut { get; set; } = true;

    /// <summary>Получает выбор запуска после установки.</summary>
    public bool LaunchAfterInstall { get; set; } = true;

    /// <summary>Получает текст состояния выполнения.</summary>
    public string StatusText { get; } = "Installing files...";

    /// <summary>Получает сообщение об ошибке.</summary>
    public string ErrorMessage { get; } = "The installer exited with code 1603. See the setup log for details.";

    /// <summary>Получает путь к журналу установщика.</summary>
    public string LogPath { get; } = @"C:\Users\User\AppData\Local\Volocy\Revit.AddinManager\logs\setup.log";

    /// <summary>Получает, видна ли страница приветствия.</summary>
    public bool IsWelcome => true;

    /// <summary>Получает, видна ли страница выполнения.</summary>
    public bool IsInstalling => false;

    /// <summary>Получает, видна ли страница успешного завершения.</summary>
    public bool IsFinished => false;

    /// <summary>Получает, видна ли страница ошибки.</summary>
    public bool IsFailed => false;

    /// <summary>Получает, разрешено ли закрытие.</summary>
    public bool CanClose => true;
}
