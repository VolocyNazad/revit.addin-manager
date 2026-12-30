namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Ends the launcher process after the update setup has been started.</summary>
public interface IApplicationLifetime
{
    /// <summary>Requests the launcher to shut down.</summary>
    void Shutdown();
}
