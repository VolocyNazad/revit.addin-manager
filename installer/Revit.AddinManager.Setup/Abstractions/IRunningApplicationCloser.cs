namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Closes running copies of the launcher before the MSI replaces its files.</summary>
public interface IRunningApplicationCloser
{
    /// <summary>Asks running copies to close and ends any that remain.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task CloseAsync(CancellationToken cancellationToken);
}
