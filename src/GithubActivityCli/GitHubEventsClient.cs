using System.Net;
using System.Net.Http.Json;

namespace GithubActivityCli;

public interface IGitHubEventsClient
{
    Task<IReadOnlyList<GitHubEvent>> GetPublicEventsAsync(string username, CancellationToken cancellationToken = default);
}

public sealed class GitHubUserNotFoundException(string username)
    : Exception($"GitHub user '{username}' was not found.");

public sealed class HttpGitHubEventsClient(HttpClient httpClient) : IGitHubEventsClient
{
    public async Task<IReadOnlyList<GitHubEvent>> GetPublicEventsAsync(
        string username, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"users/{Uri.EscapeDataString(username)}/events/public");
        request.Headers.UserAgent.ParseAdd("github-activity-cli");
        request.Headers.Accept.ParseAdd("application/vnd.github+json");

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new GitHubUserNotFoundException(username);
        }
        response.EnsureSuccessStatusCode();

        var events = await response.Content.ReadFromJsonAsync<List<GitHubEvent>>(cancellationToken);
        return events ?? [];
    }
}
