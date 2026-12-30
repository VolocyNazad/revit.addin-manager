using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Runs one guarded update check with a timeout and classifies its result.</summary>
public interface IUpdateService
{
    /// <summary>Checks for updates without overlapping another running check.</summary>
    /// <param name="manualCheck">Whether the user explicitly requested the check.</param>
    /// <param name="cancellationToken">Cancels the check when the launcher closes.</param>
    /// <returns>The classified update outcome.</returns>
    Task<UpdateOutcome> CheckAsync(bool manualCheck, CancellationToken cancellationToken = default);
}
