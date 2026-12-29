using System.IO;
using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Tests.Services;

public sealed class SettingsLocatorTests : IDisposable
{
    private readonly TempDirectorySet _tempDirectories = new();

    [Fact]
    public void Resolve_ReturnsFirstWritableCandidate()
    {
        string root = _tempDirectories.Create();
        Directory.CreateDirectory(root);
        string blocked = Path.Combine(root, "blocked");
        File.WriteAllText(blocked, "file");
        string writable = Path.Combine(root, "writable");

        string resolved = SettingsLocator.Resolve([Path.Combine(blocked, "settings"), writable]);

        Assert.Equal(writable, resolved);
        Assert.True(Directory.Exists(writable));
    }

    [Fact]
    public void Resolve_ReturnsFirstCandidateWhenNoneIsWritable()
    {
        string root = _tempDirectories.Create();
        Directory.CreateDirectory(root);
        string blocked = Path.Combine(root, "blocked");
        File.WriteAllText(blocked, "file");

        Assert.Equal(
            Path.Combine(blocked, "first"),
            SettingsLocator.Resolve([Path.Combine(blocked, "first"), Path.Combine(blocked, "second")]));
    }

    [Fact]
    public void Migrate_CopiesKnownSettingsWithoutOverwritingTarget()
    {
        string root = _tempDirectories.Create();
        string source = Path.Combine(root, "legacy");
        string target = Path.Combine(root, "current");
        Directory.CreateDirectory(source);
        File.WriteAllText(Path.Combine(source, "language.txt"), "Russian");
        File.WriteAllText(Path.Combine(source, "window-settings.json"), "{}");
        File.WriteAllText(Path.Combine(source, "ignored.txt"), "ignored");
        Directory.CreateDirectory(target);
        File.WriteAllText(Path.Combine(target, "language.txt"), "English");

        SettingsLocator.Migrate(source, target);

        Assert.Equal("English", File.ReadAllText(Path.Combine(target, "language.txt")));
        Assert.Equal("{}", File.ReadAllText(Path.Combine(target, "window-settings.json")));
        Assert.False(File.Exists(Path.Combine(target, "ignored.txt")));
    }

    /// <inheritdoc />
    public void Dispose() => _tempDirectories.Dispose();
}
