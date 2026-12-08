# Flow Diagrams

[← Project](../README.md) · [Documentation](README.md) · [Getting started](GETTING_STARTED.md) · [Local pilot](LOCAL_TARGET.md)


How control and data move through the framework, drawn with [Mermaid](https://mermaid.js.org/) so GitHub renders them and they change in the same pull request as the code. Each diagram shows one idea and only the main path; the tables under them carry the details. The text reference is [ARCHITECTURE.md](ARCHITECTURE.md); mobile details are in [MOBILE_ARCHITECTURE.md](MOBILE_ARCHITECTURE.md).

1. [Projects and layers](#1-projects-and-layers)
2. [A web UI test run](#2-a-web-ui-test-run)
3. [An API test run](#3-an-api-test-run)
4. [A mobile test run](#4-a-mobile-test-run)
5. [Settings and secrets](#5-settings-and-secrets)
6. [CI pipeline](#6-ci-pipeline)

To edit a diagram, paste it into the [Mermaid Live Editor](https://mermaid.live/) or use an editor with a Mermaid preview, then copy it back. Keep them small: one idea per diagram, no more than about eight boxes, and one arrow per group rather than one per project.

---

## 1. Projects and layers

Read top to bottom: each layer uses only the layers below it. `Core` uses none of the others (enforced by `Tests/Unit/Architecture/CoreBoundaryTests`).

```mermaid
flowchart TB
    TESTS["<b>Test projects</b><br/>Tests · Tests.UI.Mobile · Tests.Unit · Tests.Contract"]
    APP["<b>App-specific code</b><br/>Pages (page objects) · Domain (models, test data, auth)"]
    ADDONS["<b>Optional adapters</b> in Core/<br/>Ui (Playwright, Selenium) · Mobile (Appium) · Http · Elastic · Allure · Polly · AzureKeyVault · RabbitMq · Kafka"]
    CORE["<b>Core</b><br/>domain-agnostic engine"]

    TESTS --> APP
    TESTS --> ADDONS
    APP --> CORE
    ADDONS --> CORE

    classDef test fill:#e8f1fb,stroke:#3b7dd8,color:#0b2a4a
    classDef app fill:#eef7ee,stroke:#3a9a4a,color:#123d1a
    classDef core fill:#fff4e5,stroke:#e08a00,color:#4a2c00
    class TESTS test
    class APP app
    class ADDONS,CORE core
```

The web and mobile projects compile the shared SauceDemo workflows from `Tests/Workflows/SauceDemo`.

Exact references:

| Project | Uses |
|---|---|
| `Tests` (API + web UI) | `Pages`, `Domain`, `Core`, `Core.Http.Playwright`, `Core.Logging.Elastic`, `Core.Reporting.Allure`, `Core.Resilience.Polly`, `Core.Security.AzureKeyVault`, `Core.Ui.Playwright`, `Core.Ui.Selenium` |
| `Tests.UI.Mobile` (Appium) | `Pages`, `Domain`, `Core.Mobile`, `Core.Logging.Elastic`, `Core.Reporting.Allure`, `Core.Resilience.Polly`, `Core.Security.AzureKeyVault` |
| `Tests.Unit` (framework self-tests) | `Core`, `Domain`, `Pages` and every adapter, so it can test them |
| `Tests.Contract` (UI driver contract tests) | `Core`, `Core.Ui.Playwright`, `Core.Ui.Selenium` |
| `Pages`, `Domain` | `Core` |
| `Core.Http.Playwright`, `Core.Logging.Elastic`, `Core.Reporting.Allure`, `Core.Resilience.Polly`, `Core.Security.AzureKeyVault`, `Core.Ui.Playwright`, `Core.Ui.Selenium`, `Core.Messaging.RabbitMq`, `Core.Messaging.Kafka` | `Core` |
| `Core.Mobile` (Appium) | `Core`, `Core.Ui.Selenium` (Appium reuses the WebDriver session) |

---

### Local target boundary

```mermaid
flowchart LR
    T["Tests/Api/Local + Tests/UI/Web/Local"] --> C["Core contracts + HTTP/UI adapters"]
    T --> P["Pages.TaskBoard: driver-neutral interactions"]
    P --> C
    T --> S["TestTargets.TaskBoard: API + UI"]
    S --> A["ASP.NET Core shared framework"]
```

The target has no dependency on Core or test runners. Each test starts one isolated loopback instance, uses HTTP and browser adapters against it, then disposes its clients/session and stops the host.

## 2. A web UI test run

One test from start to finish. The browser is launched once per test class; each test gets a fresh context and page.

```mermaid
sequenceDiagram
    autonumber
    participant X as xUnit
    participant B as UiTestBase
    participant R as TestRunner
    participant P as Workflow + page objects
    participant O as Report + logs

    X->>B: start test
    B->>B: new browser context + page,<br/>start tracing when policy permits
    B->>R: RunAsync(test body)
    R->>O: [Start]
    R->>P: run the test steps
    P-->>R: results and assertions
    alt test failed
        B->>O: permitted screenshot + trace
    end
    R->>O: sanitized [Finish], timing, result
    X->>B: end test: close context
```

| Step | Detail |
|---|---|
| Before the first test | `TestRunSetup` calls `Framework.Configure` once per process (later configuration attempts after success are rejected) with the adapters' plugins (providers chosen in `providers.json`), and the selected reporter clears the previous run's results; `BrowserFixture` reads `testsettings.json` and launches the browser once per class through the UI driver selected with `"Ui"` in `providers.json`. |
| New context + page | Fresh cookies and storage for every test; tracing is on unless `Trace` is `off` or `DIAGNOSTIC_ARTIFACTS=restricted`. |
| Test steps | `Report.Step(...)` around assertions; page objects (on the UI contract), Mothers/Builders and `Ui.Expect(...)`; `GotoAsync` retries navigation (`Resilience.Navigation`). |
| Test failed | A `UiException` (missed `Ui.Expect`, element never actionable) is reported as a failure (not "broken"); after the screenshot and trace are attached, the exception is rethrown so the test fails. |
| Finish | The result goes to the selected reporter (Allure by default) and, as `LogMetadata`, to Elasticsearch or the console. With `Trace = on` the trace is attached even on success. The `[Start]` / `[Failed]` / `[Finish]` lines are also in the run log file (`TestResults/logs`). |

---

## 3. An API test run

Everything a test creates is registered for cleanup and removed afterwards.

```mermaid
sequenceDiagram
    autonumber
    participant B as ApiTestBase
    participant C as ApiClient
    participant API as Restful Booker
    participant CT as CleanupTracker

    B->>C: create booking
    C->>API: POST /booking
    API-->>C: booking id
    B->>CT: register "DELETE booking/{id}"
    B->>C: GET / PUT / PATCH / DELETE
    C->>API: request (retried if transient)
    API-->>C: response
    Note over B,CT: test finished
    CT->>API: DELETE each registered item, last first
```

| Rule | Detail |
|---|---|
| Retries | Only idempotent methods (GET, HEAD, OPTIONS, PUT, DELETE, TRACE), only on 502/503/504 or network errors, settings in `Resilience.Http`. A POST is never retried. |
| Errors | A non-2xx response throws `ApiException` with the status code; `SendRawAsync` returns the raw `HttpResponseData` for status checks. |
| Transport | `ApiClient` sends through the transport selected with `"Http"` in `providers.json`: Playwright's `APIRequestContext` (default) or .NET `HttpClient`. Transports only send; JSON, status and retries are `ApiClient`'s. |
| Cleanup | One auth token per test, requested again if it's rejected (401/403) or its request failed; 2xx/404/405 are expected, any other DELETE status is logged as an error; a cleanup failure never fails the test (R74, R76). |

---

## 4. A mobile test run

The Android suite drives Chrome on an emulator or device through Appium, on the same UI contract and page objects as the web suite (R47).

```mermaid
sequenceDiagram
    autonumber
    participant B as MobileTestBase<br/>(appium UI driver)
    participant AP as Appium server
    participant DEV as Device + Chrome

    B->>AP: create session (capabilities)
    AP->>DEV: start UiAutomator2, Chromedriver, Chrome
    AP-->>B: session ready
    B->>DEV: open BaseUrl, run the test steps<br/>(shared page objects, Ui.Expect)
    alt test failed
        B->>B: screenshot to report
    end
    B->>AP: quit session
```

| Step | Detail |
|---|---|
| Create session | Capabilities come from `mobilesettings.json` (`MOBILE_*` overrides) via `MobileOptionsBuilder`; `NoReset` also stops Chromedriver clearing Chrome's data. |
| Native apps | Appium launches the app under test instead of Chrome. |
| CI | `scripts/unix/run_mobile_ci.sh` boots the emulator, pre-installs Appium's helpers, downloads the matching Chromedriver and warms up Chrome before the tests. |

---

## 5. Settings and secrets

Every settings file is loaded the same way and cached for the run. Later sources override earlier ones; `secret://NAME` values are then looked up.

```mermaid
flowchart LR
    J["JSON file"] --> E["env vars"] --> A["aliases"] --> S{"secret://?"}
    S -- no --> OK["settings ready"]
    S -- yes --> V["secret providers<br/>in listed order"]
    OK --> G["Core TestSettings: generic options"]
    OK --> H["Tests SuiteSettings: application sections"]
    V -- found --> OK
    V -- missing --> F["fail with the<br/>setting named"]

    classDef ok fill:#eef7ee,stroke:#3a9a4a,color:#123d1a
    classDef bad fill:#fdecea,stroke:#d93025,color:#5a0f0a
    class OK ok
    class F bad
```

| Settings | JSON file | Env prefix | Aliases |
|---|---|---|---|
| `ProvidersSettings` | `providers.json` | `PROVIDERS_` | – |
| `TestSettings` (Core options) / `SuiteSettings` (suite application sections) | `testsettings.json` | `TESTS_` | `BROWSER`, `HEADLESS`, `TRACE` |
| `LoggingConfig` (Elastic, run log `File`) | `logging-config.json` | `LOGGING_` | `ELASTIC_URL`, `ELASTIC_USERNAME`, `ELASTIC_PASSWORD`, `ELASTIC_CERT_FINGERPRINT` |
| `MobileSettings` | `mobilesettings.json` | `MOBILE_` | `APPIUM_URL`, `DEVICE_NAME` |

`__` in an env var name means nesting (`TESTS_Resilience__Http__MaxRetries`). Secret providers are the `Secrets` list in `providers.json`, tried in order: `environment` by default; add `azure-keyvault` (with `KEYVAULT_URI` set) to use Key Vault after the environment.

---

## 6. CI pipeline

GitHub is the source; Azure Pipelines (`azure-pipelines.yml`) runs the builds and reports back as GitHub checks. One parallel job, so jobs run one after another.

Which jobs run when:

| Trigger | Controlled (Linux) | Public demos (Linux) | Android (macOS) | Windows helper check |
|---|---|---|---|---|
| Pull request into `main` | Unit, TaskBoard and driver contracts | API and TodoMVC, SauceDemo smoke | – | – |
| Push to `main` / `release/*` | Controlled suites + coverage | Full public suites + coverage | – | – |
| Nightly 02:00 UTC (if `main` changed) | Same as push | Same as push, plus web UI on Chromium, Firefox and WebKit | yes | yes |
| Manual | Same as push | Same as push | yes | yes |

What each job does:

```mermaid
flowchart LR
    subgraph C["Controlled Linux job"]
        direction LR
        C1["Build CI solution"] --> C2["Unit tests"] --> C3["TaskBoard"] --> C4["UI driver contracts"]
        C4 --> C5["Optional contract coverage<br/>on non-PR runs"]
    end
    subgraph L["Public demo Linux job"]
        direction LR
        L1["Build app test project"] --> L2["Public API and UI"] --> L3["Nightly browser matrix"]
        L2 --> L4["Allure report<br/>when publication enabled"]
        L3 --> L4
    end
    subgraph M["Android job"]
        direction LR
        M1["Boot emulator"] --> M2["Prepare Chrome"] --> M3["Mobile smoke"]
    end
    subgraph W["Windows job"]
        direction LR
        W1["Failed build never<br/>starts the tests"]
    end
```

| Job | Publishes |
|---|---|
| Controlled Linux | TRX, `taskboard-allure-results`, `taskboard-test-logs`, and `controlled-coverage` on non-PR runs |
| Public demo Linux | TRX, `allure-results`, `allure-report` (with history from the latest `main` build), `test-logs` and a non-PR public-demo coverage summary |
| Android | `mobile-results`: TRX, Allure results, Appium, emulator and logcat logs |
| Windows | `windows-helper-verification` |

Both Linux jobs use `diagnosticArtifactMode` for capture and attachment policy and require `publishWebDiagnostics=true` to publish diagnostics. Mandatory suites still check the runner status and executed test count when publication is suppressed. [Security controls](SECURITY.md)
