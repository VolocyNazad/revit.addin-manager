namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Starts the installed launcher.</summary>
public interface ILauncherProcessLauncher
{
    /// <summary>Starts the launcher executable from the install directory.</summary>
    /// <param name="installDirectory">The installation directory.</param>
    void Launch(string installDirectory);
}
