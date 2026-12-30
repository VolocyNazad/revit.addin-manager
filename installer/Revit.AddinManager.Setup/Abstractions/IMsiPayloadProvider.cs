using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Provides the MSI file that setup should install.</summary>
public interface IMsiPayloadProvider
{
    /// <summary>Returns the MSI to install, extracting the embedded payload when needed.</summary>
    /// <param name="explicitMsiPath">An explicit MSI path from the command line, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A payload lease that deletes temporary files on dispose.</returns>
    Task<MsiPayload> AcquireAsync(string? explicitMsiPath, CancellationToken cancellationToken);
}
