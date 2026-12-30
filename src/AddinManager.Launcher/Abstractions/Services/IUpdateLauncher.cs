namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Starts the downloaded setup executable in silent update mode.</summary>
public interface IUpdateLauncher
{
    /// <summary>Starts the setup executable with silent install and launch-after-install options.</summary>
    /// <param name="setupPath">The verified setup executable path.</param>
    void Start(string setupPath);
}
