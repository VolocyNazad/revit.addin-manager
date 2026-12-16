using System.IO;
using AddinManager.Core.Abstractions.Parsing;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using Microsoft.Extensions.Logging.Abstractions;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>Масштаб редактора разметки: подпись, тултип, кегль, пресеты и шаги колесом.</summary>
public sealed class MarkupViewModelEditorScaleTests : IDisposable
{
    private readonly TempDirectorySet _tempDirectories = new();
    private readonly IAddinManifestParser _parser =
        new LinqToXmlAddinManifestParser(TestLocalization.For<LinqToXmlAddinManifestParser>());

    [Fact]
    public void Initial_ShowsCurrentScaleAndBaseFontSize()
    {
        TestCulture.RunIn("en", () =>
        {
            var model = NewModel(new FakeEditorScaleService());

            Assert.Equal(100, model.EditorScalePercent);
            Assert.Equal(10, model.EditorFontSize);
            Assert.Equal("Aa 100%", model.EditorScaleButtonLabel);
            Assert.Equal("Editor scale: 100% (Ctrl + mouse wheel)", model.EditorScaleTooltip);
        });
    }

    [Fact]
    public void SetEditorScaleCommand_UpdatesServiceLabelTooltipAndFontSize()
    {
        TestCulture.RunIn("ru", () =>
        {
            var scale = new FakeEditorScaleService();
            var model = NewModel(scale);

            model.SetEditorScaleCommand.Execute(150);

            Assert.Equal(150, scale.ScalePercent);
            Assert.Equal(150, model.EditorScalePercent);
            Assert.Equal(15, model.EditorFontSize);
            Assert.Equal("Aa 150%", model.EditorScaleButtonLabel);
            Assert.Equal("Масштаб редактора: 150% (Ctrl + колесо мыши)", model.EditorScaleTooltip);
        });
    }

    [Fact]
    public void EditorScaleOptions_ListPresetsInAscendingOrder()
    {
        var model = NewModel(new FakeEditorScaleService());

        Assert.Equal(
            ["75%", "80%", "90%", "100%", "110%", "120%", "130%", "140%", "150%", "160%", "170%", "180%", "190%", "200%"],
            model.EditorScaleOptions.Select(option => option.Label));
        Assert.Equal(
            [75, 80, 90, 100, 110, 120, 130, 140, 150, 160, 170, 180, 190, 200],
            model.EditorScaleOptions.Select(option => option.Percent));
    }

    [Fact]
    public void StepEditorScale_WalksPresetsAndStopsAtRangeBounds()
    {
        var scale = new FakeEditorScaleService();
        var model = NewModel(scale);

        Assert.True(model.StepEditorScale(1));
        Assert.Equal(110, scale.ScalePercent);
        Assert.True(model.StepEditorScale(-1));
        Assert.Equal(100, scale.ScalePercent);

        scale.SetScalePercent(200);
        Assert.False(model.StepEditorScale(1));
        Assert.Equal(200, scale.ScalePercent);

        scale.SetScalePercent(75);
        Assert.False(model.StepEditorScale(-1));
        Assert.Equal(75, scale.ScalePercent);
        Assert.False(model.StepEditorScale(0));
    }

    [Fact]
    public void StepEditorScaleByCommand_MovesToNextPreset()
    {
        var scale = new FakeEditorScaleService();
        var model = NewModel(scale);

        model.StepEditorScaleByCommand.Execute(1);

        Assert.Equal(110, scale.ScalePercent);
        Assert.Equal("Aa 110%", model.EditorScaleButtonLabel);
        Assert.Equal(11, model.EditorFontSize);
    }

    private MarkupViewModel NewModel(FakeEditorScaleService editorScale)
    {
        var userRoot = _tempDirectories.Create();
        Directory.CreateDirectory(Path.Combine(userRoot, "Autodesk", "Revit", "Addins", "2025"));
        var store = new FileSystemAddinStore(
            _parser,
            NullLogger<FileSystemAddinStore>.Instance,
            new FakeRevitProcessGuard(),
            TestLocalization.For<FileSystemAddinStore>(),
            userRoot,
            _tempDirectories.Create());
        var list = ListViewModelFixture.Create(store);
        var entries = EditorZoneFixture.CreateEntries(_parser, list, list);
        return new MarkupViewModel(
            list,
            TestMarkupSearch.Create(),
            new FileAddinMarkupService(
                _parser,
                NullLogger<FileAddinMarkupService>.Instance,
                new FakeRevitProcessGuard(),
                TestLocalization.For<FileAddinMarkupService>()),
            NullLogger<MarkupViewModel>.Instance,
            new FakeLocalizationService(),
            TestLocalization.For<MarkupViewModel>(),
            new RecordingUiDispatcher(),
            new FakeRevitProcessGuard(),
            entries,
            list,
            editorScale);
    }

    /// <inheritdoc />
    public void Dispose() => _tempDirectories.Dispose();
}
