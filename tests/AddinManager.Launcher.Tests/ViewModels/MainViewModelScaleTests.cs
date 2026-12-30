using System.IO;
using AddinManager.Launcher.Services;
using AddinManager.Theming;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>Кнопка масштаба: подпись, тултип, выбор значения и тост подтверждения.</summary>
public sealed class MainViewModelScaleTests
{
    [Fact]
    public void Initial_ShowsCurrentScaleAndTooltip()
    {
        TestCulture.RunIn("en", () =>
        {
            var model = NewModel(new FakeAppScaleService());

            Assert.Equal("100%", model.ScaleButtonLabel);
            Assert.Equal("Scale: 100% (Ctrl + mouse wheel)", model.ScaleButtonTooltip);
        });
    }

    [Fact]
    public void SetScaleCommand_UpdatesLabelTooltipAndShowsToast()
    {
        TestCulture.RunIn("ru", () =>
        {
            var scale = new FakeAppScaleService();
            var model = NewModel(scale);

            model.SetScaleCommand.Execute(110);

            Assert.Equal(110, scale.ScalePercent);
            Assert.Equal("110%", model.ScaleButtonLabel);
            Assert.Equal("Масштаб: 110% (Ctrl + колесо мыши)", model.ScaleButtonTooltip);
            Assert.True(model.IsToastVisible);
            Assert.Equal("Масштаб: 110% (Ctrl + колесо мыши)", model.ToastMessage);
        });
    }

    [Fact]
    public void ScaleOptions_ListPresetsInAscendingOrder()
    {
        var model = NewModel(new FakeAppScaleService());

        Assert.Equal(
            ["75%", "80%", "85%", "90%", "95%", "100%", "105%", "110%", "115%", "120%", "125%"],
            model.ScaleOptions.Select(option => option.Label));
        Assert.Equal(
            [75, 80, 85, 90, 95, 100, 105, 110, 115, 120, 125],
            model.ScaleOptions.Select(option => option.Percent));
    }

    [Fact]
    public void StepScale_MovesByFiveAndStopsAtRangeBounds()
    {
        var scale = new FakeAppScaleService();
        var model = NewModel(scale);

        Assert.True(model.StepScale(1));
        Assert.Equal(105, scale.ScalePercent);
        Assert.True(model.StepScale(-1));
        Assert.Equal(100, scale.ScalePercent);

        scale.SetScalePercent(125);
        Assert.False(model.StepScale(1));
        Assert.Equal(125, scale.ScalePercent);

        scale.SetScalePercent(75);
        Assert.False(model.StepScale(-1));
        Assert.Equal(75, scale.ScalePercent);
        Assert.False(model.StepScale(0));
    }

    [Fact]
    public void StepScaleByCommand_MovesByStep()
    {
        var scale = new FakeAppScaleService();
        var model = NewModel(scale);

        model.StepScaleByCommand.Execute(1);

        Assert.Equal(105, scale.ScalePercent);
        Assert.Equal("105%", model.ScaleButtonLabel);
    }

    private static MainViewModel NewModel(FakeAppScaleService scale) => new(
        new ColorSchemeService(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "color-scheme.txt")),
        new ThemeService(static () => false, Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "theme.txt")),
        new AddinManager.Fonts.FontSettingsService(string.Empty),
        new FakeLocalizationService(),
        scale,
        TestLocalization.For<MainViewModel>(),
        new RecordingUiDispatcher(),
        new FakeRevitProcessGuard(),
        new FakeToastService(),
        new FakeDialogService(),
        new UpdateService(new FakeUpdateChecker(), Microsoft.Extensions.Logging.Abstractions.NullLogger<UpdateService>.Instance),
        new FakeUrlOpener());
}
