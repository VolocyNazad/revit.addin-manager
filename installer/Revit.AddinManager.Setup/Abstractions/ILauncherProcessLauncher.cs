namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Запускает установленный лаунчер.</summary>
public interface ILauncherProcessLauncher
{
    /// <summary>Запускает исполняемый файл лаунчера из каталога установки.</summary>
    /// <param name="installDirectory">Каталог установки.</param>
    void Launch(string installDirectory);
}
