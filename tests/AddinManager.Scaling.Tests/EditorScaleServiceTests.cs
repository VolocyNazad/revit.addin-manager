using System.IO;
using AddinManager.Scaling;
using AddinManager.Testing;
using Xunit;

namespace AddinManager.Scaling.Tests;

/// <summary>Выбор масштаба редактора разметки: сохранение, откат при битом файле и диапазон 75–200 %.</summary>
public sealed class EditorScaleServiceTests : IDisposable
{
    private readonly TempDirectorySet _tempDirectories = new();

    [Fact]
    public void MissingFile_DefaultsTo100Percent()
    {
        var service = new EditorScaleService(NewPath());

        Assert.Equal(EditorScaleService.DefaultPercent, service.ScalePercent);
        Assert.Equal(1.0, service.ScaleFactor);
    }

    [Fact]
    public void SetScalePercent_PersistsAcrossInstances()
    {
        string path = NewPath();
        new EditorScaleService(path).SetScalePercent(150);

        var reloaded = new EditorScaleService(path);

        Assert.Equal(150, reloaded.ScalePercent);
        Assert.Equal(1.5, reloaded.ScaleFactor, precision: 6);
    }

    [Theory]
    [InlineData("not-a-scale")]
    [InlineData("0")]
    [InlineData("74")]
    [InlineData("201")]
    public void InvalidFile_DefaultsTo100Percent(string content)
    {
        string path = NewPath();
        File.WriteAllText(path, content);

        Assert.Equal(EditorScaleService.DefaultPercent, new EditorScaleService(path).ScalePercent);
    }

    [Theory]
    [InlineData(10, EditorScaleService.MinimumPercent)]
    [InlineData(500, EditorScaleService.MaximumPercent)]
    [InlineData(175, 175)]
    public void SetScalePercent_ClampsToAllowedRange(int requested, int expected)
    {
        var service = new EditorScaleService(NewPath());

        service.SetScalePercent(requested);

        Assert.Equal(expected, service.ScalePercent);
    }

    [Fact]
    public void EmptyPath_KeepsChoiceInMemory()
    {
        var service = new EditorScaleService(string.Empty);

        service.SetScalePercent(150);

        Assert.Equal(150, service.ScalePercent);
        Assert.Equal(1.5, service.ScaleFactor, precision: 6);
    }

    private string NewPath()
    {
        string directory = _tempDirectories.Create();
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, "editor-scale.txt");
    }

    /// <inheritdoc />
    public void Dispose() => _tempDirectories.Dispose();
}
