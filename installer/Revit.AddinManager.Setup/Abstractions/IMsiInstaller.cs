using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Runs msiexec for the Revit.AddinManager MSI.</summary>
public interface IMsiInstaller
{
    /// <summary>Installs the MSI with the supplied options.</summary>
    /// <param name="options">The msiexec options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mapped msiexec result.</returns>
    Task<MsiInstallResult> InstallAsync(MsiInstallOptions options, CancellationToken cancellationToken);
}
