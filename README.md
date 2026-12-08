# Test Automation Platform

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download)
[![Language C#](https://img.shields.io/badge/language-C%23-239120)](docs/ARCHITECTURE.md)
[![MIT license](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![CI Azure Pipelines](https://img.shields.io/badge/CI-Azure_Pipelines-0078D7)](azure-pipelines.yml)

**[Quick start](#quick-start) · [Architecture](#architecture-snapshot) · [Documentation](docs/README.md) · [Review ledger](docs/REVIEW.md)**

A modular C# / .NET 10 framework for API, web UI and Android mobile-web automation. Tests use xUnit, with driver-neutral page objects, replaceable adapters, Allure reporting and configurable console/file/Elasticsearch logging.

> [!TIP]
> **Start local.** The API pilot runs without a browser, database, Docker or public demo service. Add the browser matrix when you are ready.

## Overview

- **Local pilot:** a test-owned task-board API and browser UI on an ephemeral loopback port. No public demo service, database or Docker dependency.
- **Public examples:** SauceDemo, TodoMVC and Restful Booker remain available for external integration examples.
- **Adapters:** Playwright and Selenium for web UI; HttpClient and Playwright for HTTP; Appium for mobile.
- **CI:** Azure Pipelines publishes GitHub checks and runs unit, local API/UI and browser-contract suites. Mobile hosted verification remains explicitly deferred.

## Architecture snapshot

```mermaid
flowchart LR
    T["API and UI tests"] --> P["Pages"]
    T --> D["Domain"]
    P --> C["Core + adapters"]
    D --> C
    T -. "local scenarios" .-> S["TaskBoard sample app"]
    S --> A["ASP.NET Core"]
    style C fill:#eef2ff,stroke:#6366f1
    style S fill:#ecfdf5,stroke:#10b981
```

| Layer | Responsibility |
|---|---|
| `Tests/` | Scenarios, fixtures, suite settings and workflow facades |
| `Pages/` | Driver-neutral page objects |
| `Domain/` | Application models, test data and API helpers |
| `Core/` | Shared contracts, configuration, lifecycle and optional vendor adapters |
| `TestTargets/TaskBoard/` | Standalone sample API/UI; no framework or test-runner dependencies |
| `Tests/Api/Local`, `Tests/UI/Web/Local` | Local scenarios in the existing test project, selected by `Category=local` |

Framework dependencies point toward Core; the sample application remains independent. See the [architecture](docs/ARCHITECTURE.md), [flow diagrams](docs/DIAGRAMS.md) and [adapter guide](docs/PLUGIN_ARCHITECTURE.md).

## Quick start

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), 10.0.4xx band (pinned in `global.json`). The API-only local pilot needs no browser. The full local pilot needs installed Google Chrome and its matching Selenium driver (Selenium Manager can obtain it); browser provisioning may require network access on the first run.

```sh
# Restore and build the CI solution, including the local target.
dotnet build ci.slnf

# Framework checks: no browser or external application required.
dotnet test Tests/Unit/Tests.Unit.csproj --no-build

# Local API pilot, through both HTTP transports.
dotnet test Tests/Tests.csproj --no-build --filter "Category=local&FullyQualifiedName~Tests.Api.Local"

# Full local pilot: both HTTP transports and both UI drivers; headed by default.
dotnet test Tests/Tests.csproj --no-build --filter "Category=local"

# Existing public-demo API and web examples (requires external demo access).
dotnet test Tests/Tests.csproj --no-build --filter "Category!=local"
```

The local suite binds only to `127.0.0.1`, starts and stops its own server, and isolates data per test. Local and public scenarios share the existing test project, runner and Allure reporting. Select console logging/results publishing with `PROVIDERS_Logging=console` and `PROVIDERS_ResultsPublisher=console` to avoid optional Elastic probes. Local app tests reduce external dependencies; they do not guarantee zero failures.

For Windows/macOS/Linux setup, browser options, mobile prerequisites and troubleshooting, use [Getting started](docs/GETTING_STARTED.md). See [Local target](docs/LOCAL_TARGET.md) for the pilot matrix and lifecycle.

## Links

- **[Documentation hub](docs/README.md)** — choose a setup, architecture, reference or contribution guide
- [Framework reference](docs/REFERENCE.md): project structure, configuration, logging, Allure and run scripts
- [Architecture](docs/ARCHITECTURE.md) and [diagrams](docs/DIAGRAMS.md)
- [Writing adapters](docs/PLUGIN_ARCHITECTURE.md) and [contributing](docs/CONTRIBUTING.md)
- [Security and artifact policy](docs/SECURITY.md)
- [Mobile architecture and deferred scope](docs/MOBILE_ARCHITECTURE.md)
- [Review ledger](docs/REVIEW.md) and [changelog](CHANGELOG.md)
- [MIT license](LICENSE)

<!-- Compatibility destinations for README headings moved into the reference. -->
<a id="-features"></a>
<a id="-project-structure"></a>
<a id="-prerequisites"></a>
<a id="-quick-start"></a>
<a id="-configuration"></a>
<a id="playwright-tests-teststestsettingsjson"></a>
<a id="mobile-testsuimobilemobilesettingsjson"></a>
<a id="test-data"></a>
<a id="-logging-pluggable-providers"></a>
<a id="run-log-file"></a>
<a id="-results-publishing"></a>
<a id="-allure-reporting"></a>
<a id="tags-and-categories-in-use"></a>
<a id="-running-tests-via-scripts"></a>
<a id="-cicd"></a>
<a id="triggers"></a>
<a id="jobs-azure-pipelinesyml"></a>
<a id="connecting-the-pipeline-one-time"></a>
<a id="-test-infrastructure"></a>
<a id="coretestingtestrunnercs"></a>
<a id="testsinfrastructureuitestbasecs-web-ui"></a>
<a id="testsinfrastructureapitestbasecs-api"></a>
<a id="testsuimobileinfrastructuremobiletestbasecs-appium"></a>
<a id="-adding-tests"></a>
<a id="web-ui"></a>
<a id="api"></a>
<a id="database-checks-when-a-system-under-test-has-a-database"></a>
<a id="message-checks-when-a-system-under-test-publishes-to-a-broker"></a>
<a id="mobile"></a>
<a id="-known-issues--todo"></a>
<a id="-architecture"></a>
<a id="security-controls"></a>
<a id="-contributing"></a>
<a id="-license"></a>

Detailed sections previously in this README are retained in the [framework reference](docs/REFERENCE.md), including [run logs](docs/REFERENCE.md#run-log-file) and [Allure reporting](docs/REFERENCE.md#-allure-reporting).
