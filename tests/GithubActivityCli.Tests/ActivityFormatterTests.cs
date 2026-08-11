using GithubActivityCli;

namespace GithubActivityCli.Tests;

public class ActivityFormatterTests
{
    private static GitHubEvent Event(string type, string repo, EventPayload payload) => new()
    {
        Type = type,
        Repo = new RepoInfo { Name = repo },
        Payload = payload,
    };

    [Fact]
    public void FormatsPushEvent()
    {
        var e = Event("PushEvent", "octocat/hello", new EventPayload { Ref = "refs/heads/main" });
        Assert.Equal("Pushed to main in octocat/hello", ActivityFormatter.Format(e));
    }

    [Fact]
    public void FormatsWatchEvent()
    {
        var e = Event("WatchEvent", "octocat/hello", new EventPayload { Action = "started" });
        Assert.Equal("Starred octocat/hello", ActivityFormatter.Format(e));
    }

    [Fact]
    public void FormatsForkEvent()
    {
        var e = Event("ForkEvent", "octocat/hello", new EventPayload { Action = "forked" });
        Assert.Equal("Forked octocat/hello", ActivityFormatter.Format(e));
    }

    [Theory]
    [InlineData("repository", "refs/heads/main", "Created repository octocat/hello")]
    [InlineData("branch", "refs/heads/feature-x", "Created branch feature-x in octocat/hello")]
    [InlineData("tag", "refs/tags/v1.0.0", "Created tag v1.0.0 in octocat/hello")]
    public void FormatsCreateEvent(string refType, string gitRef, string expected)
    {
        var e = Event("CreateEvent", "octocat/hello", new EventPayload { RefType = refType, Ref = gitRef });
        Assert.Equal(expected, ActivityFormatter.Format(e));
    }

    [Fact]
    public void FormatsDeleteEvent()
    {
        var e = Event("DeleteEvent", "octocat/hello", new EventPayload { RefType = "branch", Ref = "refs/heads/feature-x" });
        Assert.Equal("Deleted branch feature-x in octocat/hello", ActivityFormatter.Format(e));
    }

    [Fact]
    public void FormatsIssuesEvent()
    {
        var e = Event("IssuesEvent", "octocat/hello", new EventPayload { Action = "closed", Issue = new IssueInfo { Number = 42 } });
        Assert.Equal("Closed issue #42 in octocat/hello", ActivityFormatter.Format(e));
    }

    [Fact]
    public void FormatsIssueCommentEvent()
    {
        var e = Event("IssueCommentEvent", "octocat/hello", new EventPayload { Action = "created", Issue = new IssueInfo { Number = 7 } });
        Assert.Equal("Commented on issue #7 in octocat/hello", ActivityFormatter.Format(e));
    }

    [Fact]
    public void FormatsPullRequestEvent()
    {
        var e = Event("PullRequestEvent", "octocat/hello", new EventPayload { Action = "opened", Number = 15 });
        Assert.Equal("Opened pull request #15 in octocat/hello", ActivityFormatter.Format(e));
    }

    [Fact]
    public void FormatsReleaseEvent()
    {
        var e = Event("ReleaseEvent", "octocat/hello", new EventPayload { Action = "published" });
        Assert.Equal("Published a release in octocat/hello", ActivityFormatter.Format(e));
    }

    [Fact]
    public void FallsBackToRawTypeForAnUnknownEvent()
    {
        var e = Event("GollumEvent", "octocat/hello", new EventPayload());
        Assert.Equal("GollumEvent in octocat/hello", ActivityFormatter.Format(e));
    }
}
