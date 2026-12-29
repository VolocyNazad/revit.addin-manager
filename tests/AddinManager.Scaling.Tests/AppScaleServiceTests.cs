using System.IO;
using AddinManager.Scaling;
using AddinManager.Testing;
using Xunit;

namespace AddinManager.Scaling.Tests;

/// <summary>Выбор масштаба интерфейса: сохранение, откат при битом файле и допустимый диапазон.</summary>
public sealed class AppScaleServiceTests : IDisposable
{
    private readonly TempDirectorySet _tempDirectories = new();

    [Fact]
    public void MissingFile_DefaultsTo100Percent()
    {
        var service = new AppScaleService(NewPath());

        Assert.Equal(AppScaleService.DefaultPercent, service.ScalePercent);
        Assert.Equal(1.0, service.ScaleFactor);
    }

    [Fact]
    public void SetScalePercent_PersistsAcrossInstances()
    {
        string path = NewPath();
        new AppScaleService(path).SetScalePercent(110);

        var reloaded = new AppScaleService(path);

        Assert.Equal(110, reloaded.ScalePercent);
        Assert.Equal(1.1, reloaded.ScaleFactor, precision: 6);
    }

    [Theory]
    [InlineData("not-a-scale")]
    [InlineData("0")]
    [InlineData("74")]
    [InlineData("126")]
    public void InvalidFile_DefaultsTo100Percent(string content)
    {
        string path = NewPath();
        File.WriteAllText(path, content);

        Assert.Equal(AppScaleService.DefaultPercent, new AppScaleService(path).ScalePercent);
    }

    [Theory]
    [InlineData(10, AppScaleService.MinimumPercent)]
    [InlineData(500, AppScaleService.MaximumPercent)]
    [InlineData(110, 110)]
    public void SetScalePercent_ClampsToAllowedRange(int requested, int expected)
    {
        var service = new AppScaleService(NewPath());

        service.SetScalePercent(requested);

        Assert.Equal(expected, service.ScalePercent);
    }

    [Fact]
    public void EmptyPath_KeepsChoiceInMemory()
    {
        var service = new AppScaleService(string.Empty);

        service.SetScalePercent(120);

        Assert.Equal(120, service.ScalePercent);
        Assert.Equal(1.2, service.ScaleFactor, precision: 6);
    }

    private string NewPath()
    {
        string directory = _tempDirectories.Create();
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, "scale.txt");
    }

    /// <inheritdoc />
    public void Dispose() => _tempDirectories.Dispose();
}
