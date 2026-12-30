namespace AddinManager.Launcher.Services;

/// <summary>Classifies the outcome of one launcher update check.</summary>
public enum UpdateOutcomeKind
{
    /// <summary>No user-facing action is needed.</summary>
    Ignore,

    /// <summary>A trusted release page can be offered to the user.</summary>
    UpdateAvailable,

    /// <summary>The current version is up to date.</summary>
    UpToDate,

    /// <summary>The check failed and the user should see the reason.</summary>
    Error,

    /// <summary>Another update check is already running.</summary>
    Busy
}

/// <summary>Describes the user-facing result of one update check.</summary>
/// <param name="Kind">The classified outcome.</param>
/// <param name="Version">The available version when an update is available.</param>
/// <param name="CurrentVersion">The installed version reported by the checker.</param>
/// <param name="ReleasePage">The trusted release page when an update is available.</param>
/// <param name="Error">The failure reason when the check failed.</param>
/// <param name="InstallerUrl">The trusted setup installer URL when in-app update is possible.</param>
public sealed record UpdateOutcome(
    UpdateOutcomeKind Kind,
    string? Version = null,
    string? CurrentVersion = null,
    string? ReleasePage = null,
    string? Error = null,
    string? InstallerUrl = null);
