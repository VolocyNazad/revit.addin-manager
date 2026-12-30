namespace Revit.AddinManager.Setup.Models;

/// <summary>The outcome of an installation run.</summary>
public enum InstallOutcome
{
    /// <summary>The MSI completed successfully.</summary>
    Success,

    /// <summary>The MSI completed successfully and requires a restart.</summary>
    SuccessRebootRequired,

    /// <summary>The MSI was cancelled before it finished.</summary>
    Canceled,

    /// <summary>The installation failed.</summary>
    Failed,
}

/// <summary>The result returned by the setup service.</summary>
/// <param name="Outcome">The installation outcome.</param>
/// <param name="ExitCode">The process exit code, when available.</param>
/// <param name="ErrorMessage">A user-facing error message for a failed run.</param>
public sealed record InstallResult(InstallOutcome Outcome, int? ExitCode = null, string? ErrorMessage = null);
