using System.Net;
using System.Net.Http;
using System.Text;
using AddinManager.Core.Abstractions;
using AddinManager.Launcher.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace AddinManager.Launcher.Tests.Services;

/// <summary>
/// Проверка обновлений через GitHub: читает <c>releases/latest</c>, сравнивает <c>tag_name</c>
/// с версией сборки, отдаёт ссылку на скачивание. Сеть подменена <see cref="HttpMessageHandler"/>.
/// </summary>
public sealed class GitHubUpdateCheckerTests
{
    [Fact]
    public async Task CheckAsync_NewerTag_ReportsUpdate()
    {
        var checker = NewChecker(Status(HttpStatusCode.OK, """{"tag_name":"v1.2.3","html_url":"https://example.com/releases/tag/v1.2.3"}"""));

        var result = await checker.CheckAsync(TestContext.Current.CancellationToken);

        Assert.True(result.HasUpdate);
        Assert.Equal("1.2.3", result.LatestVersion);
        Assert.Equal("https://example.com/releases/tag/v1.2.3", result.DownloadUrl);
        Assert.Null(result.Error);
    }

    [Fact]
    public async Task CheckAsync_NewerTagWithSetupAsset_ReportsInstallerUrl()
    {
        const string installerUrl = "https://github.com/VolocyNazad/revit.addin-manager/releases/download/v1.2.3/RevitAddinManager-Setup-1.2.3.exe";
        var checker = NewChecker(Status(HttpStatusCode.OK, $$"""
            {
              "tag_name": "v1.2.3",
              "html_url": "https://example.com/releases/tag/v1.2.3",
              "assets": [
                { "name": "RevitAddinManager-1.2.3.msi", "browser_download_url": "https://example.com/msi" },
                { "name": "RevitAddinManager-Setup-1.2.3.exe", "browser_download_url": "{{installerUrl}}" }
              ]
            }
            """));

        var result = await checker.CheckAsync(TestContext.Current.CancellationToken);

        Assert.True(result.HasUpdate);
        Assert.Equal(installerUrl, result.InstallerUrl);
    }

    [Fact]
    public async Task CheckAsync_OlderTag_NoUpdate()
    {
        var checker = NewChecker(Status(HttpStatusCode.OK, """{"tag_name":"v0.1.0","html_url":"https://example.com"}"""));

        var result = await checker.CheckAsync(TestContext.Current.CancellationToken);

        Assert.False(result.HasUpdate);
        Assert.Equal("0.1.0", result.LatestVersion);
        Assert.Null(result.Error);
    }

    [Fact]
    public async Task CheckAsync_RateLimited_FallsBackToLatestReleaseRedirect()
    {
        const string tagUrl = "https://github.com/VolocyNazad/revit.addin-manager/releases/tag/v1.2.3";
        const string installerUrl = "https://github.com/VolocyNazad/revit.addin-manager/releases/download/v1.2.3/RevitAddinManager-Setup-1.2.3.exe";
        var rateLimited = Status(HttpStatusCode.Forbidden, """{"message":"API rate limit exceeded"}""");
        var redirectResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            RequestMessage = new HttpRequestMessage(HttpMethod.Get, tagUrl),
        };
        var handler = new SequenceHandler(rateLimited, redirectResponse);
        var checker = new GitHubUpdateChecker(new HttpClient(handler), NullLogger<GitHubUpdateChecker>.Instance);

        var result = await checker.CheckAsync(TestContext.Current.CancellationToken);

        Assert.True(result.HasUpdate);
        Assert.Equal("1.2.3", result.LatestVersion);
        Assert.Equal(tagUrl, result.DownloadUrl);
        Assert.Equal(installerUrl, result.InstallerUrl);
        Assert.Null(result.Error);
        Assert.Equal(
            [ProductIdentity.LatestReleaseApiUrl, ProductIdentity.LatestReleasePageUrl],
            handler.RequestedUrls);
    }

    [Fact]
    public async Task CheckAsync_RateLimitedAndReleasesPageFails_ReturnsError()
    {
        var checker = new GitHubUpdateChecker(
            new HttpClient(new SequenceHandler(
                Status(HttpStatusCode.Forbidden, """{"message":"API rate limit exceeded"}"""),
                Status(HttpStatusCode.ServiceUnavailable, ""))),
            NullLogger<GitHubUpdateChecker>.Instance);

        var result = await checker.CheckAsync(TestContext.Current.CancellationToken);

        Assert.False(result.HasUpdate);
        Assert.Equal("HTTP 503", result.Error);
    }

    [Theory]
    [InlineData("https://github.com/VolocyNazad/revit.addin-manager/releases/tag/v1.2.3", "v1.2.3")]
    [InlineData("https://github.com/VolocyNazad/revit.addin-manager/releases/tag/V1.2.3/", "V1.2.3")]
    [InlineData("https://github.com/other/repo/releases/tag/v1.2.3", null)]
    [InlineData("https://example.com/VolocyNazad/revit.addin-manager/releases/tag/v1.2.3", null)]
    [InlineData("https://github.com/VolocyNazad/revit.addin-manager/releases/latest", null)]
    public void TryGetTagFromReleaseUri_AcceptsOnlyRepositoryReleaseTags(string url, string? expected) =>
        Assert.Equal(expected, GitHubUpdateChecker.TryGetTagFromReleaseUri(new Uri(url)));

    [Fact]
    public async Task CheckAsync_NonSuccessStatus_ReturnsError()
    {
        var checker = NewChecker(Status(HttpStatusCode.InternalServerError, ""));

        var result = await checker.CheckAsync(TestContext.Current.CancellationToken);

        Assert.False(result.HasUpdate);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public async Task CheckAsync_NotFound_NoUpdateWithoutError()
    {
        var checker = NewChecker(Status(HttpStatusCode.NotFound, "{\"message\":\"Not Found\"}"));

        var result = await checker.CheckAsync(TestContext.Current.CancellationToken);

        Assert.False(result.HasUpdate);
        Assert.Null(result.Error);
        Assert.Null(result.LatestVersion);
    }

    [Fact]
    public async Task CheckAsync_MalformedJson_ReturnsError()
    {
        var checker = NewChecker(Status(HttpStatusCode.OK, "not json"));

        var result = await checker.CheckAsync(TestContext.Current.CancellationToken);

        Assert.False(result.HasUpdate);
        Assert.NotNull(result.Error);
    }

    [Theory]
    [InlineData(1, 5, 0, 0, "1.5.0")]
    [InlineData(1, 6, 0, 0, "1.6.0")]
    [InlineData(1, 6, 2, 7, "1.6.2")]
    public void FormatVersion_ShowsTheThreeNumbersOfTheTag(int major, int minor, int build, int revision, string expected) =>
        Assert.Equal(expected, GitHubUpdateChecker.FormatVersion(new Version(major, minor, build, revision)));

    [Fact]
    public void FormatVersion_MissingVersion_StaysNull() =>
        Assert.Null(GitHubUpdateChecker.FormatVersion(null));

    private static GitHubUpdateChecker NewChecker(HttpResponseMessage response)
    {
        var handler = new StubHandler(response);
        return new GitHubUpdateChecker(new HttpClient(handler), NullLogger<GitHubUpdateChecker>.Instance);
    }

    private static HttpResponseMessage Status(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private sealed class StubHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(response);
    }

    private sealed class SequenceHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> _responses = new(responses);

        public List<string> RequestedUrls { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestedUrls.Add(request.RequestUri!.ToString());
            return Task.FromResult(_responses.Dequeue());
        }
    }
}
