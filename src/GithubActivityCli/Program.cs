using GithubActivityCli;

if (args.Length < 1 || args[0] is "-h" or "--help")
{
    Console.Error.WriteLine("Usage: github-activity-cli <username> [--count N]");
    return args.Length < 1 ? 1 : 0;
}

var username = args[0];
var count = 10;
for (var i = 1; i < args.Length - 1; i++)
{
    if (args[i] == "--count" && int.TryParse(args[i + 1], out var parsed) && parsed > 0)
    {
        count = parsed;
    }
}

using var httpClient = new HttpClient { BaseAddress = new Uri("https://api.github.com/") };
IGitHubEventsClient client = new HttpGitHubEventsClient(httpClient);

try
{
    var events = await client.GetPublicEventsAsync(username);
    if (events.Count == 0)
    {
        Console.WriteLine($"No recent public activity for {username}.");
        return 0;
    }

    foreach (var e in events.Take(count))
    {
        Console.WriteLine(ActivityFormatter.Format(e));
    }
    return 0;
}
catch (GitHubUserNotFoundException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
catch (HttpRequestException ex)
{
    Console.Error.WriteLine($"Error contacting GitHub: {ex.Message}");
    return 1;
}
