using System.IO;
using AddinManager.Core.Abstractions;

namespace AddinManager.Launcher.Services;

/// <summary>Interprets update checker results and verifies trusted release links without touching the UI.</summary>
public static class UpdateResultEvaluator
{
    /// <summary>Evaluates one update checker result.</summary>
    /// <param name="result">The checker result, or <see langword="null"/> when no result was produced.</param>
    /// <param name="manualCheck">Whether the user explicitly requested the check.</param>
    /// <returns>The outcome the launcher should present.</returns>
    public static UpdateOutcome Evaluate(UpdateCheckResult? result, bool manualCheck)
    {
        if (result is null)
            return new UpdateOutcome(manualCheck ? UpdateOutcomeKind.Error : UpdateOutcomeKind.Ignore, Error: UpdateStrings.Get("NoUpdateResult"));

        if (!string.IsNullOrWhiteSpace(result.Error))
        {
            return new UpdateOutcome(
                manualCheck ? UpdateOutcomeKind.Error : UpdateOutcomeKind.Ignore,
                CurrentVersion: result.CurrentVersion,
                Error: result.Error);
        }

        if (!result.HasUpdate)
        {
            return new UpdateOutcome(
                manualCheck ? UpdateOutcomeKind.UpToDate : UpdateOutcomeKind.Ignore,
                CurrentVersion: result.CurrentVersion);
        }

        if (string.IsNullOrWhiteSpace(result.LatestVersion)
            || !IsTrustedReleasePage(result.DownloadUrl))
        {
            return new UpdateOutcome(
                manualCheck ? UpdateOutcomeKind.Error : UpdateOutcomeKind.Ignore,
                CurrentVersion: result.CurrentVersion,
                Error: UpdateStrings.Get("UntrustedUpdateLink"));
        }

        string? installerUrl = IsTrustedSetupAssetUrl(result.InstallerUrl, result.LatestVersion)
            ? result.InstallerUrl
            : null;
        return new UpdateOutcome(
            UpdateOutcomeKind.UpdateAvailable,
            result.LatestVersion,
            result.CurrentVersion,
            result.DownloadUrl,
            InstallerUrl: installerUrl);
    }

    /// <summary>Checks that a setup download URL points to the expected release asset of this repository.</summary>
    /// <param name="url">The asset download address.</param>
    /// <param name="version">The release version without the leading <c>v</c>.</param>
    /// <returns><see langword="true"/> when the address is the trusted HTTPS setup asset for the version.</returns>
    public static bool IsTrustedSetupAssetUrl(string? url, string? version)
    {
        if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(version))
            return false;
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) || uri.Scheme != Uri.UriSchemeHttps)
            return false;
        if (!Uri.TryCreate(ProductIdentity.RepositoryUrl, UriKind.Absolute, out Uri? repository))
            return false;
        if (!string.Equals(uri.Host, repository.Host, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(uri.Authority, repository.Authority, StringComparison.OrdinalIgnoreCase))
            return false;

        string expectedPath = $"{repository.AbsolutePath.TrimEnd('/')}/releases/download/v{version}/{ProductIdentity.GetSetupAssetName(version)}";
        return string.Equals(uri.AbsolutePath, expectedPath, StringComparison.Ordinal);
    }

    /// <summary>Checks that a release page URL belongs to this product's GitHub releases namespace.</summary>
    /// <param name="url">The release page address.</param>
    /// <returns><see langword="true"/> when the address is a trusted HTTPS release page.</returns>
    public static bool IsTrustedReleasePage(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return false;
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) || uri.Scheme != Uri.UriSchemeHttps)
            return false;
        if (!Uri.TryCreate(ProductIdentity.ReleasesUrl, UriKind.Absolute, out Uri? trusted))
            return false;
        if (!string.Equals(uri.Host, trusted.Host, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(uri.Authority, trusted.Authority, StringComparison.OrdinalIgnoreCase))
            return false;

        string[] trustedSegments = trusted.Segments;
        string[] segments = uri.Segments;
        if (segments.Length <= trustedSegments.Length)
            return false;

        for (int index = 0; index < trustedSegments.Length; index++)
        {
            if (!string.Equals(
                    TrimSegment(segments[index]),
                    TrimSegment(trustedSegments[index]),
                    StringComparison.OrdinalIgnoreCase))
                return false;
        }

        return segments
            .Skip(trustedSegments.Length)
            .All(segment => TrimSegment(segment) is not ("." or ".."));
    }

    private static string TrimSegment(string segment) =>
        segment.TrimEnd(Path.AltDirectorySeparatorChar);
}
