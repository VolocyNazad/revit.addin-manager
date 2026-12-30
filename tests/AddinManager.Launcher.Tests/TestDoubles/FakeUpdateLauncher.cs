using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Records setup paths passed to <see cref="IUpdateLauncher.Start"/>.</summary>
public sealed class FakeUpdateLauncher : IUpdateLauncher
{
    /// <summary>Gets the setup paths that were started.</summary>
    public List<string> StartedPaths { get; } = [];

    /// <summary>Gets or sets an optional exception thrown on start.</summary>
    public Exception? Exception { get; set; }

    /// <inheritdoc />
    public void Start(string setupPath)
    {
        if (Exception is not null)
            throw Exception;

        StartedPaths.Add(setupPath);
    }
}
