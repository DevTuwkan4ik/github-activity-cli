namespace GithubActivityCli;

public static class ActivityFormatter
{
    public static string Format(GitHubEvent e)
    {
        var repo = e.Repo.Name;
        var p = e.Payload;

        return e.Type switch
        {
            "PushEvent" => $"Pushed to {ShortRef(p.Ref)} in {repo}",
            "WatchEvent" => $"Starred {repo}",
            "ForkEvent" => $"Forked {repo}",
            "CreateEvent" => p.RefType switch
            {
                "repository" => $"Created repository {repo}",
                "branch" => $"Created branch {ShortRef(p.Ref)} in {repo}",
                "tag" => $"Created tag {ShortRef(p.Ref)} in {repo}",
                _ => $"Created {p.RefType} in {repo}",
            },
            "DeleteEvent" => $"Deleted {p.RefType} {ShortRef(p.Ref)} in {repo}",
            "IssuesEvent" => $"{Capitalize(p.Action)} issue #{p.Issue?.Number} in {repo}",
            "IssueCommentEvent" => $"Commented on issue #{p.Issue?.Number} in {repo}",
            "PullRequestEvent" => $"{Capitalize(p.Action)} pull request #{p.Number} in {repo}",
            "ReleaseEvent" => $"{Capitalize(p.Action)} a release in {repo}",
            _ => $"{e.Type} in {repo}",
        };
    }

    private static string ShortRef(string? gitRef) =>
        string.IsNullOrEmpty(gitRef) ? "" : gitRef.Replace("refs/heads/", "").Replace("refs/tags/", "");

    private static string Capitalize(string? s) =>
        string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s[1..];
}
