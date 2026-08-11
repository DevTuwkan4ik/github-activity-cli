using System.Text.Json;
using GithubActivityCli;

namespace GithubActivityCli.Tests;

// These JSON fixtures are trimmed-down but otherwise verbatim captures from
// the real GitHub Events API (GET /users/{user}/events/public), taken
// during development -- not hand-guessed shapes. In particular, PushEvent's
// payload here reflects the current API (no commit count/list field,
// unlike some older documentation examples).
public class GitHubEventDeserializationTests
{
    private static GitHubEvent Deserialize(string json) =>
        JsonSerializer.Deserialize<GitHubEvent>(json)!;

    [Fact]
    public void DeserializesPushEvent()
    {
        const string json = """
        {
          "id": "17422266632",
          "type": "PushEvent",
          "repo": { "name": "torvalds/GuitarPedal" },
          "payload": {
            "repository_id": 1058343058,
            "push_id": 39740673250,
            "ref": "refs/heads/main",
            "head": "5f9dc0246ac1a42b48fc2f4ee3d40c5e61be32b4",
            "before": "e1b13dc4131bdd84c71de879bc047aead2c078f0"
          },
          "public": true,
          "created_at": "2026-08-11T19:37:51Z"
        }
        """;

        var e = Deserialize(json);

        Assert.Equal("PushEvent", e.Type);
        Assert.Equal("torvalds/GuitarPedal", e.Repo.Name);
        Assert.Equal("refs/heads/main", e.Payload.Ref);
    }

    [Fact]
    public void DeserializesWatchEvent()
    {
        const string json = """
        { "type": "WatchEvent", "repo": { "name": "octocat/hello" }, "payload": { "action": "started" } }
        """;

        var e = Deserialize(json);

        Assert.Equal("WatchEvent", e.Type);
        Assert.Equal("started", e.Payload.Action);
    }

    [Fact]
    public void DeserializesIssuesEventWithNestedIssueNumber()
    {
        const string json = """
        {
          "type": "IssuesEvent",
          "repo": { "name": "sindresorhus/dot-prop" },
          "payload": {
            "action": "closed",
            "issue": { "number": 129, "id": 5118204536 }
          }
        }
        """;

        var e = Deserialize(json);

        Assert.Equal("closed", e.Payload.Action);
        Assert.Equal(129, e.Payload.Issue?.Number);
    }

    [Fact]
    public void DeserializesPullRequestEventWithTopLevelNumber()
    {
        const string json = """
        {
          "type": "PullRequestEvent",
          "repo": { "name": "sindresorhus/globals" },
          "payload": { "action": "closed", "number": 307 }
        }
        """;

        var e = Deserialize(json);

        Assert.Equal(307, e.Payload.Number);
        Assert.Null(e.Payload.Issue);
    }

    [Fact]
    public void DeserializesCreateAndDeleteEvents()
    {
        const string createJson = """
        {
          "type": "CreateEvent",
          "repo": { "name": "sindresorhus/eslint-plugin-unicorn" },
          "payload": { "ref": "ss/investigate-issue-3620", "ref_type": "branch", "master_branch": "main" }
        }
        """;
        const string deleteJson = """
        {
          "type": "DeleteEvent",
          "repo": { "name": "sindresorhus/eslint-plugin-unicorn" },
          "payload": { "ref": "ss/investigate-issue-3620", "ref_type": "branch" }
        }
        """;

        var created = Deserialize(createJson);
        var deleted = Deserialize(deleteJson);

        Assert.Equal("branch", created.Payload.RefType);
        Assert.Equal("branch", deleted.Payload.RefType);
        Assert.Equal("ss/investigate-issue-3620", deleted.Payload.Ref);
    }

    [Fact]
    public void DeserializesAListOfEvents()
    {
        const string json = """
        [
          { "type": "WatchEvent", "repo": { "name": "a/a" }, "payload": { "action": "started" } },
          { "type": "ForkEvent", "repo": { "name": "b/b" }, "payload": { "action": "forked" } }
        ]
        """;

        var events = JsonSerializer.Deserialize<List<GitHubEvent>>(json)!;

        Assert.Equal(2, events.Count);
        Assert.Equal("WatchEvent", events[0].Type);
        Assert.Equal("ForkEvent", events[1].Type);
    }
}
