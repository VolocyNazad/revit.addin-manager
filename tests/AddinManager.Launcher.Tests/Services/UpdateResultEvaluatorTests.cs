using AddinManager.Core.Abstractions;
using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Tests.Services;

public sealed class UpdateResultEvaluatorTests
{
    private static readonly string TrustedReleasePage = ProductIdentity.ReleasesUrl + "/tag/v1.2.3";

    [Fact]
    public void Monthly_and_manual_outcomes_are_classified()
    {
        Assert.Equal(
            UpdateOutcomeKind.UpToDate,
            UpdateResultEvaluator.Evaluate(new UpdateCheckResult(false, null, null, "1.0.0.0", null), manualCheck: true).Kind);
        Assert.Equal(
            UpdateOutcomeKind.Error,
            UpdateResultEvaluator.Evaluate(new UpdateCheckResult(false, null, null, "1.0.0.0", "boom"), manualCheck: true).Kind);
        Assert.Equal(
            UpdateOutcomeKind.Ignore,
            UpdateResultEvaluator.Evaluate(new UpdateCheckResult(false, null, null, "1.0.0.0", null), manualCheck: false).Kind);
        Assert.Equal(
            UpdateOutcomeKind.Ignore,
            UpdateResultEvaluator.Evaluate(new UpdateCheckResult(false, null, null, "1.0.0.0", "boom"), manualCheck: false).Kind);
    }

    [Fact]
    public void Trusted_release_is_offered_only_for_a_trusted_https_release_page()
    {
        UpdateOutcome trusted = UpdateResultEvaluator.Evaluate(
            new UpdateCheckResult(true, "1.2.3", TrustedReleasePage, "1.0.0.0", null),
            manualCheck: true);

        Assert.Equal(UpdateOutcomeKind.UpdateAvailable, trusted.Kind);
        Assert.Equal("1.2.3", trusted.Version);
        Assert.Equal("1.0.0.0", trusted.CurrentVersion);
        Assert.Equal(TrustedReleasePage, trusted.ReleasePage);
        Assert.True(UpdateResultEvaluator.IsTrustedReleasePage(TrustedReleasePage));
        Assert.False(UpdateResultEvaluator.IsTrustedReleasePage("https://example.com/releases/tag/v1.2.3"));
        Assert.False(UpdateResultEvaluator.IsTrustedReleasePage("http://github.com/VolocyNazad/revit.addin-manager/releases/tag/v1.2.3"));
        Assert.Equal(
            UpdateOutcomeKind.Error,
            UpdateResultEvaluator.Evaluate(
                new UpdateCheckResult(true, "1.2.3", "https://example.com/releases/tag/v1.2.3", "1.0.0.0", null),
                manualCheck: true).Kind);
    }

    [Fact]
    public void Trusted_setup_asset_url_is_passed_and_untrusted_one_is_ignored()
    {
        string trustedInstaller = ProductIdentity.ReleasesUrl + "/download/v1.2.3/" + ProductIdentity.GetSetupAssetName("1.2.3");
        UpdateOutcome trusted = UpdateResultEvaluator.Evaluate(
            new UpdateCheckResult(true, "1.2.3", TrustedReleasePage, "1.0.0.0", null, trustedInstaller),
            manualCheck: true);

        Assert.Equal(trustedInstaller, trusted.InstallerUrl);
        Assert.True(UpdateResultEvaluator.IsTrustedSetupAssetUrl(trustedInstaller, "1.2.3"));
        Assert.False(UpdateResultEvaluator.IsTrustedSetupAssetUrl(trustedInstaller, "1.2.4"));
        Assert.False(UpdateResultEvaluator.IsTrustedSetupAssetUrl(
            "https://example.com/VolocyNazad/revit.addin-manager/releases/download/v1.2.3/RevitAddinManager-Setup-1.2.3.exe",
            "1.2.3"));
        Assert.False(UpdateResultEvaluator.IsTrustedSetupAssetUrl(
            ProductIdentity.ReleasesUrl + "/download/v1.2.3/other.exe",
            "1.2.3"));

        UpdateOutcome untrusted = UpdateResultEvaluator.Evaluate(
            new UpdateCheckResult(true, "1.2.3", TrustedReleasePage, "1.0.0.0", null, "https://example.com/setup.exe"),
            manualCheck: true);
        Assert.Equal(UpdateOutcomeKind.UpdateAvailable, untrusted.Kind);
        Assert.Null(untrusted.InstallerUrl);
    }

    [Fact]
    public void Missing_result_is_an_error_only_for_a_manual_check()
    {
        Assert.Equal(UpdateOutcomeKind.Error, UpdateResultEvaluator.Evaluate(null, manualCheck: true).Kind);
        Assert.Equal(UpdateOutcomeKind.Ignore, UpdateResultEvaluator.Evaluate(null, manualCheck: false).Kind);
    }
}
