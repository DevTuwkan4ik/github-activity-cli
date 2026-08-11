using System.Text.Json.Serialization;

namespace GithubActivityCli;

// Field shapes here were verified against the real GitHub Events API
// (`GET /users/{username}/events/public`) during development, not
// guessed from memory of older API docs -- notably, PushEvent's payload
// no longer includes a commit count/list in the current API.
public sealed class GitHubEvent
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = "";

    [JsonPropertyName("type")]
    public string Type { get; init; } = "";

    [JsonPropertyName("repo")]
    public RepoInfo Repo { get; init; } = new();

    [JsonPropertyName("payload")]
    public EventPayload Payload { get; init; } = new();

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }
}

public sealed class RepoInfo
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = "";
}

public sealed class EventPayload
{
    // WatchEvent ("started"), ForkEvent ("forked"), IssuesEvent,
    // IssueCommentEvent, PullRequestEvent, ReleaseEvent.
    [JsonPropertyName("action")]
    public string? Action { get; init; }

    // CreateEvent / DeleteEvent / PushEvent.
    [JsonPropertyName("ref")]
    public string? Ref { get; init; }

    // CreateEvent / DeleteEvent: "branch", "tag", or "repository".
    [JsonPropertyName("ref_type")]
    public string? RefType { get; init; }

    // PullRequestEvent has the PR number at the top level of the payload.
    [JsonPropertyName("number")]
    public int? Number { get; init; }

    // IssuesEvent / IssueCommentEvent carry the issue number nested under
    // "issue", not at the payload's top level.
    [JsonPropertyName("issue")]
    public IssueInfo? Issue { get; init; }
}

public sealed class IssueInfo
{
    [JsonPropertyName("number")]
    public int Number { get; init; }
}
