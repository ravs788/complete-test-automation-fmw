# Local API and UI pilot

[← Project](../README.md) · [Documentation](README.md) · [Getting started](GETTING_STARTED.md) · [Local pilot](LOCAL_TARGET.md)


R79 adds a small task board with a real HTTP API and a plain browser UI. It reduces reliance on public demo availability without replacing the SauceDemo, TodoMVC or Restful Booker examples.

<details>
<summary>On this page</summary>

- [Layers](#layers)
- [Run](#run)
- [What the pilot verifies](#what-the-pilot-verifies)
- [Lifecycle and isolation](#lifecycle-and-isolation)
- [Limits](#limits)

</details>

## Layers

| Project | Responsibility | Dependencies |
|---|---|---|
| `TestTargets/TaskBoard/TestTargets.TaskBoard.csproj` | Standalone ASP.NET Core application, endpoints, in-memory state, HTML and wire contracts | .NET / ASP.NET Core shared framework only |
| `Tests/Tests.csproj` | Local API cases in `Api/Local`, UI cases in `UI/Web/Local`, support in `Fixtures/Local` and `Infrastructure/LocalTestBase.cs` | TaskBoard, Pages, Core and existing adapters |

`Pages/TaskBoard/BoardPage` holds the reusable driver-neutral UI interactions and depends only on Core, following the existing page-object layer.

The application is the system under test, not a framework adapter or an xUnit fixture. Core, Pages and the existing application suites do not reference it. The API records live with its published contract; they are not framework-wide models. There is no new NuGet package, database, container or external script/CDN dependency.

## Run

Use the .NET 10 SDK; it includes the ASP.NET Core shared framework needed by the target.

```sh
# Start just the sample application. The console prints its assigned loopback URL.
dotnet run --project TestTargets/TaskBoard/TestTargets.TaskBoard.csproj
# Ctrl+C stops it. Tests start their own instances; no manual server is needed for them.
```

```sh
dotnet build ci.slnf

# API and lifecycle scenarios, no browser required.
dotnet test Tests/Tests.csproj --no-build --filter "Category=local&FullyQualifiedName~Tests.Api.Local"

# All scenarios; installed Chrome is the default and opens visibly.
dotnet test Tests/Tests.csproj --no-build --filter "Category=local" --logger "trx;LogFileName=local_results.trx"
```

Set `BROWSER` to select a browser supported by both UI adapters, and `HEADLESS=true` only when unattended execution is intended. For example, in PowerShell use `$env:HEADLESS='false'`; on macOS/Linux prefix the command with `HEADLESS=false`. Selenium Manager may download its matching driver on first use. Provision browsers/drivers before treating a run as independent of external services.

## What the pilot verifies

- API create/read/delete, missing item status, invalid-title rejection and unchanged state through both `httpclient` and `playwright` transports.
- One API-to-UI-to-API scenario through all four HTTP/UI adapter combinations: seed via the API, display in the browser, add via the UI and verify via API, then delete via UI and verify persisted removal.
- Concurrent host instances use different ports and independent state; stopping a host releases its listener.
- The sample application has no Core or xUnit dependency.

Tests use `Core.Api.ApiClient`, `IUiSession`, `Ui.Expect` and `TestRunner.RunAsync`; vendor factory imports stay in Fixtures/Local. Assertions remain in tests. The local cases share the existing composition root, Allure reporting, result publishing and run log with the public examples. For a self-contained run choose console logging/publishing (`PROVIDERS_Logging=console`, `PROVIDERS_ResultsPublisher=console`); the target itself needs no Elastic, vault or broker. No separate test assembly is added.

## Lifecycle and isolation

Each xUnit test instance starts a new `BoardHost` on `127.0.0.1:0`; Kestrel chooses the port atomically. Each host owns its own dictionary and ID sequence. Clients and browser sessions use that exact loopback URL and are disposed before fixture teardown stops the host. No port reservation or timing sleeps are used.

The host clears external ASP.NET configuration sources before setting its explicit loopback endpoint, so `ASPNETCORE_URLS` cannot accidentally expose it. The UI uses same-origin relative fetches and a same-origin content security policy; item titles are inserted as text, not HTML. It is an unauthenticated, ephemeral demonstration target with no production or sensitive-data use intended.

Azure builds the application and existing test project through `ci.slnf` and runs `Category=local` separately before public-demo tests; its existing Linux job selects headless mode and console logging/publishing for this step. Local Allure results are copied before the public-demo run clears the output folder. Public helpers and nightly browser filters exclude `Category=local`, keeping the Chrome/Selenium matrix out of WebKit-only runs. No second CI platform is introduced and mobile work is unchanged.

## Limits

A local target exercises framework integration and the sample application's behavior. It does not demonstrate the behavior of a production application or guarantee zero flakiness. Browser/driver provisioning, machine resources and defects in either target or framework can still cause failures. Runtime and coverage evidence for this pilot is recorded in [REVIEW.md](REVIEW.md#r79).
