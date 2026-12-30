using System.IO;
using AddinManager.Core.Abstractions;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.Services;
using AddinManager.Theming;
using Microsoft.Extensions.Logging.Abstractions;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>
/// Кнопка проверки обновлений (<see cref="MainViewModel.CheckForUpdatesCommand"/>): есть
/// обновление — диалог с предложением, актуально — тост, ошибка проверки — тост с причиной.
/// </summary>
public sealed class MainViewModelUpdateTests
{
    [Fact]
    public void CheckForUpdates_HasUpdateWithoutInstaller_OpensReleasePage()
    {
        var dialog = new FakeDialogService { Result = true };
        var urlOpener = new FakeUrlOpener();
        string releasePage = ProductIdentity.ReleasesUrl + "/tag/v1.2.3";
        var checker = new FakeUpdateChecker
        {
            Result = new UpdateCheckResult(true, "1.2.3", releasePage, "1.0.0.0", null),
        };
        var model = NewModel(dialog, checker, urlOpener: urlOpener);

        TestCulture.RunIn("en", () =>
        {
            model.CheckForUpdatesCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(["Version 1.2.3 is available (you have 1.0.0.0)."], dialog.ShownMessages);
            Assert.Equal([releasePage], urlOpener.OpenedUrls);
            Assert.False(model.IsToastVisible);
        });
    }

    [Fact]
    public void CheckForUpdates_HasUpdateWithInstaller_DownloadsAndStartsUpdate()
    {
        var dialog = new FakeDialogService { Result = true };
        dialog.ConfirmResults.Enqueue(true);
        var urlOpener = new FakeUrlOpener();
        var downloader = new FakeUpdateDownloader();
        var launcher = new FakeUpdateLauncher();
        var lifetime = new FakeApplicationLifetime();
        string releasePage = ProductIdentity.ReleasesUrl + "/tag/v1.2.3";
        string installerUrl = ProductIdentity.ReleasesUrl + "/download/v1.2.3/" + ProductIdentity.GetSetupAssetName("1.2.3");
        var checker = new FakeUpdateChecker
        {
            Result = new UpdateCheckResult(true, "1.2.3", releasePage, "1.0.0.0", null, installerUrl),
        };
        var model = NewModel(dialog, checker, urlOpener, downloader, launcher, lifetime);

        TestCulture.RunIn("en", () =>
        {
            model.CheckForUpdatesCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal([installerUrl], downloader.Urls);
            Assert.Equal(["1.2.3"], downloader.Versions);
            Assert.Equal(["Update 1.2.3 has been downloaded. Restart Revit Addin Manager and install it now?"], dialog.ShownMessages.Skip(1));
            Assert.Equal([downloader.Result], launcher.StartedPaths);
            Assert.Equal(1, lifetime.ShutdownCount);
            Assert.Empty(urlOpener.OpenedUrls);
        });
    }

    [Fact]
    public async Task CheckForUpdates_UserDeclinesRestart_DoesNotStartUpdate()
    {
        var dialog = new FakeDialogService { Result = true };
        dialog.ConfirmResults.Enqueue(false);
        var downloader = new FakeUpdateDownloader();
        var launcher = new FakeUpdateLauncher();
        var lifetime = new FakeApplicationLifetime();
        string releasePage = ProductIdentity.ReleasesUrl + "/tag/v1.2.3";
        string installerUrl = ProductIdentity.ReleasesUrl + "/download/v1.2.3/" + ProductIdentity.GetSetupAssetName("1.2.3");
        var checker = new FakeUpdateChecker
        {
            Result = new UpdateCheckResult(true, "1.2.3", releasePage, "1.0.0.0", null, installerUrl),
        };
        var model = NewModel(dialog, checker, updateDownloader: downloader, updateLauncher: launcher, applicationLifetime: lifetime);

        await model.CheckForUpdatesCommand.ExecuteAsync(null);

        Assert.Equal([installerUrl], downloader.Urls);
        Assert.Empty(launcher.StartedPaths);
        Assert.Equal(0, lifetime.ShutdownCount);
    }

