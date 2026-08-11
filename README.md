<p align="right">🇷🇺 <b>Русский</b> · <a href="README_EN.md">🇬🇧 English</a></p>

# 📇 github-activity-cli

CLI на C#/.NET, показывающий последнюю публичную активность GitHub-
пользователя — через официальный REST API
(`GET /users/{user}/events/public`), без токена.

![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![CI](https://github.com/DevTuwkan4ik/github-activity-cli/actions/workflows/ci.yml/badge.svg)
![License](https://img.shields.io/badge/license-MIT-green?style=flat-square)

## ✨ Возможности

- `github-activity-cli <username> [--count N]` — последние N событий
  (по умолчанию 10) в читаемом виде
- Разбирает 9 типов событий: push, star, fork, create/delete
  ветки/тега/репозитория, issue, комментарий к issue, pull request,
  релиз — с понятным текстом под каждый
- `HttpClient` спрятан за интерфейсом `IGitHubEventsClient` — тесты
  клиента используют фейковый `HttpMessageHandler`, не трогая сеть
- 404 → понятная ошибка «пользователь не найден», а не необработанное
  исключение

## ⚠️ Про формы ответа GitHub API

Модели (`GitHubEvent`, `EventPayload`, ...) сверены с **реальным**
API во время разработки, а не взяты по памяти из документации:
например, `PushEvent` в текущей публичной API **не содержит** счётчика
коммитов (в отличие от некоторых старых примеров в интернете), а номер
issue у `IssuesEvent`/`IssueCommentEvent` лежит вложенно в
`payload.issue.number`, а не на верхнем уровне, как у `PullRequestEvent`
(`payload.number`). JSON-фикстуры в тестах — не выдуманные, а обрезанные
реальные ответы API.

## 🚀 Использование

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

## 🧪 Тесты

```bash
dotnet test
```

23 теста: форматирование для каждого типа события, десериализация
реальных JSON-фикстур API, поведение HTTP-клиента (успех, 404, прочие
ошибки, пустой список) — всё через `xUnit` и фейковый
`HttpMessageHandler`, без реальной сети.

## 🧱 Структура

```
github-activity-cli/
├── GithubActivityCli.sln
├── src/GithubActivityCli/
│   ├── Program.cs                 # CLI: аргументы, вывод, обработка ошибок
│   ├── GitHubEvent.cs               # модели (System.Text.Json)
│   ├── GitHubEventsClient.cs          # IGitHubEventsClient + HTTP-реализация
│   └── ActivityFormatter.cs             # событие → читаемая строка
└── tests/GithubActivityCli.Tests/
    ├── ActivityFormatterTests.cs
    ├── GitHubEventDeserializationTests.cs
    ├── HttpGitHubEventsClientTests.cs
    └── FakeHttpMessageHandler.cs
```

## 📝 Лицензия

[MIT](LICENSE)
