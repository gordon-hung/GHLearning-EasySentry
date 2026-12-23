# ghlearning-sentry-sample

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-sentry-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-sentry-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-sentry-sample) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-sentry-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-sentry-sample)

**English** | [繁體中文](README.zh-TW.md)

An ASP.NET Core Web API that shows how to integrate **Sentry** for error monitoring and tracing, with correlation IDs attached to every event.

## ASP.NET Core and Sentry

Sentry integrates with ASP.NET Core through the [Sentry.AspNetCore](https://www.nuget.org/packages/Sentry.AspNetCore) NuGet package. Besides capturing errors, you can monitor interactions between services by enabling [tracing](https://docs.sentry.io/concepts/key-terms/tracing/).

### Install

```shell
dotnet add package Sentry.AspNetCore
```

### Initialize

```csharp
builder.WebHost.UseSentry(); // initialize Sentry
```

### Tracing

```csharp
app.UseSentryTracing(); // enable Sentry tracing
```

### Configure

```json
"Sentry": {
  "Dsn": "",
  "SendDefaultPii": true,
  "MaxRequestBodySize": "Always",
  "MinimumBreadcrumbLevel": "Debug",
  "MinimumEventLevel": "Information",
  "AttachStackTrace": false,
  "Debug": true,
  "DiagnosticLevel": "Warning",
  "TracesSampleRate": 1.0,
  "DefaultTags": {
    "ServiceName": "ghlearning-sentry-sample-webapi-local",
    "Describe": "Gordon Hung Learning Sentry Sample"
  }
}
```

## Project structure

```
src/GHLearning.SentrySample.WebApi
├─ Controllers/        InfoController, WeatherForecastController
├─ Correlations/       CustomCorrelationIdProvider
├─ Middlewares/        CorrelationMiddleware, SentryMiddleware
└─ Program.cs
```

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a Sentry project. Put its DSN in `Sentry:Dsn` (use user secrets or an environment variable such as `Sentry__Dsn`; do not commit it).

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.SentrySample.WebApi
```

No Sentry project is needed for the tests: they never send events to Sentry.

## Sources

- [Set up Sentry for ASP.NET Core](https://docs.sentry.io/platforms/dotnet/guides/aspnetcore/)
- [Set up tracing for ASP.NET Core](https://docs.sentry.io/platforms/dotnet/guides/aspnetcore/tracing/)

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
