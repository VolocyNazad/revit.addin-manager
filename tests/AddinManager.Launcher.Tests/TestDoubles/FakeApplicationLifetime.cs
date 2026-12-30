using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Counts shutdown requests made by the view model.</summary>
public sealed class FakeApplicationLifetime : IApplicationLifetime
{
    /// <summary>Gets the number of shutdown requests.</summary>
    public int ShutdownCount { get; private set; }

    /// <inheritdoc />
    public void Shutdown() => ShutdownCount++;
}
