# ghlearning-sentry-sample

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-sentry-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-sentry-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-sentry-sample) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-sentry-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-sentry-sample)

[English](README.md) | **繁體中文**

示範如何整合 **Sentry** 進行錯誤監控與追蹤的 ASP.NET Core Web API，每個事件都會附上 Correlation ID。

## ASP.NET Core 與 Sentry

Sentry 透過 [Sentry.AspNetCore](https://www.nuget.org/packages/Sentry.AspNetCore) NuGet 套件與 ASP.NET Core 整合。除了擷取錯誤，也可以啟用 [追蹤（tracing）](https://docs.sentry.io/concepts/key-terms/tracing/) 來監控多個服務或應用程式之間的互動。

### 安裝

```shell
dotnet add package Sentry.AspNetCore
```

### 初始化

```csharp
builder.WebHost.UseSentry(); // 初始化 Sentry
```

### 追蹤

```csharp
app.UseSentryTracing(); // 啟用 Sentry 追蹤
```

### 設定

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

## 專案結構

```
src/GHLearning.SentrySample.WebApi
├─ Controllers/        InfoController、WeatherForecastController
├─ Correlations/       CustomCorrelationIdProvider
├─ Middlewares/        CorrelationMiddleware、SentryMiddleware
└─ Program.cs
```

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與一個 Sentry 專案。將 DSN 設定在 `Sentry:Dsn`（建議使用 user secrets 或環境變數 `Sentry__Dsn`，不要提交到版控）。

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.SentrySample.WebApi
```

執行測試不需要 Sentry 專案：測試不會將事件送到 Sentry。

## 參考來源

- [ASP.NET Core 設定 Sentry](https://docs.sentry.io/platforms/dotnet/guides/aspnetcore/)
- [ASP.NET Core 設定追蹤](https://docs.sentry.io/platforms/dotnet/guides/aspnetcore/tracing/)

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
