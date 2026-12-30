using System.Windows;
using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Services;

/// <summary>Завершает WPF-приложение до того, как установщик заменит его файлы.</summary>
public sealed class WpfApplicationLifetime : IApplicationLifetime
{
    /// <inheritdoc />
    public void Shutdown() => Application.Current?.Shutdown();
}
