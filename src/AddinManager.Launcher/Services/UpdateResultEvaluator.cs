using System.IO;
using AddinManager.Core.Abstractions;

namespace AddinManager.Launcher.Services;

/// <summary>Интерпретирует результаты проверки обновлений и проверяет доверенные ссылки на релизы, не затрагивая интерфейс.</summary>
public static class UpdateResultEvaluator
{
    /// <summary>Оценивает результат одной проверки обновлений.</summary>
    /// <param name="result">Результат проверки или <see langword="null"/>, если результат не был получен.</param>
    /// <param name="manualCheck">Указал ли пользователь проверку явно.</param>
    /// <returns>Результат, который должен показать лаунчер.</returns>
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

    /// <summary>Проверяет, что URL для скачивания установщика указывает на ожидаемый ресурс релиза этого репозитория.</summary>
    /// <param name="url">Адрес для скачивания ресурса.</param>
    /// <param name="version">Версия релиза без ведущей <c>v</c>.</param>
    /// <returns><see langword="true"/>, если адрес является доверенным HTTPS-ресурсом установщика для этой версии.</returns>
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

    /// <summary>Проверяет, что URL страницы релиза относится к пространству релизов GitHub этого продукта.</summary>
    /// <param name="url">Адрес страницы релиза.</param>
    /// <returns><see langword="true"/>, если адрес является доверенной HTTPS-страницей релиза.</returns>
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
