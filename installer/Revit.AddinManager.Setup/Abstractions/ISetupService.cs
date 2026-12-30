using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Runs the complete installation workflow.</summary>
public interface ISetupService
{
    /// <summary>Installs the MSI using the supplied options.</summary>
    /// <param name="options">The installation options.</param>
    /// <param name="progress">An optional progress text sink.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The installation result.</returns>
    Task<InstallResult> InstallAsync(SetupOptions options, IProgress<string>? progress, CancellationToken cancellationToken);
}