    [Fact]
    public void CheckForUpdates_DownloadFails_ShowsErrorToast()
    {
        var dialog = new FakeDialogService { Result = true };
        var downloader = new FakeUpdateDownloader
        {
            Exception = new InvalidDataException("The downloaded update is not signed by a trusted publisher."),
        };
        var launcher = new FakeUpdateLauncher();
        var lifetime = new FakeApplicationLifetime();
        string releasePage = ProductIdentity.ReleasesUrl + "/tag/v1.2.3";
        string installerUrl = ProductIdentity.ReleasesUrl + "/download/v1.2.3/" + ProductIdentity.GetSetupAssetName("1.2.3");
        var checker = new FakeUpdateChecker
        {
            Result = new UpdateCheckResult(true, "1.2.3", releasePage, "1.0.0.0", null, installerUrl),
        };
        var model = NewModel(dialog, checker, updateDownloader: downloader, updateLauncher: launcher, applicationLifetime: lifetime);

        TestCulture.RunIn("en", () =>
        {
            model.CheckForUpdatesCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.True(model.IsToastVisible);
            Assert.Contains("Couldn't install the update:", model.ToastMessage, StringComparison.Ordinal);
            Assert.Empty(launcher.StartedPaths);
            Assert.Equal(0, lifetime.ShutdownCount);
        });
    }

    [Theory]
    [InlineData(null, "You are up to date")]
    [InlineData("boom", "Couldn't check for updates: boom")]
    public void CheckForUpdates_WithoutNewVersion_ShowsToast(string? error, string expectedMessage)
    {
        var dialog = new FakeDialogService();
        var checker = new FakeUpdateChecker
        {
            Result = error is null
                ? new UpdateCheckResult(false, "1.0.0.0", null, "1.0.0.0", null)
                : new UpdateCheckResult(false, null, null, "1.0.0.0", error),
        };
        var model = NewModel(dialog, checker);

        TestCulture.RunIn("en", () =>
        {
            model.CheckForUpdatesCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.True(model.IsToastVisible);
            Assert.Equal(expectedMessage, model.ToastMessage);
            Assert.Empty(dialog.ShownMessages);
        });
    }

    [Fact]
    public void CheckForUpdates_UntrustedReleaseLink_ShowsErrorInsteadOfDialog()
    {
        var dialog = new FakeDialogService();
        var checker = new FakeUpdateChecker
        {
            Result = new UpdateCheckResult(true, "1.2.3", "https://example.com/releases", "1.0.0.0", null),
        };
        var model = NewModel(dialog, checker);

        TestCulture.RunIn("en", () =>
        {
            model.CheckForUpdatesCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Empty(dialog.ShownMessages);
            Assert.True(model.IsToastVisible);
            Assert.Contains("Untrusted update link", model.ToastMessage, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void CheckForUpdates_Busy_ShowsBusyToast()
    {
        var dialog = new FakeDialogService();
        var model = NewModel(dialog, new FakeUpdateChecker(), updateService: new BusyUpdateService());

        TestCulture.RunIn("en", () =>
        {
            model.CheckForUpdatesCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.True(model.IsToastVisible);
            Assert.Equal("An update check is already running", model.ToastMessage);
            Assert.Empty(dialog.ShownMessages);
        });
    }

    private static MainViewModel NewModel(
        FakeDialogService dialog,
        FakeUpdateChecker checker,
        FakeUrlOpener? urlOpener = null,
        FakeUpdateDownloader? updateDownloader = null,
        FakeUpdateLauncher? updateLauncher = null,
        FakeApplicationLifetime? applicationLifetime = null,
        IUpdateService? updateService = null) => new(
        new ColorSchemeService(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "color-scheme.txt")),
        new ThemeService(static () => false, Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "theme.txt")),
        new AddinManager.Fonts.FontSettingsService(string.Empty),
        new FakeLocalizationService(),
        new FakeAppScaleService(),
        TestLocalization.For<MainViewModel>(),
        new RecordingUiDispatcher(),
        new FakeRevitProcessGuard(),
        new FakeToastService(),
        dialog,
        updateService ?? new UpdateService(checker, NullLogger<UpdateService>.Instance),
        urlOpener ?? new FakeUrlOpener(),
        updateDownloader,
        updateLauncher,
        applicationLifetime);

    private sealed class BusyUpdateService : IUpdateService
    {
        public Task<UpdateOutcome> CheckAsync(bool manualCheck, CancellationToken cancellationToken = default) =>
            Task.FromResult(new UpdateOutcome(UpdateOutcomeKind.Busy));
    }
}
