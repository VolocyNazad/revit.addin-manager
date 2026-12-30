using System.IO;
using AddinManager.Launcher.Services;
using AddinManager.Theming;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>Кнопки поддержки и спонсорства открывают страницы GitHub (issues и sponsors).</summary>
public sealed class MainViewModelSupportTests
{
    [Theory]
    [InlineData(false, "https://github.com/VolocyNazad/revit.addin-manager/issues")]
    [InlineData(true, "https://github.com/sponsors/VolocyNazad")]
    public void SupportCommand_OpensGitHubPage(bool sponsor, string expectedUrl)
    {
        var opener = new FakeUrlOpener();
        var model = NewModel(opener);

        (sponsor ? model.OpenSponsorCommand : model.OpenSupportCommand).Execute(null);

        Assert.Equal([expectedUrl], opener.OpenedUrls);
    }

    private static MainViewModel NewModel(FakeUrlOpener opener) => new(
        new ColorSchemeService(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "color-scheme.txt")),
        new ThemeService(static () => false, Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "theme.txt")),
        new AddinManager.Fonts.FontSettingsService(string.Empty),
        new FakeLocalizationService(),
        new FakeAppScaleService(),
        TestLocalization.For<MainViewModel>(),
        new RecordingUiDispatcher(),
        new FakeRevitProcessGuard(),
        new FakeToastService(),
        new FakeDialogService(),
        new UpdateService(new FakeUpdateChecker(), Microsoft.Extensions.Logging.Abstractions.NullLogger<UpdateService>.Instance),
        opener);
}
