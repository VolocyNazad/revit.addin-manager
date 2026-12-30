using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using AddinManager.Core.Abstractions;
using AddinManager.Launcher.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace AddinManager.Launcher.Services;

/// <summary>
/// Проверка обновлений через GitHub API: последний релиз <c>releases/latest</c>, версия из
/// <c>tag_name</c> (префикс <c>v</c> срезается), ссылка на скачивание — <c>html_url</c>.
/// Если API недоступен или ограничен по частоте (403), проверка повторяется через публичную
/// страницу <c>releases/latest</c> и её перенаправление на тег релиза.
/// </summary>
public sealed class GitHubUpdateChecker(HttpClient httpClient, ILogger<GitHubUpdateChecker> logger) : IUpdateChecker
{
    /// <inheritdoc />
    public async Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        var current = CurrentVersion;
        try
        {
            using var response = await httpClient.GetAsync(
                ProductIdentity.LatestReleaseApiUrl,
                cancellationToken);

            // 404 — релизов ещё нет: это не ошибка, а просто "обновлений нет".
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                logger.LogInformation("CheckAsync: релизов нет (404)");
                return new UpdateCheckResult(false, null, null, FormatVersion(current), null);
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "CheckAsync: GitHub вернул {StatusCode}", (int)response.StatusCode);
                return await CheckViaLatestReleasePageAsync(current, cancellationToken);
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var tag = root.TryGetProperty("tag_name", out var tagEl) ? tagEl.GetString() : null;
            var url = root.TryGetProperty("html_url", out var urlEl) ? urlEl.GetString() : null;

            if (tag is null || url is null)
            {
                logger.LogWarning("CheckAsync: в ответе нет tag_name/html_url");
                return new UpdateCheckResult(false, null, null, FormatVersion(current), UpdateStrings.Get("UnexpectedGitHubResponse"));
            }

            var latest = StripVersionPrefix(tag);
            var installerUrl = FindSetupAssetUrl(root, latest);
            return new UpdateCheckResult(IsNewerVersion(latest, current), latest, url, FormatVersion(current), null, installerUrl);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException)
        {
            logger.LogWarning(ex, "CheckAsync: проверка обновлений не удалась");
            return new UpdateCheckResult(false, null, null, FormatVersion(current), ex.Message);
        }
    }

    private async Task<UpdateCheckResult> CheckViaLatestReleasePageAsync(
        Version? current,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            ProductIdentity.LatestReleasePageUrl,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning(
                "CheckAsync: страница релизов вернула {StatusCode}", (int)response.StatusCode);
            return new UpdateCheckResult(false, null, null, FormatVersion(current), $"HTTP {(int)response.StatusCode}");
        }

        Uri? finalUri = response.RequestMessage?.RequestUri;
        string? tag = TryGetTagFromReleaseUri(finalUri);
        if (tag is null)
        {
            logger.LogWarning("CheckAsync: страница релизов не указывает на тег релиза");
            return new UpdateCheckResult(false, null, null, FormatVersion(current), UpdateStrings.Get("UnexpectedGitHubResponse"));
        }

        var latest = StripVersionPrefix(tag);
        var releasePage = finalUri!.GetLeftPart(UriPartial.Path).TrimEnd('/');
        var installerUrl =
            $"{ProductIdentity.ReleasesUrl}/download/v{latest}/{ProductIdentity.GetSetupAssetName(latest)}";
        return new UpdateCheckResult(
            IsNewerVersion(latest, current),
            latest,
            releasePage,
            FormatVersion(current),
            null,
            installerUrl);
    }

    internal static string? TryGetTagFromReleaseUri(Uri? uri)
    {
        if (uri is null || !uri.IsAbsoluteUri || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            return null;
        if (!Uri.TryCreate(ProductIdentity.ReleasesUrl, UriKind.Absolute, out Uri? releases))
            return null;
        if (!string.Equals(uri.Host, releases.Host, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(uri.Authority, releases.Authority, StringComparison.OrdinalIgnoreCase))
            return null;

        string prefix = $"{releases.AbsolutePath.TrimEnd('/')}/tag/";
        if (!uri.AbsolutePath.StartsWith(prefix, StringComparison.Ordinal))
            return null;

        string tag = uri.AbsolutePath[prefix.Length..].TrimEnd('/');
        if (tag.Length == 0 || tag.Contains('/'))
            return null;

        return Uri.UnescapeDataString(tag);
    }

    private static string? FindSetupAssetUrl(JsonElement release, string? latestVersion)
    {
        if (string.IsNullOrWhiteSpace(latestVersion)
            || !release.TryGetProperty("assets", out JsonElement assets)
            || assets.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        string expectedName = ProductIdentity.GetSetupAssetName(latestVersion);
        foreach (JsonElement asset in assets.EnumerateArray())
        {
            if (asset.ValueKind == JsonValueKind.Object
                && asset.TryGetProperty("name", out JsonElement name)
                && string.Equals(name.GetString(), expectedName, StringComparison.Ordinal)
                && asset.TryGetProperty("browser_download_url", out JsonElement downloadUrl))
            {
                return downloadUrl.GetString();
            }
        }

        return null;
    }

    /// <summary>Текущая версия сборки (1.0.0.0 по умолчанию, если не задана).</summary>
    private static Version? CurrentVersion =>
        Assembly.GetExecutingAssembly().GetName().Version;

    /// <summary>
    /// Версия для сообщения в тех же трёх числах, что и тег релиза: сборка хранит четвёртое
    /// число ревизии, и без него «1.6.0» и «1.5.0.0» в одном окне выглядели разными форматами.
    /// </summary>
    internal static string? FormatVersion(Version? version) => version?.ToString(fieldCount: 3);

    /// <summary>Срезает префикс <c>v</c>/<c>V</c> у тега релиза.</summary>
    internal static string StripVersionPrefix(string tag) =>
        tag.Length > 1 && (tag[0] is 'v' or 'V') ? tag[1..] : tag;

    /// <summary>Парсит версию из тега; нечисловые теги (например, <c>preview</c>) не считаются версией.</summary>
    internal static bool TryParseVersion(string? text, out Version version)
    {
        version = new Version(0, 0);
        if (string.IsNullOrWhiteSpace(text))
            return false;

        if (Version.TryParse(text.Trim(), out var parsed) && parsed is not null)
        {
            version = parsed;
            return true;
        }

        return false;
    }

    /// <summary>Есть ли версия новее текущей (нечитаемый тег или отсутствие версии — не обновление).</summary>
    internal static bool IsNewerVersion(string? latestTag, Version? current)
    {
        if (current is null || !TryParseVersion(latestTag, out var latest))
            return false;

        return latest > current;
    }
}
