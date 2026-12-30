using System.Windows;
using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Services;

/// <summary>Shuts down the WPF application before setup replaces its files.</summary>
public sealed class WpfApplicationLifetime : IApplicationLifetime
{
    /// <inheritdoc />
    public void Shutdown() => Application.Current?.Shutdown();
}
