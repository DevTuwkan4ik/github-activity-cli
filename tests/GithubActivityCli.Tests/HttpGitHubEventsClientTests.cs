using System.Net;
using GithubActivityCli;

namespace GithubActivityCli.Tests;

public class HttpGitHubEventsClientTests
{
    private static HttpClient ClientWith(HttpStatusCode status, string body)
    {
        var handler = new FakeHttpMessageHandler(status, body);
        return new HttpClient(handler) { BaseAddress = new Uri("https://api.github.com/") };
    }

    [Fact]
    public async Task ReturnsDeserializedEventsOnSuccess()
    {
        const string body = """
        [
          { "type": "WatchEvent", "repo": { "name": "octocat/hello" }, "payload": { "action": "started" } }
        ]
        """;
        var client = new HttpGitHubEventsClient(ClientWith(HttpStatusCode.OK, body));

        var events = await client.GetPublicEventsAsync("octocat");

        Assert.Single(events);
        Assert.Equal("WatchEvent", events[0].Type);
    }

    [Fact]
    public async Task ThrowsUserNotFoundOn404()
    {
        var client = new HttpGitHubEventsClient(ClientWith(HttpStatusCode.NotFound, "{}"));

        await Assert.ThrowsAsync<GitHubUserNotFoundException>(() => client.GetPublicEventsAsync("does-not-exist"));
    }

    [Fact]
    public async Task ThrowsOnOtherErrorStatusCodes()
    {
        var client = new HttpGitHubEventsClient(ClientWith(HttpStatusCode.InternalServerError, "{}"));

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetPublicEventsAsync("octocat"));
    }

    [Fact]
    public async Task RequestsThePublicEventsEndpointForTheGivenUser()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "[]");
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.github.com/") };
        var client = new HttpGitHubEventsClient(httpClient);

        await client.GetPublicEventsAsync("octocat");

        Assert.NotNull(handler.LastRequest);
        Assert.Equal("https://api.github.com/users/octocat/events/public", handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task EmptyArrayResponseReturnsEmptyList()
    {
        var client = new HttpGitHubEventsClient(ClientWith(HttpStatusCode.OK, "[]"));

        var events = await client.GetPublicEventsAsync("nobody");

        Assert.Empty(events);
    }
}
