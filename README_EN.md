<p align="right"><a href="README.md">🇷🇺 Русский</a> · 🇬🇧 <b>English</b></p>

# 📇 github-activity-cli

A C#/.NET CLI that shows a GitHub user's recent public activity — via
the official REST API (`GET /users/{user}/events/public`), no token
required.

![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![CI](https://github.com/DevTuwkan4ik/github-activity-cli/actions/workflows/ci.yml/badge.svg)
![License](https://img.shields.io/badge/license-MIT-green?style=flat-square)

## ✨ Features

- `github-activity-cli <username> [--count N]` — the last N events
  (10 by default) in human-readable form
- Parses 9 event types: push, star, fork, create/delete
  branch/tag/repository, issue, issue comment, pull request, release —
  with sensible wording for each
- `HttpClient` sits behind an `IGitHubEventsClient` interface — client
  tests use a fake `HttpMessageHandler`, never touching the network
- A 404 becomes a clear "user not found" message instead of an
  unhandled exception

## ⚠️ On the GitHub API's response shape

The models (`GitHubEvent`, `EventPayload`, ...) were checked against the
**real** API during development, not taken from memory of the docs: for
example, `PushEvent` in the current public API does **not** include a
commit count (unlike some older examples floating around online), and
the issue number for `IssuesEvent`/`IssueCommentEvent` is nested under
`payload.issue.number`, not at the top level the way `PullRequestEvent`
puts it (`payload.number`). The JSON fixtures in the tests are trimmed
real API responses, not invented ones.

## 🚀 Usage

```bash
git clone https://github.com/DevTuwkan4ik/github-activity-cli.git
cd github-activity-cli
dotnet run --project src/GithubActivityCli -- torvalds --count 5
```

```
Pushed to main in torvalds/GuitarPedal
Pushed to master in torvalds/linux
...
```

## 🧪 Tests

```bash
dotnet test
```

23 tests: formatting for every event type, deserialization of real API
JSON fixtures, HTTP client behavior (success, 404, other errors, an
empty list) — all via `xUnit` and a fake `HttpMessageHandler`, no real
network involved.

## 🧱 Structure

```
github-activity-cli/
├── GithubActivityCli.sln
├── src/GithubActivityCli/
│   ├── Program.cs                 # CLI: args, output, error handling
│   ├── GitHubEvent.cs               # models (System.Text.Json)
│   ├── GitHubEventsClient.cs          # IGitHubEventsClient + HTTP impl
│   └── ActivityFormatter.cs             # event -> readable string
└── tests/GithubActivityCli.Tests/
    ├── ActivityFormatterTests.cs
    ├── GitHubEventDeserializationTests.cs
    ├── HttpGitHubEventsClientTests.cs
    └── FakeHttpMessageHandler.cs
```

## 📝 License

[MIT](LICENSE)
