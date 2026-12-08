# Framework Review

[← Project](../README.md) · [Documentation](README.md) · [Getting started](GETTING_STARTED.md) · [Local pilot](LOCAL_TARGET.md)


Findings from the 2026-11-18 security review (R61–R65), the owner-requested facade design recommendation (2026-11-18, R60), the 2026-11-18 five-skill repository review (R54–R59; code, test, coverage, documentation and test modernization), the earlier 2026-11-18 solution and adapter review (R49–R53), the 2026-11-14 consistency review (see CHANGELOG), external architecture feedback on the Core layer (2026-11-17, R34–R38) and on replaceable adapters plus the owner's plug-and-play goal (2026-11-17, R39–R48; see [Plug-and-play roadmap](#plug-and-play-roadmap)), CI investigations (R31–R33) and the 2026-11-16 project review using the code-review, test-review, coverage-review, and documentation-review skills. Each item names the affected files, what's wrong and a suggested fix. Priority: **P1** fix soon · **P2** should do · **P3** good practice · **P4** nice to have.

**How this list is maintained**

- All substantive findings and actionable recommendations from `code-review`, `test-review`, `coverage-review`, `documentation-review`, `test-modernization-skill` and `security-review` must be recorded here for standalone and pre-commit reviews, including issues fixed in the same task. Attribute the skill(s), date and reviewed scope, with evidence, priority, action, status and verification criteria. Distinguish defects, verification gaps and optional recommendations; redact sensitive evidence. Record no-findings/not-applicable outcomes in a dated review summary rather than creating empty findings. See [required review records](../AGENTS.md#required-review-records).
- IDs (`R1`, `R2`, …) never change, so re-sorting doesn't renumber anything. New findings get the next free ID.
- Use **Blocked** for explicitly deferred or externally blocked work, with the reason, date and condition for resuming. Preserve the earlier implementation and verification evidence.
- Use **Implemented (verification pending)** when the fix is present but runtime verification is outstanding. Once verified, set **Status** to `Closed` and fill in **Closed in** with the date and the commit (or PR) that fixed it. Do not invent a commit reference for working-tree changes. An item fixed and verified locally may be closed before it is committed (owner decision, 2026-12-03): write "uncommitted" and the branch in **Closed in**, and replace it with the commit when one exists.
- **Tables and sort order:** keep items that can be worked on now (Open, including fixed but not yet committed) in the open table, and items that are Blocked, Implemented (verification pending) or not reproduced in the table below it; sort both by highest priority first, then by ID. Move Closed items to the closed table, sorted by finding ID descending (highest ID first).
- The open, blocked/pending and closed tables below are the status indexes. Each section is collapsible; the closed table is collapsed by default. Move the existing row between tables when its status changes; preserve its ID and detail anchor. The detail sections stay in place, so links do not move.

## Open review items

<details open>
<summary>Show or hide this section</summary>

2 items: the remaining package updates (R89: Selenium past 4.43 with Appium 9, and coverlet) and the optional script consolidation (R93).

| ID | Priority | Status | Closed in | Item | Area |
|---|---|---|---|---|---|
| R89 | P3 | Open | – | [Several pinned packages are well behind their current releases](#r89) | Dependencies |
| R93 | P4 | Open | – | [Run scripts are duplicated for bash and Windows](#r93) | Scripts / maintainability |

</details>

## Blocked, verification pending or not reproduced

<details open>
<summary>Show or hide this section</summary>

10 items: 3 blocked (hosted mobile work deferred) and 7 implemented with verification pending.

| ID | Priority | Status | Closed in | Item | Area |
|---|---|---|---|---|---|
| R32 | P2 | Blocked (mobile work deferred) | – | [Android emulator doesn't finish booting on the hosted Mac within 300 s](#r32) | CI / mobile |
| R33 | P2 | Blocked (mobile work deferred) | – | [Appium's 20 s helper-app install timeout is too short for the hosted emulator](#r33) | CI / mobile |
| R81 | P2 | Implemented (verification pending) | – | [Mobile shopping cases can share cart state and overlap on one device](#r81) | Tests / mobile isolation |
| R82 | P2 | Implemented (verification pending) | – | [Require each mandatory CI suite to execute tests](#r82) | CI / test execution |
| R16 | P3 | Blocked (mobile work deferred) | – | [Mobile suite not in CI](#r16) | CI |
| R65 | P3 | Implemented (verification pending) | – | [Define an artifact sensitivity and publication policy](#r65) | Security hardening / diagnostics |
| R83 | P3 | Implemented (verification pending) | – | [Use controlled suites for PR validation and run public demos separately](#r83) | CI / reliability |
| R84 | P3 | Implemented (verification pending) | – | [Include shared browser driver contracts in coverage evidence](#r84) | CI / coverage |
| R88 | P3 | Implemented (verification pending) | – | [The .NET SDK isn't pinned, so CI can change compilers under warnings-as-errors](#r88) | Build / reproducibility |
| R36 | P4 | Implemented (verification pending) | – | [No secret-provider abstraction (e.g. Key Vault) behind SettingsLoader](#r36) | Security / configuration |

</details>

## Closed review items

<details>
<summary>Show the 87 closed items</summary>

87 closed items. Closure dates and verification history are preserved below.

| ID | Priority | Status | Closed in | Item | Area |
|---|---|---|---|---|---|
| R99 | P2 | Closed | 2026-12-08 · PR #55 | [Chrome's password prompts block SauceDemo tests on the Selenium driver](#r99) | UI / Selenium |
| R98 | P4 | Closed | 2026-12-08 · PR #54 | [Culture-sensitive formatting isn't checked by an analyzer (CA1305)](#r98) | Build / code quality |
| R97 | P4 | Closed | 2026-12-08 · PR #53 | [API results publish an empty browser value](#r97) | Logging / data |
| R96 | P4 | Closed | 2026-12-08 · PR #53 | [Published durations use the current culture's decimal separator](#r96) | Logging / data |
| R95 | P3 | Closed | 2026-12-08 · PR #53 | [Kibana dashboard defects found before commit](#r95) | Logging / dashboard |
| R94 | P3 | Closed | 2026-12-08 · PR #54 | [Kafka listener integration test intermittently fails with "Broker transport failure"](#r94) | Tests / messaging |
| R92 | P4 | Closed | 2026-12-08 · PR #54 | [Published results use local time and the OS user name](#r92) | Logging / data |
| R91 | P4 | Closed | 2026-12-08 · PR #52 | [A failing failure hook (screenshot, trace) leaves no trace in the logs](#r91) | Diagnostics |
| R90 | P4 | Closed | 2026-12-08 · PR #54 | [Test parallelism is implicit in the web, contract and unit projects](#r90) | Tests / execution |
| R87 | P3 | Closed | 2026-12-08 · PR #54 | [Elastic logging blocks each test on one request per log line](#r87) | Logging / performance |
| R86 | P4 | Closed | 2026-12-08 · PR #52 | [Comments and style left behind by the R75 change](#r86) | Documentation / code style |
| R85 | P3 | Closed | 2026-12-08 · `86b741b` (PR #51) | [Document both Linux CI jobs and their diagnostics](#r85) | Documentation / CI |
| R80 | P2 | Closed | 2026-12-04 · `8142185` (PR #49) | [Selenium resolves root-relative navigation as a file URL](#r80) | UI / adapter contracts |
| R79 | P3 | Closed | 2026-12-04 · `8142185` (PR #49) | [Pilot a controlled local API and UI test target](#r79) | Test modernization / reliability |
| R78 | P3 | Closed | 2026-12-04 · `8142185` (PR #49) | [Separate README onboarding from detailed reference](#r78) | Documentation / onboarding |
| R77 | P3 | Closed | 2026-12-04 · `8142185` (PR #49) | [Complete repository presentation metadata and license attribution](#r77) | Documentation / repository metadata |
| R76 | P4 | Closed | 2026-12-03 · `8441653` | [API cleanup reuses a failed token request](#r76) | Tests / API cleanup |
| R75 | P2 | Closed | 2026-12-03 · `8441653` | [Test discovery deletes the previous run's Allure results](#r75) | Reporting / Allure |
| R74 | P4 | Closed | 2026-12-03 · `8441653` | [API cleanup treats an unexpected DELETE status as success](#r74) | Tests / API cleanup |
| R73 | P4 | Closed | 2026-12-03 · `8441653` | [Allure test duration includes class setup and teardown](#r73) | Reporting / Allure |
| R72 | P3 | Closed | 2026-12-03 · `8441653` | [Allure categories match every test and replace failure triage](#r72) | Reporting / Allure |
| R71 | P2 | Closed | 2026-12-03 · `8441653` | [Allure historyId changes every run, so per-test history and retries are lost](#r71) | Reporting / Allure |
| R70 | P3 | Closed | 2026-12-03 · `9e933a6` (PR #46) | [Make run lifetime and service ownership explicit](#r70) | Architecture / composition |
| R68 | P3 | Closed | 2026-12-08 · no code change; verified locally (2026-12-03) and in Azure build 184 on `ef626d0` | [Messaging unit tests hang when coverage is collected locally](#r68) | Tests / coverage |
| R69 | P3 | Closed | 2026-12-03 · `9e933a6` (PR #46) | [Retention failures can disable the new run log](#r69) | Logging / reliability |
| R67 | P4 | Closed | 2026-12-03 · `9e933a6` (PR #46) | [Log lines are formatted and redacted twice (run log file + console)](#r67) | Logging / simplification |
| R66 | P3 | Closed | 2026-12-03 · fixed in `349766b` (PR #45), verified in Azure run 170 on `1603f09` | [Test-run logs are not kept anywhere (console only)](#r66) | Logging / diagnostics |
| R64 | P2 | Closed | 2026-11-18 · `3b2d62a` | [Manual authentication headers can cross redirect destinations](#r64) | Security / HTTP adapters |
| R63 | P2 | Closed | 2026-11-18 · `3b2d62a` | [Remote Elastic endpoints accept Basic credentials over HTTP](#r63) | Security / transport |
| R62 | P2 | Closed | 2026-11-18 · `3b2d62a` | [Diagnostic sinks expose credential-bearing URLs and exception messages](#r62) | Security / logging |
| R61 | P2 | Closed | 2026-12-03 · fixed in `3b2d62a`, verified on `1603f09` | [Local logging stack publishes unauthenticated ports beyond loopback](#r61) | Security / local infrastructure |
| R60 | P3 | Closed | 2026-12-03 · `9e933a6` (PR #46) | [Move scenario orchestration from page objects to a facade workflow API](#r60) | Architecture / test design |
| R59 | P3 | Closed | 2026-11-18 · `572cad6` | [Setup and dependency documentation contradicts current implementation](#r59) | Documentation |
| R58 | P3 | Closed | 2026-12-03 · fixed in `572cad6`, verified on `1603f09` | [RabbitMQ queue-removal test accepts unrelated exceptions](#r58) | Tests / messaging |
| R57 | P2 | Closed | 2026-11-18 · `572cad6` | [HTTP providers resolve base URLs without trailing slashes differently](#r57) | HTTP / adapter contracts |
| R56 | P2 | Closed | 2026-11-18 · `572cad6` | [Selenium CheckAsync can succeed without checking the element](#r56) | UI / adapter contracts |
| R55 | P2 | Closed | 2026-11-18 · `572cad6` | [Selenium role locators differ from Playwright semantics](#r55) | UI / adapter contracts |
| R54 | P2 | Closed | 2026-11-18 · `572cad6` | [Database setup and disposal failures can leak connections](#r54) | Data / cleanup |
| R53 | P3 | Closed | 2026-11-18 · `28b32bf` | [Top-level review status and validation summaries are stale](#r53) | Documentation / review ledger |
| R52 | P2 | Closed | 2026-11-18 · `28b32bf` | [Valid duplicate Kafka headers can fault the listener and bypass cleanup](#r52) | Messaging / cleanup |
| R51 | P2 | Closed | 2026-11-18 · `28b32bf` | [RabbitMQ startup failures leak partially created resources](#r51) | Messaging / cleanup |
| R50 | P2 | Closed | 2026-11-18 · `28b32bf` | [Playwright HTTP transport ignores cancellation](#r50) | HTTP / adapter contracts |
| R49 | P2 | Closed | 2026-11-18 · `28b32bf` | [Selenium silently chooses among ambiguous element matches](#r49) | UI / adapter contracts |
| R48 | P4 | Closed | 2026-11-17 · `70afeff` | [xUnit-specific code isn't isolated in a thin host layer](#r48) | Architecture / test host |
| R47 | P4 | Closed | 2026-11-17 · `1d6fdec` | [Only one implementation exists for the UI contract (no second browser or device driver)](#r47) | Architecture / UI |
| R46 | P3 | Closed | 2026-11-17 · `70afeff` | [No guardrail or contract tests that prove adapters are replaceable](#r46) | Architecture / quality |
| R45 | P3 | Closed | 2026-11-17 · `c557c08` | [Polly types are part of Core's public resilience API](#r45) | Architecture / resilience |
| R44 | P3 | Closed | 2026-11-17 · `8bd245b` | [Core references seven vendor packages; the target is none](#r44) | Architecture |
| R43 | P3 | Closed | 2026-11-17 · `0a3cd2a` | [No dependency inventory, contract list or provider guide](#r43) | Documentation / architecture |
| R42 | P3 | Closed | 2026-11-17 · `8bd245b` | [The web UI layer is Playwright-specific end to end](#r42) | Architecture / web UI |
| R41 | P3 | Closed | 2026-11-17 · `1de545d` | [Playwright types are part of the API client's public surface](#r41) | Architecture / API |
| R40 | P3 | Closed | 2026-11-17 · `659a228` | [Providers are chosen three different ways; there is no composition root or plugin model](#r40) | Architecture |
| R39 | P3 | Closed | 2026-11-17 · `be94933` | [Allure is called directly from the shared runner, the base classes and every test](#r39) | Architecture / reporting |
| R38 | P4 | Closed | 2026-11-17 · `cf18aa0` | [Mobile driver bootstrapping can't be reused outside the mobile test project](#r38) | Architecture / mobile |
| R37 | P4 | Closed | 2026-11-17 · `8a6dc6d` | [No data / infrastructure helpers (database, message queue) with cleanup tracking](#r37) | Test infrastructure |
| R35 | P3 | Closed | 2026-11-17 · `1b8f9d3` | [No central retry / polling policy; retries are hand-written per class](#r35) | Resilience |
| R34 | P3 | Closed | 2026-12-03 · `9e933a6` (PR #46) | [Core contains app-specific code, so it can't be shared as a domain-agnostic package](#r34) | Architecture |
| R31 | P2 | Closed | 2026-11-17 · `4304475` | [Allure history download never finds a report, so every build is "partially succeeded"](#r31) | CI / reporting |
| R30 | P3 | Closed | 2026-11-16 · `5cdb42c` | [Mobile troubleshooting omits explicit UDID selection](#r30) | Documentation |
| R29 | P2 | Closed | 2026-11-16 · `5cdb42c` | [Shared mobile settings pin a specific emulator](#r29) | Mobile / configuration |
| R28 | P2 | Closed | 2026-11-16 · `5cdb42c` | [API update tests do not verify persistence](#r28) | Tests / API |
| R27 | P2 | Closed | 2026-11-16 · `5cdb42c` | [Screenshot failure prevents trace capture](#r27) | Diagnostics |
| R26 | P2 | Closed | 2026-11-16 · `5cdb42c` | [Mobile setup disables proxies process-wide](#r26) | Mobile / networking |
| R25 | P2 | Closed | 2026-11-17 · `5cdb42c` | [Report scripts can succeed after a failed build](#r25) | Run scripts |
| R24 | P1 | Closed | 2026-11-16 · `5cdb42c` | [Elastic probe bypasses TLS verification](#r24) | Security |
| R23 | P4 | Closed | 2026-11-14 · `03cf510` | [Allure results pile up across local runs](#r23) | Reporting |
| R22 | P4 | Closed | 2026-11-14 · `e8ba96d` | [`Console.Enabled` in `logging-config.json` does nothing](#r22) | Logging / config |
| R21 | P3 | Closed | 2026-11-14 · `0f492d8` | [Elastic probe treats 4xx as "up", so a misconfigured cluster fails every write](#r21) | Logging |
| R20 | P3 | Closed | 2026-11-14 · `95440c4` | [No retry for transient navigation errors](#r20) | Reliability |
| R19 | P4 | Closed | 2026-11-14 · `aa1079f` | [`ITestDataLoader` has one implementation](#r19) | Simplification |
| R18 | P4 | Closed | 2026-11-14 · `536694d` | [No unit tests for the framework itself](#r18) | Quality |
| R17 | P4 | Closed | 2026-11-14 · `e4691ba` | [`Tests/UI/Mobile/.npmrc` points at a private registry](#r17) | Tooling |
| R15 | P3 | Closed | 2026-11-14 · `7cd6f22` | [`Tests/Desktop` is an empty project](#r15) | Structure |
| R14 | P3 | Closed | 2026-11-14 · `7a8e003` | [Allure published as raw results only](#r14) | CI / reporting |
| R13 | P3 | Closed | 2026-11-14 · `7a8e003` | [CI only runs Chrome](#r13) | CI |
| R12 | P3 | Closed | 2026-11-14 · `5c0fa57` | [Logging index names differ by suite](#r12) | Logging |
| R11 | P3 | Closed | 2026-11-14 · `064182c` | [Restful Booker auth inside the generic `ApiClient`](#r11) | API layer |
| R10 | P3 | Closed | 2026-11-14 · `0419662` | [Mixed test method naming](#r10) | Conventions |
| R9 | P3 | Closed | 2026-11-14 · `beadaa5` | [CSS-class locators](#r9) | Page objects |
| R8 | P3 | Closed | 2026-11-14 · `ad1a51e` | [Page methods don't return the next page](#r8) | Page objects |
| R7 | P2 | Closed | 2026-11-14 · `4ab0cef` | [No `Directory.Build.props`; project settings have drifted](#r7) | Build |
| R6 | P2 | Closed | 2026-11-14 · `9ec39c5` | [Three hand-written config providers, few env overrides](#r6) | Configuration |
| R5 | P2 | Closed | 2026-11-14 · `c523e7b` | [API tests leave bookings behind](#r5) | Test hygiene |
| R4 | P2 | Closed | 2026-11-14 · `e053af8` | [No Playwright trace on failure](#r4) | Debugging |
| R3 | P1 | Closed | 2026-11-14 · `676a882` | [Elastic probed several times per test](#r3) | Logging / speed |
| R2 | P1 | Closed | 2026-11-14 · `676a882` | [Local logging stack (OpenSearch) vs Elasticsearch client](#r2) | Logging |
| R1 | P1 | Closed | 2026-11-14 · `676a882` | [Elastic password committed in `logging-config.json`](#r1) | Security |

---

</details>

## Commit-specific six-skill review — 2026-12-08 (Elastic client and stack 8.19)

<details open>
<summary>Scope, outcomes and verification limits</summary>

Scope: the staged changes on `deps/elastic-client-8.19`, based on `deps/selenium-4.43` (PR #55). They cover R89 group 3 (see [R89](#r89)), the gzip-aware test server, docs and this ledger. All six reviews apply. Reviewed by this agent, with the security review as a separate sub-task; no independent review is claimed.

| Skill | Outcome and evidence |
|---|---|
| Code review | Three important findings, all resolved. (1) An 8.19 client against an 8.15.3 server is outside Elastic's supported range (clients support the same or a later server minor): `docker-compose.yml` moved to 8.19.26 and was verified live. (2) The CHANGELOG said client and server matched when they didn't: rewritten. (3) Ledger not updated: done here. Three nits, all addressed: the test server decodes every standard coding and coding lists and marks unsupported ones; the payload test parses JSON and checks the gzip encoding; the server's summary documents decoding, with a new `LoopbackHttpServerTests` (6 cases). REFERENCE also says to use Elasticsearch 8.19 or later for other clusters, because the connectivity check only rejects versions before 8. |
| Test review | The payload test was silently weakened by the client change: the compressed body made `DoesNotContain` pass vacuously, and only the `REDACTED` assertion caught it. It now fails on an undecoded body and fails against the no-redaction mutant. `LoopbackHttpServerTests` covers `gzip`, `x-gzip`, `deflate`, `br`, `gzip, identity` and an unsupported coding. No findings. |
| Coverage review | No production code changed; only package and image versions. The test server's new decoding branches are covered by `LoopbackHttpServerTests`. The production Elastic paths ran live against 8.19.26: probe, index, results publishing. |
| Documentation review | Updated CHANGELOG (client and stack), REFERENCE (supported server versions; the dashboard file imports into later Kibana versions), PLUGIN_ARCHITECTURE inventory and the server's XML summary. The historical 8.15 CHANGELOG entry is left as it was. No findings remain. |
| Test modernization | Checked 2026-12-08: NuGet lists Elastic.Clients.Elasticsearch 8.19.28 as the newest 8.x (9.x exists; moving to 9 needs an Elasticsearch 9 server and is a separate decision). Elastic's registry has 8.19.26 as the newest 8.19 Elasticsearch and Kibana images. |
| Security review | No vulnerabilities above the confidence threshold (each candidate scored 1–2 out of 10). TLS, authentication and certificate handling are unchanged in `ElasticClientFactory`. Redaction still runs before serialization, and gzip changes only how the body is encoded, not what it contains. No debug or body-capture options are used. Port bindings and the no-auth local setup are unchanged. `dotnet list package --vulnerable --include-transitive`: none. Elastic security announcements checked 2026-12-08: the 2026 Kibana 8.19 advisories ([ESA-2026-203](https://discuss.elastic.co/t/kibana-8-19-24-9-4-9-9-5-6-security-update-esa-2026-203/391357/1), [ESA-2026-204](https://discuss.elastic.co/t/kibana-8-19-24-9-4-9-9-5-6-security-update-esa-2026-204/391358/1) and earlier) are fixed by 8.19.24, and the stack is now on 8.19.26. The previous 8.15.3 images predate all of these fixes. |

**Verification (2026-12-08, macOS, Docker Desktop):** `CI=true dotnet build`: 0 warnings. `dotnet format --verify-no-changes`: passed. Unit tests: 333/333 with live brokers. Headed driver contracts: 44/44. Live stack 8.19.26: headed `Tests` 44/45 with 45 results and 108 log lines indexed and no console fallback; the one public-API timeout passed on two reruns. Dashboard screenshot on Kibana 8.19.26.

**Limits:** checked on macOS only. Other Elasticsearch clusters older than 8.19 aren't rejected by the probe (documented). No hosted run yet.

**Counts after this change:** **99 findings: 87 closed, 2 open, 3 mobile-blocked, 7 implemented with verification pending.**

</details>

## Commit-specific six-skill review — 2026-12-08 (Selenium 4.43 and password prompts)

<details open>
<summary>Scope, outcomes and verification limits</summary>

Scope: the staged changes on `deps/selenium-4.43`, based on `fix/open-review-items` (PR #54). They cover R89's Selenium update (partial: [R89](#r89)), the new [R99](#r99), docs and this ledger. All six reviews apply. Reviewed by this agent, with the security review as a separate sub-task; no independent review is claimed.

| Skill | Outcome and evidence |
|---|---|
| Code review | Two important findings, both resolved. (1) The claim that Appium 8 "can load" Selenium 4.43 rested only on a build: verified by running the mobile suite, 11/11, on the emulator. (2) The ledger wasn't updated yet: done here. Six nits, all addressed: the headless branch is now tested; assertions parse the options JSON instead of matching substrings; a comment warns that Chromium keeps only the last `--disable-features`; Edge verified (22/22); Firefox now gets `signon.rememberSignons` and breach alerts off; CHANGELOG and GETTING_STARTED counts and scope agree. |
| Test review | `SeleniumBrowserOptionsTests` checks Chrome and Edge, each headed and headless, plus Firefox headed and headless. It asserts the parsed `prefs` and `args` and that there's exactly one `--disable-features`. The test fails when leak detection is removed (mutant). The browser-launch `switch` itself isn't unit-tested; it's covered by headed runs. No findings. |
| Coverage review | `dotnet test Tests/Unit/Tests.Unit.csproj --collect "XPlat Code Coverage"`: the new `Chromium` and `Firefox` helpers are fully covered. Not covered by unit tests: `SeleniumUiDriver.Start`'s browser cases and `NewSessionAsync`, which launch real browsers; these ran in the headed Chrome, Edge and Firefox runs and in the driver contracts. |
| Documentation review | Updated CHANGELOG, GETTING_STARTED (Selenium paragraph: R99 cause and the Firefox "Profile Missing" note; the earlier "cart link ignored native clicks" note now points to the dialog), REFERENCE (why Selenium is pinned), PLUGIN_ARCHITECTURE (inventory), and the `Directory.Packages.props` comment. No findings remain. |
| Test modernization | Checked 2026-12-08: NuGet lists Selenium.WebDriver up to 4.54.0, and the assembly rename at 4.44 was confirmed from the package contents. Moving past 4.43 depends on Appium.WebDriver 9.x (mobile, deferred), recorded in R89. No new item. |
| Security review | No vulnerabilities above the confidence threshold (each candidate scored 1–2 out of 10). Turning off the password manager and leak detection affects only throwaway automation browsers with temporary profiles, and also stops test credential hashes from being sent to breach services. No certificate, sandbox or remote-debugging flags were added. `InternalsVisibleTo` exposes only two option builders to `Tests.Unit`. `dotnet list package --vulnerable --include-transitive` reports nothing for 4.43.0. Not checked: real-browser behaviour, which was covered by the headed runs instead. |

**Verification (2026-12-08, macOS, SDK 10.0.400):**
- `CI=true dotnet build`: 0 warnings. `dotnet format --verify-no-changes`: passed. Unit tests: 327/327 with live brokers.
- Headed driver contracts: 44/44. Headed `Tests`: 45/45.
- `PROVIDERS_Ui=selenium` web tests (`Tests.UI.Web`, 22): Chrome 22/22 (12 SauceDemo failures before R99), Edge 22/22.
- Firefox through Selenium: the local Firefox 150.0.2 has a staged update to 160.0 and exits at startup with "Profile Missing". This is an environment problem: it happens without this change too, and launching Firefox directly fails the same way. Playwright's Firefox (reinstalled, v1572) passes the local Playwright cases.
- Mobile suite: 11/11 on the Android 14 emulator.

**Limits:** Firefox through Selenium couldn't be verified on this machine. No hosted run yet.

**Counts after this change:** **99 findings: 87 closed, 2 open, 3 mobile-blocked, 7 implemented with verification pending.**

<a id="r99"></a>
### R99. Chrome's password prompts block SauceDemo tests on the Selenium driver

- **Priority / kind / status:** P2, confirmed defect (pre-existing), Closed.
- **Origin and scope:** 2026-12-08, found while verifying the R89 Selenium update on `deps/selenium-4.43`. The owner reported the "Change your password" pop-up at the same time.
- **Evidence:** with `PROVIDERS_Ui=selenium`, 12 of the 22 web tests (all SauceDemo) failed headed on Chrome with Selenium 4.35.0 and with 4.43.0 alike, for example "Expected [data-test=\"title\"] to have text \"Your Cart\" within 5 s; got text \"Products\"" and "Could not fill [data-test=\"firstName\"] within 30 s". Selenium starts the installed Chrome with its password manager on. After the login with SauceDemo's published password, Chrome shows "Change your password" (the password is in breach lists), and the dialog covers the page. Playwright isn't affected because it uses a clean automation profile.
- **Fix:** `SeleniumUiDriver.Chromium` (Chrome and Edge) sets `credentials_enable_service`, `profile.password_manager_enabled` and `profile.password_manager_leak_detection` to false and adds `--disable-features=PasswordLeakDetection`. `SeleniumUiDriver.Firefox` sets `signon.rememberSignons` and `signon.management.page.breach-alerts.enabled` to false.
- **Verification:** Chrome 22/22 and Edge 22/22 headed on Selenium; `SeleniumBrowserOptionsTests` (6 cases) fails against the mutant. Firefox not verified locally (see the review above).
- **Closed in:** 2026-12-08 · PR #55.

</details>

## Commit-specific six-skill review — 2026-12-08 (open review items)

<details open>
<summary>Scope, outcomes and verification limits</summary>

Scope: the staged changes on `fix/open-review-items`, based on `c9f76b7` (merged to `main` in PR #53). They close [R87](#r87) (measured, no code change), [R90](#r90), [R92](#r92), [R94](#r94) and [R98](#r98), with docs and this ledger. All six reviews apply. Reviewed by this agent, with the security review as a separate sub-task; no independent review is claimed.

| Skill | Outcome and evidence |
|---|---|
| Code review | No correctness bugs. Four nits, all fixed before commit: this ledger hadn't been updated yet; `BUILD_REQUESTEDFOR` is the pipeline requester's full name, so the CI value became `ci:<BUILD_REASON>`; ARCHITECTURE still said xUnit's default parallelism; `RESULTS_TRIGGERED_BY` wasn't listed next to the configuration table. |
| Test review | New tests follow the naming and Arrange/Act/Assert conventions. Culture-switching tests restore the culture in `finally`, which affects only their own execution context. Each culture and UTC test fails against its mutant. The `ResolveTriggeredBy` theory includes a pipeline requester name that must never appear. No findings. Limit: the CI `triggeredBy` value and the UTC times in CI are covered by unit tests only until a hosted run. |
| Coverage review | `dotnet test Tests/Unit/Tests.Unit.csproj -c Release --collect "XPlat Code Coverage"` with live brokers. Changed coverable lines hit: `TestRunner.cs` 25/25, `LogIndexName.cs` 4/4, `BookingBuilder.cs` 2/2, `ConsoleLoggingService.cs` 1/1, `DbTestScope.cs` 1/1. Not hit by unit tests: `ElasticLoggingService.cs:98` and `ElasticResultsPublisher.cs:40` (error-message branches that run only when Elasticsearch rejects a write; the change only adds a culture argument), and `ElasticLoggingService.cs:133`, which now just calls the fully covered `LogIndexName.Resolve` and ran live (indices `*-logs-2026.12.08` created). |
| Documentation review | Updated GETTING_STARTED (parallelism override and long-running reports; Kafka port binding; RabbitMQ `--user`), REFERENCE (folder tree, results fields, `RESULTS_TRIGGERED_BY`), ARCHITECTURE (parallelism), CONTRIBUTING (invariant-culture rule), CHANGELOG. Links and the `#-results-publishing` anchor checked. No findings remain. |
| Test modernization | Checked 2026-12-08: [xUnit v2 `xunit.runner.json`](https://xunit.net/docs/config-xunit-runner-json) (`maxParallelThreads`; long-running reports need `diagnosticMessages`), [Microsoft-hosted agents](https://learn.microsoft.com/en-us/azure/devops/pipelines/agents/hosted) (standard size 2 vCPU), [CA1305](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1305) (off by default in .NET 10). `TimeProvider` was considered for R92 but not needed: `CreateResult` takes the times as arguments, which makes them testable. No new items. |
| Security review | No vulnerabilities above the confidence threshold (each candidate scored 1–2 out of 10). Checked: `LogIndexName` formats only a `DateTime` into an operator-configured pattern and passes it as a typed index argument; `triggeredBy` now publishes no person's name; `diagnosticMessages` adds only xUnit runner diagnostics (thread count, long-running test names); redaction is unchanged on every changed path; `DbTestScope` only gained a format provider; no credentials added. Note: results already indexed before this change still hold the old OS account name; removing them is a data-retention choice, not a code fix. |

**Verification (2026-12-08, macOS, SDK 10.0.400):**
- `CI=true dotnet build TestAutomationPlatform.slnx -c Release --no-incremental`: 0 warnings with CA1305 on. `dotnet format --verify-no-changes`: passed.
- Unit tests with live RabbitMQ and Kafka: 321/321 in two runs after the review fixes.
- Headed driver contracts: 44/44. Headed `Tests` on Chrome: 45/45 at 2 threads (run before the `triggeredBy` change to `ci:<reason>`, which only affects CI runs).
- R94: 5 failures in 20 runs with the `127.0.0.1`-only container, 0 in 20 with `-p 9092:9092`.
- R87: timings above.
- No test browsers left open.

**Limits:** no hosted run yet for this change. Mobile not run (deferred). Timing measured on one laptop.

**Counts after this change:** **98 findings: 86 closed, 2 open, 3 mobile-blocked, 7 implemented with verification pending.**

</details>

## Commit-specific six-skill review — 2026-12-08 (R96 and R97 follow-up)

<details open>
<summary>Scope, outcomes and verification limits</summary>

Scope: the staged changes on `feat/kibana-dashboard` after the dashboard change (R95). They fix R96 (`Core/Testing/TestRunner.cs`, `Core/Logging/Files/RunLogFile.cs`, two unit tests) and R97 (the `browserLabel` runtime field in `docker/kibana/test-results-dashboard.ndjson`), with CHANGELOG, REFERENCE and this ledger. All six reviews apply. Reviewed by this agent, with the security review as a separate sub-task; no independent review is claimed.

| Skill | Outcome and evidence |
|---|---|
| Code review | Four findings, all addressed: the first label claimed local browser tests had no browser (now `(not recorded)`, see [R97](#r97)); REFERENCE and CHANGELOG said the label applied to API results only (corrected); the run-log timestamp had the same culture bug (fixed with a test, see [R96](#r96)); the Allure parameters and published value aren't asserted directly (recorded as R96's verification limit). |
| Test review | Two new tests follow the naming and Arrange/Act/Assert conventions. Each switches the current culture in `try`/`finally`, which affects only that test's execution context, so they're safe under parallel runs. Each fails against its mutant. No findings beyond the limit recorded in R96. |
| Coverage review | `dotnet test Tests/Unit/Tests.Unit.csproj -c Release --collect "XPlat Code Coverage"` with live brokers: every changed line runs (`TestRunner.cs` lines 68 and 94–95: 7 hits each; `RunLogFile.cs:40`: 523 hits). The ndjson and docs can't be measured. |
| Documentation review | REFERENCE (runtime fields) and CHANGELOG updated, then corrected after the code review. The REFERENCE run-log example already uses `.`. No findings remain. |
| Test modernization | Checked 2026-12-08: [CA1305](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1305) flags calls that skip an `IFormatProvider` overload; it isn't enabled by default in .NET 10, and this repo doesn't enable it. Optional item [R98](#r98). |
| Security review | No vulnerabilities above the confidence threshold (each candidate scored 1 out of 10). Checked: the `browserLabel` Painless script is a fixed literal that only reads `browser.keyword`; its values are shown as before, with no new field formatter (`fieldFormatMap` is still empty); the run-log change touches only the timestamp, so messages still go through the same redaction; the TestRunner values come from the stopwatch and clock, not user input. Limit: that Lens escapes term values as text is based on Kibana's rendering and wasn't re-checked against the documentation. |

**Verification (2026-12-08, macOS, SDK 10.0.400):**
- `CI=true dotnet build TestAutomationPlatform.slnx -c Release`: 0 warnings, 0 errors.
- `dotnet format --verify-no-changes`: passed.
- Unit tests with live RabbitMQ and Kafka: 310/310 in two full runs. One earlier full run had the intermittent [R94](#r94) Kafka failure (first broker run after an idle gap; the error text wasn't captured), and the test passed when rerun alone.
- Dashboard re-imported with `docker compose up -d` (`kibana-setup` exit 0); the browser label was checked in a screenshot and by query.

The data now also includes a full `Tests` run and a mobile run from about 14:40 UTC that this agent didn't start. All 11 mobile results failed with `Connection refused (127.0.0.1:4723)`: Appium wasn't running. That's unrelated to this change.

**Counts after this change:** **98 findings: 81 closed, 7 open, 3 mobile-blocked, 7 implemented with verification pending.**

<a id="r98"></a>
### R98. Culture-sensitive formatting isn't checked by an analyzer (CA1305)

- **Priority / kind / status:** P4, optional modernization recommendation, Closed.
- **Origin and scope:** 2026-12-08, test-modernization review of the R96 fix on `feat/kibana-dashboard`.
- **Evidence:** R96 found two culture-dependent `ToString` calls in published and logged values by reading the code. Neither `.editorconfig` nor `Directory.Build.props` enables CA1305 ([rule docs](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1305); not enabled by default in .NET 10), so nothing prevents new ones.
- **Consequence:** machine-readable values (logs, published results, file names, request bodies) can differ by machine culture without any warning.
- **Action (optional):** set `dotnet_diagnostic.CA1305.severity = warning` in `.editorconfig`, build with `CI=true`, and fix or justify each warning (invariant culture for stored or machine-read values, current culture for text shown to people). Do it in its own PR, because CI treats warnings as errors.
- **Acceptance:** `CI=true dotnet build` passes with CA1305 enabled.
- **Fix — 2026-12-08:** `dotnet_diagnostic.CA1305.severity = warning` in `.editorconfig`. It reported 9 sites in 6 files, all fixed with `CultureInfo.InvariantCulture`. Two were real defects: daily log index names (`string.Format("…{0:yyyy.MM.dd}", DateTime.UtcNow)` in both loggers, now one shared `Core.Logging.LogIndexName.Resolve`) and Restful Booker booking dates (`BookingBuilder`), both of which would use the Thai Buddhist year (2569) on a th-TH machine. The others: an HTTP status number in two Elastic error messages, `DbTestScope`'s `Convert.ChangeType`, and date parsing in `BookingBuilderTests`. CONTRIBUTING states the rule.
- **Verification:** `CI=true dotnet build TestAutomationPlatform.slnx -c Release --no-incremental`: 0 warnings with the rule on, mobile included. New th-TH tests `Resolve_Should_UseTheGregorianDate_When_TheCultureUsesAnotherCalendar` and `Build_Should_WriteIsoGregorianDates_When_TheCultureUsesAnotherCalendar` each fail against their mutant; 3 more `LogIndexName` cases cover lowercasing and invalid patterns. A live run wrote `api-logs-2026.12.08`, `ui-web-logs-2026.12.08` and `local-logs-2026.12.08`.
- **Closed in:** 2026-12-08 · PR #54.

</details>

## Commit-specific six-skill review — 2026-12-08 (Kibana test-results dashboard)

<details open>
<summary>Scope, outcomes and verification limits</summary>

Scope: the exact staged changes on `feat/kibana-dashboard`, based on `fix/solution-review-quick-wins` (PR #52). The changes are `docker-compose.yml` (a Kibana healthcheck and a one-shot `kibana-setup` import service), the new `docker/kibana/test-results-dashboard.ndjson` (2 data views, 8 Lens panels and 1 dashboard for Kibana 8.15.3), docs and this ledger. All six reviews apply because configuration and a non-Markdown file are staged. Reviewed by this agent, with the security review run as a separate sub-task; no independent review is claimed.

| Skill | Outcome and evidence |
|---|---|
| Code review | Seven findings. Five were confirmed and fixed before commit ([R95](#r95)): the failures table dropped reasons over 256 characters; the import exited 0 on a partial failure; durations with a decimal comma were never parsed; the healthcheck matched any service's status and had no start period; and the data views matched the unit and contract tests' indices. Two pre-existing data-quality items are recorded as [R96](#r96) and [R97](#r97). |
| Test review | No C# or test files changed, so there are no automated tests to review. The behaviour was checked by hand instead (see Verification). Gap: nothing checks the saved objects in CI, because CI has no Kibana. That is acceptable for an optional local tool. No findings. |
| Coverage review | Not applicable: no production code changed (only Compose, the Kibana saved objects and Markdown), so there is nothing for coverlet to measure. |
| Documentation review | Updated REFERENCE (folder tree, Elasticsearch prerequisite, new [Kibana dashboard](REFERENCE.md#kibana-dashboard) section), GETTING_STARTED, ARCHITECTURE and CHANGELOG. After the code-review fixes, the REFERENCE and CHANGELOG text was corrected to describe the narrower index lists and both runtime fields. DIAGRAMS has no Docker stack diagram, so it is unchanged. SECURITY.md is still accurate: the setup container publishes no port. No findings remain. |
| Test modernization | Checked 2026-12-08. The saved-objects `_import`/`_export` APIs are not deprecated ([kibana#149988](https://github.com/elastic/kibana/issues/149988)); the old dashboard import API was deprecated in 7.15 and is due for removal in 9.0 ([8.19 docs](https://www.elastic.co/guide/en/kibana/8.19/dashboard-api.html)). Saved objects import only into the same or a later version ([saved objects](https://www.elastic.co/docs/explore-analyze/find-and-organize/saved-objects)). Kibana 9.5.x is published ([downloads](https://www.elastic.co/downloads/past-releases/kibana-9-5-1)), while Compose pins 8.15.3. That is pre-existing and recorded under [R89](#r89); the export has to be re-exported when the stack moves. |
| Security review | No vulnerabilities above the confidence threshold (each candidate scored 1–2 out of 10). Checked: the setup service publishes no ports and the existing bindings stay on `127.0.0.1`; both `sh -c` strings are fixed literals; the mount is read-only and serves one fixed file; there are no credentials and no `--insecure`; the saved objects contain no Markdown, link, URL-format or HTML panels, and Lens escapes `reasonShort` as text; both Painless scripts are static; `overwrite=true` touches only `tafw-` IDs. Not re-reviewed: the stack's existing lack of authentication (documented in SECURITY.md). |

**Verification on this staged content (2026-12-08, macOS, Docker Desktop, Elasticsearch/Kibana 8.15.3):**
- `docker compose config -q` passed.
- Starting from an empty Kibana (the 11 objects deleted), `docker compose up -d` re-imported all 11, and `kibana-setup` exited 0.
- The setup command run against an unsupported object type got HTTP 200 with `success:false` and exited 1. `curl --fail` alone would have exited 0.
- Headless Chrome screenshots of the dashboard showed every panel populated by a real headed run of `Tests` (45/45 passed).
- A temporary failed result with duration `9,250` and a 368-character reason showed in the failed count, the failures table (truncated reason) and the slowest-tests panel (about 9.25 s). It was deleted afterwards.

**Limits:** checked only on Kibana 8.15.3 on macOS (not on Windows or Linux Docker). There is no automated check of the saved objects. The screenshots were taken headless, outside the test suites.

**History:** the dashboard, the R96/R97 follow-up and their ledger updates were squashed into one commit before pushing, so closures name the pull request (PR #53) rather than a commit.

**Counts after this change:** **97 findings: 79 closed, 8 open, 3 mobile-blocked, 7 implemented with verification pending.**

<a id="r95"></a>
### R95. Kibana dashboard defects found before commit

- **Priority / kind / status:** P3, confirmed defects in the staged change, Closed (fixed before commit).
- **Origin and scope:** 2026-12-08, code review of `feat/kibana-dashboard`.
- **Evidence and fixes:**
  1. The failures table grouped by `reason.keyword`, which is empty for reasons over 256 characters (dynamic mapping `ignore_above: 256`), so those failures were dropped. Fixed with a `reasonShort` runtime field (the first 200 characters, read from `_source`). Setting `missingBucket` on the column did not help.
  2. `_import` returns HTTP 200 with `success:false` when objects fail, so `kibana-setup` exited 0. It now checks the body.
  3. `TestRunner` formats `duration` in the current culture ([R96](#r96)), so `Double.parseDouble` dropped values like `9,250`. The runtime field now accepts a decimal comma.
  4. The healthcheck matched any `"level":"available"` in `/api/status`, and slow first boots had no grace period. It now matches the overall status and has `start_period: 120s`.
  5. `*-logs-*` and `search-*` also matched the unit and contract tests' `contract-logs-*` and `search-unit`. The data views now list the API, web, mobile and local suites' indices.
- **Verification:** see the verification paragraph above. Each fix was observed in Kibana or by exit code.
- **Closed in:** 2026-12-08 · PR #53.

<a id="r96"></a>
### R96. Published durations use the current culture's decimal separator

- **Priority / kind / status:** P4, confirmed defect (pre-existing), Closed.
- **Origin and scope:** 2026-12-08, code review of `feat/kibana-dashboard`.
- **Evidence:** `Core/Testing/TestRunner.cs:66` formats `stopwatch.Elapsed.TotalSeconds.ToString("F3")` without a culture. The resulting string is published as `LogMetadata.Duration`, written to the `[Finish]` log line and added as the Allure "Duration (s)" parameter.
- **Consequence:** on a machine with a decimal comma (for example de-DE), results hold `"12,345"`. Consumers that parse numbers expect `.`; the Kibana dashboard works around it.
- **Action:** format with `CultureInfo.InvariantCulture`, and add a unit test that runs `RunAsync` under a comma culture and asserts the published duration uses `.`.
- **Acceptance:** that unit test passes, and the `[Finish]` line and Allure parameter show `.` under de-DE.
- **Fix — 2026-12-08 (owner request "include the small fixes"):** `TestRunner` formats the duration and the Allure Start/End Time parameters with `CultureInfo.InvariantCulture`. The follow-up code review found the same bug in the run-log timestamp (`Core/Logging/Files/RunLogFile.cs:40`, which a th-TH machine would write as year 2569), which is now invariant too. New tests: `RunAsync_Should_FormatDurationWithAPoint_When_CultureUsesADecimalComma` (de-DE) and `RunLogFile_Should_WriteGregorianUtcTimes_When_TheCultureUsesAnotherCalendar` (th-TH). Each fails against its mutant, with the culture argument removed.
- **Verification limit:** the published `LogMetadata.Duration` and the Allure parameters aren't asserted directly, because unit tests have no way to capture the results publisher or reporter (`Framework` is configured once per process). The `[Finish]` line uses the same `duration` string as the published value. The Allure date parameters are covered only by inspection, and de-DE couldn't catch a regression there.
- **Closed in:** 2026-12-08 · PR #53.

<a id="r97"></a>
### R97. API results publish an empty browser value

- **Priority / kind / status:** P4, optional data-quality recommendation, Closed.
- **Origin and scope:** 2026-12-08, code review of `feat/kibana-dashboard`.
- **Evidence:** API and local-API tests publish `browser: ""` (`TestRunInfo.Browser` is empty). Kibana shows these rows as "(empty)" in "Results by suite and browser".
- **Consequence:** cosmetic; it reads like missing data rather than "not applicable".
- **Action (optional):** publish a fixed label (for example `n/a`) or omit the field when there is no browser. Since `missingBucket` is set on that column, omitting it would show "(missing value)".
- **Acceptance:** API rows show a meaningful label in the dashboard.
- **Fix — 2026-12-08:** fixed in the dashboard rather than in the published data, so results stored before the fix are labelled too and other consumers see no change. A `browserLabel` runtime field shows `(not recorded)` where `browser` is empty. The follow-up code review found that the local suite also publishes an empty browser (`LocalTestBase` passes none, although `BoardWorkflowTests` drive a browser), so the first label, `n/a (no browser)`, was replaced with the neutral `(not recorded)`. Checked with the same script against the stored data: `search-api` 35 and `search-local` 20 show `(not recorded)`, `search-ui-web` shows `chromium` and `search-ui-mobile` shows `mobile`.
- **Closed in:** 2026-12-08 · PR #53.

</details>

## Commit-specific six-skill review — 2026-12-08 (solution review quick wins)

<details open>
<summary>Scope, outcomes and verification limits</summary>

Scope: the exact staged changes on `fix/solution-review-quick-wins`, based on `ef626d0`. They implement R86, R88, R91 and the first package group of R89 from the solution review below, and include the ledger records for that review. All six reviews apply because code, project, pipeline and `global.json` files are staged. Reviewed by this agent; no independent review is claimed.

| Skill | Outcome and evidence |
|---|---|
| Code review | No correctness bugs. Six nits, all addressed before commit: the SDK-pin docs claimed CI and local always match (reworded: CI installs the pinned SDK, local may use a later 10.0.4xx patch); newer SDK bands are refused too (documented in GETTING_STARTED); the ledger didn't yet show the implemented items, quoted SDK 10.0.404 instead of the installed 10.0.400, and said "warning" where the code logs an error (all corrected); a throwing logger in the new catch could replace the test's exception (now guarded, with a test). |
| Test review | Two new `TestRunnerTests` cases follow the naming and AAA conventions and use no shared state. Each fails against its mutant (redaction removed; inner `try` removed). `ApiFixture`'s import change is exercised by the API suite. No findings. Limit: the mobile project builds with the new Polly but wasn't run (mobile deferred). |
| Coverage review | Measured with `dotnet test Tests/Unit/Tests.Unit.csproj -c Release --collect "XPlat Code Coverage"` and live brokers: every changed line in `TestRunner.cs` (53–59) is executed, including the inner catch (2 hits), and the following branch is 2/2. `ApiFixture` (import only), `global.json` and the pipeline aren't measurable. One intermittent, unrelated Kafka failure seen in those runs: [R94](#r94). |
| Documentation review | Fixed: REFERENCE described the failure hook without the new logging (updated); CHANGELOG had no entry for the 2026-12-08 Linux CI change R82–R85 (added with this change's entry); SDK requirement updated in README, GETTING_STARTED, REFERENCE and CONTRIBUTING; package inventory in PLUGIN_ARCHITECTURE updated; ledger statuses, counts and the SDK version corrected. Historical ledger entries that recorded 10.0.404 on their own dates were left as they were. |
| Test modernization | Checked 2026-12-08: [Playwright .NET release notes](https://playwright.dev/dotnet/docs/release-notes) (1.65 breaking changes don't touch the APIs used here), [RabbitMQ .NET client v7.3.0](https://github.com/rabbitmq/rabbitmq-dotnet-client/releases/tag/v7.3.0) (four security fixes; 7.2.x end of life; upgrade actions don't apply), [UseDotNet@2](https://learn.microsoft.com/en-us/azure/devops/pipelines/tasks/reference/use-dotnet-v2) (`useGlobalJson`). Polly 8.9.1 and Test SDK 18.12.0 notes couldn't be retrieved; covered by the test runs only. No new modernization items beyond R89's remaining groups. |
| Security review | No high or medium findings. The new log line is redacted (tested with a bearer token); the pipeline change adds no triggers, secrets or permissions; no vulnerable packages after the update, and RabbitMQ.Client 7.3.0 brings in four advisory fixes. Residual note: if `UseDotNet@2` installs exactly the pinned 10.0.400, CI could lag on SDK patches until the pin moves (tracked in R88's pending check). |

**Verification run on this staged content (2026-12-08, macOS, SDK 10.0.400):** `CI=true dotnet build TestAutomationPlatform.slnx -c Release`: 0 warnings, 0 errors. `dotnet format --verify-no-changes`: passed. Unit tests with live RabbitMQ 3.13.7 and Kafka 3.8.0: 307–308 passed in 6 of 7 runs, and 1 run had the R94 Kafka failure (unrelated; Confluent.Kafka and the listener are unchanged). Headed driver contracts: 44/44. Headed `Tests` on Chrome: 45/45. No leftover test browsers. `dotnet list package --vulnerable --include-transitive`: none.

**History:** the change and its ledger update were squashed into one commit before pushing, so closures name the pull request (PR #52) rather than a commit. **Limits:** no hosted CI run yet (R88 needs one); mobile not run; the RabbitMQ container had to run as the `rabbitmq` user because the image's entrypoint couldn't read its Erlang cookie on this Docker Desktop (4.19), which is an environment issue. Counts after this change: **94 findings: 78 closed, 6 open, 3 mobile-blocked, 7 implemented with verification pending.**

<a id="r94"></a>
### R94. Kafka listener integration test intermittently fails with "Broker transport failure"

- **Priority / kind / status:** P3, verification gap, Closed (cause found: local environment).
- **Origin and scope:** 2026-12-08, coverage review of `fix/solution-review-quick-wins` (based on `ef626d0`); not caused by that change (Confluent.Kafka 2.16.0 and `KafkaListener` are unchanged).
- **Evidence:** `KafkaListenerIntegrationTests.Listener_Should_ReceiveMessagesProducedAfterItStarted` failed in 2 of 7 local unit runs with `Confluent.Kafka.KafkaException: Local: Broker transport failure`, thrown by `consumer.QueryWatermarkOffsets` in `Core/Messaging/Kafka/KafkaListener.cs:63` during `StartAsync`. Broker: `apache/kafka:3.8.0` in Docker, published on `127.0.0.1:9092`, `KAFKA_BOOTSTRAP=localhost:9092`. Both failures were the first run after an idle gap; the next four runs passed. CI skips the broker tests, so this only affects local and future broker-enabled runs.
- **Consequence:** a flaky integration test makes real listener regressions harder to see, and if `StartAsync` itself fails on a transient broker error, callers outside tests would see the same exception.
- **Candidate causes (unconfirmed):** the test's freshly created topic may not have an elected leader when the listener queries its watermarks; or `localhost` resolves to `::1` first while the port is bound only to IPv4 loopback, so the first connection fails.
- **Action:** Reproduce with `librdkafka` debug logging. If it's topic readiness, wait in the test (with `Poll`) until the topic's metadata shows a leader before starting the listener; if it's address resolution, use `127.0.0.1:9092` in the documented `KAFKA_BOOTSTRAP` example. Only consider a bounded retry inside `StartAsync` if the error is shown to be transient in normal use.
- **Acceptance:** 20 consecutive local runs of the broker tests, including the first run after the broker has been idle for several minutes, pass.
- **Cause — 2026-12-08:** the second candidate cause. The container used for these runs published Kafka only on `127.0.0.1` (`docker port kafka`: `127.0.0.1:9092`); `localhost` resolves to `::1` first on macOS (`getaddrinfo` lists `::1` before `127.0.0.1`), and `::1:9092` was closed. Kafka advertises `localhost:9092`, so a new broker connection could be refused and `QueryWatermarkOffsets` failed. Reproduced: 5 failures in 20 consecutive runs (4 × "Local: Broker transport failure", 1 × "Local: Broker handle destroyed without termination"). After recreating the container as GETTING_STARTED documents (`-p 9092:9092`, published on `0.0.0.0` and reachable on `::1`): 0 failures in 20 consecutive runs. The 20 runs weren't spread over an idle period; the earlier "first run after idle" pattern is explained by which address was tried first.
- **Fix:** no code change (`KafkaListener` behaves correctly with a reachable broker, and a retry would hide a misconfigured one). GETTING_STARTED now warns against publishing the port only on `127.0.0.1` and notes the RabbitMQ `--user rabbitmq` workaround.
- **Closed in:** 2026-12-08 · PR #54.

</details>

## Solution review — 2026-12-08

<details open>
<summary>Scope, evidence, outcomes and limits</summary>

- **Scope:** owner-requested review of the whole solution with improvement suggestions, on clean `main` at `ef626d0` (after PR #51). This was not a run of the six review skills. It was a targeted inspection of the code every test goes through: `Core/Composition/Framework.cs`, `Core/Testing/*`, `Tests/Infrastructure/*TestBase.cs`, `Tests/Fixtures/*`, `Core/Api/*`, `Core/Logging/LoggingServiceFactory.cs`, `ResultsPublisherFactory.cs` and the Elastic write path, plus `Directory.*.props`, `providers.json`, `azure-pipelines.yml`, `scripts/`, sample web and API tests and the open ledger items. The other ~110 Core files were not read line by line.
- **Fresh evidence (2026-12-08, local, SDK 10.0.400):** `CI=true dotnet build TestAutomationPlatform.slnx -c Release`: 0 warnings, 0 errors. `dotnet list package --vulnerable --include-transitive`: no vulnerable packages in any of the 18 projects. `dotnet list package --outdated`: see R89. `dotnet test Tests/Unit/Tests.Unit.csproj -c Release --no-build`: 304 passed, 2 skipped (broker tests), 0 failed.
- **Hosted evidence:** Azure build 184 (push to `main` at `ef626d0`) succeeded: unit 304 passed / 2 skipped with coverage, TaskBoard 10, contracts 44 (plus 44 under coverage), public demos 35. Used to close R68 and recorded as partial evidence on R82–R84 (still pending). Nightly build 177 noted on R32.
- **Overall:** the solution is in good shape: clean CI-mode build, no known vulnerable packages, layered projects with a provider registry, consistent test structure (`RunAsync`, Builders/Mothers, report steps, cleanup tracking) and an up-to-date ledger. No P1/P2 defects found. New items R86–R93 are one minor confirmed defect (R86) and seven optional recommendations. R89's package updates and R87's logging change need their own verification runs.
- **Ledger maintenance:** R77–R80 now cite `8142185` (PR #49) and R85 `86b741b` (PR #51) instead of "this commit" (confirmed with `git log -S` on each heading). R68 closed. Counts: **93 findings: 76 closed, 8 open (R86–R93), 3 mobile-blocked, 6 implemented with verification pending.**
- **Sources checked 2026-12-08:** [Allure.Xunit.v3 on NuGet](https://www.nuget.org/packages/Allure.Xunit.v3/) (3.0.0-preview.1; xUnit v3 on Microsoft Testing Platform only), [Allure xUnit docs](https://allurereport.org/docs/xunit/), [Elastic.Clients.Elasticsearch on NuGet](https://www.nuget.org/packages/Elastic.Clients.Elasticsearch) (8.19.x and 9.x lines), [Elastic .NET client 8.19 docs](https://www.elastic.co/guide/en/elasticsearch/client/net-api/8.19/introduction.html), [Microsoft-hosted agents](https://learn.microsoft.com/en-us/azure/devops/pipelines/agents/hosted?view=azure-devops). The xUnit v3 / Allure decision from 2026-12-07 stands: the v3 integration is still a preview.
- **Limits:** no performance measurement (R87's cost is inferred from the code), no package-update trial build (R89), and the mobile and messaging add-ons were not reviewed in depth.

<a id="r86"></a>
### R86. Comments and style left behind by the R75 change

- **Priority / kind / status:** P4, confirmed minor defect (stale comment and style rule). **Status:** Closed, 2026-12-08, PR #52.
- **Origin and scope:** 2026-12-08, solution review, `ef626d0`.
- **Evidence and consequence:** `Tests/Infrastructure/TestRunSetup.cs:23–24` and `Tests/UI/Mobile/Infrastructure/TestRunSetup.cs:24–25` still say "The selected reporter clears the previous run's results here (R23)". Since R75 that happens when the first test starts (`Framework.BeginRunOnce`), not in the module initializer, so the comment misleads anyone debugging missing results. `Tests/Fixtures/ApiFixture.cs:12` calls `Core.Composition.Framework.BeginRunOnce()` by its full name, against the "always use `using` imports" rule in `docs/CONTRIBUTING.md`.
- **Action:** Reword both comments to say the reporter begins the run when the first test starts (R75), and import `Core.Composition` in `ApiFixture`.
- **Acceptance:** `grep -rn "results here (R23)" Tests` finds nothing, `ApiFixture` has no fully qualified framework call, and the CI-mode build stays warning-free.
- **Implementation and verification (2026-12-08):** both `TestRunSetup` comments now say the module initializer also runs during discovery and the reporter begins the run when the first test starts (R75); `ApiFixture` imports `Core.Composition`. `grep -rn "results here (R23)" Tests` finds nothing; `CI=true dotnet build TestAutomationPlatform.slnx -c Release`: 0 warnings, 0 errors; `dotnet format --verify-no-changes` passed; the API suite that constructs `ApiFixture` passed (below).

<a id="r87"></a>
### R87. Elastic logging blocks each test on one request per log line

- **Priority / kind / status:** P3, performance recommendation, Closed (measured; no change needed for the local stack).
- **Origin and scope:** 2026-12-08, solution review, `ef626d0`.
- **Evidence and consequence:** `providers.json` selects `"Logging": "elastic"`. `Core/Logging/Elastic/ElasticLoggingService.cs:94` sends every line with a synchronous `_client.Index(...)`, and `ElasticResultsPublisher.cs:34` does the same for each result. When Elasticsearch is up, each `Logger.Info` inside a test waits for an HTTP round trip on the test's own thread, so logging time adds directly to test time and worsens with a remote or slow cluster. (When Elasticsearch is down, the service falls back to console once, so CI without Elastic is unaffected.)
- **Action:** Measure first: time the web suite with `PROVIDERS_Logging=console` and with local Elastic. If the difference matters, queue entries in a bounded `Channel` and send them in batches with the Bulk API from a background task, flushed when the run ends. Keep redaction before queueing, the disable-on-first-failure fallback and the run log file unchanged.
- **Acceptance:** With local Elastic, the suite's duration is within measurement noise of the console run; every line still reaches the index (count check) and the run log; a stopped Elasticsearch still falls back to console once.
- **Measurement — 2026-12-08 (`fix/open-review-items`, macOS, Elasticsearch 8.15.3 in Docker):** the headed local TaskBoard suite (`--filter Category=local`, 10 tests), alternating `PROVIDERS_Logging=console` and `elastic`, three runs each: console 7.6 / 7.3 / 7.2 s, Elastic 7.5 / 7.2 / 7.2 s wall time. No run fell back to the console, and `local-logs-*` grew with each Elastic run. 100 single-document index requests averaged 7.3 ms each, so the few lines a test logs cost tens of milliseconds against tests that take seconds. The suite's duration with Elastic is within noise of the console run, so batching isn't worth its complexity now and logging stays synchronous.
- **Revisit if:** results are logged to a remote or slow cluster (for example more than 50 ms per request), or a suite logs hundreds of lines per test. Then implement the batched `Channel` + Bulk design above.
- **Closed in:** 2026-12-08 · PR #54 (measurement only; no code change).

<a id="r88"></a>
### R88. The .NET SDK isn't pinned, so CI can change compilers under warnings-as-errors

- **Priority / kind / status:** P3, reproducibility recommendation. **Status:** Implemented (verification pending), 2026-12-08, on `fix/solution-review-quick-wins`.
- **Origin and scope:** 2026-12-08, solution review, `ef626d0`.
- **Evidence and consequence:** There is no `global.json`. Every `UseDotNet@2` step installs `version: "10.x"` (`azure-pipelines.yml:108`, `:214`, `:354`), so CI takes whichever 10.x SDK is newest that day, while the local SDK is 10.0.400 (build 184 installed 10.0.404). `Directory.Build.props` enables `EnforceCodeStyleInBuild` and, on CI, `TreatWarningsAsErrors`. A new SDK feature band can add analyzer or style warnings, failing CI on unchanged code or producing different results locally and in CI.
- **Action:** Add a `global.json` pinning the SDK (e.g. `10.0.400`, the SDK installed locally, with `"rollForward": "latestPatch"`) and use `useGlobalJson: true` in the `UseDotNet@2` steps. Move the pin deliberately in its own PR.
- **Acceptance:** `dotnet --version` reports the same feature band locally and in each CI job's log, and the CI-mode build stays warning-free.
- **Implementation and local verification (2026-12-08):** `global.json` pins `10.0.400` with `rollForward: latestPatch` and `allowPrerelease: false`; the three `UseDotNet@2` steps use `useGlobalJson: true` instead of `version: "10.x"`. Locally `dotnet --version` reports 10.0.400 and the CI-mode build is warning-free. Docs: README, GETTING_STARTED (including the "no compatible SDK" case for other bands), REFERENCE, CONTRIBUTING. **Pending:** a hosted run's "Setup .NET SDK (global.json)" logs showing which 10.0.4xx SDK each job installed. Whether `UseDotNet@2` installs exactly 10.0.400 or rolls to the latest patch isn't documented clearly; if it is exactly 10.0.400, move the pin when new patches ship.

<a id="r89"></a>
### R89. Several pinned packages are well behind their current releases

- **Priority / kind / status:** P3, dependency maintenance recommendation (no known advisories), Open.
- **Origin and scope:** 2026-12-08, solution review, `ef626d0`; `dotnet list package --outdated` against nuget.org.
- **Evidence:** `Directory.Packages.props`: Selenium.WebDriver 4.35.0 → 4.54.0 (line 30; 19 minor releases), coverlet.collector 6.0.2 → 10.1.1 (line 12; major), Elastic.Clients.Elasticsearch 8.12.0 → 8.19.x in the same major (line 60; 9.x also exists), Microsoft.Playwright 1.64.1 → 1.65.2, Polly.Core 8.8.1 → 8.9.1, RabbitMQ.Client 7.2.2 → 7.3.0, Microsoft.NET.Test.Sdk 18.9.0 → 18.12.0, Appium.WebDriver 8.0.0 → 9.1.0 (mobile; deferred). No package has a known vulnerability today.
- **Consequence:** bug fixes and browser and driver compatibility (Selenium Manager, CDP versions) fall behind, and the larger the gap, the bigger and riskier each eventual upgrade.
- **Keep as is:** `xunit.runner.visualstudio` 2.8.2 (documented: 3.x/4.x can't load Allure's v2 reporter) and the `Microsoft.Extensions.*` and `Microsoft.Data.Sqlite` 10.x line, which matches the .NET 10 LTS target (11.0 belongs to .NET 11).
- **Action:** Update in small groups, one PR each: (1) Playwright, Polly, RabbitMQ and the Test SDK (patch/minor); (2) Selenium 4.54 with the driver contract suite; (3) Elastic client to 8.19.x against the docker-compose Elasticsearch 8 server; (4) coverlet 10.x, comparing Cobertura output with the current numbers. Appium waits for mobile work to resume. Optionally add Dependabot for NuGet on GitHub so drift is visible (owner decision; it opens PRs).
- **Acceptance:** each group passes the CI-mode build, unit, contract and TaskBoard suites; Selenium passes both driver contracts; coverlet produces comparable coverage for the same tests.
- **Progress — 2026-12-08, group 1 done on `fix/solution-review-quick-wins`:** Microsoft.Playwright 1.64.1 → 1.65.2, Polly.Core 8.8.1 → 8.9.1, RabbitMQ.Client 7.2.2 → 7.3.0, Microsoft.NET.Test.Sdk 18.9.0 → 18.12.0 (inventory in `docs/PLUGIN_ARCHITECTURE.md` updated). Release notes checked: Playwright 1.65's breaking changes (inert-element waits, RFC 6265 cookie matching, proxy credentials, accessible names, `ParamsString` appending) don't touch this code's APIs; RabbitMQ.Client 7.3.0 fixes GHSA-7xr9-fg47-hh5x, GHSA-5wrf-cc49-8x6j, GHSA-qqh4-4hmj-6ph2 and GHSA-qhmm-xgrg-q669 and ends 7.2.x support, and its upgrade actions (TLS name checks, `IChannel` implementers, consumer-tag reuse) don't apply here. Polly 8.9.1 and Test SDK 18.12.0 notes weren't retrieved; they're covered only by the runs. Verified locally: CI-mode build 0 warnings; unit 307 passed with live RabbitMQ 3.13.7 and Kafka 3.8.0 (see R94 for one intermittent Kafka failure); headed contracts 44/44 on Playwright 1.65.2 (Chromium 1255 installed) and Selenium; headed `Tests` on Chrome 45/45 (35 public demo, 10 TaskBoard). Mobile builds but wasn't run (deferred). `dotnet list package --vulnerable --include-transitive`: none. Groups 2–4 (Selenium, Elastic client, coverlet) and Appium remain, so the item stays open.
- **Progress — 2026-12-08, group 2 on `deps/selenium-4.43` (PR #55):** Selenium.WebDriver 4.35.0 → **4.43.0**, not 4.54.0. Selenium 4.44 renamed its assembly from `WebDriver.dll` to `Selenium.WebDriver.dll` (checked in each package's `lib/net8.0`), and Appium.WebDriver 8.0.0, compiled against `WebDriver, Version=4.0.0.0`, then fails to build `Core.Mobile` (CS0012, plus CS1061 for `SessionId`). 4.43.0 is the newest release Appium 8 can load. Moving further needs Appium 9.x, which waits for the mobile work. Verified on 4.43.0: CI-mode build 0 warnings (mobile included); no vulnerable packages; headed driver contracts 44/44; headed `Tests` 45/45; the 22 web tests on Selenium pass with Chrome and Edge (after [R99](#r99)); **mobile suite 11/11 on the local Android 14 emulator** with Appium, so Appium 8 works with Selenium 4.43 at runtime, not only at build time. Remaining: group 2's rest (with Appium 9), groups 3 (Elastic client) and 4 (coverlet).
- **Progress — 2026-12-08, group 3 on `deps/elastic-client-8.19` (PR #56):** Elastic.Clients.Elasticsearch 8.12.0 → 8.19.28 (newest 8.x; transitive Elastic.Transport 2.0.0). The local stack moved with it, Elasticsearch and Kibana 8.15.3 → 8.19.26, because Elastic's clients support servers of the same or a later minor version. `docker compose up -d` upgraded in place: existing indices kept, the dashboard re-imported (11 objects, exit code 0) and rendered on Kibana 8.19.26. The 8.19 client gzips request bodies, which made `ElasticDiagnosticPayloadTests` fail: its loopback server recorded compressed bytes, so its `DoesNotContain("canary")` check had stopped meaning anything. The server now decodes `gzip`/`deflate`/`br` (and coding lists), records the encoding, and writes a marker for unsupported ones; the test parses the body as JSON and checks it arrived gzipped. Removing the publisher's redaction now fails the test (mutant). Verified: CI-mode build 0 warnings; unit 333/333; headed contracts 44/44; headed `Tests` 44/45 against the 8.19 stack (45 results and 108 log lines indexed, no console fallback); the one failure was a public Restful Booker 30 s timeout that passed on two reruns. Remaining for R89: Selenium past 4.43 (with Appium 9) and coverlet (group 4).
- **Note — 2026-12-08, test-modernization review of `feat/kibana-dashboard`:** `docker-compose.yml` pins Elasticsearch and Kibana 8.15.3 while Kibana 9.5.x is published. Move the stack with group 3 (the Elastic client), within 8.x first (8.19), and re-export `docker/kibana/test-results-dashboard.ndjson` from the upgraded Kibana, because saved objects import only into the same or a later version.

<a id="r90"></a>
### R90. Test parallelism is implicit in the web, contract and unit projects

- **Priority / kind / status:** P4, reproducibility recommendation, Closed.
- **Origin and scope:** 2026-12-08, solution review, `ef626d0`.
- **Evidence and consequence:** Only the mobile project sets parallelism (`[assembly: CollectionBehavior(DisableTestParallelization = true)]`). `Tests`, `Tests/Contract` and `Tests/Unit` have no `xunit.runner.json` or assembly attribute, so xUnit runs test classes in parallel up to the machine's core count. Each web test class launches its own browser (`BrowserFixture`), so a developer's 10-core laptop may run about 10 browsers at once while a 2-core agent runs 2. Timing-sensitive failures can then appear in one place only.
- **Action:** Add an `xunit.runner.json` per test project with an explicit `maxParallelThreads` (overridable for CI) and `longRunningTestSeconds` so a hanging test is reported. Document the choice in GETTING_STARTED.
- **Acceptance:** the same thread count is used locally and in CI unless deliberately overridden, and a deliberately slow test is reported as long-running.
- **Fix — 2026-12-08:** `xunit.runner.json` in `Tests`, `Tests/Contract` and `Tests/Unit` (copied to the output by each `.csproj`): `maxParallelThreads: 2`, the same as the 2-vCPU Microsoft-hosted agents ([hosted agents](https://learn.microsoft.com/en-us/azure/devops/pipelines/agents/hosted)), so CI behaviour doesn't change; `longRunningTestSeconds` 120 (30 for unit tests) with `diagnosticMessages` on, which xUnit needs to show them ([xUnit configuration](https://xunit.net/docs/config-xunit-runner-json)). Documented in GETTING_STARTED (override with `-- xUnit.MaxParallelThreads=N`), ARCHITECTURE and REFERENCE. Mobile keeps parallelism off.
- **Verification:** xUnit logged `parallel test collections = on [2 threads]` for `Tests` and `Tests/Unit`, and `[4 threads]` with the override. With the threshold lowered to 1 s in the build output only, the Kafka test was reported as `[Long Running Test]`. Headed `Tests` on Chrome: 45/45 in 51.6 s (42 s before, with the default thread count on a 10-core laptop).
- **Closed in:** 2026-12-08 · PR #54.

<a id="r91"></a>
### R91. A failing failure hook (screenshot, trace) leaves no trace in the logs

- **Priority / kind / status:** P4, diagnostics recommendation. **Status:** Closed, 2026-12-08, PR #52.
- **Origin and scope:** 2026-12-08, solution review, `ef626d0`.
- **Evidence and consequence:** `Core/Testing/TestRunner.cs:53` runs the failure hook in `try { await onFailureAsync(); } catch { }`. Not masking the test's own failure is right, but the swallowed exception isn't logged. When a failed test has no screenshot or trace in the report, nothing says why (browser already closed, attachment policy, driver error).
- **Action:** Keep the original exception as the test outcome, and log the hook's exception as a redacted error line (`[Failure hook] … failed: …`); `ILoggingService` has no warning level, and cleanup failures are logged the same way. A logger that throws there must not replace the original exception either.
- **Acceptance:** a unit test with a throwing hook still surfaces the original exception, the log contains one redacted `[Failure hook]` error line, and a logger that throws on that line still leaves the original exception as the outcome.
- **Implementation and verification (2026-12-08):** `Core/Testing/TestRunner.cs:53–59` logs the redacted hook error inside its own `try`, so neither the hook nor the logger can replace the test's failure. New unit tests `RunAsync_Should_LogRedactedHookError_When_OnFailureThrows` and `RunAsync_Should_KeepTheOriginalError_When_HookAndItsLogLineBothThrow` pass; each fails against its mutant (redaction removed, inner `try` removed). `docs/REFERENCE.md` describes the behaviour.

<a id="r92"></a>
### R92. Published results use local time and the OS user name

- **Priority / kind / status:** P4, data quality and privacy recommendation, Closed.
- **Origin and scope:** 2026-12-08, solution review, `ef626d0`.
- **Evidence and consequence:** `Core/Testing/TestRunner.cs:36` and `:59` take `DateTime.Now` for the start and end times sent to the report and the results index, while Elastic log entries use `DateTime.UtcNow`. Runs on a UTC agent and on a developer's machine (IST) therefore record times in different zones, and a DST change can make durations look odd when comparing. `TestRunner.cs:105` publishes `TriggeredBy = Environment.UserName`, which sends the OS account name of whoever ran the tests to a shared index; redaction doesn't remove it because it isn't a secret.
- **Action:** Use `DateTimeOffset.UtcNow` (or `TimeProvider`) for published times, and convert only for display. Make `TriggeredBy` come from the CI identity (`BUILD_REQUESTEDFOR` or a configured value), or a neutral `local` when none is set.
- **Acceptance:** published start and end times carry a UTC offset of zero locally and in CI, and a local run doesn't publish the OS user name unless configured to.
- **Fix — 2026-12-08:** `TestRunner` takes `DateTime.UtcNow`, and the new `CreateResult` converts any time to UTC before publishing; the Allure Start Time and End Time parameters show local time for people. `triggeredBy` comes from `ResolveTriggeredBy`: `RESULTS_TRIGGERED_BY` when set, else `ci:<BUILD_REASON>` when `TF_BUILD` is set, else `local`. The first draft used `BUILD_REQUESTEDFOR`, but the code review pointed out that it's the requester's full name, so the CI value is now the build reason and no person's name is published. Documented in REFERENCE (results publishing and configuration) and CHANGELOG.
- **Verification:** unit tests `CreateResult_Should_PublishUtcTimes_When_GivenLocalTimes` (fails when the conversion is removed) and `ResolveTriggeredBy_Should_PreferConfiguredThenCiReasonThenLocal` (5 cases, including a pipeline requester that must not appear). A headed `Tests` run published 45 results with `triggeredBy: local` and `startTime`/`runTime` ending in `Z`. The CI value (`ci:PullRequest`) is covered only by the unit test until the next hosted run.
- **Closed in:** 2026-12-08 · PR #54.

<a id="r93"></a>
### R93. Run scripts are duplicated for bash and Windows

- **Priority / kind / status:** P4, optional maintainability recommendation, Open.
- **Origin and scope:** 2026-12-08, solution review, `ef626d0`.
- **Evidence and consequence:** `scripts/unix` and `scripts/windows` hold parallel versions of the same runners (`run_all_tests_gen_report`, `run_api_tests_gen_report`, `run_web_tests_gen_report`, `run_ui_web_all_browsers`, `run_mobile_android_web`, `_run_playwright_tests`). Each change has to be made twice, and the Windows set needs its own CI job (`verify_build_failure.ps1`) to stay honest. Behavior can drift between the two.
- **Action (optional, larger change):** Write each runner once, either in PowerShell 7 (`pwsh` runs on macOS, Linux and Windows and is already on the hosted images) or as a small `dotnet run` build script, keeping one-line `.sh`/`.bat` wrappers for familiarity. Only worth doing when the scripts next need real changes.
- **Acceptance:** one implementation per runner, the same outputs (TRX, Allure, logs) on macOS, Linux and Windows, and the Windows verification job still passing.

</details>

## Commit-specific six-skill review — 2026-12-08 (Linux CI)

Scope: staged R82–R84 pipeline, runner script, test project, runsettings and documentation on `main` against `b5c9846`. All six reviews apply. Current index: 75 closed, 3 blocked, 6 implemented with verification pending and 1 not reproduced.

| Skill | Outcome and evidence |
|---|---|
| Code review | Traced job independence, filters, artifact paths and exit propagation. The wrapper uses a fresh result directory and requires positive TRX execution after runner success. Allure copying preserves the suite exit code, and optional coverage runs after baseline publication. No additional defect identified. |
| Test review | Compared selectors to TaskBoard traits and public suites, and inspected TaskBoard lifecycle and both browser fixtures. Existing assertions and resource ownership are preserved. Reused the matching shell harness for no matches, all skips, missing/malformed TRX, partial skips, suite failure and simulated demo failure. The harness does not establish native VSTest or hosted behavior. |
| Coverage review | PR runs omit collection. On non-PR runs the unit, TaskBoard and public suites retain collection, and the separate contract coverage run selects both browser adapter assemblies. Historical unit Cobertura files do not cover this CI change. No current measured coverage or fresh native contract execution. Playwright CLI cannot run this xUnit/Coverlet path. R84 retains the hosted acceptance checks for both assemblies, test counts and duration. |
| Documentation review | Fixed R85 and checked job names, trigger filters, artifact names, publication flags, file references and ledger counts against the staged implementation. Rendered the CI Mermaid diagram and confirmed both Linux job labels. |
| Test modernization | Azure independent jobs, VSTest run settings and the Coverlet 6.0.2 collector fit the current pilot. The package catalog has a newer collector line. Keep the existing central pin through the baseline comparison to isolate the CI wiring change. No runner or package upgrade proposed for this commit. |
| Security review | No issue identified in changed paths. Shell arguments are quoted and suite identifiers are fixed by CI. Restored contract direct and transitive packages reported no advisories in the current nuget.org query. Publication gates were checked for all Linux result and artifact tasks. See control scope below. |

Reused the passing Release build of `ci.slnf` with zero warnings/errors for the same project and settings. Subsequent changes are documentation and a pipeline comment. Scoped formatter verification and staged whitespace checks passed. No hosted build was triggered.

| Behavior | Existing evidence | Hosted check |
|---|---|---|
| R82, fail when a required suite executes zero tests | Stubbed runner and an existing passing TRX with optional skips | Exercise the no-match and all-skipped paths with native VSTest and diagnostic publication disabled. |
| R83, keep controlled results visible during a demo failure | Independent job definitions and stubbed demo failure | Observe both job results, artifact names and PR checks during an authorized hosted comparison. |
| R84, produce scoped driver coverage | Matching build, collector configuration, separate baseline and instrumented paths | Check that Playwright and Selenium both appear with executed lines, and compare native TRX counts and duration. |

| Security control | Outcome and scope |
|---|---|
| CI identity and credentials | The added job uses hosted agents and standard `checkout: self` without persisted credentials, new token mappings, variable groups or service connections. Effective Azure permissions, fork secret policy and GitHub required-check settings were unverified. |
| Artifact content and access | The diagnostic parameter gates Linux TRX, coverage and Allure/log artifacts. TaskBoard data is synthetic and served on loopback. The contract artifact includes test result diagnostics and source coverage paths. Hosted reader access, retention and restricted publication remain pending under R65. |
| Dependencies and execution | The restored contract project uses the centrally pinned test-only collector, 6.0.2. The shell resolves its TRX inside a new suite directory and parses it without evaluating process output. NuGet advisory inspection is scoped to the restored contract project. |
| Network and application controls | No changed TLS, proxy, authentication, redirect, application data or database code. Those controls and mobile infrastructure are outside the staged delta. |

Primary sources checked 2026-12-08: [Azure job dependencies](https://learn.microsoft.com/en-us/azure/devops/pipelines/process/phases), [VSTest run settings](https://learn.microsoft.com/en-us/visualstudio/test/configure-unit-tests-by-using-a-dot-runsettings-file), [Coverlet 6.0.2 integration](https://github.com/coverlet-coverage/coverlet/blob/v6.0.2/Documentation/VSTestIntegration.md), [collector package versions](https://www.nuget.org/packages/coverlet.collector), [Azure checkout credentials](https://learn.microsoft.com/en-us/azure/devops/pipelines/yaml-schema/steps-checkout), [Azure fork policy](https://learn.microsoft.com/en-us/azure/devops/pipelines/security/repos), [Azure artifacts](https://learn.microsoft.com/en-us/azure/devops/pipelines/artifacts/pipeline-artifacts), [NuGet advisory auditing](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages) and [NIST SSDF 1.1](https://csrc.nist.gov/pubs/sp/800/218/final). Used as guidance for the changed controls.

<a id="r85"></a>
### R85. Document both Linux CI jobs and their diagnostics

- **Priority / kind / status:** P3, documentation mismatch, closed in this change.
- **Origin and scope:** 2026-12-08, documentation review of the R83/R84 changes against `b5c9846`.
- **Evidence and consequence:** `docs/DIAGRAMS.md:200–235` and `docs/SECURITY.md:33–38` still described one Linux job. The staged `azure-pipelines.yml` runs two jobs and publishes TaskBoard and controlled coverage separately. The old guidance misdirected readers looking for controlled diagnostics.
- **Action and verification:** Updated the Mermaid CI flow, trigger and artifact tables and security parameter explanation. Checked job labels, optional coverage and artifact destinations against parsed YAML. Rendered an SVG preview with Mermaid CLI 11.12.0 and confirmed both Linux job labels. Hosted publication remains pending.

## Framework modernization assessment — 2026-12-07

- **Scope:** `test-modernization-skill`, clean `main` at `8575cbf` before this ledger update. Inspected Azure filters and reporting, package pins, the TaskBoard lifecycle and provider matrix, the driver contract project and recent review history.
- **Outcome:** Start with R82, then pilot R83 and add R84 to a main-branch coverage run. TaskBoard already verifies isolated loopback hosts and exercises both HTTP transports and both UI adapters. The existing coverage recommendation from November is now tracked in R84. R79 stays closed for the local pilot. Mobile and other pending dispositions retain their existing acceptance criteria.
- **Stack:** Retain .NET 10 LTS, Playwright and Selenium contracts, and the current xUnit 2.9.3 / VS adapter 2.8.2 / Allure 2.15.0 combination. Microsoft lists .NET 10 support through November 2028. The current Allure xUnit integration documents v2 support, and its separate v3 integration is listed as preview. Revisit after a stable integration can reproduce CI result counts, Allure steps, attachments and history in a pilot. Keep the current integration if any of those checks regress. [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), [Allure xUnit prerequisites](https://allurereport.org/docs/xunit/), [Allure xUnit v3 on NuGet](https://www.nuget.org/packages/Allure.Xunit.v3/).
- **Verification:** Static inspection and current primary-source research on 2026-12-07. Local SDK reports 10.0.404. Earlier local and hosted evidence remains historical. No fresh test execution, CI run, measured coverage, package advisory audit or PR duration and flake measurements. Timing and reliability gains are hypotheses for the pilot.
- **Current counts:** 84 findings: 74 closed, 3 open, 3 mobile-blocked, 3 implemented with verification pending and 1 not reproduced.

<a id="r82"></a>
### R82. Require each mandatory CI suite to execute tests

- **Priority / kind:** P2, verification gap. **Status:** Implemented (verification pending).
- **Origin and scope:** 2026-12-07, test modernization, `8575cbf`.
- **Evidence / consequence:** `azure-pipelines.yml:78–85,114–144,163–171` invokes filtered VSTest runs and publishes results using one TRX glob, conditional on diagnostics. A successful command and a TRX from another suite can leave a missing or empty mandatory suite undetected by that publication step. No hosted occurrence was verified.
- **Action:** Apply VSTest's `TreatNoTestsAsError` to mandatory Linux runs. Verify executed counts from each expected TRX to catch an all-skipped suite, independently of diagnostic publication. A missing-results publication check can complement the per-suite guard. Small change using the current runner. [VSTest run settings](https://learn.microsoft.com/en-us/visualstudio/test/configure-unit-tests-by-using-a-dot-runsettings-file), [Azure test publication options](https://learn.microsoft.com/en-us/azure/devops/pipelines/tasks/reference/publish-test-results-v2).
- **Acceptance:** A deliberately unmatched filter, missing suite TRX and all-skipped fixture each fail validation clearly, including when diagnostic publication is disabled. A normal run with successful tests and legitimate optional skips passes.
- **Implementation and verification (2026-12-07, working tree):** The Linux unit, TaskBoard, public-demo, driver-contract and nightly browser steps call `scripts/unix/run_ci_suite.sh`. The wrapper enables VSTest's empty-filter guard, writes results to a fresh per-invocation directory and requires a positive TRX execution count after a successful runner exit. Azure publishes from the Linux result tree. Bash syntax, parsed YAML wiring and a local shell harness passed. The harness accepted an existing TRX with 253 executed and 2 skipped, rejected missing, malformed and all-skipped results, and preserved simulated unmatched-filter and runner failure statuses. Native VSTest and hosted Azure execution remain pending.
- **Hosted evidence — 2026-12-08:** Azure build 184 (push to `main` at `ef626d0`, 2026-12-08), read from the step logs through `az devops`. The wrapper reported a positive executed count for every mandatory suite: `unit: 304 tests executed`, `local: 10`, `contract: 44`, `contract_coverage: 44`, `playwright: 35`. This verifies the passing path on the hosted agent only. The negative acceptance cases (unmatched filter, missing TRX, all-skipped suite) have not run natively, so the item stays pending.

<a id="r83"></a>
### R83. Use controlled suites for PR validation and run public demos separately

- **Priority / kind:** P3, reliability recommendation and bounded CI pilot. **Status:** Implemented (verification pending).
- **Origin and scope:** 2026-12-07, test modernization, `8575cbf`.
- **Evidence / consequence:** `azure-pipelines.yml:78–85,114–161` already runs unit, TaskBoard and driver contracts, but the Linux PR job also runs public demos from `Tests/testsettings.json:10–13`. Demo availability, shared state or upstream changes can block validation. The current schedule at `azure-pipelines.yml:44–51` can skip unchanged revisions, although public services can change independently. Frequency and cost are unmeasured.
- **Action:** Pilot a required unit, TaskBoard and driver-contract check, with public SauceDemo, TodoMVC and Restful Booker in a separately reported job on main or a dedicated web/API schedule. Keep the existing PR check for comparison during the pilot. Use a dedicated schedule that runs on unchanged revisions if the goal is to detect upstream drift. Preserve public scenario filters and reports. Requires agreement on required check names and the pilot's execution budget. [Playwright guidance on third-party dependencies](https://playwright.dev/docs/best-practices#avoid-testing-third-party-dependencies), [Azure scheduling behavior](https://learn.microsoft.com/en-us/azure/devops/pipelines/process/scheduled-triggers?view=azure-devops#batch-considerations-for-scheduled-triggers).
- **Acceptance:** With the three demo hosts deliberately unavailable after tooling setup, required controlled suites still execute and pass while the external failure is visible in its own job. Compare PR duration, failure causes and coverage of required behaviors during the pilot. Keep the current gate if material regression checks would move out of required validation before controlled equivalents exist.
- **Implementation and verification (2026-12-07, working tree):** `ControlledTests` runs unit, TaskBoard and driver contract suites alongside the independent `Tests` public-demo job. The public job retains its YAML job identity, filters, nightly matrix and public Allure artifacts. TaskBoard publishes its own raw Allure and logs. The jobs have separate checkouts, and the public job builds only its test project and references. Parsed YAML and a stubbed runner verified that the public failure exit is preserved and controlled steps still succeed. A hosted run must verify GitHub check names, behavior with the demo hosts unavailable, duration and artifact publication. Existing branch protection and scheduled triggers stay in place for the pilot.
- **Hosted evidence — 2026-12-08:** Azure build 184 (push to `main` at `ef626d0`, 2026-12-08), read from the step logs through `az devops`, and PR #51's build. Both Linux jobs ran as separate jobs with their own names and artifacts (`controlled-coverage`, `taskboard-allure-results`, `taskboard-test-logs`, plus the public job's artifacts), and both succeeded. The demo-hosts-unavailable check and the duration comparison have not been done, so the item stays pending.

<a id="r84"></a>
### R84. Include shared browser driver contracts in coverage evidence

- **Priority / kind:** P3, evidence improvement. **Status:** Implemented (verification pending).
- **Origin and scope:** 2026-12-07, test modernization, `8575cbf`. Carries forward the coverage recommendation under the November modernization roadmap.
- **Evidence / consequence:** `azure-pipelines.yml:114–142,173–177` collects coverage from selected unit/app invocations and publishes Cobertura files. The separate contract invocation at line 142 has no collector flag, and `Tests/Contract/Tests.Contract.csproj:12–19` lacks the collector reference. The published coverage therefore omits lines and branches reached only from those contract runs.
- **Action:** Pilot the centrally pinned Coverlet VSTest collector in the contract project on the existing non-PR coverage path. Label coverage with revision, suite, browser/provider and exclusions. Start with scoped reports and record added runtime before deciding whether to merge them into the summary. [Microsoft VSTest and Coverlet guidance](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-test-vstest).
- **Acceptance:** The coverage run executes both driver contracts and emits attributable Cobertura coverage for Playwright and Selenium adapter assemblies at the same revision. Compare test counts and elapsed time to the uninstrumented run. Keep contract execution independent of optional coverage collection if instrumentation proves unstable.
- **Implementation and verification (2026-12-08, working tree):** The contract project references the centrally pinned Coverlet collector. On non-PR runs, the controlled job records the normal contract result first, then runs a scoped, warning-only coverage rerun using `Tests/Contract/coverage.runsettings`. The `controlled-coverage` artifact carries both contract TRXs, Cobertura output, unit and TaskBoard coverage and revision/browser metadata. The Azure Code Coverage tab shows public-demo coverage during the pilot. The Release build of `ci.slnf` passed with zero warnings or errors, and the restored contract assets include Coverlet 6.0.2. Parsed XML/YAML and a stubbed runner verified instrumentation arguments, separate result directories and detection of missing Cobertura output. Actual coverage for both adapter assemblies, matching test counts, and elapsed-time comparison await a hosted run.
- **Hosted evidence — 2026-12-08:** Azure build 184 (push to `main` at `ef626d0`, 2026-12-08), read from the step logs through `az devops`. The baseline contract run and the instrumented rerun both executed 44 tests (35 s and 33 s), and the rerun wrote a Cobertura file. The artifact itself wasn't downloaded (the CLI's ArtifactTool still fails here, as for R66), so whether both the Playwright and Selenium adapter assemblies appear in it is unverified; the item stays pending.

## Commit-specific six-skill review — 2026-12-04 (SauceDemo and Restful Booker)

Reviewed the staged scenario, page-object, mobile project and documentation changes on `main` against `91dce61`. The change adds ten discovered cases each for web, mobile and API. The Azure PR filter selects the API cases and SauceDemo smoke. The broader web runs include the new web cases. The separate Android job still selects smoke. Hosted mobile work under R16/R32/R33 remains deferred.

| Skill | Outcome and evidence |
|---|---|
| Code review | Traced browser and Appium session ownership, checkout page transitions, linked MSBuild sources, and API creation/cleanup across failures. Fixed the mobile profile and device isolation issue under R81. Cross-checked names and scope against the existing UI/HTTP adapter contracts. |
| Test review | The Dec 4 native web report showed three strict-mode failures on product details because the same test IDs matched six inventory rows during navigation. The shared journeys now wait for the details-specific Back to products button before asserting the name or price, using the test-ID convention from R9. Checkout assertions check cart contents, totals, validation and completion. API assertions check exact seeded search results, stored values and deletion. No fixed waits or generic assertion retries were introduced. |
| Coverage review | Classified the exercise of the changed page paths below. The available Cobertura reports predate these changes or cover unrelated suites. No measured changed-line or branch coverage is available. Playwright CLI is the authorized executor and cannot instrument the .NET assemblies. Appium device and Selenium provider evidence remain unavailable for the new cases. |
| Documentation review | Updated the mobile layout, application state setup, smoke and regression filters, dependency reference diagram and onboarding. The previous Selenium result is labeled historical (R59 follow-up) and the changelog summarizes the change. Checked the affected paths and command filters against the staged project and source. |
| Test modernization | Retain test-ID locators and retrying state assertions, the shared UI contract and xUnit v2. The mobile suite uses xUnit's assembly-level serialization for its single device. The API uses the existing nullable patch model and System.Text.Json's null-only omission, preserving zero and false. No dependency or runner migration is needed for this diff. Playwright 1.64.1, xUnit 2.9.3 with runner 2.8.2, and Appium.WebDriver 8.0.0 were inspected. Allure still documents v2 runner compatibility. |
| Security review | No new security defect identified in the staged changes. See the scoped control notes below. The 2026-12-04 NuGet advisory query against nuget.org with direct and transitive dependencies reported no vulnerable packages in the restored solution. Browser binaries, Appium server, remote infrastructure and artifact governance were outside that package query. |

| Changed behavior | Scenario evidence and limits |
|---|---|
| Inventory, details and cart | Product selection, detail price, add/remove and continuing shopping are exercised by the edited checkout and detail-removal flows. Mobile emulation also checks removing two retained items before each signed-in journey (R81). |
| Checkout information, overview and completion | Three required-field rows cover error and recovery. The other journeys exercise both cancel destinations, totals, confirmation and returning to an empty cart. |
| API query, patch and cleanup | Prior matching headed CLI evidence from Dec 4 covers the ten live API scenarios against unchanged API test behavior. Existing C# fixture cleanup registers each returned booking ID, including setup decoys and the explicitly deleted booking. The live CLI checks cleaned their own records and do not provide native xUnit or coverage results. |
| Appium assembly and project wiring | Build and test discovery verify the wiring. The recorded Dec 4 native mobile attempt failed before executing any journey when the local Appium endpoint refused the session connection. The device execution gap and acceptance check are tracked under R81. |

Final verification passed the full solution build with zero warnings and errors, all ten headed Chrome CLI scenarios, and all ten headed Chrome mobile-emulation scenarios. The browser checks ran separately from the xUnit test bodies. Both test windows were closed.

Security control scope:

- **Secrets and test data:** Tests use existing demo identities and synthetic checkout and booking data. New scenarios pass credentials through existing login and auth APIs. They do not write tokens or credentials into report step names or query strings.
- **HTTP and input:** The API queries encode dynamic names and keep their endpoint path relative. Authenticated requests use the existing configured transport and its redirect guard (R64). Default demo endpoints are HTTPS. TLS configuration, process launching, custom deserialization and filesystem inputs are unchanged or inapplicable.
- **Reports and delivery:** Existing artifact handling is used. The review did not verify hosted access or retention, alternate provider settings or external service permissions. Existing R65 verification remains pending. CI permissions and artifact publication behavior are unchanged.

Current primary sources checked on 2026-12-04: [Playwright locator strictness](https://playwright.dev/dotnet/docs/locators#strictness), [Playwright assertions](https://playwright.dev/dotnet/docs/test-assertions), [xUnit parallel execution](https://xunit.net/docs/running-tests-in-parallel), [Allure xUnit compatibility](https://allurereport.org/docs/xunit/), [Appium capabilities](https://appium.io/docs/en/latest/guides/caps/), [System.Text.Json omission rules](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/ignore-properties), [NuGet package auditing](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages), [OWASP logging exclusions](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html#data-to-exclude) and [NIST SSDF 1.1](https://csrc.nist.gov/pubs/sp/800/218/final). The security review uses these as guidance without claiming formal compliance.

<a id="r81"></a>
### R81. Mobile shopping cases can share cart state and overlap on one device

- **Priority / kind:** P2, test isolation defect. **Status:** Implemented (verification pending).
- **Origin and scope:** 2026-12-04, code review, test review, coverage review and test modernization on `main`, staged shopping cases against `91dce61`.
- **Evidence and consequence:** `Core/Mobile/Driver/MobileOptionsBuilder.cs:97` retains Chrome data under the configured NoReset setting. Cart-only cases leave selected products, so later cases can encounter stale items or already-selected products. The Dec 4 mobile log shows the two classes trying to start sessions concurrently against the same configured device.
- **Action:** `Tests/UI/Mobile/Infrastructure/TestRunSetup.cs:11` serializes the assembly. `Tests/UI/Mobile/SauceDemo/ShoppingJourneyTests.cs:52` opens the cart after login, removes retained items through the UI, verifies zero items and returns to inventory. The profile warm-up configuration stays available.
- **Acceptance:** On an Appium-connected device with NoReset enabled, seed two cart items and run the mobile assembly twice. Both shopping runs should start with an empty cart, and session start/finish logs should show no overlap. Headed mobile emulation exercises the seeded cart setup. Device verification is pending.

## Commit-specific six-skill review — 2026-12-04 (repository polish and local target)

<details open>
<summary>Reviewed staged scope, outcomes and verification limits</summary>

Scope: the staged R77–R80 changes on `feat/repository-polish-local-target`, based on `20b3548`: standalone TaskBoard target, conventional API/UI local cases, shared fixture/page, root-relative Selenium fix, solution/CI/helper wiring, confirmed MIT attribution, project-only AGENTS.md and documentation/navigation changes. All six skills were performed by this agent; no independent reviewer or subagent is claimed. Native test/coverage authorization for this branch remains applicable. Mobile work is not resumed.

| Skill | Outcome | Evidence / limits |
|---|---|---|
| Code review | No new blocking defect identified. R80's existing fix preserves base-relative/root/absolute navigation. Traced target startup/disposal, per-host state, browser/client ownership, fixture failure paths, shared reporter initialization and pipeline result staging. | Reused matching zero-warning build, 304 unit passes/2 broker skips, 10 local passes, 15 public passes, 44 browser-contract passes and 7 host-boundary passes from this task. Source implementation is unchanged since those runs; ApiTestBase change only reorders imports. Windows helper scopes delayed expansion after filter use; Windows execution remains unavailable. |
| Test review | Tests assert persistence across API/UI boundaries, real deletion, invalid input, host-state separation, endpoint closure and app dependency boundaries. Explicit adapter combinations exercise both HTTP transports and both UI drivers. No sleeps, shared app state, swallowed assertions or modified architecture guard. | Current TRX evidence is reused from the final layout, not from the discarded separate test project. Helpers use a scratch fake-runner harness for argument composition; it is not claimed as browser/test execution. Startup failure cleanup and UI fetch-error presentation are not forced by an automated regression; normal disposal and invalid API paths are tested. |
| Coverage review | Reused the final matching local Cobertura report with IncludeTestAssembly=true and mapped staged changed executable lines; table below. The root URI path and page interactions are measured. | Report covers local cases only, not all 44 browser contracts or the standalone entry point. Partial fallback coverage and error catches are explicit; no whole-solution percentage or complete branch-coverage claim. Optional startup-failure test belongs to R79's residual verification notes. |
| Documentation review | Checked README/reference transfer, nav/contents links, project layout, commands, filters, labels, license attribution and project-only agent instructions. Fixed the reference PR filter to show local exclusion and added local target/case locations to CONTRIBUTING. | Markdown links/anchors, IDs/counts and source diagrams checked. Rendered Mermaid preview, Windows runtime and hosted CI remain unverified. Existing review history and mobile deferrals preserved. |
| Test modernization | Kestrel loopback/OS-assigned ports, existing adapter contracts and retrying assertions fit this bounded pilot; no new NuGet dependency or runner migration required. Current Allure docs still support the retained xUnit v2/runner pairing. | Current primary documentation checked on 2026-12-04 (links below). Existing package pins were read, not claimed to be latest or upgraded. Native Coverlet settings use the documented v6.0.2 IncludeTestAssembly mechanism. |
| Security review | No new security defect identified in the inspected scope. App binds only to IPv4 loopback, stores synthetic ephemeral data, validates titles and writes user text via textContent. CI introduces no permissions/secrets and stages local results before later runs clear their output. | Fresh direct/transitive NuGet advisory query for Tests.csproj against nuget.org reported no vulnerable packages. ASP.NET shared-runtime advisories and other environments are outside that package result; no blanket security/compliance claim. Existing R36/R65 verification gaps remain. |

### Measured changed executable lines

Reused `/private/tmp/r79-local-final/*/coverage.cobertura.xml`, produced by the final 10/10 headed local run on this implementation. `IncludeTestAssembly=true` was set. These are unique executable sequence-point lines intersecting staged added/modified ranges, not every physical source line.

| File | Covered / measured changed lines | Uncovered / partially covered paths |
|---|---|---|
| Core/Ui/Selenium/WebDriverUiSession.cs | 2/2 | No-base fallback conditions on line 29 partial/unexecuted; the unchanged no-base behavior is not reached by the local matrix. Absolute data navigation is exercised by the separately reused shared contracts, without claiming merged instrumentation. |
| Pages/TaskBoard/BoardPage.cs | 10/10 | No uncovered changed line in this report. |
| TestTargets/TaskBoard/BoardHost.cs | 43/48 | WaitForShutdownAsync line 22 and startup catch/disposal/rethrow lines 59–62. Standalone startup/shutdown was manually verified in this task; startup failure was not forced. |
| TestTargets/TaskBoard/Contracts/BoardItem.cs | 3/3 | No uncovered changed line. |
| TestTargets/TaskBoard/Contracts/CreateItem.cs | 1/1 | No uncovered changed line. |
| TestTargets/TaskBoard/Program.cs | 0/5 | Standalone entry point is not executed by the test host; verified separately through dotnet run and HTTP create/read, then shutdown. |
| Tests/Fixtures/Local/LocalProviders.cs | 10/12 | Unknown-name guards, lines 15/22. Inputs are fixed theory arguments; accepted defensive guard gap. |
| Tests/Infrastructure/LocalTestBase.cs | 16/16 | Normal setup/body/teardown measured; failed setup is not injected. |

BoardHtml is a constant string and has no C# executable sequence point; browser workflow success is not a JavaScript branch-coverage measurement. Contracts, test rows, docs/config/project files and import-only changes are not conflated with production coverage. Optional R79 follow-up: a controlled startup-failure seam could test `Host_Should_DisposeApplication_WhenStartupFails`; UI fetch-error presentation could be exercised separately. These are verification gaps, not confirmed leaks or blockers for the pilot's demonstrated scenarios.

### Security control applicability

| Boundary / control | Outcome |
|---|---|
| Loopback listener / lifetime | Explicit IPAddress.Loopback + port 0; per-instance dictionary/ID state; normal endpoint release asserted. Startup exception disposal inspected statically, not fault-injected. |
| Untrusted item text / browser execution | Title validation; textContent rather than HTML interpolation; same-origin fetches and CSP. Inline script is deliberately permitted for the constant demo script, so CSP is not claimed as the primary XSS defense. |
| Secrets, authentication and transport | No app credentials, persistent customer data or new secret source. Unauthenticated HTTP is scoped to this loopback synthetic-data target, not recommended as a production authentication/TLS design. |
| CI and artifacts | No added token rights or external service. Category filters reviewed, local Allure copied before public run, existing publication policy preserved. Effective hosted permissions/retention remain unverified under R65. |
| Shell/process inputs | Trusted local helper arguments passed as quoted filter arguments; no new eval or downloaded execution. Unix helper argument harness passed; batch delayed expansion/CRLF statically checked, not executed on macOS. |
| Dependencies | `dotnet list Tests/Tests.csproj package --vulnerable --include-transitive --no-restore --format json` completed using https://api.nuget.org/v3/index.json and reported no vulnerable packages. No claim that this scans shared-framework/runtime advisories. |
| Production server authorization / compliance | Not assessed or claimed for the synthetic sample. No ASVS/NIST control-ID mapping or certification assertion. |

Primary sources checked 2026-12-04: [Kestrel endpoints](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/endpoints?view=aspnetcore-10.0), [Uri base resolution](https://learn.microsoft.com/en-us/dotnet/api/system.uri.-ctor?view=net-10.0), [Playwright assertions](https://playwright.dev/dotnet/docs/test-assertions), [Allure xUnit prerequisites](https://allurereport.org/docs/xunit/), [Coverlet v6.0.2](https://github.com/coverlet-coverage/coverlet/blob/v6.0.2/Documentation/VSTestIntegration.md) and [OWASP safe DOM sinks](https://cheatsheetseries.owasp.org/cheatsheets/DOM_based_XSS_Prevention_Cheat_Sheet.html#rule-6---populate-the-dom-using-safe-javascript-functions-or-properties).

The documentation fixes were revisited after staging; they describe the reviewed behavior and add no source/runtime change. No new R-number: corrections are tracked by R78/R79 and the existing R80 fix. Counts remain 80 findings: 74 closed, 0 open, 3 mobile-blocked, 2 verification-pending and 1 not reproduced. Final link/ledger/whitespace checks are recorded before commit. Hosted CI and Windows execution will require their actual environment after push; neither is claimed to have passed here.

</details>

## Repository polish and local target implementation — 2026-12-04

<details open>
<summary>Changes, layer decisions and verification</summary>

- **Scope / authorization:** Based on `20b3548`, branch `feat/repository-polish-local-target`; preserves the previously uncommitted R77–R79 review comments. Owner requested all three fixes, confirmed license attribution and native .NET/coverage execution for this branch, then requested a separate application layer, conventional API/UI local folders, documentation polish and project-only AGENTS.md. No commit/push requested. GitHub description/topics are the only remote writes; no new website, CI service or external infrastructure was provisioned.
- **Layering:** `TestTargets/TaskBoard` owns the sample app and its published API contracts with no Core/xUnit dependency. `Pages/TaskBoard` uses only the existing Core UI contract. The existing Tests project owns local scenarios under API/UI, with `Category=local`, shared fixtures and a root Infrastructure base. This follows the current test/page conventions and retains Allure, run logs and result publishing. No mobile files or hosted mobile execution changed; mobile remains deferred.
- **Code review / implementation findings:** New R80 is a confirmed adapter defect found by the pilot, fixed and verified. The first standalone-test layout had 8 passes / 2 Selenium failures: root-relative `/` was interpreted as a file URL. Resolving against the base first fixes both browser combinations and preserves absolute data-page behavior (44 shared contract passes). During the requested folder move, the lifecycle architecture guard correctly rejected a base in Infrastructure.Local; moving the base into the existing Infrastructure namespace fixed the failure without editing the guard. The 7 host-boundary checks now pass unchanged.
- **Documentation review:** R77/R78 fixed, including confirmed license, remote About metadata readback, concise README, full reference preservation, docs hub/navigation, updated CI descriptions, old link aliases and project-only AGENTS. README is 119 lines including compatibility anchors. All existing guide content/history remains in place. The docs index is optional navigation, not another reference manual. Full solution formatter also reordered two pre-existing using lines in ApiTestBase; no behavior change there.
- **Modernization outcome:** R79 implemented using Kestrel on an OS-assigned IPv4 loopback port and the ASP.NET Core shared framework; no new NuGet package or Docker dependency. Fresh primary guidance was checked for [Kestrel endpoints](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/endpoints?view=aspnetcore-10.0) and [Playwright network behavior](https://playwright.dev/dotnet/docs/network). The pilot is a framework integration target, not evidence of production-app behavior or a zero-flake guarantee.
- **Fresh build / formatting:** `dotnet build ci.slnf --no-restore -warnaserror -m:1 -nr:false` passed with 0 warnings/errors after the final layout changes. `dotnet format TestAutomationPlatform.slnx --no-restore` and the final `--verify-no-changes` check passed. Final validation checked 322 local Markdown links/fragments, balanced sections, all 80 finding anchors, descending closed IDs and 74 closed rows. No dependency versions changed.
- **Fresh execution:** Unit suite **304 passed, 2 broker-dependent skips**, `/private/tmp/r77-r80-final-unit/final-unit.trx`. Host-boundary-only rerun **7/7**, `/private/tmp/r79-host-boundary-final`. Final `HEADLESS=false BROWSER=chrome PROVIDERS_Logging=console PROVIDERS_ResultsPublisher=console` local run used `--filter Category=local`, XPlat Code Coverage with IncludeTestAssembly=true and results under `/private/tmp/r79-local-final`: **10/10 passed**, about 6 s. HTTP_PROXY/HTTPS_PROXY were set to a closed loopback proxy, with NO_PROXY for localhost; this verifies the selected app paths without relying on public demos but does not block every possible browser background request. The public run with `--filter Category!=local` passed **15/15**, `/private/tmp/r77-r80-public-final`.
- **Reused execution from this task:** **44/44** shared headed Playwright/Selenium contracts passed after the R80 production fix, before the later source-folder/reporting-only changes. Earlier 10/10 local results from the temporary separate test project are historical and are not the evidence for the final Tests.csproj arrangement.
- **Reports / cleanup:** The final local run's 10 passing Allure results and coverage are retained under `/private/tmp/r79-local-final`; local run logs contain Start/Finish records. A previous shared report was preserved under `/private/tmp/r79-preserved-existing-report` before final runs. The standalone `dotnet run --project TestTargets/TaskBoard/TestTargets.TaskBoard.csproj` printed an ephemeral loopback URL, served HTML/CSP and API create/read, and exited on Ctrl+C; the port was confirmed closed. Browser cases dispose only their owned sessions/drivers.
- **CI/helpers:** Added the local category run to Azure and stage its Allure output before running public examples. Unit/local/public/contract results remain in one Linux job. Public and nightly filters exclude local scenarios to keep the Selenium matrix out of WebKit runs. Unix helper syntax plus all/API/web/smoke filter composition passed in an isolated fake-dotnet harness. Windows batch keeps CRLF and disables delayed expansion while processing filters containing `!`; it was statically inspected but cannot be executed on this macOS host. No hosted pipeline was triggered.
- **Limits / counts:** Mermaid sources and local links checked statically, not rendered in a browser. No mobile/device, real vault, new broker or artifact-permission verification performed. Existing R16/R32/R33, R36/R65 and R68 dispositions remain. **80 findings: 74 closed, 0 open, 3 mobile-blocked, 2 implemented with verification pending and 1 not reproduced.** This task did not claim a six-skill pre-commit review; that gate applies if a commit is requested.

<a id="r80"></a>
### R80. Selenium resolves root-relative navigation as a file URL

- **Date / originating skill / scope:** 2026-12-04; `code-review`; observed during the R79 working-tree pilot based on `20b3548`.
- **Priority / type / status:** P2; confirmed UI adapter correctness defect; Closed in the working tree.
- **Evidence / trigger:** `Core/Ui/Selenium/WebDriverUiSession.cs:26–31` previously tried `Uri.TryCreate(url, Absolute)` before considering the session base. On this Unix host, `/` was accepted as a file URI; a board session with a valid loopback HTTP base navigated away from the app. Both Selenium matrix cases consequently saw no task items, while Playwright and API cases passed.
- **Fix / consequence:** Resolve through `new Uri(baseUri, url)` first when a valid base exists; absolute URLs still replace the base, and root-relative paths retain HTTP origin. This restores the documented driver-neutral navigation behavior. No scheme-policy or mobile-specific implementation change was made.
- **Verification:** The same root-opening local workflow now passes through all four HTTP/UI combinations; the shared driver contracts pass 44/44, including their absolute data-page navigation. The final local suite passes 10/10 and its coverage report is retained. The no-base-URI fallback remains unchanged. No mobile runtime verification is claimed.

</details>

## External framework feedback assessment — 2026-12-03

<details open>
<summary>Assessment, recommendations and evidence</summary>

- **Scope / skills:** `documentation-review` and `test-modernization-skill`; clean main at `20b3548` plus read-only GitHub metadata/check-runs. Inspected LICENSE, README, Azure pipeline, UI/HTTP contract fixtures, mobile wrapper/options tests and the existing ledger. This is an assessment and review-record update, not authorization to implement every quoted recommendation. No code, CI, GitHub metadata or license changed; no tests, builds or measured coverage performed.
- **Documentation outcome:** Confirmed empty GitHub description/homepage/topics and literal license attribution placeholders (R77); README is 541 lines and combines onboarding with detailed reference (optional R78). A missing website is not itself a defect when no project website exists.
- **Modernization outcome:** A local application target is a useful bounded pilot (R79); existing HTTP loopback and data-page browser contracts already avoid demo-site dependencies for those framework checks. A local API alone does not serve the UI scenarios, and local targets do not establish zero flakiness. Avoid adding Docker solely for a small target if an owned loopback host suffices.
- **CI feedback correction:** Azure already runs framework unit and both UI-driver contract suites and reports GitHub check-runs. GitHub currently reports build 174 successful for this reviewed revision. The premise that GitHub Actions is needed for GitHub checkmarks is not supported. A second workflow is optional portability work, with duplicated setup/runtime/maintenance to justify; no new finding or workflow is added. Authenticated Azure logs/artifacts were not inspected.
- **Mobile feedback disposition:** `AppiumUiSession` inherits the shared WebDriver implementation, whose web behavior has shared browser contracts. MobileOptionsBuilder has existing unit tests. After mobile work is explicitly resumed, targeted command-executor doubles can supplement verification of gesture/capability translation, bounded scrolling and error propagation. These checks would not verify emulator boot, Appium/helper installation or device/browser compatibility, so they do not close R16/R32/R33. Reuse that deferred scope rather than creating a duplicate mobile item; no mobile work resumed.
- **Sources checked 2026-12-03:** [GitHub topics](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/classifying-your-repository-with-topics), [Azure integration with GitHub](https://learn.microsoft.com/en-us/azure/devops/pipelines/repos/github?view=azure-devops), [Playwright guidance on controlled dependencies](https://playwright.dev/docs/best-practices#avoid-testing-third-party-dependencies), [ASP.NET Core integration testing](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0). The attempted .NET-specific Playwright best-practices URL and UseKestrel API URL were inaccessible; no claim about a particular UseKestrel API/version is made. Applying the general dependency guidance to this framework is an architectural recommendation, not a measured reliability result.
- **Current counts:** **79 findings: 70 closed, 3 open recommendations (R77–R79), 3 mobile-blocked, 2 implemented with verification pending (R36/R65) and 1 not reproduced (R68).** Older dated summaries retain their historical counts.

<a id="r77"></a>
### R77. Complete repository presentation metadata and license attribution

- **Implementation / current status — 2026-12-04:** Closed in the working tree. Owner confirmed “2026 Ravi Shankar”; LICENSE now contains that attribution. GitHub description and the six requested topics were updated using gh and verified by readback. Homepage remains empty because no maintained project website exists; no placeholder website was invented. The remote metadata is already saved; the license change is not yet committed/pushed.

- **Date / originating skills / reviewed scope:** 2026-12-03; `documentation-review`; revision `20b3548` and current GitHub repository metadata.
- **Original priority / type / status:** P3; confirmed presentation/documentation gap; Open.
- **Evidence:** `LICENSE:3` contains `[Year] [Your Name]`. `gh repo view ravs788/complete-test-automation-fmw --json description,homepageUrl,repositoryTopics,licenseInfo` returned empty description/homepage and no topics; GitHub recognizes the MIT license template. No legal-validity conclusion is made.
- **Consequence:** Visitors see incomplete project attribution and have less context for finding or evaluating the repository.
- **Proposed action:** Add a concise description and relevant topics (`dotnet`, `playwright`, `appium`, `test-automation`, `xunit`, `csharp`). Add a homepage only if an actual maintained project website exists. Replace license placeholders using the owner's confirmed copyright holder/year rather than inferring them from a Git username.
- **Acceptance / verification:** GitHub readback shows the approved description/topics and any genuine homepage; LICENSE contains the confirmed attribution without placeholders. No remote write or attribution change was performed.

<a id="r78"></a>
### R78. Separate README onboarding from detailed reference

- **Implementation / current status — 2026-12-04:** Closed in the working tree. README is now 119 lines (including compatibility anchors), focused on overview, architecture, quick start and links, with compact badges and a dependency diagram. Detailed material moved to docs/REFERENCE.md; known inbound run-log links point there and old README heading aliases remain. Added an optional docs/README.md navigation hub, consistent guide navigation and collapsible contents. Owner requested project-only agent instructions: removed the Personal defaults section from tracked AGENTS.md while preserving repository review rules. No personal/global instruction files were written. Root README and the docs index serve separate overview/navigation roles. Local file/fragment validation and commands were checked; Windows execution and rendered Mermaid preview remain unverified.

- **Date / originating skills / reviewed scope:** 2026-12-03; `documentation-review`, `test-modernization-skill`; revision `20b3548`.
- **Original priority / type / status:** P3; optional documentation/maintainability recommendation; Open. Length alone is not a correctness defect.
- **Evidence:** README has 541 lines. Deep configuration starts at `README.md:175`, logging at `:260`, reporting at `:344`, infrastructure at `:427` and extension guidance at `:471`, alongside overview and quick start. docs/GETTING_STARTED.md, ARCHITECTURE.md, PLUGIN_ARCHITECTURE.md and SECURITY.md already provide destinations to reconcile before creating more copies.
- **Consequence / action:** A newcomer must scan implementation reference to find the first useful commands, and duplicated facts can drift. Keep overview, a compact architecture snapshot, prerequisites/quick start and focused links in README; move or reconcile detailed reference in docs. Preserve security cautions and distinguish API/browser/mobile setup instead of shortening to an arbitrary line limit.
- **Acceptance / verification:** A new contributor can find and follow the relevant quick-start path from README; moved material is retained once, local file links/anchors are checked and inbound links to removed README headings are updated or deliberately redirected. No README restructuring or execution was performed.

<a id="r79"></a>
### R79. Pilot a controlled local API and UI test target

- **Implementation / current status — 2026-12-04:** Closed after local verification in the working tree. Standalone application is in TestTargets/TaskBoard, reusable page object in Pages/TaskBoard, API cases in Tests/Api/Local and browser cases in Tests/UI/Web/Local. Local providers live in Tests/Fixtures/Local; LocalTestBase sits beside the existing bases in Tests/Infrastructure, satisfying the unchanged architecture guard. Local cases share Tests.csproj and Category=local; no extra test assembly remains. New target references only the ASP.NET shared framework. Native cases cover both HTTP transports and all four HTTP/UI combinations, persistence, invalid input, separate host state, dependency boundaries and endpoint disposal. The Azure local step copies Allure results before the public run; public helpers/nightly filters exclude local cases. Final evidence: 10/10 headed local cases with coverage and closed outbound HTTP proxies/loopback bypass; 10 passing Allure results and run-log entries. This is not a claim of OS-level network isolation or zero flakiness. Standalone app HTML/CSP and API create/read were verified independently, then its process/port was closed. Hosted CI and Windows batch execution remain unverified. Initial integration failures and their fixes are recorded below.

- **Date / originating skills / reviewed scope:** 2026-12-03; `test-modernization-skill`; revision `20b3548`.
- **Original priority / type / status:** P3; optional architecture/reliability recommendation; Open. No fresh outage or measured flake rate is asserted.
- **Evidence:** `Tests/testsettings.json:10–13` directs application scenarios to public TodoMVC, SauceDemo and Restful Booker hosts. Existing `Tests/Unit/Http/LoopbackHttpServer.cs:13–23` supports transport contracts, and `Tests/Contract/UiDriverContractTests.cs:13` supplies local HTML for UI contracts; these already protect part of the framework from external availability. Historical R20/R74 record network/cleanup problems on the public demos, without proving their current frequency.
- **Proposed action:** Pilot a small suite-owned local API with isolated/resettable state and a minimal browser UI against it, outside generic Core. Reuse the current contracts/fixture lifecycle, use an ephemeral loopback endpoint and prove both HttpClient and Playwright can reach it. WebApplicationFactory's in-memory client is useful for an owned ASP.NET app but does not by itself expose an endpoint to a separate browser/Playwright process; select an appropriate HTTP host for those paths. Docker is an option rather than a prerequisite. Keep a small labelled public-demo smoke suite to retain real external integration examples.
- **Acceptance / verification:** The chosen API and UI scenario pass against the controlled target with external demo access disabled, through the relevant adapters; concurrent tests isolate state and cleanup releases owned server/browser resources. Record runtime, failures and maintenance cost before expanding. This would reduce external dependencies, not guarantee zero flakiness. No app, package, container or CI change was implemented.

</details>

## Commit-specific six-skill review — 2026-12-03 (Allure report fixes R71–R76)

<details open>
<summary>Show or hide this section</summary>

Scope: exact staged changes on `docs/allure-report-findings`, based on `287a4d5`: reporter parameter exclusion, failure categories, setup/teardown steps, run-start clearing, booking cleanup and token reuse, their unit tests, README/ARCHITECTURE/DIAGRAMS/CHANGELOG/pipeline comment and this ledger. No dependency, CI behaviour or mobile code changed (the pipeline change is a comment). Reviewed by this agent; `code-review` ran as Claude Code's built-in skill in a forked context. No independent human review is claimed.

| Skill | Outcome | Limits |
|---|---|---|
| Code review | 7 findings. Fixed: setup-failure results deleted and stale results kept when no test reaches `RunAsync`, unlogged `BeginRun` failure, timing-based concurrency test (all under [R75](#r75)); stale counts in this ledger; pre-existing failed-token reuse ([R76](#r76)). Accepted and documented: messageless results fall back to Allure's built-in categories ([R72](#r72)). | – |
| Test review | Fixed: the reporter contract suite now calls `AddParameter(..., excludeFromHistory: true)` for every reporter. Optional (P4, no R-number): `TestRunner`'s excluded timing parameters, the base classes' Setup/Teardown steps and the fixtures' run start are checked only by headed runs, because `Framework.Reporter` is process-wide; the R75 concurrency test's 50 ms window (see R75). 39 affected unit tests and a fresh headed 15/15 run passed. | Mutation checks only for the new tests named in each item. |
| Coverage review | Measured with coverlet (`IncludeTestAssembly`), unit (304 passed, 2 broker skips) + headed app run (15/15). Changed lines covered: `RunStart` 11/11, `BookingCleanup` 12/12 (branches 14/14), `CleanupAuth` 7/7 (8/8), `ApiTestBase` 14/14 (6/6), `UiTestBase` 10/10, `AllureTestReporter` 6/6, `TestRunner` 4/4, fixtures 3/3, `Framework` 6/9. Uncovered: `Framework.cs:73-75`, the logging-only warning callback; the behaviour it serves is tested in `RunStartTests`. | Branch counts merged across the two runs by taking the higher count per line. |
| Documentation review | Fixed: `docs/DIAGRAMS.md` cleanup row (token refresh, error statuses) and the `docs/ARCHITECTURE.md` run-start flow; ledger counts (with code review). README, CHANGELOG, pipeline comment and XML comments match the code. | – |
| Test modernization | No outdated usage. Checked 2026-12-03: Allure [test identifiers](https://allurereport.org/docs/how-it-works-test-identifiers/) and [allure-csharp #414](https://github.com/allure-framework/allure-csharp/pull/414) (excluded parameters), [categories file](https://allurereport.org/docs/how-it-works-categories-file/) / [categories](https://allurereport.org/docs/categories/), [Allure.Xunit 2.15.0](https://www.nuget.org/packages/allure.xunit) (latest for xUnit v2), [Allure.Xunit.v3](https://www.nuget.org/packages/Allure.Xunit.v3/) (3.0.0-preview.1 only). CI uses `allure-commandline` 2.46.1, which reads `categories.json`. Optional: Allure 3 ignores `categories.json` ([migration guide](https://allurereport.org/docs/v3/migrate/)); move the rules to its config if CI ever adopts Allure 3. | Search summaries; pages not all fetched in full. |
| Security review | No vulnerability found. The built-in skill's embedded diff covered the branch's committed changes vs `main`, so the staged diff was reviewed manually against its categories: new log lines carry endpoint and status only (no cookie or token); the warning is redacted; token refresh is limited to one retry on 401/403 to the same client (R64 redirect controls unchanged); results deletion is limited to the configured Allure folder; test tokens are fake. No dependency manifests changed, so the earlier NuGet audit is not rerun. | No dynamic testing; Azure artifact access/retention remains R65. |

</details>

## Allure report check — 2026-12-03

<details open>
<summary>Show or hide this section</summary>

Owner asked to check that the Allure report generates correctly with correct data. Scope: a fresh headed Chromium Release run of `Tests/Tests.csproj` on `docs/verify-r58-r61-r68` at `287a4d5` (framework code as `main` `1603f09`), results collected as CI does (with `categories.json`), report built with the Allure 2.33.0 CLI. Not one of the six review skills; no source file changed.

| Check | Result |
|---|---|
| Generation | Report generated without errors. |
| Counts and statuses | 15 results for 15 TRX results; all passed in both; summary 15/15. |
| Names, suites and tags | Every result has the framework's parentSuite/suite/subSuite (Suites tab: UI Web 8, API 7), tags, host and thread; browser in UI names; theory cases keep their arguments. |
| Steps | Present and passed (1–4 per test). |
| History | **Defect, [R71](#r71):** `historyId` changes every run. |
| Categories | **Defect, [R72](#r72):** both categories contain all tests; built-in failure triage is lost. |
| Durations | **Observation, [R73](#r73):** Allure time includes class setup/teardown (up to 9.9× the body time). |
| API cleanup | **Observation, [R74](#r74):** a cleanup DELETE ended with 403 after a timeout and retry, logged only at Info. |
| Environment / executor | Both widgets are empty; no `environment.properties` or `executor.json` is written. Optional, not logged as a finding. |

**Follow-up (same day):** owner asked to fix all four; R71–R74 are fixed and verified locally (see each item), not yet committed. The ledger now has separate open and blocked/pending tables, and collapsible sections.

**Follow-up — R75:** the owner then saw an empty report. Test discovery (`--list-tests`, IDE test explorers) clears the results folder, logged as [R75](#r75). A full run through `scripts/unix/run_all_tests_gen_report.sh` produced 15 results and a working single-file report (`allure generate --single-file`).

**Closure:** R71–R75 closed on 2026-12-03 after local verification at the owner's request, before being committed. Counts: **76 findings: 70 closed, 0 open, 3 mobile-blocked, 2 implemented with verification pending (R36, R65), 1 not reproduced (R68).**

**Limits:** the hosted CI `allure-report` artifact wasn't opened (artifact download is blocked from this machine, as for R66), so CI behaviour is inferred from identical code and CI's results collection. Failed and broken categorisation used synthetic copies of real results, not real failures.

</details>

## Docker verification — 2026-12-03

<details open>
<summary>Show or hide this section</summary>

Owner asked to verify implemented-but-unverified items using Docker, now available locally. Scope: `main` at `1603f09` (after PRs #45/#46), Docker Desktop 4.19.0 / Engine 23.0.5 on macOS 27.2.1. This was runtime verification only (R66 used the hosted build's logs); no review skill was run and no source file changed.

| Item | Result |
|---|---|
| [R61](#r61) | **Closed.** Resolved and live bindings are loopback-only; localhost 200, host LAN address refused on 9200 and 5601. |
| [R58](#r58) | **Closed.** Live test passes; temporary edits show an existing queue, an unrelated 406 and a closed channel all fail the assertion. |
| [R68](#r68) | Still open (not reproduced). Full unit project with coverage and live brokers: 290 passed, 0 skipped, no hang. CI half of acceptance still pending. |
| [R66](#r66) | **Closed** (owner follow-up, same day). Azure run 170 on `1603f09`: 15/15 web+API tests passed and the `test-logs` artifact was published with one 4,877-byte file. Contents not downloaded; see R66. |
| R36, R65 | Unchanged; owner asked to leave them pending. They need a real Azure Key Vault and identity (R36) or effective Azure artifact access/retention settings (R65). |

**Documentation review (pre-commit, documentation-only exception):** Scope: working-tree changes to `docs/REVIEW.md`, `AGENTS.md`, `docs/CONTRIBUTING.md` and `CHANGELOG.md` on `docs/verify-r58-r61-r68`, based on `1603f09`. Every staged file is Markdown, so under the new AGENTS.md exception only `documentation-review` ran. Checked the new rule against CONTRIBUTING.md and the trigger text, the ledger tables against details and counts (6 active, 64 closed; anchors `#r58`, `#r61`, `#r66`, `#r68` resolve), and README/SECURITY/DIAGRAMS/GETTING_STARTED statements about loopback bindings, broker tests and `test-logs` (still accurate). Fixed during review: the closed-table entries for R34, R60, R67, R69 and R70 still said "this commit" after merging; they now cite `9e933a6` (PR #46), confirmed from that commit's diff. Added a CHANGELOG entry for the rule change and verifications. No new R-number; no remaining documentation findings. `docs/SECURITY.md` still points to R61–R65 for outstanding environment verification, which stays true for R65.

**Limits:** no second physical host for R61 (the LAN-address check from the same host stands in for it); no new hosted CI run was triggered (R66 used the existing run 170). Docker Desktop's VM first had to be fully restarted: it had stopped earlier in the day after a boot that stalled after mounting its disk. Docker Desktop 4.19.0 is old for this macOS version, so updating it is advisable; that is an environment note, not a framework finding. Counts: **70 findings: 64 closed, 1 open (R68), 3 mobile-blocked, 2 implemented with verification pending (R36, R65).**

</details>

## Commit-specific six-skill review — 2026-12-03 (architecture follow-ups)

<details open>
<summary>Show or hide this section</summary>

Scope: exact staged changes on `feat/architecture-review-followups`, based on `9677fe1`: suite-owned configuration, checkout facade, configure-once guard, retention error handling, shared diagnostic body formatting, seven new unit cases, documentation and active/closed review tables. A formatter-only change to KafkaCleanupTests is included. No mobile code, dependency versions or CI behavior changed. Reviewed by this agent using all six skills; no independent/subagent review is claimed.

| Skill | Outcome | Verification / limits |
|---|---|---|
| Code review | No new blocking defect identified. Traced configuration consumers, inheritance/binding, guarded setup, lazy provider caches, retention failure isolation, shared formatting and checkout page/session ownership. Core app-property removal is intentional (R34); consumers now use SuiteSettings. | Reused the matching zero-warning solution build and 288-pass unit run from this task. Configure-once is the chosen process contract, not a multiple-runtime implementation. |
| Test review | New tests assert observable retained log content, inherited settings/env precedence, one successful initialization, rejection without invoking a replacement factory, retry and parallel callers. Unique temp directories/env prefixes are cleaned up; tests do not mutate Framework global state. Checkout retains every business/checkpoint assertion and RunAsync. Kafka change is whitespace only. | Reused 288 passed / 2 live-broker skips and headed checkout on both adapters. Fresh application coverage runs each passed 15/15. File output/redaction is asserted; the console envelope was statically compared rather than checked byte-for-byte by a new test (R67). |
| Coverage review | Measured changed executable lines using the reused final unit Cobertura report plus a fresh application report with IncludeTestAssembly=true; see table below. All reported changed conditions are fully covered. | Two uncovered defensive catch lines remain: RunLog.cs:83 (real undeletable-file path; injected retention failures test the outer boundary) and LogText.cs:19 (unsupported metadata serialization; current sealed scalar metadata cannot normally trigger it). Physical Windows ACL behavior remains unverified under R69. No arbitrary coverage threshold or whole-solution percentage claimed. |
| Documentation review | Fixed remaining R34/R60/R70 guidance in README structure/startup notes, plugin composition guidance and lifecycle diagram; moved the new changelog entry to the top. Active table keeps 9 unresolved items; closed table has 61 IDs descending; all detail anchors/history retained. | 51 local Markdown file targets checked before the final ledger links were added; final link/count checks follow staging. Diagram flow/source checked statically; no rendered Mermaid preview (no installed renderer and browser computer use not approved). |
| Test modernization | Current primary sources support typed application settings, page objects below workflow APIs and explicit ownership. Retain existing xUnit v2/runner pairing with Allure; no dependency migration is required for this change. Coverlet 6.0.2 supports IncludeTestAssembly and VSTest command-line settings, used for the facade measurement. | Sources checked 2026-12-03: Microsoft options and DI guidance, Playwright POM, Allure xUnit prerequisites, Coverlet v6.0.2 documentation, pinned Binder NuGet page. NuGet lists newer versions; no claim that pins are latest, no upgrade performed. |
| Security review | No new security defect identified in the staged scope. Shared LogText retains message/metadata redaction; file continuation escaping and strict retention filename matching remain. Configuration and output paths remain trusted local inputs; no new credential source, process execution, HTTP policy or publication path. | Read-only Core direct/transitive NuGet advisory scan against nuget.org reported no vulnerable packages; other projects were not scanned. Existing remote access/retention and live infrastructure gaps remain R36/R58/R61/R65/R66. No compliance/certification claim. |

### Changed executable-line coverage

Reports: reused `/private/tmp/architecture-review-final-coverage` (288 passed, 2 skips) and fresh `/private/tmp/architecture-commit-app-inclusive` (15/15 passed). The fresh command used `HEADLESS=false BROWSER=chrome PROVIDERS_Ui=playwright dotnet test Tests/Tests.csproj --no-build --no-restore --collect 'XPlat Code Coverage' --results-directory /private/tmp/architecture-commit-app-inclusive -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.IncludeTestAssembly=true`. An earlier fresh run without IncludeTestAssembly passed 15/15 but did not measure facade/fixture code, so it was not used to infer that coverage. Counts below are the union of unique executable sequence-point lines intersecting staged added/modified line ranges, not all physical diff lines. No executable line was added in TestSettings itself.

| File | Covered / measured changed executable lines | Uncovered lines |
|---|---|---|
| `Core/Composition/Framework.cs` | 2/2 | – |
| `Core/Composition/RunInitialization.cs` | 14/14 | – |
| `Core/Configuration/ConfigurationProvider.cs` | 2/2 | – |
| `Core/Logging/Console/ConsoleLoggingService.cs` | 2/2 | – |
| `Core/Logging/Files/RunLog.cs` | 8/9 | 83 |
| `Core/Logging/Files/RunLogFile.cs` | 1/1 | – |
| `Core/Logging/LogText.cs` | 12/13 | 19 |
| `Tests/Configuration/SuiteConfigurationProvider.cs` | 2/2 | – |
| `Tests/Configuration/SuiteSettings.cs` | 3/3 | – |
| `Tests/Fixtures/ApiFixture.cs` | 1/1 | – |
| `Tests/Fixtures/BrowserFixture.cs` | 1/1 | – |
| `Tests/Infrastructure/UiTestBase.cs` | 1/1 | – |
| `Tests/Workflows/SauceDemo/CheckoutFacade.cs` | 10/10 | – |

Changed condition records: RunInitialization.cs:13, LogText.cs:12/:16 and CheckoutFacade.cs:11 each report 100%; other changed lines have no condition record. This does not measure every possible schedule, platform permission failure or application workflow.

### Security control applicability

| Control / boundary | Evidence / outcome |
|---|---|
| Secrets and diagnostic content | Inspected SettingsLoader/provider precedence, LogMetadata.Redacted, shared formatter and existing canary/continuation tests. No issue identified in the changed paths; redaction still occurs independently per sink. |
| Files, retention and availability | Trusted configured directory; unchanged strict project/date/PID filename filter; expected access/IO failures no longer prevent new-file creation. Forced pruning failure tests pass; platform ACL/enumeration behaviors not all exercised. |
| Lifecycle and isolation | Gate is owned once per process; session/client ownership is unchanged. Facade adds no shared browser, retries or exception swallowing. Existing headed success and controlled-failure evidence remains applicable. |
| Dependencies and delivery | No package/source/CI permission changes. `dotnet list Core/Core.csproj package --vulnerable --include-transitive --no-restore --format json` completed against https://api.nuget.org/v3/index.json with no vulnerable Core dependencies reported. No claim about unscanned adapters or organizational delivery controls. |
| Artifact access/retention and external services | Not verified: authenticated Azure artifact contents/policies, live Key Vault, live RabbitMQ, Docker networking and second-host isolation. Existing pending items retain their status. |
| Server authentication, authorization and CSRF | Not applicable to this client-framework refactor; application-under-test server controls were not assessed. No external security scan or exploit attempted. |

Primary guidance checked 2026-12-03: [Microsoft options](https://learn.microsoft.com/en-us/dotnet/core/extensions/options), [Microsoft DI guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines), [Playwright POM](https://playwright.dev/dotnet/docs/pom), [Allure xUnit prerequisites](https://allurereport.org/docs/xunit/), [Coverlet 6.0.2 VSTest options](https://github.com/coverlet-coverage/coverlet/blob/v6.0.2/Documentation/VSTestIntegration.md), [Binder 10.0.12](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Binder/10.0.12) and [OWASP Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html) (event sanitization, preserving application operation on logging failures, verification and log protection). Guidance is applied proportionately; no ASVS/NIST version/control mapping is asserted for this narrow change.

Final pre-commit checks: `dotnet format TestAutomationPlatform.slnx --no-restore --verify-no-changes` passed after the Kafka whitespace correction; `git diff --cached --check` passed; all 70 anchors, 9 active rows, 61 closed rows (descending ID) and 53 local Markdown file targets were validated. No Mermaid rendering, live external services or hosted artifact permissions were verified.

Review fixes were revisited after staging: documentation changes clarify existing code behavior; the Kafka initializer formatter only splits assignments onto separate lines, so matching execution evidence is reused. No new R-number was warranted: documentation follow-ups belong to R34/R60/R70, remaining formatter/permission test limits to R67/R69. Counts remain 70 total, 61 closed, 1 open, 3 mobile-blocked and 5 verification-pending. Closure entries for the five implemented follow-ups refer to this commit without inventing its hash.

</details>

## Verification-pending checkpoint — 2026-12-03

<details open>
<summary>Show or hide this section</summary>

Owner subsequently asked to leave the external verification pending. No external service was provisioned and none of the five pending items was closed.

| Item | Local/reused evidence | Remaining condition |
|---|---|---|
| R36 | Fresh SecretClient-double and precedence tests pass. KEYVAULT_URI and Azure service-principal variables are not configured. | Resolve a placeholder using an authorized real vault/identity; no secret values should be recorded. |
| R58 | Fresh cleanup tests pass; the live broker test explicitly skips. No broker on local 5672, no RABBITMQ_URI and no installed RabbitMQ/Docker command found. | Run the integration case against an authorized broker and verify queue behavior. |
| R61 | Parsed docker-compose.yml with Ruby YAML; ports are exactly 127.0.0.1:9200:9200 and 127.0.0.1:5601:5601. | Resolve/run Compose and check localhost versus an authorized second host on a Docker-capable machine. |
| R65 | Fresh restricted headed failure had Allure status failed and zero attachment references/files; its text log retained Start/Failed/Finish. Reused standard controlled failure has non-empty screenshot/trace. Normal checkout rerun passed 1/1 afterward. | Effective Azure artifact reader permissions/retention and hosted restricted-publication run. |
| R66 | Reused current-branch 15-test log has every Start/Finish pair. GitHub check summaries report historical base revision 9677fe1 build 168 succeeded (340 passed, 2 other results). | Inspect the hosted test-logs artifact itself; successful build status alone does not prove publication because the task can continue on error. |

Fresh selected unit verification: **44 passed, 1 broker-dependent skip**, TRX under `/private/tmp/pending-review-verification`. Restricted expected-failure TRX and verified zero-attachment Allure copy are under `/private/tmp/pending-review-restricted`. Normal checkout restoration passed 1/1. Hosted evidence came from GitHub read-only check-runs for 9677fe1; [Azure build 168](https://dev.azure.com/ravs7880010/62fe7963-9a8f-4454-80d3-c17559db00f5/_build/results?buildId=168) API returned sign-in HTML, and computer use was not approved for Chrome. No Azure content/access/retention claim is made. Earlier summaries remain historical.

</details>

## Architecture implementation — 2026-12-03

<details open>
<summary>Show or hide this section</summary>

- **Scope / authorization:** `feat/architecture-review-followups`, based on `9677fe1`; includes the review-ledger changes already present before branching. Owner requested implementation of R34/R60/R70/R69 and explicitly included R67/R68. Owner authorized native .NET tests and coverage for this branch. Mobile remains deferred. At this implementation checkpoint no commit or push had been requested; the later commit-specific review above records the commit request.
- **Code-review outcome:** R34, R60, R67, R69 and R70 implemented and locally verified, closed in the working tree with evidence in each item. R60 remains a bounded pilot; broader adoption is optional. R68 investigated on the branch and unmodified base; currently not reproduced, no claimed fix. Existing hosted-service checks (R36/R58/R61/R65/R66) remain unchanged. This task is not a six-skill pre-commit gate.
- **Build / checks:** `dotnet build ci.slnf --no-restore -warnaserror -m:1 -nr:false` passed, zero warnings/errors. Formatting completed for the changed C# files via `dotnet format ci.slnf --no-restore --include ...`; `git diff --check` passed. The sandboxed build was cancelled after it stalled; successful builds used approved native execution with MSBuild pipe access.
- **Fresh test evidence:** Final `dotnet test Tests/Unit/Tests.Unit.csproj --no-build --no-restore --collect 'XPlat Code Coverage' --results-directory /private/tmp/architecture-review-final-coverage`: **288 passed, 2 skipped, 0 failed**; skips require live Kafka/RabbitMQ. Cobertura XML retained in that results directory. Full application suite with `HEADLESS=false BROWSER=chrome PROVIDERS_Ui=playwright`: **15/15 passed**, TRX under `/private/tmp/architecture-review-final-ui`. Checkout-only runs with `PROVIDERS_Ui=playwright` and `selenium`: **1/1 each**, headed Chrome, TRX under `/private/tmp/architecture-review-ui`; fixture teardown completed for owned browsers. No unrelated browser surfaces were controlled.
- **Controlled failure:** Temporary checkout probe submitted empty customer details through the facade and failed as expected (`Checkout: Your Information` instead of `Checkout: Overview`). Allure result status is `failed`; non-empty `image/png` and `application/vnd.allure.playwright-trace` attachments were verified and copied to `/private/tmp/architecture-review-failure/allure-results`. The original assertion/call log remains visible. The probe source was then removed; this intentional failure is separate from the passing final regression.
- **R68 comparison:** In an isolated `git archive` of base `9677fe1` at `/private/tmp/architecture-review-baseline-9677fe1`, `dotnet test Tests/Unit/Tests.Unit.csproj --collect 'XPlat Code Coverage' --blame-hang-timeout 45s --blame-hang-dump-type mini --results-directory /private/tmp/architecture-review-baseline-coverage -m:1 -nr:false` completed **281 passed, 2 skipped**. Earlier branch runs with and without the blame collector each completed **287 passed, 2 skipped** before the seventh new unit case. No hang dump exists because no run hung. No hosted CI verification or broker provisioning performed.
- **Current counts:** **70 findings: 61 closed, 1 open (R68), 3 mobile-blocked, 5 implemented with verification pending.** Earlier dated summaries retain their historical counts. No new finding ID was needed for this implementation task.

</details>

## Architectural follow-up — 2026-12-03

<details open>
<summary>Show or hide this section</summary>

### Requested architectural review comments

Owner requested these comments be retained on 2026-12-03, including file logging. This records the requested direction; it does not claim the recommendations have all been implemented.

| Reference | Review comment | Current state / completion criteria |
|---|---|---|
| [R34](#r34) | Move application-specific settings and demo endpoints out of reusable Core; retain generic framework options and the shared settings loader. | Implemented and locally verified; suite-owned settings keep new apps out of Core. |
| [R70](#r70) | Define run lifetime and ownership of configuration, providers and shared resources explicitly. | Implemented the configure-once option for the current process model; independent runtimes remain optional future work. |
| [R60](#r60) | Pilot a checkout facade that exposes business workflows over the existing page objects, keeping business assertions in tests. | Pilot implemented and verified on both adapters; controlled-failure artifacts verified. Broader adoption remains optional. |
| [R66](#r66), [R69](#r69), [R67](#r67) | Persist test-run logging to a configurable local file alongside the selected logging provider, including when Elastic is unavailable. Retain redaction, bounded retention and CI publication. | R66 is already implemented in the current revision; hosted artifact verification remains pending. R69 retention handling and R67 shared formatting are implemented and locally verified. |

- **Skill / scope:** `code-review`; architectural follow-up at `9677fe1` plus the ledger-only working-tree update. Inspected ARCHITECTURE, PLUGIN_ARCHITECTURE, composition and registry, settings, factory caches, UI contracts, boundary checks and SauceDemo checkout orchestration.
- **Outcomes:** Reopened R34 for remaining app-specific configuration, preserving the earlier extraction history; added optional R70 for explicit run ownership; reaffirmed the bounded R60 checkout-facade pilot without authorizing implementation or changing its status. Existing vendor adapters, explicit registration and capability interfaces already provide useful boundaries; no evidence supports a wholesale rewrite or mandatory container dependency.
- **Verification:** Static inspection; Microsoft primary DI guidance checked on 2026-12-03 (linked in R70). No tests, build, measured coverage or performance comparison. Current totals: **70 findings: 56 closed, 6 open, 3 mobile-blocked, 5 implemented with verification pending**.

<a id="r70"></a>
### R70. Make run lifetime and service ownership explicit

- **Implementation / current status — 2026-12-03:** Closed in the uncommitted working tree using the smaller configure-once option. `RunInitialization` serializes setup and rejects a second configuration after success; failed setup may be retried. Framework.Configure uses this gate. Three regressions cover rejection without invoking a replacement factory, retry after failure and concurrent callers (one winner). They pass in the final 288-pass unit run. Process/class/test ownership is documented in ARCHITECTURE; no independent-runtime or DI-container implementation is claimed.

- **Date / skill / scope:** 2026-12-03; `code-review`; architectural inspection at `9677fe1`.
- **Original priority / type / status:** P3; optional architectural recommendation; Open. No failure observed under the documented one-configuration-per-process model.
- **Evidence:** `Core/Composition/Framework.cs:17–23,89–109` keeps mutable process-wide providers/settings/reporter; `Core/Logging/ResultsPublisherFactory.cs:14–16` lazily captures a publisher once; `Core/Logging/LoggingServiceFactory.cs` caches loggers independently. `Core/Http/Playwright/PlaywrightHttpTransportFactory.cs:12–25` owns a process-wide driver until ProcessExit. Reconfiguration is therefore not an atomic replacement of all resolved services; process exit supplies part of the ownership model.
- **Rationale / action:** Before supporting several differently configured runs in one process, introduce an explicit run owner that freezes provider selection, owns shared resources and disposes them at run completion. Resolve dependencies into fixtures/clients at startup and keep browser sessions/API clients scoped per test. A small instance-based runtime is sufficient; adopting a DI container is a separate choice. Until that use case exists, a configure-once guard and explicit lifetime documentation are a smaller option.
- **Acceptance:** Chosen contract is explicit: either reject a second configuration after initialization, or verify independent run instances cannot share stale publishers/loggers/settings and dispose only their owned resources. Preserve current session isolation and report output. No runtime verification performed.
- **Primary guidance:** [Microsoft DI guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines) advises avoiding static service access and defining disposal through service lifetimes. Applying that guidance to this repository is an architectural judgment, not evidence that its current process-scoped design fails.

</details>

## Additional code review — 2026-12-03

<details open>
<summary>Show or hide this section</summary>

- **Scope:** Clean working tree at `9677fe1`; targeted repository inspection of the recently merged run logging, logger composition, HTTP adapters, shared test runner, project dependencies and CI wiring. This was a code review, not a fresh six-skill commit gate or exhaustive repository audit.
- **Outcome:** One new confirmed error-path defect, R69. Existing R67/R68 and verification-pending items remain unchanged; the local coverage hang recorded in R68 has not been established on Linux CI.
- **Verification limits:** Static control-flow inspection only; no build, tests, measured coverage, browser run or external CI inspection performed. Only this ledger was edited. Current totals: **69 findings: 57 closed, 4 open, 3 mobile-blocked, 5 implemented with verification pending**.

<a id="r69"></a>
### R69. Retention failures can disable the new run log

- **Implementation / current status — 2026-12-03:** Closed in the uncommitted working tree. RunLog.Create treats expected retention IO/access failures separately from new writer creation; individual undeletable files are skipped. Two regression cases inject UnauthorizedAccessException and IOException through an internal pruning seam and confirm that the new log still contains the current message. Both pass in the final 288-pass unit run. Physical Windows ACL behavior was not exercised; the injected failure verifies the control-flow fix. Writer creation failures retain the existing outer fallback.

- **Date / skill / scope:** 2026-12-03; `code-review`; repository revision `9677fe1`.
- **Original priority / type / status:** P3; confirmed error-path defect by static inspection; Open.
- **Evidence:** `Core/Logging/Files/RunLog.cs:43` runs retention before constructing the new writer. `DeleteOldLogs` at lines 62–75 catches only `IOException` around deletion. An `UnauthorizedAccessException` deleting an old log (for example a read-only old log on Windows in an otherwise writable directory) escapes to `Open` at lines 102–106, which returns null. `Core/Logging/Files/RunLogSession.cs` then permanently marks the session opened with no file.
- **Consequence:** A housekeeping failure suppresses all file diagnostics for the current run even when a new file could be created. The console warning reports the failure but does not restore logging.
- **Proposed action:** Treat retention as best effort separately from writer creation; handle expected access/enumeration failures, warn once, and still attempt to create the current log. Preserve the existing fallback when writer creation itself fails.
- **Acceptance / verification:** With a writable output directory and an old matching file whose deletion fails, the current run still creates its own file and records messages; inaccessible output directories continue to fall back without failing tests. Add an appropriate platform-aware failure-path check when implementing. No runtime reproduction was performed in this review.

</details>

## Commit-specific six-skill review — 2026-12-03 (R66 run log file)

<details open>
<summary>Show or hide this section</summary>

Scope: the staged R66 change on `feat/run-log-file` (based on `4486cfd`): `Core/Logging/Files/*`, logging configuration/factory/fallback changes, Elastic's disable message, `Framework.Configure`, the CI `test-logs` artifact, the new tests, the four repository review skills in `.claude/skills/` and all affected docs.

| Skill | Outcome | Evidence / remaining limit |
|---|---|---|
| Code review (built-in, medium) | 10 findings. Fixed: lines lost if written while the file opens; held lines dropped silently past the cap (now counted); Elastic's mid-run disable message missing from the log; no tests for `RunLog`'s holding/opening logic (now `RunLogSession` + `RunLog.Create`, 9 tests); unbounded growth of `TestResults/logs` (`KeepLast`, default 20); docs claiming a log for every test project; the R66 "Where" list. Recorded: R67 (double formatting/redaction, optional). Accepted: one flush per line (a few lines per test; keeps the file complete if the run is killed); project name falls back to `test-run` with a custom output folder (documented). | Rerun after the fixes: build with warnings as errors, 281 unit tests, headed web + API 15/15. |
| Test review | New tests assert observable file content (format, levels, categories, metadata JSON, redaction, concurrency, indentation, held-line times, drop marker, re-entrant open, disabled/relative/absolute directory, retention including other projects' files). AAA comments and naming follow the repo conventions; temp folders are unique and deleted. One `Thread.Sleep(20)` is a time separation for an ordering assertion, not synchronization; a correct implementation always passes. | The static `RunLog.Open`/`TestProjectName` and `CreateLogger` wrapping are verified by the real headed run, not unit tests. |
| Coverage review | Measured with coverlet (unit project, Debug, `FullyQualifiedName!~Tests.Unit.Messaging`) on the changed lines: `RunLogSession` 49/49, `Framework` 4/4, `ProviderFallback` 1/1, `FileLogSection` 3/3, `FileLoggingService` 22/24 (pass-through `Inner`/`Configure`), `RunLogFile` 35/50 before the metadata test was added (metadata path then tested; remaining: the ignored `IOException`/`ObjectDisposedException` catches), `RunLog` 36/66 (`Open`, `TestProjectName`, the delete-failure catch: exercised only by real runs), `LoggingServiceFactory.CreateLogger` 1/7 (real runs only). | The full unit project hangs under coverage in the messaging tests: recorded as R68 (not caused by this change; not checked on `main`). Coverage was not re-measured after the metadata test. |
| Documentation review | Checked README (settings table, JSON, Run log file section, tree), ARCHITECTURE, DIAGRAMS, GETTING_STARTED, MOBILE_ARCHITECTURE, PLUGIN_ARCHITECTURE, SECURITY, CONTRIBUTING, AGENTS, CHANGELOG, pipeline comments and XML docs against the code. Fixed: "one file per test project" (Unit/Contract write none), missing `KeepLast`, stale R66 file list and test counts, missing SECURITY note. | `#run-log-file` anchor and relative links checked by reading; no rendered preview. |
| Test modernization | Sources checked 2026-12-03: [Microsoft.Extensions.Logging providers](https://learn.microsoft.com/dotnet/core/extensions/logging-providers) and the [10.0 package](https://www.nuget.org/packages/Microsoft.Extensions.Logging/10.0.0) list no general file provider (only the Azure App Service one), so a small in-house decorator without a new dependency is reasonable. [xUnit v3 capturing output](https://xunit.net/docs/capturing-output) brings back opt-in `[CaptureConsole]`; that would also put console lines in test results, but the earlier review found Allure's xUnit docs exclude v3, so no migration is proposed. | Optional; no new finding beyond the existing runner constraint. |
| Security review | The built-in `security-review` skill could not run: it diffs `origin/HEAD...`, which isn't set in this clone and wouldn't include uncommitted changes. Performed manually on the staged diff with the same scope. Trust boundaries: local files under a configured folder (config/env are trusted inputs), CI artifact publication. Checked: redaction of messages and metadata (tests), log injection per the [OWASP Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html) (CR/LF/NEL/U+2028/U+2029 continue indented, tested), retention deletes only `<project>-<digits>-<digits>-<digits>.log` (tested), publication gated by `publishWebDiagnostics`. Documented in SECURITY: default file permissions, stack traces with local paths, restricted mode doesn't stop text logs. | Other control characters (e.g. ANSI escapes) are not neutralized: low risk for local test logs, not changed. Effective Azure artifact access/retention not checked (as R65). Owner granted an exception on 2026-12-03 for the manual security review instead of the built-in skill run. |

</details>

## Mobile work status — 2026-11-18

<details open>
<summary>Show or hide this section</summary>

At the user's request, **R16, R32 and R33 are Blocked (mobile work deferred)** until mobile work is resumed. Their existing implementations and verification history remain recorded. Closed mobile findings remain closed; shared web/API adapter findings remain active. This is a review-tracking update; pipeline scheduling/configuration is unchanged.

</details>

## Earlier adapter review scope and validation — 2026-11-18

<details open>
<summary>Show or hide this section</summary>

- **Comparison:** `d8d9aee` (last local commit in the November 16 session) to `a45b1d7` (current main at review time), plus working-tree inspection. The reflog confirms the checkout was pulled forward from the earlier main on November 18. The working tree was clean at review time.
- **Change scale:** 64 subsequent commits; 216 changed files; 6,348 additions and 1,055 deletions. The solution expanded from 5 to 17 projects, separating Domain and vendor adapters from Core and adding shared contract/architecture tests.
- **Findings:** R49–R52 are P2 adapter/failure-path gaps; R53 is a P3 documentation consistency issue. These extend the earlier contract-test work; they do not reopen the historical architecture findings.
- **Completed checks:** Restored the newly pulled project dependencies, then built `ci.slnf` with warnings treated as errors: 0 warnings, 0 errors. `git diff --check` passed. No source files were changed by the review.
- **Original static-review limits (before the fixes below):** Tests were not rerun for the initial review. The existing local TRX records 37 passing tests on November 16 and does not validate the newer adapter refactor. No current measured coverage report was available. Verification steps for the new findings are proposed regression checks, not completed executions.
- **Historical summaries below:** The November 16 snapshots retain their original evidence and are now explicitly labelled historical. R53 reconciles them with the current summary and validation below.

</details>

## Current status and verification — 2026-11-18

<details open>
<summary>Show or hide this section</summary>

| State | Findings | Count |
|---|---|---|
| Open; facade workflow migration recommendation | R60 | 1 |
| Blocked at user request; mobile work deferred | R16, R32, R33 | 3 |
| Implemented; live Key Vault, RabbitMQ, Docker isolation and Azure policy verification pending | R36, R58, R61, R65 | 4 |
| Closed; verified security changes in `3b2d62a` | R62–R64 | 3 |
| Closed in the R54–R59 fix pass | R54–R57, R59 | 5 |
| Closed after the earlier framework fix pass | R49–R53 | 5 |
| Closed in earlier reviews | R1–R15, R17–R31, R34–R35, R37–R48 | 44 |
| Total | R1–R65 | 65 |

R49–R53 were fixed and verified in `28b32bf` on `fix/framework-adapter-contracts`, based on `a45b1d7`; that branch has since been merged into main and is included in the new branch base `5636b07`. R25 is closed, as recorded by its existing finding. Mobile work remains blocked until the user resumes it; no mobile tests or CI changes were made in this pass. R36 still requires a real vault/identity; KEYVAULT_URI is not configured.

**Earlier framework-fix validation (reused evidence, not rerun by the five-skill review):** Full solution build passed with warnings treated as errors (0 warnings, 0 errors). The final framework suite passed **191 tests, 0 failed, 2 skipped** (193 total); the skipped cases require live Kafka/RabbitMQ brokers. Controlled vendor-interface tests cover the new broker failure paths without external services. The shared UI suite passed **28 tests, 0 failed, 0 skipped** against Playwright and Selenium in headed Chrome, and fixture cleanup closed its owned browsers. Shell/.NET execution used the user's earlier explicit verification exception. `git diff --check` passed.

**Evidence:** [Summary](../artifacts/framework-fixes-2026-11-18/summary.json), [framework TRX](../artifacts/framework-fixes-2026-11-18/framework-fixes.trx), and [UI contract TRX](../artifacts/framework-fixes-2026-11-18/framework-ui-fixes.trx). These generated local artifacts are ignored by Git. An initial RabbitMQ test-double type-conversion error was corrected before the final passing run.

**Earlier framework-fix coverage boundary:** No instrumented coverage was collected in that earlier run. UI checks used controlled local pages, HTTP checks used loopback servers, and broker failure checks used interface doubles; this does not claim a fresh external-app, live-broker, mobile or Key Vault integration run. The November 16 37-test result below is historical and does not establish current coverage.

</details>

## Five-skill repository review — 2026-11-18

<details open>
<summary>Show or hide this section</summary>

- **Scope:** Revision `8337c0453be7471bdc9ce4067a967cf9a9c14062` plus the working-tree `AGENTS.md` and `docs/CONTRIBUTING.md` pre-commit rules. Inspected implementation, representative scenarios, fixtures, contracts, project/package configuration, CI and documentation using `code-review`, `test-review`, `coverage-review`, `documentation-review` and `test-modernization-skill`. This was a repository review, not just a review of the documentation diff.
- **Outcome:** Six new findings: R54–R57 are P2, R58–R59 are P3. No new P1 finding was identified in the inspected paths. These are additional failure-path and consistency findings; earlier closed findings remain closed.
- **Fresh verification:** `dotnet build ci.slnf --no-restore -m:1 -p:UseSharedCompilation=false -p:TreatWarningsAsErrors=true` passed with zero warnings/errors. `git diff --check` passed. Scanned local Markdown file targets in README, AGENTS and docs; none were missing. Anchor/external-link validity was not exhaustively checked.
- **Execution limits:** No tests were rerun. Existing November 18 TRX files record 191 framework passes, two broker skips and 28 UI contract passes; their summary was generated before the fixes were committed and describes that earlier working tree. These are reused test records, not fresh verification of R54–R59. No instrumented coverage report was found locally. No live broker, Key Vault, external-application or mobile run was performed.
- **Deferrals:** R16/R32/R33 remain blocked at the user's request. R36 still needs live Key Vault verification. R59 permits correcting descriptions of mobile status; it does not resume mobile implementation or execution.

### Coverage gaps and evidence

At the five-skill review, measured line/branch coverage was **unavailable locally**; the subsequent unit-only collection is recorded below. Test counts and a successful build do not establish percentages. CI supplies `--collect "XPlat Code Coverage"` to unit and application suites outside PR runs, but the UI contract invocation in `azure-pipelines.yml` does not receive that option and `Tests/Contract/Tests.Contract.csproj` has no collector reference. Before interpreting reports as browser-adapter coverage, instrument that suite and retain the revision, executed suites, assemblies, exclusions and report provenance. See [Microsoft coverage guidance](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-code-coverage).

| Behavior / risk | Existing evidence | Gap / smallest valuable test | Tracking |
|---|---|---|---|
| Database lifecycle | SQLite tests exercise normal rollback and commit | Inject connection-open, begin-transaction, rollback and disposal failures; verify every owned resource is released and the first failure is preserved | R54 |
| UI provider equivalence | Shared happy-path and ambiguity contracts; earlier 28-pass TRX | Associated labels, `aria-labelledby`, hidden role matches, invalid checkbox targets and prevented checkbox changes | R55, R56 |
| HTTP URL resolution | Shared relative-URL test uses a trailing-slash base | Run identical endpoint cases against both providers with and without a trailing slash | R57 |
| Broker cleanup | Controlled failure tests; environment-gated live tests were skipped in the latest local run | Require RabbitMQ's precise missing-queue response; retain live broker checks for actual protocol behavior | R58 |

These scenario gaps are static inferences from inspected tests, not measured uncovered lines. A native collection command for an authorized follow-up is `dotnet test Tests/Unit/Tests.Unit.csproj --collect "XPlat Code Coverage"`; UI contract collection first needs its collector/configuration wiring and must follow the active execution rules.

### Modernization assessment and roadmap

Research date: **2026-11-18**. The current .NET 10 / xUnit v2 / Playwright 1.64.1 framework already has useful domain boundaries, explicit composition, replaceable adapters, isolated sessions, shared contract tests and controlled failure tests. Retain these choices and improve observable guarantees before considering a broader migration. The recommendations below are review outcomes, not authorization to add packages, provision infrastructure or change CI.

| Current approach | Recommendation and current reference | Effort / risk, prerequisites and acceptance |
|---|---|---|
| Driver-neutral adapters with shared contracts | **Retain and strengthen.** Extend contracts around R55–R57 instead of adding another provider. [Playwright role semantics](https://playwright.dev/dotnet/docs/api/class-locator#locator-get-by-role), [checked-state guarantee](https://playwright.dev/dotnet/docs/api/class-locator#locator-check), [URL resolution](https://playwright.dev/dotnet/docs/api/class-apirequest#api-request-new-context) | Small–medium. Existing Playwright/Selenium implementations must give equivalent outcomes for the added cases without changing intended page-object behavior. |
| Coverage collection omits UI contracts | **Adopt consistent collection and revision-labelled reports.** Keep behavior coverage distinct from execution metrics. [Microsoft guidance](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-code-coverage) | Small. Verify collector compatibility with the current VSTest/xUnit host; retain suite/assembly/exclusion information with the report. Do not introduce an arbitrary percentage threshold. |
| Broker integration tests depend on externally configured services | **Pilot an isolated RabbitMQ fixture.** Reuse existing Docker scripts first, or evaluate [Testcontainers for .NET](https://dotnet.testcontainers.org/modules/rabbitmq/). | Medium; requires Docker-capable CI and an approved broker image. Validate startup readiness, actual test execution, unique resources and cleanup after success/failure. Keep the current setup if compatibility, resource cost or cleanup fails the pilot. No package/version migration was validated in this review. |
| xUnit 2.9.3, runner 2.8.2 and Allure 2.15.0 | **Retain for now.** [Current Allure guidance](https://allurereport.org/docs/xunit/) still states xUnit v3 is unsupported and runner v3 cannot load its reporter. | No migration proposed. Reconsider only after a compatible host/reporter combination demonstrates equivalent results, labels, steps and attachments. |
| .NET 10 target | **Retain the supported LTS target.** [Microsoft's support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) lists .NET 10 as active LTS. | No major-version change justified. This support check does not establish that every installed SDK/runtime/package is on its latest servicing patch. |

**Sequence:** (1) fix R54–R57 with focused regression tests; tighten R58 and correct R59; (2) collect coverage including UI contracts with clear provenance; (3) pilot isolated broker execution if Docker CI capacity is available. Larger runner/tool migrations remain conditional on demonstrated compatibility and benefit. No speed or flake reduction is claimed without measurements. Mobile work remains deferred throughout.

</details>

## R54–R59 implementation and verification — 2026-11-18

<details open>
<summary>Show or hide this section</summary>

Work continues on **`fix/review-r54-r59`**, created from the latest `origin/main` at `5636b07` after the previous adapter branch was merged. Earlier uncommitted AGENTS/contribution rules and this review ledger were preserved. These fixes were committed in `572cad6`; the subsequent security work is recorded separately below.

- **Implemented:** R54–R57 and R59 are verified and closed in this commit. R58's stricter RabbitMQ assertion is implemented, with live protocol verification pending. R16/R32/R33 remain blocked and R36 remains pending.
- **Build:** `dotnet build ci.slnf --no-restore -m:1 -p:UseSharedCompilation=false -p:TreatWarningsAsErrors=true` passed with zero warnings/errors, including the final Selenium checkbox implementation.
- **Framework tests:** `dotnet test Tests/Unit/Tests.Unit.csproj --no-build --no-restore --logger 'trx;LogFileName=review-r54-r59.trx' --collect 'XPlat Code Coverage'` passed **217**, failed **0**, skipped **2** (219 total). The skips require live Kafka/RabbitMQ endpoints. New database failure and HTTP URL-resolution regressions passed.
- **UI contracts:** An initial headed Chrome run passed 38 cases. The final run passed **42**, failed **0**, skipped **0**, including custom ARIA checkbox success/idempotence and failure cases against both adapters. Fixtures dispose their sessions and owned browsers.
- **Execution:** Used the user's earlier shell/.NET verification exception. Initial sandbox attempts aborted before test execution because VSTest could not bind local sockets; the authorized runs outside the sandbox executed successfully.
- **Coverage:** The unit suite produced Cobertura data: **1,249 / 2,733 lines**, **304 / 776 branches** across its reported assemblies. This is a unit-run denominator, including referenced Pages, scenario/host and adapter assemblies, not whole-solution behavior coverage. UI contracts were not instrumented. The final Selenium ARIA follow-up was validated separately; this collection is evidence for the database/HTTP fixes and must not be represented as coverage of that follow-up. The earlier review's missing-report observation remains historical.
- **Limits:** No fresh external-application, live-broker, mobile or live Key Vault test run. Docker and a local RabbitMQ executable are unavailable; R58 remains verification pending. Optional CI coverage wiring and an isolated broker fixture remain recommendations, not implemented changes.
- **Local evidence:** [Summary](../artifacts/review-r54-r59-2026-11-18/summary.json), [framework TRX](../artifacts/review-r54-r59-2026-11-18/review-r54-r59.trx), [unit coverage](../artifacts/review-r54-r59-2026-11-18/coverage.cobertura.xml), [final UI contract TRX](../artifacts/review-r54-r59-2026-11-18/review-ui-r54-r59.trx). Generated artifacts are ignored by Git; the tracked ledger records their scope and results for readers without local artifacts.

</details>

## Commit-specific five-skill review — 2026-11-18 (`572cad6`)

<details open>
<summary>Show or hide this section</summary>

Scope: the staged R54–R59 fixes, regression tests, documentation/review ledger and new AGENTS pre-commit rule on `fix/review-r54-r59`, based on `5636b07`. All five skills were applied to the staged diff and relevant callers/configuration. Earlier repository review conclusions were rechecked rather than treated as a substitute for this review.

| Skill | Outcome | Evidence / remaining limit |
|---|---|---|
| Code review | Database ownership and first-error preservation, provider URL parity, computed role lookup and checkbox postconditions reviewed. The pre-commit review found and corrected an additional R56 enabled-state wait regression. | An unchecked disabled element now waits until enabled; an already checked disabled element remains a no-op. No further defect identified in the inspected changes. Mobile runtime compatibility remains deferred. |
| Test review | Failure injection checks actual resource disposal; loopback checks server-observed URLs; shared UI contracts check real DOM effects and failed state changes. | Added delayed-enable regression. R58 requires the exact exception type and reply code; its live case remains skipped/pending. |
| Coverage review | Reused unit-only Cobertura and TRX evidence, with UI contracts reported separately. No whole-solution or changed-line percentage claimed. | Database factory lines/branches: 100%/100%; DbTestScope: 100%/75% in that unit report. Covered lines do not prove assertion effectiveness. UI contracts are not instrumented and the final checkbox follow-up is outside the unit coverage snapshot. |
| Documentation review | Current CI/device/Selenium descriptions traced to configuration/projects; current and historical test evidence distinguished; stable finding IDs retained. | Local file targets and finding anchors checked. The mobile deferral and live Key Vault/RabbitMQ verification limits remain explicit. |
| Test modernization | Current online guidance rechecked; retain existing contracts and browser-computed accessibility rather than introduce another dependency or migrate runners. | Small follow-ups remain: instrument UI contracts, then pilot isolated broker execution if infrastructure is available. Optional improvements do not block this commit. |

**Final commit checks:** Formatting completed for the changed C# files. The post-review build passed with zero warnings/errors. The fresh headed Chrome contract run passed **44/44**, including the delayed-enable R56 regression; owned sessions/browsers completed fixture cleanup. The earlier **217-pass / 2-skip** framework run and unit coverage were reused because the database/HTTP code and unit assertions are unchanged. Initial formatter attempts could not open sandbox-local named pipes; the authorized outside-sandbox formatter succeeded. No live broker or mobile checks were added.

Modernization sources checked live for this commit: [Selenium computed accessibility properties](https://www.selenium.dev/selenium/docs/api/dotnet/webdriver/OpenQA.Selenium.WebElement.html), [Playwright checked-state/actionability semantics](https://playwright.dev/dotnet/docs/api/class-locator#locator-check), and [Allure xUnit compatibility](https://allurereport.org/docs/xunit/). These support the incremental changes and retaining xUnit v2/runner 2.8.2 while Allure's current documentation excludes v3. No dependency upgrade or broader migration was proposed or performed. The earlier modernization matrix records effort, prerequisites, acceptance criteria and pilot stop conditions.

</details>

## Security review — 2026-11-18

<details open>
<summary>Show or hide this section</summary>

- **Skill / scope:** `security-review`, revision `758bab4045b74f99e3fb74841cd337eb787080e5` on `docs/facade-design-review`, plus current AGENTS/contribution/review-ledger changes. Inspected relevant settings and secret providers, HTTP/UI and logging/reporting adapters, database/broker helpers, run scripts, package manifests/restore assets and pipeline configuration. Assets include service credentials, test data, source, CI identities and diagnostic artifacts. Boundaries include the developer host/network, application endpoints and redirect destinations, logging backend and CI artifact readers.
- **Outcome:** R61–R64 are new P2 security gaps supported by code/configuration and primary documentation; R65 is a P3 optional hardening recommendation. No new P1 finding was identified in the inspected scope. Exposure depends on the prerequisites in each finding; no actual credential theft or externally exposed running deployment was demonstrated. No source, tests, pipeline or infrastructure were modified by this review.
- **Standards:** Consulted [OWASP ASVS 5.0.0](https://asvs.owasp.org/), [NIST SSDF 1.1](https://csrc.nist.gov/projects/ssdf) and relevant vendor/OWASP guidance live on the assessment date. These inform applicable transport, data-handling and delivery topics; this is not a complete ASVS requirement mapping, certification or compliance assessment. CWE-532 is used only for the concrete conditional logging path in R62.
- **Dependency check:** .NET SDK **10.0.404**, `net10.0`, `dotnet list ci.slnf package --vulnerable --include-transitive --no-restore --format json`. The authorized network-enabled run completed across **17 projects** and reported **zero vulnerable packages** in the NuGet advisory response. A separate resolved inventory contains **65 unique package/version pairs** (360 per-project/framework entries). The first sandbox attempt failed DNS lookup and provided no audit result. This uses existing restore assets and NuGet's public advisory feed, not fresh restores or proof of vulnerability absence. Container images, npm/tools, browsers, JDK, OS and a complete native-binary inventory were not audited.
- **Secret inspection:** A bounded pattern scan of tracked working-tree text files up to 1 MB found no private-key headers, GitHub-token shapes or AWS access-key shapes. Four credential-assignment matches were inspected as sample/demo locations, with values omitted from the report. This was not a dedicated secret-scanner run or a Git-history scan. R1's owner action to rotate any previously real historical credential remains unverified; its implementation stays closed and no historical credential was retrieved or reproduced.
- **Verification limits / deferrals:** Static inspection and read-only inventory/advisory checks only; no tests, exploitation, external target scans, pipeline runs or deployment changes. Azure/GitHub permissions, fork secret policy, artifact access/retention and real vault authorization were not inspected remotely. R36/R58 stay verification pending; R16/R32/R33 remain blocked. The facade pilot R60 is not implemented by this security review.
- **Local evidence:** [Summary](../artifacts/security-review-2026-11-18/summary.json), [NuGet advisory result](../artifacts/security-review-2026-11-18/nuget-vulnerabilities.json), [resolved inventory](../artifacts/security-review-2026-11-18/nuget-inventory.json). Generated evidence is ignored by Git; tracked findings below retain the actionable details and limitations.

| Control area / applicability | Inspected evidence | Outcome / next check |
|---|---|---|
| Local service isolation; applicable to the development stack | Docker port bindings with Elasticsearch security disabled | Finding R61; validate loopback-only publishing after remediation. |
| Credential transport and destination scope; applicable when service credentials are configured | Elastic URI/auth construction and HTTP redirect/header defaults | Findings R63/R64; add isolated synthetic-credential contract checks, without probing public sites. |
| Diagnostic confidentiality; applicable when URLs/errors/data contain secrets | ApiException, TestRunner, Elastic fallback and artifact capture/publication | Finding R62; optional hardening R65. Use synthetic canaries for follow-up verification. |
| HTTPS certificate verification; applicable to HTTPS adapters | No IgnoreHTTPSErrors flag in HTTP adapters; Elastic fingerprint/default policy, loopback-only development exception and existing TLS tests inspected | No new certificate-validation bypass identified; R24 stays closed. Tests were not rerun. |
| Secret sourcing and access; applicable to configured secrets | SettingsLoader precedence, environment/composite/Key Vault providers; bounded pattern scan | No new secret-source defect identified in inspected paths. R1 rotation and R36 live authorization remain not verified. |
| Input/command/SQL safety; applicable to reachable inputs | Database parameters and shell quoting; diagnostic command strings are locally constructed | No reachable remote-input injection established in sampled callers. This does not certify arbitrary SQL/commands supplied by trusted test authors. |
| NuGet dependencies; applicable to resolved .NET packages | Successful direct/transitive advisory query and resolved inventory | No vulnerable package reported by that feed; non-NuGet components not verified. |
| CI permissions and artifact governance; applicable to hosted runs | YAML checkout, execution and publication steps only | Remote permission/fork/retention settings not verified. R65 records the artifact-policy recommendation without alleging public artifact access. |
| Server-side authentication, browser security headers and application authorization | This repository is a test client/framework, not the application server | Not applicable as framework implementation requirements; application-under-test assessment requires separate scope. |

</details>

## Security fixes and verification — 2026-11-18

<details open>
<summary>Show or hide this section</summary>

- **Branch / scope:** `fix/security-r61-r65`, created from latest `origin/main` at `758bab4`. The uncommitted six-skill/ledger rules and R60 facade recommendation were carried over. R60 is still open; this pass addresses R61–R65 and does not resume mobile work. The security fixes were committed in `3b2d62a` and merged into main in `c788c61`.
- **Implementation:** Local development port bindings are explicit loopback; remote Elastic connections require HTTPS; HTTP redirects are returned without network replay; framework diagnostics are redacted at sinks/report/error boundaries; sensitive web captures and web CI publishing can be suppressed independently. [Security controls](SECURITY.md) documents intentional behavior changes, scope and operational prerequisites.
- **Build / tests:** The full CI solution build passes with warnings as errors (zero warnings/errors). The initial framework regression passed **252**, skipped **2** live broker cases, failed **0**; the final run, including actual serialized Elastic payload verification, passed **253**, skipped **2**, failed **0** (255 total). The shared headed Chrome UI contracts passed **44/44**. Native execution used the user's existing shell/.NET verification authorization; synthetic security checks targeted only controlled loopback/data pages.
- **Controlled failure evidence:** The isolated headed harness exercised the actual UiTestBase and real Allure writer. Standard mode captured a screenshot and trace; restricted mode collected neither. Both modes disposed owned sessions and browsers. Allure attachment counts were standard=1, restricted=0, and both error JSON records omitted synthetic canaries. The harness first found an unstarted-trace cleanup edge case, fixed by tracking trace startup. Its next attempt assumed Allure filenames followed case UUIDs; correcting only that harness assumption allowed final checks to pass. Generated harness/evidence are ignored, not new production dependencies.
- **Configuration checks:** Parsed Compose YAML confirms loopback-only host bindings. Parsed Azure YAML confirms four web publication tasks are gated and diagnostic capture mode is scoped to the web job; history/download/generation use the same publication parameter. These are static configuration checks, not a successful hosted Azure run or Docker network test.
- **Status / limits:** R62/R63/R64 are closed with the stated local verification. R61 and R65 are implemented with environment verification pending (Docker connectivity and effective Azure publication/access/retention). R36/R58 remain pending and R16/R32/R33 remain blocked. No real secret, external application security probe, live broker/vault test or mobile run was used. No new coverage measurement was collected; the earlier NuGet audit is historical evidence, not rerun here. The first harness restore was stalled by sandbox network lookup and superseded by a successful dependency-cache restore; initial missing import/build errors were corrected before the passing build.
- **Local evidence:** [Summary](../artifacts/security-fixes-2026-11-18/summary.json), [UI contract TRX](../artifacts/security-fixes-2026-11-18/security-ui-r61-r65.trx), [controlled policy results](../artifacts/security-fixes-2026-11-18/policy-results.json). [Final framework TRX](../artifacts/security-fixes-2026-11-18/security-final-r61-r65.trx); artifacts are ignored by Git.

</details>

## Commit-specific six-skill review — 2026-11-18 (security fixes)

<details open>
<summary>Show or hide this section</summary>

**Scope:** Exact staged security changes on `fix/security-r61-r65`, based on `758bab4`, including code, tests, Docker/Azure configuration, security guidance, six-skill review rules and the ledger. Each skill's workflow was applied; earlier repository reviews were not treated as the commit review. Subsequent settings/test/ledger edits were rechecked before committing.

| Skill | Outcome | Evidence / remaining limits |
|---|---|---|
| Code review | Found an R62 follow-up: secret resolution under an ordinary key was not registered, while secret-provider collection names were registered accidentally. Corrected registration at resolution and limited plaintext-field inference to the leaf key. No further supported defect identified in the inspected changes. | Traced settings, diagnostic sinks/errors, transport defaults, lifecycle and publication controls. The missing namespace import and trace cleanup issue from implementation were already resolved. |
| Test review | Reviewed actual secret removal, preserved request data, real Elastic serialization, both transport redirect outcomes and controlled capture/report behavior. Added regressions for opaque secrets under ordinary keys and readable provider names. | New tests use unique values and do not mutate shared secret-provider selection. The earlier 253-pass/2-skip framework run, 44 headed UI passes and controlled failure results are reused for unchanged behavior; fresh follow-up result is recorded below. |
| Coverage review | Existing Cobertura reports predate the security changes and cannot establish current line/branch or changed-line coverage. No percentages claimed for this commit. | Behavior evidence and remaining acceptance checks are mapped in the matrix below. TRX success is execution evidence, not instrumentation. |
| Documentation review | Traced security defaults/options and publication conditions to code/YAML, including loss of automatic redirects, restricted capture scope, native-host redaction limits and unchanged mobile job configuration. | Local Markdown targets, stable R1–R65 IDs/anchors/counts and parsed configuration checked. Docker networking and effective Azure permissions/retention remain unverified, explicitly tracked by R61/R65. |
| Test modernization | Researched current official guidance and retained shared transport contracts, synthetic canaries and explicit artifact policy. No new package, second provider or runner migration is justified by this change. | Comparison and decision below; dependencies/runtime targets are unchanged. |
| Security review | Rechecked data flow from secret sources through logs/report errors, HTTP redirect destinations and Elastic transport setup. R62 registration follow-up fixed; no further supported defect identified in this staged scope. | Existing NuGet audit reused because dependency manifests are unchanged; not rerun. R61/R65 environment checks, R36/R58 live checks and the R1 owner rotation follow-up remain unverified. Mobile findings R16/R32/R33 stay blocked. No external attack/probe performed. |

| Behavior / risk | Test evidence | Remaining gap / smallest useful check |
|---|---|---|
| Registered and URL/header secrets | Synthetic-canary unit tests, actual serialized Elastic payload and real Allure error JSON | Fresh tests cover ordinary-key secret resolution/provider-name distinction. Arbitrary private data and binary traces remain outside text redaction; use restricted capture mode. |
| Redirect credential/body replay | Shared tests return the first 301/302/303/307/308 response; no request reaches the second loopback origin | Reuse these contracts for future providers. No live application security probe needed. |
| Capture and publication policy | Unit callbacks and controlled headed UiTestBase/Allure checks; parsed Azure conditions | R65: execute a hosted parameterized run and inspect effective reader/retention settings. |
| Local service isolation | Exact loopback port bindings validated in parsed Compose YAML | R61: localhost/authorized second-host check on a Docker-capable host. |

| Current approach | Alternative / decision | Benefit, effort/risk and acceptance |
|---|---|---|
| Explicit first-response HTTP policy | **Retain** instead of automatic header/body forwarding; reviewed [Microsoft redirect behavior](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclienthandler.allowautoredirect?view=net-10.0) and [Playwright redirect controls](https://playwright.dev/dotnet/docs/api/class-apirequestcontext#api-request-context-fetch) live on 2026-11-18 | Shared contract now demonstrates no replay. No further migration; a future redirect feature requires explicit destination/method/body acceptance tests. |
| Capture suppression plus independent web publishing parameter | **Retain** instead of trying to rewrite binary trace ZIPs; reviewed [Azure parameter expansion](https://learn.microsoft.com/en-us/azure/devops/pipelines/process/runtime-parameters?view=azure-devops) and [OWASP diagnostic exclusions](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html#data-to-exclude) live | Existing demo defaults preserved. Small local changes verified; hosted verification is still needed under R65 before claiming effective Azure governance. |

**Final commit checks:** The post-review full solution build passed with zero warnings/errors. Fresh settings/redaction tests passed **22/22**, including both new regressions. The earlier **253-pass / 2-skip** framework run, **44/44** headed UI contract result and controlled standard/restricted failure checks are reused for unchanged behavior; they were not rerun as part of this commit review. Formatting completed for the follow-up C# files; whitespace, local file targets and ledger IDs/counts were checked. No current security-diff coverage percentage is available.

**Sequence / stop conditions:** Commit the locally verified fixes and their limits; complete R61's Docker and R65's Azure acceptance checks when those environments are available. Preserve the current policy if a proposed expansion cannot prove credential isolation, capture suppression and trustworthy test failures. No broader modernization or mobile work is authorized by this review.

</details>

## Commit-specific six-skill review — 2026-11-18 (AAA comments)

<details open>
<summary>Show or hide this section</summary>

**Scope:** Staged changes against `c788c61` on `main`: Arrange, Act and Assert comments in all **177 test methods across 52 C# files**, plus this ledger update. Reviewed the staged diff and relevant test bodies, web/mobile/API bases, browser fixture, shared contract fixtures, project/package/build files, solution filter and CI suite/coverage wiring. No executable code, assertion, test name, test data, dependency or pipeline changes are intended. Combined action/assertion expressions retain an explicit `Act & Assert` label; intermediate checks and cleanup are identified without moving statements.

| Skill | Outcome | Evidence / limits |
|---|---|---|
| Code review | No new correctness, compatibility or security defect identified in the changed scope. | C# syntax/token comparison verifies unchanged executable tokens; session ownership, callbacks, configuration and dependency boundaries are untouched. |
| Test review | No new assertion, isolation, synchronization or cleanup defect introduced. | Traced representative scenario, unit, exception, shared-contract and integration patterns. Comments preserve setup supplied by fixtures and existing intermediate assertions. All 177 methods have phase annotations; this is static evidence, not test execution. |
| Coverage review | No changed runtime behavior requiring additional tests; no new scenario gap identified for this comment-only change. | One historical Cobertura report exists under `artifacts/review-r54-r59-2026-11-18/`; it predates the security fixes and has no current-diff coverage value. No measured percentage claimed or fresh instrumentation performed. |
| Documentation review | Comments agree with the inspected actions and assertions. Replaced ambiguous historical security-fix references with `3b2d62a` so this commit does not appear to implement R61–R65. | Checked this ledger's stable finding IDs, detail anchors and counts; the historical commit is present locally. Existing documentation and setup instructions are otherwise unchanged. |
| Test modernization | Retain the current framework and explicit AAA comments; no migration or new tool is warranted by this change. | Current primary-source research and the scoped comparison below support a readability improvement without altering test execution. |
| Security review | No new security weakness identified in the staged comments/ledger. | Inspected added text for sensitive values and checked unchanged code tokens and manifests. This is not a new dependency audit, external scan or compliance assessment; applicability is recorded below. |

**Coverage / behavior matrix:**

| Behavior or risk | Evidence | Gap / smallest useful check |
|---|---|---|
| Test phase readability | All 177 Fact/Theory/custom-Fact method bodies are annotated; representative nested and combined phases inspected. | None identified for this change; check phase accuracy when behavior is changed later. |
| Assertions and execution order | Syntax/token equality against the pre-change source, including attributes and literal values. | No new runtime scenario; no additional test needed for comments. |
| Whole-framework coverage and live integrations | Historical reports and existing R36/R58/R61/R65 acceptance criteria. | Unchanged pending checks remain; this commit does not close them or establish current measured coverage. |

**Modernization comparison and sequence:** Research checked live on **2026-11-18** against [Microsoft's .NET unit-testing guidance](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices#arrange-your-tests), which describes AAA as a readability aid. The installed .NET 10 / xUnit 2.9.3 / runner 2.8.2 / Playwright 1.64.1 package selections are unchanged; no upgrade or support-status claim is made.

| Current approach | Alternative / decision | Benefit, effort/risk and acceptance |
|---|---|---|
| Existing assertions and workflows with explicit phase comments | **Retain** instead of extracting/reordering every inline assertion solely for three visually separate sections. | Makes intent visible with low implementation risk; acceptance is phase annotation completeness and unchanged C# tokens. |
| Existing shared contracts, page objects and fixtures | **Retain** for this commit; R60 remains the separately tracked facade recommendation. | No new migration or pilot follows from comments. First commit the annotated tests; reconsider structure only in authorized behavior/design work. Stop and reassess if a proposed comment edit requires changing execution. |

**Security control applicability:** The relevant changed asset is source documentation. [OWASP logging guidance](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html#data-to-exclude), checked live on **2026-11-18**, supports excluding sensitive values from diagnostic text; no standard control ID or compliance mapping is asserted here.

| Control / boundary | Outcome | Evidence / next check |
|---|---|---|
| Sensitive data in added source comments and review text | No issue identified in inspected additions. | Phase descriptions introduce no credentials, tokens or payload dumps. Existing diagnostic test canaries and data are unchanged. |
| HTTP/TLS, secret resolution, SQL/process inputs, session cleanup and artifact capture | No behavior change; controls not re-certified. | Identical C# tokens and no configuration changes. Existing R61/R65 environment acceptance checks remain pending. |
| Dependencies, package provenance and current advisories | No dependency changes; fresh advisory scan not performed. | Project and central package manifests are unchanged. No claim that dependencies are currently vulnerability-free. |
| Effective CI identity permissions, artifact readers/retention and live services | Not verified; outside this local comment change. | R36/R58/R61/R65 remain verification pending; mobile R16/R32/R33 remain blocked. Server-side application authentication controls are not applicable to these comments. |

**Verification and residual state:** Static C# syntax/token and annotation checks passed for 177 methods in 52 files; whitespace checks passed. `dotnet format TestAutomationPlatform.slnx --no-restore --include Tests` completed successfully (the initial sandbox attempt could not bind its build-host pipe; the permitted retry succeeded). Final staged consistency checks confirm the same comments-only C# scope and valid ledger links, IDs and counts. No tests were executed for this comment-only change, and prior test passes are not presented as a fresh run. Native xUnit/coverage execution is unnecessary for unchanged code and was not substituted with browser checks. No new R-number is warranted: **65 total findings, 57 closed, 1 open (R60), 3 mobile-blocked and 4 verification-pending**, unchanged by this review.

</details>

## Historical status snapshot — 2026-11-16

<details open>
<summary>Show or hide this section</summary>

| State | Findings | Count |
|---|---|---|
| Implemented; Windows verification pending | R25 | 1 |
| Implemented; hosted CI verification pending | R16 | 1 |
| Closed after fixes and verification | R24, R26–R30 | 6 |
| Closed in earlier reviews | R1–R15, R17–R23 | 22 |

Fixes and hosted CI jobs are committed in `5cdb42c` on `fix/review-p1-p2`; no PR has been created. R25 passed on Unix; a scheduled/manual hosted Windows verification job is now configured and awaits its first execution. R16 now has a hosted macOS mobile job and awaits its first successful Azure execution; R30 is closed: the troubleshooting guide now explains explicit UDID selection and stale override cleanup.

**Agent-executed validation:** The user explicitly allowed shell and native .NET verification for this run. Framework unit tests passed: **37 passed, 0 failed, 0 skipped**, including the three TLS regression cases. Targeted checks passed for Unix build failure handling (R25), controlled local/remote Appium proxy routing without global mutations (R26), headed Chrome screenshot failure with valid trace attachment and original exception preservation (R27), and default/explicit UDID serialization (R29). The dedicated browser was closed in fixture cleanup. The earlier full build passed with 0 warnings/errors.

**Evidence:** [Verification summary](../artifacts/review-verification-2026-11-16/summary.json), [unit TRX](../artifacts/review-verification-2026-11-16/verification-unit.trx), and [R27 trace ZIP](../artifacts/review-verification-2026-11-16/r27-trace.zip). These are generated local artifacts in the ignored `artifacts/` directory, not committed files. The isolated harness and scenario JSON evidence are saved alongside them.

**Verification boundary:** Windows script execution was unavailable on this Mac. Proxy checks used controlled HTTP responders that implement Appium session/orientation/quit responses, not a live device cloud. UDID checks verified configuration and serialized capabilities, not two physical devices. API PUT/PATCH execution for R28 remains supported by the user's earlier all-tests-passed report; it was not repeated in this run. No measured coverage was collected.

**Harness setup:** The first native test attempt was blocked by sandbox socket restrictions; the authorized retry outside the sandbox passed. The first browser harness attempt had missing Allure metadata; after adding the required fullName, the rerun passed. Neither setup failure was a product assertion failure.

</details>

## Historical coverage snapshot — 2026-11-16

<details open>
<summary>Show or hide this section</summary>

A TRX report now records 37 passing framework tests, and targeted harness evidence is available above. No Cobertura, OpenCover, or LCOV data was collected, so measured line/branch coverage remains unavailable. Passing results apply only to the stated execution scope.

| Area | Current implementation / evidence | Remaining gap | Tracking |
|---|---|---|---|
| Mobile capability construction | Current configuration and actual Appium capabilities checked with empty and explicit UDID | Optional broader matrix for Android/iOS, web/native, and Firefox | R29 (closed) and follow-up test work |
| Failure artifacts | Headed Chrome check forced screenshot failure, validated the attached trace ZIP, and preserved the original error | No remaining verification for this finding | R27 (closed) |
| Elastic transport security | Probe now reuses client TLS policy; ElasticTlsTests adds three cases for cloud rejection, matching fingerprint, and mismatched fingerprint | Agent ran all three TLS regression cases as part of 37 passing unit tests; loopback bypass boundaries remain optional additional coverage | R24 (closed) |
| API updates | PUT/PATCH tests now GET and compare the persisted record after writing | User reports all tests passed; an echo-only mutation check remains optional additional coverage | R28 (closed) |
| Mobile CI | Hosted macOS Android smoke job configured for scheduled/manual runs; Linux compilation retained | First actual Azure execution, smoke result discovery and artifact publication | R16 (CI verification pending) |

**Original review checks:** Source/configuration tracing and 14 local documentation file-link checks across six Markdown files (none missing). External links and anchors in those documentation files were not checked. Per-finding verification steps below remain outstanding unless marked completed or supported by the user-reported test run above.

---

</details>

## Plug-and-play roadmap

<details open>
<summary>Show or hide this section</summary>

Goal (owner, 2026-11-17): every external library replaceable, plug and play. Direction: **`Core` holds contracts and the engine with no vendor packages; each library sits in its own adapter project under `Core/<Area>/<Vendor>/`; one composition root picks adapters from a `Providers` configuration section; every contract has a second implementation and a shared contract test suite.** xUnit stays the host and `Microsoft.Extensions.*` are accepted platform dependencies (R43, R48). Each phase keeps all tests green and ships as its own PR.

| Phase | Work | Items | Proves |
|---|---|---|---|
| 0 | Dependency inventory, contract list, `docs/PLUGIN_ARCHITECTURE.md` | [R43](#r43) | the scope and rules |
| 1 | Composition root + plugin model; logging and secrets moved onto it; first guardrail tests | [R40](#r40), [R44](#r44), [R46](#r46) | console ↔ Elastic by config only |
| 2 | Reporting contract; Allure and Console reporter adapters | [R39](#r39) | report unchanged; runs without Allure |
| 3 | HTTP transport contract; Playwright and `HttpClient` adapters | [R41](#r41) | API tests without Playwright |
| 4 | Resilience contract (Polly adapter + built-in retry); settings source contract | [R45](#r45), [R44](#r44) | `Core` has no vendor packages |
| 5 | UI contract with capability interfaces and framework assertions; Playwright adapter; one slice, then all web tests | [R42](#r42) | `Pages` and web tests free of Playwright |
| 6 | Selenium web adapter; Appium on the same UI contract | [R47](#r47) | same tests on another driver |
| 7 | xUnit confined to a thin host layer | [R48](#r48) | a later runner move is contained |

---

</details>

## P1: Fix soon

<details open>
<summary>Show or hide this section</summary>

<a id="r24"></a>
### R24. Elastic probe bypasses TLS verification

- **Status:** Closed, 2026-11-16, based on the user-reported passing test run. Fix committed in `5cdb42c` on `fix/review-p1-p2`.
- **Implementation:** The probe now uses ElasticClientFactory and the actual Elastic transport for TLS and authentication. Provider callers pass their profile and fingerprint, and the probe cache separates connection/security configurations. The no-fingerprint development bypass is restricted to loopback URLs. Added ElasticTlsTests for accepted and rejected certificates and whether credentials reach the HTTP server; compiled and passed in the subsequent agent-executed unit test run.
- **Where:** Core/Logging/Elastic/ElasticConnectivity.cs:85 (`Probe`), and the logging/results provider factories.
- **Problem:** The probe accepts any server certificate and sends Basic authentication credentials when configured. Unlike the actual Elastic client, the probe does not apply the selected profile or certificate fingerprint. For a remote HTTPS endpoint, an intercepted connection could expose credentials before the client validates the server certificate.
- **Fix:** Use the same certificate validation policy for the probe and client, including fingerprint validation when configured. Restrict any explicitly enabled development bypass to its intended profile.
- **Verification:** Agent ran `dotnet test Tests/Unit/Tests.Unit.csproj --no-restore --logger "trx;LogFileName=verification-unit.trx"`: 37 passed, 0 failed, 0 skipped, including all three ElasticTlsTests cases. See the saved TRX above.

<a id="r1"></a>
### R1. Elastic password committed in `logging-config.json`

- **Status:** Closed, 2026-11-14 · `676a882`. Credentials are now read from `ELASTIC_USERNAME` / `ELASTIC_PASSWORD` only, and the HTTPS profile uses its own `CertificateFingerprint` setting (it used to pass the password as the fingerprint). **Still to do by the owner:** the old password is in the public git history since `ec92ad9`, so rotate it on whatever cluster used it.
- **Where:** `logging-config.json` (`Elastic.Password`).
- **Problem:** the file contains what looks like a real Elasticsearch password, and the README itself says not to commit credentials. It stays in the git history even after it's removed.
- **Fix:** if the password was ever real, rotate it. Replace it with a placeholder and read the real value from an environment variable (e.g. `ELASTIC_PASSWORD`; see R6). Optionally add a secret scanner (e.g. gitleaks) to CI.

<a id="r2"></a>
### R2. Local logging stack (OpenSearch) vs Elasticsearch client

- **Status:** Closed, 2026-11-14 · `676a882`. Verified: OpenSearch 2.17 answers every write from the 8.12 client with HTTP 406 (`Content-Type … compatible-with=8 is not supported`) while the probe reports it as up. `docker-compose.yml` now runs Elasticsearch 8.15.3 + Kibana; a full run indexed 15 result documents and 2 log entries per test.
- **Where:** `docker-compose.yml` (OpenSearch images), `Directory.Packages.props` (`Elastic.Clients.Elasticsearch` 8.12.0), `Core/Logging/Elastic/*`.
- **Problem:** `docker compose up` starts **OpenSearch**, but `Core` uses Elastic's 8.x .NET client. That client checks that the server identifies itself as Elasticsearch, so it will very likely reject OpenSearch, and the logs silently go to the console fallback instead.
- **Fix:** pick one product. Either switch `docker-compose.yml` to the Elasticsearch + Kibana images, or switch `Core/Logging/Elastic` to `OpenSearch.Client`. Then check end to end that a test run's logs and results show up in the cluster.

<a id="r3"></a>
### R3. Elastic probed several times per test

- **Status:** Closed, 2026-11-14 · `676a882`. The probe is cached per URL, with one logger per index and one publisher per run. API suite with an unreachable Elastic URL: 7.7 s → ~4 s wall-clock.
- **Where:** `Core/Logging/LoggingServiceFactory.cs`, `Core/Logging/ResultsPublisherFactory.cs`, `Core/Logging/Elastic/ElasticLoggingService.cs`, `Core/Logging/Elastic/ElasticConnectivity.cs`; called from `UiTestBase`/`ApiTestBase`/`MobileTestBase` (constructor) and `TestRunner` (after each test).
- **Problem:** with `Provider: "elastic"`, every test instance probes the server three times: in `CreateLogger`, again in `ElasticLoggingService.Configure`, and again in `ResultsPublisherFactory.Create()`. Each probe has a 750 ms timeout, so an unreachable remote URL costs up to about 2 s per test.
- **Fix:** probe once per test run and cache the chosen logger/publisher per index (a `Lazy<>`, as the config providers do). Consider buffering result documents and sending them in bulk at the end of the run.

---

</details>

## P2: Should do

<details open>
<summary>Show or hide this section</summary>

<a id="r61"></a>
### R61. Local logging stack publishes unauthenticated ports beyond loopback

- **Status:** Closed, 2026-12-03. Fixed in `3b2d62a`; runtime-verified on `main` at `1603f09` (Docker Desktop 4.19.0, Engine 23.0.5, macOS 27.2.1).
- **Docker verification — 2026-12-03:** `docker compose config` resolves both ports with `host_ip: 127.0.0.1`. After `docker compose up -d`, `docker inspect` shows `HostIp 127.0.0.1` for 9200 and 5601, and `lsof` shows Docker's listeners only on `127.0.0.1:9200` and `127.0.0.1:5601` (IPv4 loopback; no wildcard or IPv6 listener). `http://127.0.0.1:9200/` and `:5601/` returned 200; the same ports on the host's LAN address were refused (curl exit 7). A separate second machine was not used: the LAN-address check from the host stands in for it, and is sufficient because nothing listens on a non-loopback address. The stack was stopped afterwards (`docker compose down`, volume kept).
- **Prior status / type:** Implemented (verification pending), 2026-11-18; security fixes in `3b2d62a` on `fix/security-r61-r65`. Original `security-review` assessment scope is preserved above.
- **Implementation:** Compose now explicitly binds both ports to 127.0.0.1. Parsed YAML asserts the exact Elasticsearch/Kibana bindings.
- **Verification / remaining checks:** Docker is unavailable here. Verify the resolved Compose configuration and localhost/authorized second-host connectivity on a Docker-capable host before closing.
- **Where:** `docker-compose.yml:14`, `:23` and `:36`.
- **Original trigger / boundary / consequence:** Starting the documented local stack disables Elasticsearch authentication but publishes 9200 and 5601 without a host IP. With Docker's normal binding defaults, another machine able to reach the host ports can access the unauthenticated logging services, including stored results and available administrative operations. Host firewall/daemon settings can mitigate exposure but were not inspected; no running deployment was probed.
- **Existing mitigation:** The file labels this stack local-development-only. That comment does not enforce network isolation.
- **Fix:** Explicitly bind published ports to loopback (for example `127.0.0.1:9200:9200` and `127.0.0.1:5601:5601`). Require an authenticated/TLS deployment for deliberate shared access rather than relying on the development stack.
- **Acceptance / verification:** Inspect resolved Compose bindings and, on a Docker-capable host, confirm localhost access still works while another authorized host cannot connect. No Docker runtime check was performed here.
- **Primary reference:** [Docker publishing behavior and loopback bindings](https://docs.docker.com/engine/network/port-publishing/) states that unspecified host addresses normally publish on all interfaces.

<a id="r62"></a>
### R62. Diagnostic sinks expose credential-bearing URLs and exception messages

- **Status / type:** Closed, 2026-11-18; security fixes in `3b2d62a` on `fix/security-r61-r65`. Original `security-review` assessment scope is preserved above.
- **Implementation:** Added DiagnosticRedactor for URI user information, query values, fragments, common credential fields/headers and registered configuration secrets. API errors, fallback reasons, console/Elastic messages and metadata, report-step failures and native host failure boundaries sanitize diagnostics. Secret-bearing failures have no raw inner exception; requests/responses are not altered.
- **Commit-review follow-up (`code-review`, `security-review`, `test-review`):** Register values at the secret-provider resolution boundary even when the destination key is ordinary; avoid classifying provider-list names as secret values. Added two regressions.
- **Verification / remaining checks:** Synthetic-canary unit tests passed for URI/JSON/header/registered-secret redaction, idempotence, metadata and the host failure. Controlled headed failures showed sanitized console output, and real Allure result JSON omitted the canary in standard/restricted modes. The final 253-pass framework run also verified the actual serialized Elastic request payload excludes synthetic secrets.
- **Where:** `Core/Api/ApiException.cs:5`, `Core/Logging/Elastic/ElasticConnectivity.cs:104`, `Core/Testing/TestRunner.cs:48`, `Core/Logging/Console/ConsoleLoggingService.cs:31`; Elastic logging/results also persist message/reason fields.
- **Original trigger / boundary / consequence:** If an API endpoint contains sensitive query parameters or a configured Elastic URL contains user information, these strings enter exception/fallback messages verbatim. TestRunner logs exception messages and publishes the reason without sanitization, allowing credentials to cross into console/build logs and configured log/result indexes whose readers may have broader access. This is supported by the string construction and sink path, not by an assumption that current public demo credentials are production secrets.
- **Existing mitigation:** Credentials can be supplied through environment/Key Vault providers and default demo endpoints do not require sensitive query strings. Those mechanisms do not redact a secret after it enters a message.
- **Fix:** Use safe URI formatting that removes user information and redacts sensitive query values; centralize redaction at framework diagnostic boundaries for messages/metadata and review native error propagation into test reports. Retain enough sanitized route/status context for debugging. Do not assume a console sanitizer alone removes secrets from Allure/TRX or attached artifacts.
- **Acceptance / verification:** With synthetic canaries only, force failed API/logging paths containing sensitive URL components and verify that console, metadata, Elastic payloads and published report errors omit the canaries while preserving useful diagnostics. These checks are proposed, not executed.
- **Primary references / mapping:** [OWASP logging exclusions](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html#data-to-exclude), [CWE-532](https://cwe.mitre.org/data/definitions/532.html). Artifact content/policy is tracked separately in R65.

<a id="r63"></a>
### R63. Remote Elastic endpoints accept Basic credentials over HTTP

- **Status / type:** Closed, 2026-11-18; security fixes in `3b2d62a` on `fix/security-r61-r65`. Original `security-review` assessment scope is preserved above.
- **Implementation:** ElasticClientFactory rejects non-HTTPS remote endpoints before constructing a client and rejects URL user information. HTTP remains allowed on loopback; ordinary HTTPS/fingerprint validation remains intact.
- **Verification / remaining checks:** Constructor tests passed for rejected remote HTTP (cloud and default insecure profiles), rejected URL credentials and accepted loopback HTTP/remote HTTPS configuration; existing TLS tests passed in the framework run. No real remote endpoint was contacted.
- **Where:** `Core/Logging/Elastic/ElasticClientFactory.cs:33`, `:38` and `:49`; `Core/Logging/Elastic/ElasticConnectivity.cs:97` uses the same factory for its startup probe.
- **Original trigger / boundary / consequence:** The cloud profile accepts an arbitrary configured scheme, and the default insecure profile also accepts a non-loopback URL. When username/password are set with a remote `http://` endpoint, the factory applies Basic authentication without requiring TLS. Credentials can traverse the network in recoverable form, including during the initial probe. HTTPS certificate validation from R24 does not protect an HTTP connection.
- **Existing mitigation:** The secure-local profile rewrites HTTP to HTTPS; correctly configured HTTPS endpoints retain default/fingerprint validation. The no-auth local development stack need not send credentials.
- **Fix:** Reject non-HTTPS authenticated remote endpoints before creating/probing a client. Constrain any intentional plaintext development exception to explicit loopback use and document it; preserve normal TLS/fingerprint behavior.
- **Acceptance / verification:** Isolated construction/probe checks should reject authenticated remote HTTP without sending any request, allow a supported no-auth loopback setup and preserve HTTPS trust-policy tests. Use synthetic credentials; no remote endpoint was tested.
- **Primary reference:** [RFC 7617 security considerations](https://www.rfc-editor.org/info/rfc7617/) explains that Basic authentication does not protect passwords without transport protection such as HTTPS. This is separate from the closed certificate-validation finding R24.

<a id="r64"></a>
### R64. Manual authentication headers can cross redirect destinations

- **Status / type:** Closed, 2026-11-18; security fixes in `3b2d62a` on `fix/security-r61-r65`. Original `security-review` assessment scope is preserved above.
- **Implementation:** HttpClient AllowAutoRedirect=false and Playwright MaxRedirects=0 return the first 3xx response. The common contract/security guide documents the explicit policy for same-origin requests as well.
- **Verification / remaining checks:** Fourteen shared loopback redirect cases passed across both adapters: 301/302/303/307/308, manual Cookie/Authorization/custom key headers in defaults and requests, synthetic bodies, same-origin targets and loops. No request reached the second origin.
- **Where:** `Domain/Api/RestfulBooker/AuthClient.cs:20`; `Core/Http/HttpClientTransport.cs:14` and `:34`; `Core/Http/Playwright/PlaywrightHttpTransport.cs:69`–`:76`.
- **Original trigger / boundary / consequence:** Restful Booker authentication is a manually supplied Cookie header. Both transports retain automatic redirect behavior with no framework origin policy. HttpClient does not clear manually supplied Cookie headers on redirects; Playwright documents request headers applying to redirected requests. If a trusted endpoint returns a redirect to another destination, authentication material can be sent outside the intended origin. No claim is made that the current demo application provides an exploitable redirect or that .NET forwards Authorization identically to Cookie.
- **Existing mitigation:** Original requests normally use configured HTTPS demo URLs. TLS protects each connection but does not authorize a different redirect destination to receive the original credentials.
- **Fix:** Define a shared safe redirect policy, preferably disabling automatic redirects for credential-bearing requests or handling redirects explicitly with origin/scheme checks and sensitive-header removal. Do not forward request bodies or authentication material to untrusted destinations; preserve intentional same-origin behavior with bounded redirects.
- **Acceptance / verification:** Shared HTTP contracts using two controlled local origins should verify that synthetic Cookie/Authorization/custom secret headers never reach an unauthorized destination. Cover same-origin redirects, loops and any supported method/body replay. Do not probe public demo targets for this behavior.
- **Primary references:** [.NET 10 AllowAutoRedirect remarks](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclienthandler.allowautoredirect?view=net-10.0), [Playwright FetchAsync header/redirect options](https://playwright.dev/dotnet/docs/api/class-apirequestcontext#api-request-context-fetch). The documented Playwright options predate installed version 1.64.1.

<a id="r54"></a>
### R54. Database setup and disposal failures can leak connections

- **Status:** Closed, 2026-11-18; verified in `572cad6` on `fix/review-r54-r59`.
- **Implementation:** Connection setup and transaction startup now dispose the acquired connection on failure without masking the setup exception. Scope disposal attempts rollback, transaction disposal and connection disposal independently and rethrows the first failure.
- **Verification completed:** Ten new DbFailureTests cases passed (setup/transaction failures and cancellation, disposal failure combinations, committed cleanup), alongside the existing SQLite tests in the 217-pass framework run.
- **Where:** `Core/Data/DbConnectionFactory.cs:18` and `:26`; `Core/Data/DbTestScope.cs:50`.
- **Original problem / trigger:** A connection is created but not disposed if assigning its connection string or opening it fails; an opened connection is also retained if beginning its transaction throws or is cancelled. During scope cleanup, a transaction-disposal exception prevents connection disposal. Repeated failures can retain provider resources or exhaust a connection pool.
- **Fix:** Retain ownership until each successful handoff. Dispose partially acquired resources on setup failure, attempt transaction and connection cleanup independently, and preserve the original/first failure.
- **Verify:** Inject failures in connection setup/open, transaction creation, rollback and disposal. Assert that all acquired resources receive disposal and that later cleanup errors do not replace the first failure; retain the normal SQLite rollback/commit checks.

<a id="r55"></a>
### R55. Selenium role locators differ from Playwright semantics

- **Status:** Closed, 2026-11-18; verified in `572cad6` on `fix/review-r54-r59`.
- **Implementation:** Replaced hand-built accessible-name inference with WebDriver computed role/label commands. Role candidates are filtered by actual role and ARIA/rendering visibility; explicit overrides, associated labels and aria-labelledby precedence are respected. Transparent elements remain eligible for role lookup.
- **Verification completed:** Shared headed Chrome contracts cover associated labels, aria-labelledby precedence, hidden/ARIA-hidden duplicates, explicit role overrides and transparent role matches against both adapters; see the recorded UI verification results.
- **Where:** `Core/Ui/Selenium/WebDriverLocate.cs:20` and `:30`; compare `Core/Ui/Playwright/PlaywrightElement.cs` role resolution and `Core/Ui/Locate.cs` accessible-name contract.
- **Original problem / trigger:** Selenium's CSS role query includes hidden matches and approximates accessible names from aria-label, text, value or an ancestor label. It misses ordinary associated labels (`<label for="email">Email</label><input id="email">`) and `aria-labelledby`. Switching providers can make an otherwise valid role locator miss its element or become ambiguous because of hidden duplicates.
- **Fix:** Define equivalent accessible-name and hidden-element semantics across providers and implement them for Selenium. Keep the intentional strict ambiguity rule; do not hide the discrepancy by always choosing First.
- **Reference:** [Playwright role locators](https://playwright.dev/dotnet/docs/api/class-locator#locator-get-by-role) match accessible names and exclude ARIA-hidden elements by default; these capabilities predate the installed 1.64.1 version.
- **Verify:** Add shared provider contracts for associated labels, aria-labelledby and visible/hidden role duplicates, and confirm the same intended element is selected by both adapters.

<a id="r56"></a>
### R56. Selenium CheckAsync can succeed without checking the element

- **Status:** Closed, 2026-11-18; verified in `572cad6` on `fix/review-r54-r59`.
- **Implementation:** Selenium validates native checkbox/radio or ARIA checkbox/radio targets, preserves already checked state and verifies the state after a click. Unchecked disabled controls wait until enabled; a prevented state change throws UiException.
- **Verification completed:** Shared contracts cover normal checking, disabled already-checked no-op, invalid targets without clicks, prevented native changes, repeated ARIA checks and prevented ARIA changes against both adapters; see the recorded UI verification results.
- **Where:** `Core/Ui/Selenium/WebDriverElement.cs:42`; compare `IElement.CheckAsync` and the Playwright adapter.
- **Original problem / trigger:** The action clicks any unselected element and returns without checking its type or final selected state. A checkbox whose click handler prevents the state change can therefore produce a successful action while remaining unchecked; a wrong element can also receive a click rather than a checkbox error.
- **Fix:** Validate supported checkbox targets, retain no-op behavior for an already checked checkbox, and verify the checked postcondition after interaction. Return a framework failure when checking did not succeed.
- **Reference:** [Playwright CheckAsync](https://playwright.dev/dotnet/docs/api/class-locator#locator-check) validates the target and checked state after clicking.
- **Verify:** Add shared contracts for an already checked checkbox, a normal unchecked checkbox, a prevented state change and an invalid target. Require equivalent success/failure outcomes and preserve framework exception mapping.

<a id="r57"></a>
### R57. HTTP providers resolve base URLs without trailing slashes differently

- **Status:** Closed, 2026-11-18; verified in `572cad6` on `fix/review-r54-r59`.
- **Implementation:** Playwright now applies the same directory-base convention as HttpClient: append a trailing slash when absent. The factory contract and provider guide document relative, root-relative and absolute resolution.
- **Verification completed:** Sixteen added shared loopback cases passed across both transports, covering trailing/non-trailing path bases, parent-relative and root-relative endpoints, and an absolute URL overriding an unreachable base host.
- **Where:** `Core/Http/HttpClientTransport.cs:16`; `Core/Http/Playwright/PlaywrightHttpTransport.cs:30`; `Tests/Unit/Http/HttpTransportContractTests.cs` relative-URL test.
- **Original problem / trigger:** HttpClientTransport appends a trailing slash to the base URL, while Playwright preserves it. For base `https://host/api` and endpoint `items`, the providers resolve `/api/items` and `/items` respectively. Changing the configured provider can send API calls to a different route. The existing shared test only exercises a base ending in `/`.
- **Fix:** Choose and document one resolution policy, apply it consistently in both factories/transports, and retain absolute-URL handling.
- **Reference:** [Playwright base URL resolution](https://playwright.dev/dotnet/docs/api/class-apirequest#api-request-new-context) explicitly distinguishes a path base with and without a trailing slash.
- **Verify:** Extend loopback contracts with trailing/non-trailing path bases and relative/root-relative/absolute endpoints; assert identical server-observed request paths for both providers.

<a id="r49"></a>
### R49. Selenium silently chooses among ambiguous element matches

- **Status:** Closed, 2026-11-18, verified and committed in `28b32bf` on `fix/framework-adapter-contracts`.
- **Implementation:** Selenium now requires an unambiguous match before checking enabled/visible state. Single-element actions, text/visibility reads and scalar assertions reject multiple matches; collection operations and explicit First remain supported. The contract is documented in IElement/IElementAssertions.
- **Where:** `Core/Ui/Selenium/WebDriverElement.cs:85` (`ActAsync`); compare `Core/Ui/Playwright/PlaywrightElement.cs:20`.
- **Original problem:** When a locator matches multiple actionable elements, the Selenium adapter chooses the first displayed/enabled candidate. The Playwright adapter delegates to a strict locator and rejects ambiguous action targets. Switching the configured driver can therefore turn a selector error into a click or fill on an unintended element. The shared UI contract does not make this difference explicit, and the current contract suite does not exercise ambiguous matches.
- **Fix:** Define a consistent single-element action policy across adapters. Prefer rejecting ambiguous matches and requiring the existing `First` operation when selection of the first match is intentional. Align applicable single-element assertions as well.
- **Verification:** The headed Chrome driver contract run passed 28/28 for Playwright and Selenium. New shared cases cover duplicate click/fill targets, hidden/disabled duplicate matches, scalar reads/assertions, list/count operations and intentional First selection.
- **Reference:** [Playwright locator strictness](https://playwright.dev/dotnet/docs/locators#strictness).

<a id="r50"></a>
### R50. Playwright HTTP transport ignores cancellation

- **Status:** Closed, 2026-11-18, verified and committed in `28b32bf` on `fix/framework-adapter-contracts`.
- **Implementation:** Playwright HTTP requests now own independent native request contexts. Pre-cancelled tokens are checked before context/request creation; in-flight cancellation aborts and drains the owned native operation. Disposing a transport cancels its active contexts without poisoning another request or later reuse after per-request cancellation. Default headers are snapshotted; implicit cookie jars are not retained, matching HttpClientTransport.
- **Where:** `Core/Http/Playwright/PlaywrightHttpTransport.cs:8` (`SendAsync`); compare `Core/Http/IHttpTransport.cs` and `Core/Http/HttpClientTransport.cs`.
- **Original problem:** The Playwright implementation accepts a CancellationToken but never checks or observes it. A request can reach the server even when its token is already cancelled, and cancellation during a request does not interrupt the operation. HttpClientTransport passes the token to send/body-reading operations, so cancellation behavior changes when the transport provider is switched.
- **Fix:** Honor pre-cancelled tokens before starting a request, and define and implement in-flight cancellation and resource cleanup for the Playwright transport. Do not report cancellation while silently leaving an unowned operation or response behind.
- **Verification:** The framework suite passed 191 tests with 2 environment-gated broker skips. Both HTTP implementations passed shared tests for pre-cancelled POST/no server request, cancellation during a gated response, concurrent/future request success and cancellation on transport disposal.

<a id="r51"></a>
### R51. RabbitMQ startup failures leak partially created resources

- **Status:** Closed, 2026-11-18, verified and committed in `28b32bf` on `fix/framework-adapter-contracts`.
- **Implementation:** RabbitMQ startup retains ownership of partial resources and disposes them on every startup exception. Cleanup independently attempts channel close/dispose and connection close/dispose, preserving the first error; startup cleanup cannot mask the original startup exception.
- **Where:** `Core/Messaging/RabbitMq/RabbitMqListener.cs:36` (`StartAsync`) and `:64` (`DisposeAsync`).
- **Original problem:** The connection, channel and temporary queue are acquired before startup completes, with no failure cleanup. If channel creation, queue declaration/binding or BasicConsumeAsync fails (for example, a missing exchange causes binding to fail), StartAsync throws without returning a listener the caller can dispose. The connection and any surviving exclusive queue can remain allocated. During normal disposal, a channel-close exception also skips connection cleanup.
- **Fix:** Keep ownership of partially created resources until startup succeeds and release them on every failure path. Use nested try/finally or equivalent cleanup during disposal so a channel failure cannot prevent connection disposal.
- **Verification:** Six lifecycle regression cases passed using controlled vendor-interface doubles: channel creation, queue declaration, binding and consumer-start failure; cancelled startup; and channel close/dispose failure while still releasing the connection. No live RabbitMQ broker was configured; its separate integration test was skipped.

<a id="r52"></a>
### R52. Valid duplicate Kafka headers can fault the listener and bypass cleanup

- **Status:** Closed, 2026-11-18, verified and committed in `28b32bf` on `fix/framework-adapter-contracts`.
- **Implementation:** Kafka repeated header keys use an explicitly documented last-value-wins projection; null values become empty strings. Fatal consumption errors are observable through Completion and WaitForAsync. Dispose always attempts consumer close/dispose and cancellation-source disposal even when the worker or close operation fails, preserving the first failure.
- **Where:** `Core/Messaging/Kafka/KafkaListener.cs:90` (`ConsumeLoop`) and `:103` (`DisposeAsync`); `Core/Messaging/ReceivedMessage.cs`.
- **Original problem:** Kafka allows repeated header keys, but the listener converts headers directly with ToDictionary. A message with duplicate keys throws ArgumentException, which the KafkaException catch does not handle, terminating the background loop. DisposeAsync then awaits the faulted loop before closing/disposing the consumer and cancellation source, so cleanup is skipped as well. Existing integration coverage uses only a single unique header.
- **Fix:** Define how the framework represents repeated header keys (preserve all values or document an explicit reduction policy), and handle nullable header values consistently. Ensure worker faults are observable and that consumer/cancellation resources are released in finally even when the worker fails.
- **Verification:** Two worker regression cases passed using controlled vendor-interface doubles: duplicate/null headers followed by successful receipt of a later message, and fatal worker failure with prompt wait failure and consumer cleanup even when Close throws. No live Kafka broker was configured; its separate integration test was skipped.
- **Reference:** [Confluent message metadata](https://docs.confluent.io/platform/current/clients/confluent-kafka-dotnet/_site/api/Confluent.Kafka.MessageMetadata.html) documents that duplicate header keys are allowed.

<a id="r25"></a>
### R25. Report scripts can succeed after a failed build

- **Status:** Closed, 2026-11-17 · `5cdb42c`. Verified on the hosted `windows-2025` agent in run 108 (nightly 2026-11-17): `PASS R25: build exit 37 preserved; stale binary present; test command never invoked`.
- **Implementation:** Both shared helpers now return the failed build exit code before invoking dotnet test --no-build. Unix syntax and runtime failure-path checks passed. The WindowsHelperVerification job now runs the isolated PowerShell verification on a hosted windows-2025 agent for scheduled/manual builds; its first execution remains pending.
- **Where:** scripts/unix/_run_playwright_tests.sh:36 and scripts/windows/_run_playwright_tests.bat:30.
- **Problem:** Both helpers record the build exit code but continue with dotnet test --no-build and return the test exit code. If previously compiled tests are available, they can pass even when the current source fails to build, producing a misleading successful run.
- **Fix:** Exit with the build failure before starting tests. Preserve failure status for required result-copy steps as appropriate.
- **Verification:** Unix check passed in an isolated temporary repository with a stale Tests.dll and a controlled dotnet command returning build exit 37: helper returned 37 and never invoked the test command. Windows execution remains pending on the hosted agent. No developer-owned Windows machine is required; the pipeline publishes JSON evidence and helper output as windows-helper-verification.

<a id="r26"></a>
### R26. Mobile setup disables proxies process-wide

- **Status:** Closed, 2026-11-16, after agent-executed targeted verification. Fix committed in `5cdb42c` on `fix/review-p1-p2`.
- **Implementation:** Appium now uses a per-session HttpCommandExecutor. Only loopback sessions receive a direct proxy; remote sessions retain default proxy behavior. No proxy environment variables or process-wide HTTP defaults are modified. Executor is disposed if session creation fails. Compiled and verified with controlled local/remote Appium responders.
- **Where:** Tests/UI/Mobile/Driver/MobileDriverFactory.cs:49 (`DisableProxyForLocalAppium`).
- **Problem:** Every session clears proxy environment variables and replaces global proxy defaults, regardless of Server.Url. A remote Appium server or logging endpoint that requires a corporate proxy can become unreachable; unrelated HTTP clients in the process also inherit the change.
- **Fix:** Scope proxy bypass to the local Appium connection. Preserve proxy configuration for remote Appium URLs and other clients.
- **Verification:** Passed using the actual MobileDriverFactory and two controlled HTTP responders: local session/orientation/quit requests reached Appium directly; remote requests for appium.verification.invalid went through the configured proxy. All proxy environment variables and both global HTTP proxy objects remained unchanged. See r26.json in the local evidence directory.

<a id="r27"></a>
### R27. Screenshot failure prevents trace capture

- **Status:** Closed, 2026-11-16, after agent-executed targeted verification. Fix committed in `5cdb42c` on `fix/review-p1-p2`.
- **Implementation:** Trace capture is attempted in a finally block around screenshot capture/attachment, so screenshot failure cannot skip trace capture. TestRunner still preserves the original test failure. Compiled and verified with an injected screenshot failure in headed Chrome.
- **Where:** Tests/Infrastructure/UiTestBase.cs:83 (`AttachFailureArtifactsAsync`).
- **Problem:** Screenshot capture and attachment happen before trace capture. If either throws, the failure hook exits before saving the trace. Under the default on-failure mode, AttachTraceIfAlwaysOnAsync does not retry, losing diagnostic evidence even when tracing remains usable. This is a distinct failure-path gap in the trace support added for R4; R4 remains closed.
- **Fix:** Attempt screenshot and trace capture independently while preserving the original test failure.
- **Verification:** Passed with a real headed Chrome context and an Allure test case. Closed the page before the deliberately failing test body, forcing screenshot capture to fail. A valid 8,244-byte trace ZIP with six entries was attached, the original exception object was preserved, and browser/context cleanup completed. See r27.json and r27-trace.zip.

<a id="r28"></a>
### R28. API update tests do not verify persistence

- **Status:** Closed, 2026-11-16, based on the user-reported passing test run. Fix committed in `5cdb42c` on `fix/review-p1-p2`.
- **Implementation:** PUT and PATCH tests now GET the created booking after the write and compare the persisted record against the expected update, including unchanged PATCH fields. Compiled; subsequent test run reported passing by the user.
- **Where:** Tests/Api/BookingApiUpdateTests.cs:29 and Tests/Api/BookingApiPatchTests.cs:29.
- **Problem:** The PUT and PATCH tests assert only the write-response body. An endpoint that echoes the expected payload without persisting the update would pass, despite the tests claiming that booking fields were replaced or patched.
- **Fix:** After each successful write, GET the created booking by ID and assert the persisted fields, including unchanged fields for PATCH.
- **Verification:** User reports all tests passed after these fixes, covering the added TLS cases and updated API persistence assertions. The agent did not rerun the suite; no command, counts, browser/device matrix, or test artifacts were supplied.

<a id="r29"></a>
### R29. Shared mobile settings pin a specific emulator

- **Status:** Closed, 2026-11-16, after agent-executed targeted verification. Fix committed in `5cdb42c` on `fix/review-p1-p2`.
- **Implementation:** Restored the shared Device.Udid default to an empty string, preserving local device selection through MOBILE_Device__Udid. This restores the tracked baseline for mobilesettings.json; the prior typed-property changes in MobileOptionsBuilder are preserved. Configuration binding and capability serialization verification passed.
- **Where:** Tests/UI/Mobile/mobilesettings.json:15; Tests/UI/Mobile/Configuration/MobileSettingsProvider.cs; Tests/UI/Mobile/Driver/MobileOptionsBuilder.cs:29.
- **Original problem (corrected; shared default confirmed at `5cdb42c`):** Device.Udid was set to emulator-5554. DEVICE_NAME overrides only Device.DeviceName, so selecting another emulator or physical device through that alias still leaves the explicit UDID targeting emulator-5554.
- **Fix:** Keep the shared UDID default empty and select a specific local device using MOBILE_Device__Udid.
- **Verification:** Passed against current mobilesettings.json and SettingsLoader environment binding: default capabilities omitted both udid/appium:udid; setting MOBILE_Device__Udid=verification-device-1234 produced that exact appium:udid value in actual AppiumOptions capabilities. Environment override was restored afterward. See r29.json.

<a id="r4"></a>
### R4. No Playwright trace on failure

- **Status:** Closed, 2026-11-14 · `e053af8`. New Trace setting (off | on-failure | on; alias TRACE). Checked with a temporarily failing test: screenshot + 76 KB trace attached as application/vnd.allure.playwright-trace; passing tests have no trace; TRACE=on attaches one to every test.
- **Where:** `Tests/Infrastructure/UiTestBase.cs`, `Tests/Fixtures/PlaywrightFixture.cs`.
- **Problem:** a failing UI test only attaches a screenshot. CI failures that don't reproduce locally are hard to diagnose from that alone.
- **Fix:** start `Context.Tracing` for each test (screenshots, snapshots, sources). On failure, stop it into a `trace.zip` and attach that to Allure; on success, discard it. Optionally make this configurable (`Trace: off | on-failure | on`). Already on the ARCHITECTURE roadmap.

<a id="r5"></a>
### R5. API tests leave bookings behind

- **Status:** Closed, 2026-11-14 · `c523e7b`. ApiTestBase.CreateBookingAsync records each booking and DisposeAsync deletes them. Checked: a run created 5 bookings; 4 cleaned up with 201, 1 already deleted by the delete test (405).
- **Where:** `Tests/Api/BookingApi{Post,Get,Patch,Update}Tests.cs`, `Tests/Infrastructure/ApiTestBase.cs`.
- **Problem:** each of these tests creates a booking on the shared Restful Booker demo and never deletes it.
- **Fix:** give `ApiTestBase` a helper (e.g. `CreateBookingAsync`) that records the new ID, and delete the recorded bookings in `DisposeAsync`. Cleanup failures should be logged, never fail the test.

<a id="r6"></a>
### R6. Three hand-written config providers, few env overrides

- **Status:** Closed, 2026-11-14 · `9ec39c5`. SettingsLoader (Microsoft.Extensions.Configuration): JSON, then TESTS_/LOGGING_/MOBILE_ environment variables (__ for nesting), then aliases (BROWSER, HEADLESS, TRACE, ELASTIC_*, APPIUM_URL, DEVICE_NAME). Checked: TESTS_RestfulBooker__Password=wrong breaks exactly the 3 auth tests; TESTS_SauceDemo__BaseUrl redirects the UI tests.
- **Where:** `Core/Configuration/ConfigurationProvider.cs`, `Core/Logging/LoggingConfigProvider.cs`, `Tests/UI/Mobile/Configuration/MobileSettingsProvider.cs`.
- **Problem:** the same load-JSON-then-cache code is written three times, and only `BROWSER`/`HEADLESS` can be overridden from the environment. Credentials and machine-specific values (Appium URL, device name) can only be changed by editing committed files.
- **Fix:** use `Microsoft.Extensions.Configuration` (JSON + environment variables + user-secrets) and bind it to the existing records. Any value then becomes overridable, e.g. `RestfulBooker__Password`, `Elastic__Password`, `Server__Url`. Keep `BROWSER`/`HEADLESS` as aliases. This also helps with R1 and R3.

<a id="r7"></a>
### R7. No `Directory.Build.props`; project settings have drifted

- **Status:** Closed, 2026-11-14 · `4ab0cef`. Directory.Build.props holds the shared settings; EnforceCodeStyleInBuild reports .editorconfig violations in the build; TreatWarningsAsErrors when TF_BUILD/CI is set. Fixed the remaining warnings (MobileDriverFactory nullable flow, PlaywrightDriverFactory param docs). Checked: a file with a block namespace and an unused using fails a CI-mode build.
- **Where:** `Core/Core.csproj`, `Pages/Pages.csproj`, `Tests/Tests.csproj`, `Tests/UI/Mobile/Tests.UI.Mobile.csproj`, `Tests/Desktop/Tests.Desktop.csproj`.
- **Problem:** each project repeats `TargetFramework`/`Nullable`/`ImplicitUsings`, and they've drifted apart: only Core and Mobile set `LangVersion`, and Pages has no `IsPackable`. The `.editorconfig` rules are only checked when someone runs `dotnet format`.
- **Fix:** move the shared properties into a root `Directory.Build.props` and add `EnforceCodeStyleInBuild=true`. Set `TreatWarningsAsErrors=true` for CI builds. First fix the existing nullable warnings in `Tests/UI/Mobile/Driver/MobileDriverFactory.cs` (lines 36, 40, 45; the two in `ElasticClientFactory.cs` were fixed with R1).

<a id="r33"></a>
### R33. Appium's 20 s helper-app install timeout is too short for the hosted emulator

- **Status:** Blocked (mobile work deferred), 2026-11-18, at the user's request.
- **Blocker / scope:** Further mobile framework and hosted emulator investigation/verification is deferred for now. Existing implementation and evidence are retained; this finding is not closed.
- **Resume when:** The user resumes mobile work; continue from the recorded implementation, run history and outstanding verification below.
- **Prior status / evidence:** Implemented (verification pending), 2026-11-17, in `c1e23a8`. Configurable UiAutomator2 timeouts (CI: 120 s); the CI script waits for background compilation, turns off adb install verification and pre-installs Appium's 3 helper apps (timed in `boot-progress.log`). Unit tests for the capability mapping; the script block was checked locally under `set -euo pipefail` with a fake `adb`. **Verify:** a manual run whose smoke test passes. **Run 118 (manual, 2026-11-17):** the fix worked (helpers pre-installed in 19/34/9 s; Appium found them, `sameVersionInstalled`, and started UiAutomator2 in 30 s; boot took 446 s). The session then failed at the next step: Appium auto-downloaded Chromedriver for the device's Chrome 113 and was starting Chrome for the first time when the .NET client's 120 s command timeout (`Server.CommandTimeoutSec`) expired. **Next (parked by the owner on 2026-11-17):** raise `MOBILE_Server__CommandTimeoutSec` on CI and pre-download Chromedriver 113 (`Android.ChromedriverExecutable`). **Follow-up `41d50c8` (2026-11-17, owner asked to resume):** the CI script pre-downloads the Chromedriver matching the device's Chrome, pre-warms Chrome with first-run screens disabled, and raises the client timeout to 300 s (checked locally with a fake `adb` for Chrome 113/131/unknown). **Run 130 (manual, 2026-11-17, `6694a9b`):** boot 405 s, helpers pre-installed, Chromedriver 113.0.5672.63 pre-downloaded for Chrome 113.0.5672.136, warm-up 204 s. The session then failed with `chrome not reachable`: Chromedriver **cleared Chrome's app data** before launching it (its default unless `androidKeepAppData` is set), which threw away the warm-up; the cold Chrome start (from 10:49:46) wasn't answering after about 70 s and Chromedriver gave up. The emulator was also overloaded (35 ANRs, mostly Google services and `com.android.phone`). **Follow-up:** `goog:chromeOptions.androidKeepAppDataDir` follows `Behavior.NoReset` (default true), so the warmed-up Chrome is reused; unit-tested. PR #35 first used `androidKeepAppData`, which Chromedriver rejects (`unrecognized chrome option`), caught by a local run before CI; corrected on `fix/mobile-keep-chrome-data-main` (replaces PRs #35/#36). **Local check (2026-11-17, Apple Silicon, Appium 3.6 + UiAutomator2 8.7.3, Android 14 arm64 emulator, Chrome 113.0.5672.136):** emulator booted in 49 s, smoke test passed in 11 s, device log shows no Chrome data clear. **Verify:** a manual run where the smoke test passes; that closes R33, R32 and R16.
- **Where:** `Core/Mobile/Driver/MobileOptionsBuilder.cs`, `Core/Mobile/Configuration/AndroidSettings.cs`, `scripts/unix/run_mobile_ci.sh`.
- **Problem:** manual run 115 (2026-11-17) was the first where the emulator booted (505 s) and the smoke test ran, but session creation failed: `adb install … appium-uiautomator2-server-v7.7.1.apk timed out after 20000ms`. Appium installs two helper apps when the session starts: `io.appium.settings` took 16.1 s, and the UiAutomator2 server hit the 20 s default. Android was still compiling apps in the background after boot (355 `dex2oat` lines in logcat) on its single vCPU (see R32).
- **Fix:** make the UiAutomator2 timeouts configurable (`adbExecTimeout`, `uiautomator2ServerInstallTimeout`, `uiautomator2ServerLaunchTimeout`; normal defaults locally, about 120 s on CI through `MOBILE_Android__*`). In the CI script, wait for background compilation to settle after boot, turn off install verification, and pre-install Appium's helper apps with plain `adb install` before the session starts, so the session doesn't have to.

<a id="r31"></a>
### R31. Allure history download never finds a report, so every build is "partially succeeded"

- **Status:** Closed, 2026-11-17 · `4304475`. Verified: PR build 109 downloaded history from #108 and succeeded; push build 114 on `main` downloaded from #111 ("Using previous history") and **succeeded**, the first fully successful `main` push build since 99.
- **Where:** `azure-pipelines.yml` (`Download Previous Allure History`, `DownloadPipelineArtifact@2` with `buildVersionToDownload: latestFromBranch`).
- **Problem:** found while checking runs 107 and 108 (2026-11-17). `latestFromBranch` only looks at builds that *succeeded* (plus failed ones, because of `allowFailedBuilds`); *partially succeeded* builds need `allowPartiallySucceededBuilds: true`. The last fully successful `main` build is 99, which ran before the report step existed, so every `main` build since (102–108) downloads from build 99, warns `Artifact allure-report was not found for build 99`, and ends "partially succeeded", which keeps it out of the next build's search too. PR builds (`refs/pull/N/merge`) have no earlier builds at all, so they warn as well. Result: no Allure trends, and no build is ever fully green.
- **Fix:** set `allowPartiallySucceededBuilds: true` and take the history from `refs/heads/main` for every build (PRs and branches then compare against `main`).

<a id="r32"></a>
### R32. Android emulator doesn't finish booting on the hosted Mac within 300 s

- **Status:** Blocked (mobile work deferred), 2026-11-18, at the user's request.
- **Solution review note — 2026-12-08:** still blocked; no change made. Nightly build 177 (2026-12-04, `91dce61`) failed the same way: boot 412 s, the UiAutomator2 server APK pre-install failed after 82 s, Chrome warm-up 206 s, then `chrome not reachable` at session start. Seven of the eight nightlies from 2026-11-27 to 2026-12-04 failed (2026-12-03 passed on the same commit as six of the failures), so the hosted result depends on the agent's speed, not the code. The same smoke test passes locally on Apple Silicon (boot about 49 s). Recommended when mobile work resumes: run `MobileSmoke` on a self-hosted macOS (Apple Silicon) agent, or a device cloud; a hosted Linux agent with KVM is unconfirmed for Microsoft-hosted Azure agents. Until then, `continueOnError: true` on that job would keep the nightly from showing as failed. Owner decision pending.
- **Blocker / scope:** Further mobile framework and hosted emulator investigation/verification is deferred for now. Existing implementation and evidence are retained; this finding is not closed.
- **Resume when:** The user resumes mobile work; continue from the recorded implementation, run history and outstanding verification below.
- **Prior status / evidence:** Implemented (verification pending), 2026-11-17, in `be414c3` and a follow-up on `fix/emulator-boot-progress`. Run 110 (manual, 2026-11-17) did **not** verify it: (1) the new 30-second progress report exited the script silently under `set -e`/`pipefail` when `adb` failed while the device was still offline, so the boot never got its 600 s (fixed: those `adb` calls can no longer fail the script); (2) the emulator still set 1 vCPU (`less than 6 logical cores`) despite `-cores 2` and `hw.cpu.ncore=2`, so on hosted macOS the core count can't be raised (those settings were removed). All software prerequisites were present (.NET 10.0.404, Node 22.23.2, Temurin 17, Appium 2.19.0 + UiAutomator2 4.2.9, SDK/image/AVD, Hypervisor.Framework). **Verify:** the next manual run should show `[boot]` progress lines and either "Android booted in N seconds" or how far it got in 600 s. If 1 core isn't enough, next options: a lighter image (API 30/31 `google_apis`), a self-hosted agent with more cores, or a device cloud. **Runs 115/118:** booted in 505 s / 446 s. **Run 127 (manual, 2026-11-17, `6e774e7`):** device online at 154 s and boot animation done at 186 s, but `sys.boot_completed` never reached 1 within 600 s, so the R33 Chrome steps never ran. Follow-up on `fix/mobile-boot-timeout`: the pipeline sets `BOOT_TIMEOUT_SECONDS=900` and the job limit is 45 minutes. **Verify:** two manual runs that boot and pass the smoke test close R32, R33 and R16.
- **Where:** `scripts/unix/run_mobile_ci.sh` (emulator start and boot wait), `azure-pipelines.yml` (`MobileSmoke`).
- **Problem:** the first hosted run (run 108, nightly 2026-11-17) failed with `Emulator failed to boot within 300 seconds`. The `mobile-results` logs show it isn't a missing-acceleration problem: `acceleration.log` reports Hypervisor.Framework available on the Intel (`osx-x64`) `macos-15` agent, and the emulator ran for the whole 300 s. It was too slow: `emulator.log` says `Running on a system with less than 6 logical cores. Setting number of virtual cores to 1`, rendering is all on the CPU (`-gpu swiftshader`), the emulator window is still created (no `-no-window`), and every run is a cold boot of a heavy Android 14 `google_apis` image. Knock-on: `Publish Mobile Test Results` failed because no TRX was written. Also `NodeTool@0` is deprecated (`UseNode@1`).
- **Fix:** start headless with lighter rendering (`-no-window -gpu swiftshader_indirect`), give the guest 2 cores and more RAM (`-cores 2 -memory 3072`, and `hw.cpu.ncore=2` in the AVD config), allow a longer boot (600 s), log boot progress, and switch to `UseNode@1`. If that still isn't enough, use a lighter system image.

---

<a id="r75"></a>
### R75. Test discovery deletes the previous run's Allure results

- **Status:** Closed, 2026-12-03, after local verification; committed in `8441653` on `docs/allure-report-findings`. `Framework.Configure` no longer calls `BeginRun`. A new internal `RunStart` begins the run once, under a lock, and `Framework.BeginRunOnce()` is called at the start of `TestRunner.RunAsync`; every web, API and mobile test goes through it. Docs updated (README, ITestReporter/AllureTestReporter comments, pipeline comment). **Verification:** 4 new `RunStartTests` (once only; reporter resolved once; concurrent callers wait until clearing has finished; a failing `BeginRun` fails only the first caller) all fail with the guard removed; 301 unit tests pass. With 15 results plus a planted stale file in the Release results folder, `--list-tests` left all 16 in place; the next headed run passed 15/15, removed the stale file and kept all 15 new results (tests run in parallel). The CI solution builds with warnings as errors.
- **Pre-commit review follow-up — 2026-12-03 (`code-review`, `test-review`):** clearing on the first `RunAsync` alone could delete results of tests that fail in setup (fixture or `InitializeAsync`) and never reach `RunAsync`, and left stale results when no test reached it; a `BeginRun` error failed the first test unlogged; the concurrency test relied on a fixed delay. Fixed: `BrowserFixture.InitializeAsync`, the `ApiFixture` constructor and the `UiTestBase`/`ApiTestBase` constructors also call `Framework.BeginRunOnce()`; `RunStart` catches a `BeginRun` failure and reports it (Framework logs a redacted `[Report]` warning to the console and run log); the concurrency test waits until every caller has started (`CountdownEvent`) before observing. **Verification:** with `BROWSER=no-such-browser`, a full run kept all 8 setup-failed UI results next to the 7 passed API results and removed a planted stale file; a UI-only run (no test reached `RunAsync`) also removed it; the setup failures land in "Broken tests (setup, data, framework)". 304 unit tests pass; the concurrency test fails with the lock removed. Residual (optional, P4): the concurrency test still observes over a 50 ms window, so a loaded agent could miss a regression (it can't fail spuriously).
- **Found:** 2026-12-03, confirmed defect, while investigating the owner's report of an empty Allure report ("unknown – unknown", 0 test cases) on `docs/allure-report-findings`, based on `287a4d5`.
- **Where:** `Core/Composition/Framework.cs:99` (`reporter.BeginRun()` in `ConfigureRun`), which runs from each test project's module initializer; `Core/Reporting/Allure/AllureTestReporter.cs:10` (`CleanupResultDirectory`).
- **Problem:** the results folder is cleared when the framework is configured, and that also happens when tests are only discovered, not run. IDE test explorers such as VS Code's Testing panel discover tests in the background after builds, so they silently empty `Tests/bin/<Configuration>/net10.0/allure-results`. Serving that folder, as the README Quick Start suggests (`allure serve Tests/bin/Debug/net10.0/allure-results`), then gives an empty report. The run scripts aren't affected, because they copy the results to `./allure-results` straight after the run. CI isn't affected either, because it copies straight after each `dotnet test`. This is the same discovery side effect R66 avoided for the run log by opening it on first use.
- **Evidence:** `Tests/bin/Debug/net10.0/allure-results` held 0 results. With 3 files in the Release results folder, `dotnet test Tests/Tests.csproj -c Release --no-build --list-tests` (15 tests listed, none run) left 0 files.
- **Fix:** clear the results once, when the first test actually starts (e.g. a thread-safe once-only call at the start of `TestRunner.RunAsync`), not when the framework is configured. Then discovery leaves the previous run's results alone, and every real run still starts clean. Consider also pointing the README's Quick Start at the scripts' `./allure-results`.
- **Verify:** `--list-tests` leaves an existing results folder unchanged; a real run still removes the previous run's results before writing its own, including with tests running in parallel; a unit test covers the once-only behaviour.

<a id="r71"></a>
### R71. Allure historyId changes every run, so per-test history and retries are lost

- **Status:** Closed, 2026-12-03, after local verification; committed in `8441653` on `docs/allure-report-findings`. `ITestReporter.AddParameter` takes `excludeFromHistory`; the Allure reporter sets Allure's `excluded` flag; `TestRunner` passes it for the three timing parameters. **Verification:** new `AllureTestReporterTests` (excluded flag set only when requested; `IdFunctions.CreateHistoryId` equal for different timings, different for another browser) fail with the flag forced off. Two headed web + API runs: 15/15 passed each time and all 15 `historyId`s were identical across the runs; timing parameters are `excluded`, `browser` is not.
- **Found:** Confirmed defect. Found 2026-12-03 by an owner-requested Allure report check (not one of the six review skills) on `docs/verify-r58-r61-r68` at `287a4d5` (Core code identical to `main` `1603f09`): headed Chromium, Release, `Tests/Tests.csproj` 15/15 passed, Allure 2.33.0 CLI, Allure.Net.Commons/Allure.Xunit 2.15.0.
- **Where:** `Core/Testing/TestRunner.cs:83-85` (`AddTiming`), through `Core/Reporting/Allure/AllureTestReporter.cs` `AddParameter`.
- **Problem:** every test gets `Start Time`, `End Time` and `Duration (s)` as Allure parameters. Allure.Net.Commons builds `historyId` from the full name plus all non-excluded parameter values, so a test's `historyId` differs on every run. The report matches results across runs by `historyId`. Each test's History tab, retries, flaky marking and "new failed/passed" information therefore never link to earlier runs. This includes CI, which carries `history/` over from the latest `main` build. Aggregate trend charts still work, because they use counts.
- **Evidence:** `Ping_Should_Return201` and both `Login_Should_ShowError_When_CredentialsInvalid` cases were run twice. With the timing parameters, all three `historyId`s changed between runs; a diff of the full result JSON shows only the timing values (plus start/stop/uuid) differ. With the three `AddParameter` calls temporarily commented out, all three `historyId`s were identical across two runs. The change was reverted (`git status` clean).
- **Fix:** add the timing parameters with Allure's `excluded: true` flag. The flag is documented for "timestamps, random values, and other values that may change across runs by design". That needs an exclusion option on `ITestReporter.AddParameter`, or a separate timing method, implemented by the Allure reporter and ignored by others. Alternatively, drop the parameters, since Allure already shows start, stop and duration.
- **Verify:** two consecutive runs give identical `historyId`s for the same test and parameter set while the timing values are still displayed. A unit test asserts the Allure reporter marks these parameters excluded. After two CI builds on `main`, the report's History tab shows the previous result.

</details>

## P3: Good practice

<details open>
<summary>Show or hide this section</summary>

<a id="r68"></a>
### R68. Messaging unit tests hang when coverage is collected locally

- **Live-broker coverage run — 2026-12-03 (`main` at `1603f09`):** with RabbitMQ 3.13.7 and Kafka 3.8.0 running in Docker (`RABBITMQ_URI`, `KAFKA_BOOTSTRAP` set), `dotnet test Tests/Unit/Tests.Unit.csproj -c Release --collect "XPlat Code Coverage" --blame-hang-timeout 90s --blame-hang-dump-type mini` completed in about 13 s: **290 passed, 0 skipped**, Cobertura report written, no hang and no dump. This is the first local coverage run with the broker integration tests actually running instead of skipped. Still not reproduced, so the item stays open only for the CI half of its acceptance criterion (coverage completing on the hosted Linux agent).

- **Investigation / current status — 2026-12-03:** Open (not reproduced). No speculative messaging or coverage-exclusion change was made. Full coverage on this branch completed with 287 passed / 2 broker skips both with and without the blame collector; after the additional suite-settings regression, final coverage completed with 288 passed / 2 skips. An isolated archive of unmodified base revision `9677fe1` also completed with coverage (281 passed / 2 skips), using SDK 10.0.404. The base run used `--blame-hang-timeout 45s --blame-hang-dump-type mini`; no hang occurred and no dump was generated. Commands/results are recorded in the implementation summary above. This establishes current local completion, not the historical cause or hosted CI behavior. Keep the original observation and capture a dump if it recurs.

- **Status:** Closed, 2026-12-08; not reproduced, no code change. **Hosted check:** Azure build 184 (push to `main` at `ef626d0`, 2026-12-08) ran the full unit project with `--collect "XPlat Code Coverage"` on the hosted Linux agent: 304 passed, 2 skipped (broker tests; no broker in CI), 3 s, Cobertura written, no hang. With the 2026-12-03 local runs this meets both halves of **Verify**. If the hang recurs, reopen with a `--blame-hang` dump.
- **Original status:** Open, 2026-12-03. Found by `coverage-review` during the R66 pre-commit review; verification gap, not a confirmed defect in the messaging code.
- **Where:** `Tests/Unit/Messaging/*` under `dotnet test Tests/Unit/Tests.Unit.csproj --collect "XPlat Code Coverage"` (coverlet.collector 6.0.2, macOS, .NET 10.0.11).
- **Observation:** with coverage on, the test host stayed idle at 0% CPU for 10 minutes and had to be killed. The same project without coverage passes in about 1 s; with coverage and `FullyQualifiedName!~Tests.Unit.Messaging` all 270 other tests pass. Messaging code isn't touched by R66; whether this also happens on `main` or on the Linux CI agent (which collects coverage on main pushes) wasn't checked.
- **Fix:** reproduce on `main`, capture a hang dump (`--blame-hang-timeout 60s --blame-hang-dump-type mini`), then fix the test or listener shutdown path, or exclude the broker integration classes from instrumentation.
- **Verify:** the full unit project completes with coverage locally and in CI.

<a id="r66"></a>
### R66. Test-run logs are not kept anywhere (console only)

- **Owner reconfirmation — 2026-12-03:** Include file logging among the architectural review comments. Reuse R66 because the current revision already implements configurable per-run file logging; complete the outstanding hosted `test-logs` artifact verification and address the separate R69 retention failure. This request adds review comments, with no source implementation change or new verification claim.

- **Status:** Closed, 2026-12-03. Fixed in `349766b` (merged in PR #45, `9677fe1`); hosted publication verified in Azure Pipelines run 170 (pipeline 22, `main` at `1603f09`, individual CI, succeeded).
- **Hosted verification — 2026-12-03:** read through `az devops` (build timeline and step logs). In the Linux web job, "Run Playwright UI + API Tests" reported 15 passed, 0 failed, 0 skipped. "Upload Test Run Logs" (Publish Pipeline Artifacts 1.279.0) succeeded with no issues: "Processed 1 files from /home/runner/work/1/s/TestResults/logs successfully", "Uploaded 4,877 out of 4,877 bytes", "Associated artifact 301 with build 170". The run's artifact list contains `test-logs` with `allure-results`, `allure-report` and the coverage report. **Limit:** the artifact's contents were not downloaded. The CLI's ArtifactTool crashed and the content URL rejected the CLI's credentials (TF400813), so the hosted file's lines are inferred from the same code's local 15-test log, not read. Artifact reader permissions and retention belong to R65 and were not checked.
- **Prior status:** Implemented (verification pending), 2026-12-03, on `feat/run-log-file` (`349766b`). Owner request: write each test run's log to a file and show an example.
- **Implementation:** `Core/Logging/Files`: `RunLog` (one file per run of each test project that logs, `TestResults/logs/<project>-<yyyyMMdd-HHmmss>-<pid>.log`, keeps the newest `KeepLast` = 20; `Create` is testable), `RunLogSession` (opens on the first logger; holds up to 1,000 earlier lines with their times, then reports how many were dropped; keeps lines written while opening), `RunLogFile` (thread-safe, redacted, flushed lines; line breaks incl. NEL/U+2028/U+2029 continue indented; metadata as redacted JSON; write failures ignored) and `FileLoggingService` (decorator added by `LoggingServiceFactory.CreateLogger`). `Framework.Configure`, `ProviderFallback` and Elastic's mid-run disable message also write to it. `File` section in `logging-config.json`; `test-logs` artifact in the web CI job.
- **Verification so far:** Release build of `ci.slnf` with warnings as errors; 281 framework tests passed (26 new), 2 live-broker cases skipped. Headed Chromium web + API run: 15/15 passed, one log with all 15 `[Start]`/`[Finish]` pairs, API cleanups and the Elastic fallback. Forced failure (`TESTS_TodoMvc__BaseUrl` pointed at a missing page): `[Failed]` with Playwright's call log, indented. `dotnet test --list-tests` wrote no file (the IDE's discovery process had created a stray file before the open was deferred). No browsers left running. Changed-line coverage: see the 2026-12-03 review summary.
- **Remaining (resolved 2026-12-03, run 170):** a hosted CI run that publishes the `test-logs` artifact. `Tests/Unit` and `Tests/Contract` create no logger, so they write no log; the mobile job doesn't publish its log while mobile work is deferred (R16).
- **Where (problem):** `Core/Logging/LoggingServiceFactory.cs`, `Core/Logging/Console/ConsoleLoggingService.cs` (console only), `Core/Testing/TestRunner.cs` (the lines that were lost), `azure-pipelines.yml`. **Changed by the fix:** `Core/Logging/Files/*` (new), `Core/Logging/FileLogSection.cs` (new), `LoggingConfig.cs`, `LoggingConfigProvider.cs`, `LoggingServiceFactory.cs`, `ProviderFallback.cs`, `Core/Composition/Framework.cs`, `Core/Logging/Elastic/ElasticLoggingService.cs`, `logging-config.json`, `azure-pipelines.yml`, `Tests/Unit/Logging/RunLog*Tests.cs`.
- **Problem:** with `"Logging": "elastic"` and no Elasticsearch server (the usual local and CI case), every logger falls back to console. xUnit v2 doesn't capture `Console` output, so the `[Start]` / `[Failed]` / `[Finish]`, cleanup, retry and provider-fallback lines are not in the `.trx`, not in Allure and not on disk. After a run there's no log to read.
- **Fix:** keep a plain-text log file per test run (per test process), written next to whichever logging provider is selected: a decorator around `ILoggingService`, added in `LoggingServiceFactory`, so console and Elastic keep working unchanged. Configurable in `logging-config.json` (`File.Enabled`, `File.Directory`), overridable with `LOGGING_File__*`; secrets redacted like every other sink. CI publishes the folder as an artifact.
- **Verify:** unit tests for the writer (lines, levels, redaction, concurrent writes, forwarding to the inner logger); a real web/API run produces a log file with a header and the start/finish lines of every test.

<a id="r65"></a>
### R65. Define an artifact sensitivity and publication policy

- **Status / type:** Implemented (verification pending), 2026-11-18; security fixes in `3b2d62a` on `fix/security-r61-r65`. Original `security-review` assessment scope is preserved above.
- **Implementation:** Added DIAGNOSTIC_ARTIFACTS standard/restricted mode. The shared web base suppresses screenshots/tracing before capture; built-in reporters suppress attachments. Added web-only Azure capture/publication parameters, security guidance and diagrams. Mobile job configuration remains unchanged.
- **Verification / remaining checks:** Controlled headed failures passed through the real web base: standard captured one screenshot/trace and two attachments; restricted started no trace, took no screenshot and attached nothing. Both disposed owned sessions/browsers. Real Allure tests produced one standard attachment, zero restricted attachments and sanitized failure JSON. YAML publication guards were checked statically. Effective Azure access/retention and a hosted parameterized run remain unverified, so this finding stays verification pending.
- **Where:** `Core/Ui/Playwright/PlaywrightUiSession.cs:34`, `Tests/Infrastructure/UiTestBase.cs:86` and `:120`, `Core/Reporting/Allure/AllureTestReporter.cs:34`, `azure-pipelines.yml:158` and `:200`.
- **Original observation / rationale:** Failure capture collects full-page screenshots and traces with screenshots, DOM snapshots and sources; Allure attaches the raw bytes and CI publishes raw results and generated reports. For a future authenticated/non-demo application, captured page/network content may include sensitive data that message redaction in R62 cannot address. Actual artifact reader permissions and retention were not inspected, so their adequacy is unverified rather than assumed insecure.
- **Existing mitigation:** Trace modes include off/on-failure/on; tracing defaults to attaching on failure. Generated output is ignored by Git and temporary trace ZIPs are deleted. These controls do not govern copies already retained in reports or CI artifacts.
- **Recommendation / tradeoff:** Add an explicit capture/publication policy for sensitive suites: configurable screenshot masking or suppression, trace/source capture choices, restricted publication and documented access/retention. Preserve useful diagnostics for normal demo tests. Treat raw traces as sensitive rather than attempting fragile string replacement inside trace ZIPs, and verify effective Azure policies before changing permissions.
- **Acceptance / verification:** An authorized controlled run with synthetic sensitive data should show that the selected policy excludes/masks it, normal failures retain the intended artifacts and owned browsers clean up. Record actual artifact access/retention settings separately. No such run or permission change was performed in this review; mobile work stays deferred.
- **Primary references:** [Playwright trace contents](https://playwright.dev/dotnet/docs/trace-viewer#network), [OWASP logging data exclusions](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html#data-to-exclude).

<a id="r60"></a>
### R60. Move scenario orchestration from page objects to a facade workflow API

- **Implementation / current status — 2026-12-03:** Closed in the uncommitted working tree. `Tests/Workflows/SauceDemo/CheckoutFacade.cs` coordinates cart preparation and exposes checkout operations over the existing pages. CheckoutFlowTests now uses it while retaining every existing intermediate/cart/completion assertion. The facade creates no session and adds no retries/catches; page objects retain report steps and UI mechanics. The pilot passes through Playwright and Selenium in headed Chrome; the full 15-test API/web run also passes. No mobile changes. A temporary missing-customer-details probe failed at the expected overview assertion, preserving the original call log and producing non-empty screenshot and Playwright trace attachments with Allure status `failed`. Evidence is retained under `/private/tmp/architecture-review-failure`; the temporary probe source was removed. The pilot hides the repeated cart preparation while keeping all checkpoints visible; single-page wrapper methods are deliberately small, so no broad migration or measured maintenance benefit is claimed. Broader adoption remains optional.

- **Prior status:** Open, 2026-11-18. Owner-requested architecture improvement; no migration implemented or runtime benefit measured.
- **Source / intent:** The owner requested a review comment to move from Page Object Model to the Facade design pattern. Move the scenario-facing API toward business workflows through a bounded facade pilot; retain useful page/component objects as implementation details during the migration.
- **Where / local evidence:** `Tests/UI/Web/SauceDemo/CheckoutFlowTests.cs` directly coordinates inventory, cart, checkout information, overview and completion pages. `Pages/SauceDemo/InventoryPage.cs`, `CartPage.cs`, `CheckoutInformationPage.cs` and `CheckoutOverviewPage.cs` encapsulate individual page interactions but expose navigation steps to the scenario. `Tests/UI/Web/SauceDemo/SauceDemoTestBase.cs` already shares login setup; compare that existing helper before adding another abstraction.
- **Motivation / consequence:** Multi-page workflow knowledge currently lives in the test. As more scenarios reuse checkout, changes to navigation could require edits across those scenarios. This is a maintainability opportunity, not evidence that the current POM is incorrect or that workflow duplication is already widespread.
- **Proposed change:** Pilot a focused `CheckoutFacade` in a scenario-support folder such as `Tests/Workflows/SauceDemo/`. Let it coordinate the existing driver-neutral pages and expose business operations such as preparing a cart, submitting checkout information and completing an order. Keep app-specific orchestration out of generic Core and preserve the Domain/Pages dependency direction. Return observable state or a small result model so tests retain explicit business assertions and can inspect intermediate outcomes. Preserve `RunAsync`, report steps, failure artifacts and per-test session ownership; the facade must not create shared browser state, swallow failures or add blanket retries.
- **Design rationale / alternatives:** A facade supplies a simpler interface over collaborating objects; page objects encapsulate UI mechanics. These responsibilities can coexist, so deleting all page objects is not an acceptance criterion. Compare the pilot with keeping the current small scenario or extracting a narrow helper. Avoid one application-wide facade that accumulates every feature, and keep lower-level page access available for tests specifically checking an intermediate UI state. References checked 2026-11-18: [Facade intent and tradeoffs](https://refactoring.guru/design-patterns/facade), [Fowler on Page Object responsibilities and layering](https://martinfowler.com/bliki/PageObject.html).
- **Migration / effort:** Small–medium pilot: introduce one checkout facade, migrate the successful checkout scenario and compare readability, repeated workflow code, assertion visibility and failure diagnostics. Broader adoption depends on that comparison. Do not change mobile tests while R16/R32/R33 are deferred.
- **Acceptance / verification:** The migrated scenario expresses business intent without constructing the intermediate checkout pages. Existing cart/content and order-completion assertions remain meaningful; intermediate checkpoints remain possible. Run it through both configured web adapters when authorized, and verify a controlled failure retains useful report steps and artifacts. Reject or revise the pilot if it hides assertions, changes tested behavior, weakens isolation, or merely relocates an equally complex navigation script without a useful API. Record actual results before closing this finding; no tests were run for this documentation addition.

<a id="r58"></a>
### R58. RabbitMQ queue-removal test accepts unrelated exceptions

- **Status:** Closed, 2026-12-03. Fixed in `572cad6`; runtime-verified on `main` at `1603f09` against RabbitMQ 3.13.7 in Docker (`RABBITMQ_URI=amqp://guest:guest@localhost:5672/`, .NET SDK 10.0.400, Release).
- **Live-broker verification — 2026-12-03:** the unmodified integration test passed (all 7 RabbitMQ tests passed, none skipped). Temporary, reverted edits to the check showed the assertion rejects the wrong outcomes: (A) passively checking a queue that still exists failed with "No exception was thrown"; (B1) an unrelated channel error of the same exception type (redeclaring the topic exchange as fanout, 406 PRECONDITION_FAILED) failed with "Expected: 404, Actual: 406"; (B2) a closed checking channel failed the exact-type check (`AlreadyClosedException`). After `git checkout` the file had no diff and the test passed again. A first attempt at (A), re-declaring the `amq.gen-*` name, failed for an unrelated reason (403 reserved prefix) and was discarded. That attempt closed the admin channel, so its `finally` couldn't delete the temporary exchange; the container was removed afterwards.
- **Prior status:** Implemented (verification pending), 2026-11-18; implemented in `572cad6` on `fix/review-r54-r59`.
- **Implementation / evidence:** The passive-declaration check now requires OperationInterruptedException and broker reply code 404. The solution builds with warnings as errors. The live RabbitMQ case was skipped in the framework run because RABBITMQ_URI is unset; neither Docker nor rabbitmq-server is available locally.
- **Remaining verification:** Run the integration case against a broker and confirm missing-queue, existing-queue and unrelated-channel-error outcomes. This item is not closed by compilation or the skipped test.
- **Where:** `Tests/Unit/Messaging/RabbitMqListenerIntegrationTests.cs:39`.
- **Problem / trigger:** `Assert.ThrowsAnyAsync<Exception>` treats every failed passive queue declaration as proof that the queue disappeared. An unrelated error on the checking channel can satisfy the assertion even when queue removal has not been established.
- **Fix:** Assert the broker's specific missing-queue protocol response and let unrelated channel/connection errors fail the check.
- **Verify:** Run against a live broker: the removed queue produces the expected not-found response, an existing queue fails the removal assertion, and an unrelated checking-channel failure is not accepted as successful verification.

<a id="r59"></a>
### R59. Setup and dependency documentation contradicts current implementation

- **2026-12-04 follow-up (documentation review):** Updated the mobile regression filter and Domain reference, and labeled the previous Selenium result in Getting Started as historical. See the SauceDemo commit review.
- **Status:** Closed, 2026-11-18; verified in `572cad6` on `fix/review-r54-r59`.
- **Implementation:** Corrected README, GETTING_STARTED and ARCHITECTURE to describe configured scheduled/manual mobile CI with blocked hosted verification, automatic UDID selection and the optional Selenium web adapter. Updated the package comment and removed the driver-specific Pages label.
- **Verification completed:** Compared wording with pipeline jobs, the empty shared UDID and Selenium/Appium project references. Local Markdown target/anchor checks and git diff --check validate the edited documentation; no mobile execution was needed.
- **Where / evidence:** `README.md:478` says mobile tests are only compiled and hosted agents have no emulator, whereas `azure-pipelines.yml` defines scheduled/manual `MobileSmoke` execution. `docs/GETTING_STARTED.md:24` and `docs/ARCHITECTURE.md` still say the first CI run is pending, although R32/R33 record completed failed attempts. `docs/GETTING_STARTED.md:153` says shared settings expect emulator-5554, whereas `Tests/UI/Mobile/mobilesettings.json` has the empty UDID established by R29. `Directory.Packages.props:29` says Selenium exists only for Appium, whereas `Core/Ui/Selenium/Core.Ui.Selenium.csproj` implements an optional web provider.
- **Original consequence:** Readers receive conflicting explanations of CI readiness, device selection and the purpose of Selenium in the current framework.
- **Fix:** Describe mobile CI as configured for scheduled/manual runs with successful hosted verification blocked/deferred (R16/R32/R33); explain automatic device selection with optional explicit UDID; describe Selenium as the optional web adapter and shared WebDriver basis for Appium. Correcting prose does not resume mobile work or reopen R29/R30.
- **Verify:** Trace replacement text to the pipeline, shared configuration and adapter references; check affected links and remove contradictory current-state claims while preserving dated historical evidence.

<a id="r53"></a>
### R53. Top-level review status and validation summaries are stale

- **Status:** Closed, 2026-11-18, verified and committed in `28b32bf` on `fix/framework-adapter-contracts`.
- **Implementation:** Added a current November 18 status/validation summary reconciled with all 53 finding rows and details. Renamed the old November 16 sections as historical status/coverage snapshots, preserved their original evidence, and recorded the current native test scope separately.
- **Where:** `docs/REVIEW.md`, sections `Current state — 2026-11-16` and `Coverage state — 2026-11-16`; compare the findings table and individual R25, R32, R33 and R36 entries.
- **Original problem:** The top-level summary still describes the November 16 state, including R25 awaiting its first Windows run and a 30-finding status breakdown. Before this review, the ledger already contained 48 findings and marked R25 closed. The dated 37-test result is valid historical evidence, but presenting these snapshots as current obscures newer implementation and verification states.
- **Fix:** Label the November 16 status/coverage sections as historical and add a current summary reconciled with every finding, or refresh the current summaries while retaining the original evidence as history. Keep reported test runs distinct from current locally observed evidence.
- **Verification:** Validated 53 unique table/detail IDs and anchors, 49 closed findings, 3 explicitly blocked mobile findings, and 1 implemented Key Vault finding awaiting live verification. R25 is closed. Current TRX reports distinguish 191 unit/framework passes plus 2 broker skips and 28 headed UI contract passes from the historical 37-test run; no coverage percentage is claimed.

<a id="r30"></a>
### R30. Mobile troubleshooting omits explicit UDID selection

- **Status:** Closed, 2026-11-16, committed in `5cdb42c` on `fix/review-p1-p2`.
- **Where:** `docs/GETTING_STARTED.md` (mobile troubleshooting), `docs/MOBILE_ARCHITECTURE.md` (device configuration).
- **Original problem:** Troubleshooting described DeviceName but did not explain independent UDID selection or how to clear stale overrides.
- **Implementation:** Added macOS/Linux and Windows PowerShell commands for selecting the serial from `adb devices -l`, checking device readiness, and clearing the environment override. Explained that removing an environment override restores the JSON value, so stale JSON UDIDs must also be cleared. Documented that DEVICE_NAME changes DeviceName only, and cross-referenced R29's empty shared default.
- **Verification:** Checked the instructions against SettingsLoader precedence, MobileSettingsProvider aliases, and MobileOptionsBuilder's nonempty-UDID capability handling. R29's agent-executed capability check already verified omission of the default UDID and exact serialization of a different device serial. Documentation file links and whitespace checks passed; no additional product test run was required.

<a id="r8"></a>
### R8. Page methods don't return the next page

- **Status:** Closed, 2026-11-14 · `ad1a51e`. Navigation methods return the next page (LoginAsync → InventoryPage, OpenCartAsync → CartPage, CheckoutAsync → CheckoutInformationPage, FillAndContinueAsync → CheckoutOverviewPage, FinishAsync → CheckoutCompletePage); a rejected login uses LoginExpectingErrorAsync. Tests only create entry pages.
- **Where:** `Pages/SauceDemo/*`, `Pages/Todo/TodoPage.cs`, and the tests that use them.
- **Problem:** tests write `await inventory.OpenCartAsync(); var cart = new CartPage(Page);`. Tests have to know which page comes next, and nothing stops them creating a page the browser isn't on.
- **Fix:** have navigation methods return the next page object, e.g. `Task<CartPage> OpenCartAsync()`, `Task<CheckoutInformationPage> CheckoutAsync()`, `Task<InventoryPage> LoginAsync(...)`.

<a id="r9"></a>
### R9. CSS-class locators

- **2026-12-04 follow-up (code review, test review, test modernization):** The staged SauceDemo details page uses the screen-specific Back to products test ID as a readiness check in the journey. This replaces a class-based scope while guarding the three observed strict-mode failures. See the SauceDemo commit review.
- **Status:** Closed, 2026-11-14 · `beadaa5`. BasePage.TestId(id) with a per-app attribute (SauceDemoPage: data-test; default data-testid), plus GetByRole / GetByPlaceholder. No CSS class or #id selectors remain in Pages/. All 8 UI tests pass.
- **Where:** `Pages/SauceDemo/*` (`.title`, `.inventory_item`, `.cart_item`, …), `Pages/Todo/TodoPage.cs`.
- **Problem:** styling classes change more often than behaviour, so these locators break easily. SauceDemo exposes `data-test` attributes.
- **Fix:** prefer `GetByRole` / `GetByLabel` / `GetByTestId`, with `data-test` configured as the test-id attribute (`Playwright.Selectors.SetTestIdAttribute("data-test")`). Fall back to CSS only when there's no alternative.

<a id="r10"></a>
### R10. Mixed test method naming

- **Status:** Closed, 2026-11-14 · `0419662`. All 16 tests follow Subject_Should_Outcome[_When_Condition] (e.g. Cart_Should_ContainProduct_When_ProductAdded); the rule is in CONTRIBUTING. Allure history restarts once for these tests.
- **Where:** all test classes, e.g. `CanAddBackpackToCart`, `Create_New_Booking_Should_Succeed`, `UserCanCompleteTodoItem`, `Saucedemo_Login_ShouldShowInventory`.
- **Problem:** three naming styles across the suites.
- **Fix:** pick one, e.g. `Subject_Should_Outcome[_When_Condition]`, rename every test, and add the rule to `docs/CONTRIBUTING.md`. Note: renaming resets each test's Allure history (its ID is derived from the full name), so do it in a single change.

<a id="r11"></a>
### R11. Restful Booker auth inside the generic `ApiClient`

- **Status:** Closed, 2026-11-14 · `064182c`. ApiClient methods take optional per-request headers; AuthClient.Headers / GetAuthHeadersAsync build Restful Booker's token cookie; ApiTestBase exposes GetAuthHeadersAsync().
- **Where:** `Core/Api/ApiClient.cs` (`SendRawAsync` sets `Cookie: token=…`), `Core/Api/RestfulBooker/AuthClient.cs`.
- **Problem:** the generic client knows Restful Booker's token-cookie scheme, so a second API that authenticates differently (e.g. a Bearer header) would need changes to the shared client.
- **Fix:** have `ApiClient` accept per-request headers (or an auth strategy). Let the Restful Booker code turn its token into the cookie header, e.g. a `RestfulBookerAuth.Cookie(token)` helper next to `AuthClient`.

<a id="r12"></a>
### R12. Logging index names differ by suite

- **Status:** Closed, 2026-11-14 · `5c0fa57`. API logs now go to api-logs-{date}, the same pattern as ui-web-logs / ui-mobile-logs. Checked against the compose stack (api-logs-* got 19 entries for 7 tests: start, finish, and 5 cleanup lines). **Owner action:** update any Kibana data view or dashboard that used test-logs-*.
- **Where:** `Tests/Infrastructure/ApiTestBase.cs` (`test-logs-…`), `Tests/Infrastructure/UiTestBase.cs` (`ui-web-logs-…`), `Tests/UI/Mobile/Infrastructure/MobileTestBase.cs` (`ui-mobile-logs-…`).
- **Problem:** the API index name doesn't follow the `<project>-logs-` pattern the others use.
- **Fix:** rename it to `api-logs-…`. It was left unchanged on purpose, because existing Elastic dashboards and index patterns use the current names. Update those at the same time.

<a id="r13"></a>
### R13. CI only runs Chrome

- **Status:** Closed, 2026-11-14 · `7a8e003`. Nightly schedule (02:00 UTC, main, only when it changed) runs the web UI tests on Playwright's Chromium, Firefox and WebKit; PRs stay on Chrome. The loop was run locally (Chromium and WebKit pass; Firefox can't start on macOS, a known local issue). **To confirm:** the first nightly run in Azure DevOps.
- **Where:** `azure-pipelines.yml`.
- **Problem:** the framework supports Chromium, Firefox and WebKit, but CI only ever runs `BROWSER=chrome`, so browser-specific breakage goes unnoticed.
- **Fix:** add a scheduled nightly pipeline (or stage) that runs `scripts/unix/run_ui_web_all_browsers.sh` with Playwright's browsers installed. Keep PR runs on Chrome only, so they stay fast.

<a id="r14"></a>
### R14. Allure published as raw results only

- **Status:** Closed, 2026-11-14 · `7a8e003`. Every run publishes an allure-report artifact (Allure CLI 2.46.1) with trends from the previous report on the same branch, plus a single-file allure-report.html. Checked locally: two generations give 2 trend points. **To confirm:** the first pipeline run after merge.
- **Where:** `azure-pipelines.yml` ("Collect Allure Results" / "Upload Allure Results").
- **Problem:** to see the report you have to download the artifact and run `allure serve`, and there's no history to show trends.
- **Fix:** generate the HTML report in the pipeline (`allure generate`) and publish it, e.g. as an artifact or with an Allure report extension. Carry the `history/` folder over from the previous run to get trend charts.

<a id="r15"></a>
### R15. `Tests/Desktop` is an empty project

- **Status:** Closed, 2026-11-14 · `7cd6f22`. Removed the empty project; the docs describe how a FlaUI suite would be added later (Windows only).
- **Where:** `Tests/Desktop/Tests.Desktop.csproj`, `TestAutomationPlatform.slnx`.
- **Problem:** the project is in the solution but has no code, which suggests a capability the framework doesn't have.
- **Fix:** remove it until there's a plan, or add a first FlaUI (UI Automation) test with the same structure as the other suites (Configuration/, Driver/, Pages/<App>/, Infrastructure/DesktopTestBase, <App>/ tests). Note that desktop testing is Windows-only.

<a id="r16"></a>
### R16. Mobile suite not in CI

- **Status:** Blocked (mobile work deferred), 2026-11-18, at the user's request.
- **Blocker / scope:** Further mobile framework and hosted emulator investigation/verification is deferred for now. Existing implementation and evidence are retained; this finding is not closed.
- **Resume when:** The user resumes mobile work; continue from the recorded implementation, run history and outstanding verification below.
- **Prior status / evidence:** Implemented (CI verification pending), 2026-11-16, committed in `5cdb42c` on `fix/review-p1-p2`; no hosted run has been executed by the agent.
- **Where:** `azure-pipelines.yml` (`MobileSmoke`) and `scripts/unix/run_mobile_ci.sh`.
- **Original problem:** CI compiled the mobile project but never executed its tests. Hosted Ubuntu lacks Android emulator hardware acceleration; hosted macOS supports this workflow, so self-hosting or a device cloud is not required for the initial smoke job.
- **Implementation:** A separate `macOS-15` job runs on Schedule/Manual builds. It installs pinned Node.js 22.23.2, Appium 2.19.0 and UiAutomator2 4.2.9, creates an Android 14 emulator, waits for Android and Appium with bounded deadlines, sets the device through `MOBILE_*`, and runs the mobile smoke project. TRX is checked for actual execution and all-passing results. Always-run publishing retains TRX, raw Allure and diagnostics in `mobile-results`; the helper traps exits to stop its owned processes. Linux PR/push checks retain mobile compilation.
- **Verification:** Local validation passed: YAML parsing, mobile job gating/publishing checks, and shell syntax. Four isolated helper scenarios (success, zero tests, test failure, build failure) passed with controlled tool doubles; cleanup stopped all owned processes and removed temporary work. Evidence: `artifacts/mobile-ci-validation/control-flow.json` (generated, ignored). This validates helper control flow, not a real emulator or Azure execution. An actual Azure hosted run remains pending. Close only after a scheduled/manual run executes the smoke test, reports success, publishes mobile results/diagnostics, and completes cleanup.
- **Reference:** [Microsoft's Android emulator guidance](https://learn.microsoft.com/en-us/azure/devops/pipelines/ecosystems/android?view=azure-devops#test-on-the-android-emulator).

<a id="r20"></a>
### R20. No retry for transient navigation errors

- **Status:** Closed, 2026-11-14 · `95440c4`. BasePage.GotoAsync retries net::ERR_* navigation failures up to twice. Checked with Playwright routing: 2 simulated connection resets, then the page loads; 3 resets, then it fails with net::ERR_CONNECTION_RESET.
- **Where:** `Pages/SauceDemo/LoginPage.cs`, `Pages/Todo/TodoPage.cs` (`OpenAsync`), `Tests/Infrastructure/UiTestBase.cs`.
- **Problem:** on 2026-11-14 two UI tests failed once with `net::ERR_CONNECTION_RESET` while opening saucedemo.com and passed on the rerun. A momentary network blip at the demo site fails the whole test. (The failure reasons were read back from Elasticsearch, which shows the R2 fix working.)
- **Fix:** retry the initial navigation only (not the assertions), e.g. up to 2 extra attempts on network errors (`net::ERR_*`) with a short backoff, in a shared `BasePage.GotoAsync` helper. Avoid blanket test reruns, which hide real failures.

<a id="r21"></a>
### R21. Elastic probe treats 4xx as "up", so a misconfigured cluster fails every write

- **Status:** Closed, 2026-11-14 · `0f492d8`. The probe requires a 2xx GET / with the configured credentials from Elasticsearch 8+ (not OpenSearch) and explains a failure in one message. If writes fail later, Elastic logging switches to the console once and results publishing stops after one failure. Checked against an unreachable URL, a fake OpenSearch, a wrong password on a secured ES 8.15 and a read-only fake ES (one message each, all tests pass), plus the right password (everything indexed). 10 new unit tests.
- **Where:** `Core/Logging/Elastic/ElasticConnectivity.cs` (`code >= 200 && code < 500`), `ElasticLoggingService.Write`, `ElasticResultsPublisher.Publish`.
- **Problem:** the reachability probe counts any 2xx–4xx answer as "reachable". With wrong credentials (401/403), or an incompatible server (the OpenSearch 406 found in R2), the `elastic` provider is chosen anyway. Then every log line prints an indexing error, every test logs a publish failure, and nothing reaches the console fallback. Seen during the R2 investigation.
- **Fix:** probe with the configured credentials and require 2xx (and, ideally, an Elasticsearch 8.x `version.number` from `GET /`); otherwise fall back to the console with one clear message. Also disable the Elastic logger after the first failed write instead of failing on every line.

<a id="r34"></a>
### R34. Core contains app-specific code, so it can't be shared as a domain-agnostic package

- **Implementation / current status — 2026-12-03:** Closed in the uncommitted working tree on `feat/architecture-review-followups`. `Core.Configuration.TestSettings` now contains only reusable options; `Tests.Configuration.SuiteSettings` owns all three application sections and defaults. `SuiteConfigurationProvider` uses the shared `ConfigurationProvider.Load<T>` conventions. Boundary and inherited-schema/environment-precedence regressions pass in the final 288-pass unit run; all 15 API/web tests pass. The public removal of app properties from Core is intentional: suite consumers now use SuiteSettings. Historical extraction evidence below remains historical.

- **Initial 2026-12-03 follow-up:** Reopened for a configuration boundary gap; `code-review`, static architecture assessment at `9677fe1`. P3 maintainability issue, not a runtime failure. The original model/auth extraction and its historical verification below remain valid.
- **New evidence:** `Core/Configuration/TestSettings.cs:26–30` declares TodoMvc, SauceDemo and RestfulBooker sections and demo URLs; `ConfigurationProvider` binds this fixed application-specific schema in Core. `Tests/Unit/Architecture/CoreBoundaryTests.cs` checks assembly references and namespaces but misses application-specific members in `Core.Configuration`.
- **Action / acceptance:** Keep reusable browser, timeout and resilience options in Core; move the suite application schema/default endpoints into the test host or Domain configuration. Use the existing generic SettingsLoader rather than introducing a second loader. Demonstrate that adding a fourth application requires no Core edit, and extend boundary verification to cover this settings seam. No implementation or runtime verification performed.

- **Prior status:** Closed, 2026-11-17 · `d01fbf0`. App-specific code moved to a new Domain project (Domain/Api/RestfulBooker, Domain/Models/<App>, Domain/TestData/<App>); Core keeps only generic code. Tests/Unit/Architecture/CoreBoundaryTests enforces the boundary (no references to Domain, Pages or test projects; no app-named namespaces). Unit 44/44, Playwright 15/15. Not done: the optional split of Core into a light core plus Core.Playwright / Core.Logging.Elastic add-ons (see R38 for the mobile part).
- **Source:** external architecture feedback, 2026-11-17 ("the golden rule of Core: zero references to Page Objects, UI locators or specific test suites").
- **Where:** `Core/Api/RestfulBooker/`, `Core/Models/{RestfulBooker,SauceDemo,Todo}/`, `Core/TestData/{RestfulBooker,SauceDemo,Todo}/`. Only `Tests` and `Tests/Unit` use them; `Pages` doesn't.
- **Problem:** Core mixes the reusable engine (configuration, driver/client factories, `TestRunner`, logging, the `TestDataLoader`) with models, Builders/Mothers and auth for three specific apps. Another product team couldn't consume Core (for example as an internal NuGet package) without inheriting SauceDemo/Restful Booker/TodoMVC code. Core also references Playwright and the Elasticsearch client, so even a mobile-only or API-only consumer would get both.
- **Fix:** move the app-specific folders to a separate project (e.g. `Domain/<App>/{Api,Models,TestData}` or per-app client libraries) referenced by `Tests` and `Tests/Unit`, keeping `<Layer>/<App>/` inside it. Optionally split Core further into a dependency-light core (configuration, `TestRunner`, logging abstractions, `TestDataLoader`) plus add-ons (`Core.Playwright`, `Core.Logging.Elastic`), so each consumer only takes what it needs. Add an architecture test (e.g. NetArchTest) that fails if Core references app-specific namespaces.

<a id="r35"></a>
### R35. No central retry / polling policy; retries are hand-written per class

- **Status:** Closed, 2026-11-17 · `1b8f9d3`. Core/Resilience (Polly.Core 8.8.1): RetryPolicies.TransientHttp (idempotent methods only in ApiClient), Navigation, Transient, and Poll.UntilAsync; the three hand-written loops now use them; retry counts in Resilience settings. Checked with 18 unit tests and against real Playwright (GET retried twice on 503 then 200, POST not retried; navigation recovered from 2 routed resets); Playwright suite 15/15.
- **Source:** external architecture feedback, 2026-11-17.
- **Where:** `Pages/Common/BasePage.cs` (`GotoAsync` retry loop, R20), `Tests/UI/Mobile/Pages/Common/MobileBasePage.cs` (two `while (attempts++ < 3)` loops), `Core/Api/ApiClient.cs` (no retry).
- **Problem:** each retry is hand-written with its own attempts, backoff and exception filter, and `ApiClient` doesn't retry transient `502/503/504` responses or network errors from slow-starting test environments. There's no shared "poll until a condition holds" helper for eventually consistent backends, so future tests are likely to add ad-hoc loops or sleeps. (Playwright's auto-waiting already covers most UI waits.)
- **Fix:** add `Core/Resilience/` with named policies built on Polly (`Microsoft.Extensions.Resilience` / Polly v8): transient-HTTP retry with jittered backoff for **idempotent** requests only (never blindly retry a POST that creates data), navigation retry, and a `PollAsync(condition, timeout, interval)` helper. Use them in `ApiClient`, `BasePage.GotoAsync` and `MobileBasePage`. Retry counts belong in settings, and assertions are never retried.

<a id="r39"></a>
### R39. Allure is called directly from the shared runner, the base classes and every test

- **Status:** Closed, 2026-11-17 · `be94933`. Core/Reporting (ITestReporter, Report.Step, built-in console reporter) selected with "Reporting" in providers.json; Allure moved into the Core.Reporting.Allure adapter (Core no longer references Allure.Net.Commons); TestRunner, UiTestBase, MobileTestBase and the 13 test classes call the contract. Verified: Allure results of the 15 Playwright tests and the Android smoke identical to a pre-change baseline (names, status, labels, parameters, steps, attachments; ids and times ignored); TRACE=on still attaches traces; PROVIDERS_Reporting=console passes 15/15 with steps printed; AdapterBoundaryTests keeps Allure out of Core. Not done (kept per the plan): class labels are still Allure.Xunit attributes, and Allure.Xunit (the xUnit hook) still writes a basic outcome file per test, see R48.
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 2.**
- **Where:** `Core/Testing/TestRunner.cs` (Allure timing parameters), `Core/Testing/AllureResults.cs`, `Tests/Infrastructure/UiTestBase.cs` (test name, browser parameter, screenshot and trace attachments), `Tests/UI/Mobile/Infrastructure/MobileTestBase.cs`, and all 13 test classes (`AllureApi.Step`, about 30 calls, plus `[AllureParentSuite]`/`[AllureSuite]`/… attributes).
- **Problem:** reporting has no contract of its own. `Core` references `Allure.Net.Commons` and test code calls Allure's static API, so swapping or adding a reporter (ReportPortal, plain HTML/JSON, none) touches the runner, every base class and every test.
- **Fix:** `Core/Reporting/ITestReporter` (start/finish test, name and parameters, `StepAsync(name, body)`, `Attach(name, contentType, bytes)`, labels) with adapters `Core/Reporting/Allure` and `Core/Reporting/Console` (the second implementation). `TestRunner` and the base classes call the contract; tests use a framework `Step(...)` helper. Class-level suite labels move to a framework attribute mapped by the adapter (Allure.Xunit reads its own attributes at discovery, so keep them in the adapter layer until then).
- **Verify:** Allure report unchanged (names, steps, parameters, attachments, labels) for the Playwright and mobile tests; the same run with `Reporting: console` passes with no Allure output; `CoreBoundaryTests`: `Core` doesn't reference Allure.

<a id="r40"></a>
### R40. Providers are chosen three different ways; there is no composition root or plugin model

- **Status:** Closed, 2026-11-17 · `659a228`. Core/Composition (Framework.Configure composition root in each TestRunSetup, IFrameworkPlugin, ProviderRegistry with explicit named registration) and providers.json (PROVIDERS_* overrides) replace the reflection scan and the per-project Key Vault wiring; plugins: ElasticLoggingPlugin, AzureKeyVaultPlugin, built-in console/environment. Verified: PROVIDERS_Logging=console switches logging and results publishing with no code change; Secrets [environment, azure-keyvault] without KEYVAULT_URI stops the run at startup with the reason; the run prints the selection once; unit 111 (+2 skipped), Playwright 15/15, Android 1/1 locally. Uses a small ProviderRegistry instead of Microsoft.Extensions.DependencyInjection (not needed yet).
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 1.**
- **Where:** `Core/Logging/LoggingServiceFactory.cs` + `ResultsPublisherFactory.cs` (reflection scan of loaded types, selection by `Provider` name), `Core/Configuration/SettingsLoader.cs` (static settable `SecretProvider`, replaced in each `TestRunSetup` module initializer), static factories `PlaywrightDriverFactory`, `ApiClient.CreateAsync`, `MobileDriverFactory`.
- **Problem:** each seam is wired differently and the wiring is spread over fixtures, base classes and module initializers; the reflection scan only finds providers in assemblies that happen to be loaded; nothing shows which implementations a run uses.
- **Fix:** a composition root in `TestRunSetup`: read a `Providers` section (e.g. `"Ui": "playwright", "Http": "playwright", "Reporting": "allure", "Logging": "elastic", "Secrets": ["environment", "azure-keyvault"], "Resilience": "polly"`) and register the chosen adapters in `Microsoft.Extensions.DependencyInjection`. Each adapter project exposes one plugin class (`IFrameworkPlugin`: kind, name, `Register(services, configuration)`); registration is explicit, not a type scan. Fixtures and base classes resolve contracts from the container. Unknown or missing provider names fail at startup with the valid names listed.
- **Verify:** switching logging between console and Elastic, and secrets between environment-only and environment + Key Vault, needs only a config change; the run log states the selected provider for each kind.

<a id="r41"></a>
### R41. Playwright types are part of the API client's public surface

- **Status:** Closed, 2026-11-17 · `1de545d`. Core/Http (IHttpTransport, IHttpTransportFactory, HttpRequestData/HttpResponseData, built-in HttpClient transport) and the Core.Http.Playwright adapter, selected with "Http" in providers.json; ApiClient keeps JSON, status and retries; SendRawAsync returns HttpResponseData; ApiFixture no longer owns Playwright. Verified: the 7 API tests pass with PROVIDERS_Http=playwright and =httpclient; Allure results identical to the baseline; HttpTransportContractTests (status, body, headers incl. Cookie, relative URLs, 404 returned, HttpRequestException when no response) pass for both transports.
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 3.**
- **Where:** `Core/Api/ApiClient.cs`: `CreateAsync(IPlaywright playwright, …)` and `SendRawAsync(…)` returning Playwright's `IAPIResponse`; `Tests/Fixtures/ApiFixture.cs` owns an `IPlaywright`; raw-response assertions read `IAPIResponse`.
- **Problem:** the transport isn't behind a contract, so replacing Playwright's `APIRequestContext` changes the client's signatures and every raw-response assertion, and API-only runs need Playwright installed.
- **Fix:** `Core/Http/IHttpTransport` (method, URL, headers, body → status, headers, body) with adapters `Core/Http/Playwright` and `Core/Http/HttpClient`. `ApiClient` keeps JSON, `ApiException`, retries and test semantics; `SendRawAsync` returns a framework `ApiResponse` record; `ApiFixture` resolves the transport. Migrate one test class first, then the rest.
- **Verify:** the 7 API tests pass with `Http: playwright` and with `Http: httpclient`; the API test project no longer needs a Playwright instance when `httpclient` is selected.

<a id="r42"></a>
### R42. The web UI layer is Playwright-specific end to end

- **Status:** Closed, 2026-11-17 · `8bd245b`. Core/Ui contract (IUiDriverFactory/IUiDriver/IUiSession, IElement with Locate/WithChild/First, Ui.Expect assertions, UiException/UiAssertionException, capabilities IScreenshots/ITracing via TryGet, Native<T> escape hatch) with the Core.Ui.Playwright adapter, selected with "Ui" in providers.json; page objects, UiTestBase and web tests use only the contract; PlaywrightFixture renamed BrowserFixture. Verified: 15/15 Playwright tests with Allure results identical to the pre-phase-2 baseline; Tests/Contract UI driver contract suite 8/8 (found and fixed Playwright TimeoutException not being mapped); AdapterBoundaryTests: Pages doesn't reference Playwright.
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 5.**
- **Where:** `Pages/Common/BasePage.cs` (`BasePage(IPage)`, `ILocator` helpers), all page objects, `Tests/Infrastructure/UiTestBase.cs` (`IPage`, `IBrowserContext`, tracing), `Tests/Fixtures/PlaywrightFixture.cs`, `Core/Driver/PlaywrightDriverFactory.cs`, web tests using Playwright's `Expect(...)`.
- **Problem:** swapping the browser library means rewriting the page layer, the UI base and the assertions.
- **Fix:** a small UI contract in `Core/Ui` (`IUiSession`: navigate, find; `IElement`: click, fill, text, visible, enabled; waits) plus **capability interfaces** that adapters implement only if they can (`ITracing`, `IScreenshots`, `INetworkControl`, `IMobileGestures`), queried with `session.TryGet<T>(out …)`, and a visible escape hatch `session.Native<T>()` for rare vendor-only needs. Framework assertions `Ui.Expect(element).ToBeVisible()/ToHaveText(...)` implemented per adapter (Playwright's web-first assertions; polling via `Poll` elsewhere). Do **not** flatten everything to a lowest common denominator. Adapter `Core/Ui/Playwright`; migrate one slice (SauceDemo login → inventory) end to end, then the remaining pages and tests.
- **Verify:** all web tests pass on the Playwright adapter with no `Microsoft.Playwright` reference in `Pages` or `Tests/UI/Web`; traces and screenshots still attached on failure through the capabilities.

<a id="r43"></a>
### R43. No dependency inventory, contract list or provider guide

- **Status:** Closed, 2026-11-17 · `0a3cd2a`. docs/PLUGIN_ARCHITECTURE.md (target shape, contract list, dependency inventory checked against every csproj and vendor namespace use, design rules, provider guide with per-kind guarantees, accepted host/platform dependencies); CONTRIBUTING 'Adding or replacing a library'; linked from README and ARCHITECTURE. Verified: every R39-R48 item appears in the contract list, inventory or rules.
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 0.**
- **Where:** `docs/ARCHITECTURE.md`, `docs/CONTRIBUTING.md`; new `docs/PLUGIN_ARCHITECTURE.md`.
- **Problem:** nothing lists, per external dependency, whether it is core, optional (adapter) or host-level, its realistic replacement and where its types leak today; there is no written contract for adding a provider.
- **Fix:** (1) inventory table: Playwright (web UI + HTTP), Appium/Selenium, Allure, xUnit, Elasticsearch client, Polly, Azure SDK, RabbitMQ.Client, Confluent.Kafka, Microsoft.Extensions.Configuration/DependencyInjection: role, kind, replacement, current leaks, R item. (2) `docs/PLUGIN_ARCHITECTURE.md`: target shape (contracts in `Core`, one adapter project per vendor under `Core/<Area>/<Vendor>/`, composition root), the design rules (contracts describe framework behaviour, not vendor APIs; capability interfaces; framework assertions; one registration pattern; guardrail and contract tests; a second implementation per contract) and the roadmap. (3) "Writing a provider" in CONTRIBUTING. (4) Record the accepted platform dependencies: xUnit as the host (R48) and `Microsoft.Extensions.*` (already abstraction libraries; not wrapped again).
- **Verify:** docs reviewed against the code; every R39–R48 item links to its inventory row.

<a id="r44"></a>
### R44. Core references seven vendor packages; the target is none

- **Status:** Closed, 2026-11-17 · `8bd245b`. Core references no vendor package: Elasticsearch (R40), Allure (R39), Playwright HTTP (R41), Polly (R45) and Playwright UI (R42) are adapter projects; Microsoft.Extensions.Configuration stays as an accepted platform dependency with IConfiguration out of Core's public API. Verified: Core.csproj has only the Microsoft.Extensions.Configuration packages; AdapterBoundaryTests fails if Core references Elastic, Allure, Polly, Playwright, Azure, RabbitMQ or Kafka assemblies.
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 1–4 (umbrella).**
- **Where:** `Core/Core.csproj`: `Microsoft.Playwright`, `Allure.Net.Commons`, `Elastic.Clients.Elasticsearch`, `Polly.Core`, `Microsoft.Extensions.Configuration.{Binder,EnvironmentVariables,Json}`; public signatures exposing them: `ApiClient` (R41), `PlaywrightDriverFactory` (R42), `RetryPolicies` returning `ResiliencePipeline` (R45), `SettingsLoader.ResolveSecrets(IConfiguration, …)`.
- **Problem:** anything that uses `Core` pulls in all of these, and their types reach callers, so a swap ripples beyond one project.
- **Fix:** move each vendor into its adapter project as the phases land: `Core/Logging/Elastic` and `Core/Logging/Console` become projects (phase 1), `Core/Reporting/Allure` (R39), `Core/Http/Playwright` (R41), `Core/Resilience/Polly` (R45), `Core/Ui/Playwright` (R42). Settings loading moves behind an `ISettingsSource` contract with a `Microsoft.Extensions.Configuration` adapter, keeping `IConfiguration` out of public `Core` signatures.
- **Verify:** `Core.csproj` has no `PackageReference` to a vendor library; enforced by R46.

<a id="r45"></a>
### R45. Polly types are part of Core's public resilience API

- **Status:** Closed, 2026-11-17 · `c557c08`. IRetryPolicy / IRetryPolicy<T> / IRetryPolicyFactory in Core/Resilience with a built-in implementation and the Core.Resilience.Polly adapter, selected with "Resilience" in providers.json; RetryPolicies keeps its named policies on the contract; ApiClient, BasePage and MobileBasePage depend on IRetryPolicy only. Verified: the former RetryPoliciesTests now run as a contract suite against both implementations (20 passing); Playwright 15/15 with PROVIDERS_Resilience=polly and =builtin; Android 1/1.
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 4.**
- **Where:** `Core/Resilience/RetryPolicies.cs`: `TransientHttp<T>`, `Navigation`, `Transient` return Polly `ResiliencePipeline`/`ResiliencePipeline<T>`; callers in `ApiClient`, `BasePage.GotoAsync`, `MobileBasePage`.
- **Problem:** replacing Polly (or using a simpler retry for a lightweight build) changes every caller.
- **Fix:** `Core/Resilience/IRetryPolicy` (`ExecuteAsync(action)`, created from `RetryOptions` + a transient predicate), `Poll` stays framework code; adapter `Core/Resilience/Polly`, plus a small built-in retry as the second implementation. Callers depend on `IRetryPolicy` only.
- **Verify:** existing `RetryPoliciesTests`/`PollTests` pass against both implementations (as contract tests, R46).

<a id="r46"></a>
### R46. No guardrail or contract tests that prove adapters are replaceable

- **Status:** Closed, 2026-11-17 · `70afeff`. Guardrails: AdapterBoundaryTests (Core references no vendor assembly; Pages uses only the UI contract; each adapter depends on Core only, with the documented Core.Mobile -> Core.Ui.Selenium exception), TestHostBoundaryTests (scenario code and test assemblies), every contract has at least two registered implementations. Shared contract suites for every contract: HTTP transport, retries, UI driver (Tests/Contract), reporting, logging/publishing, secrets. Verified: all pass; each guardrail was shown to fail on an injected violation.
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 1 onwards (grows with each phase).**
- **Where:** `Tests/Unit/Architecture/CoreBoundaryTests.cs` (checks project references and app-named namespaces only).
- **Problem:** nothing stops vendor namespaces creeping back into `Core`, `Pages`, `Domain` or tests, and nothing checks that two adapters of one contract behave the same; without that, "replaceable" is an assumption.
- **Fix:** (1) architecture tests: `Core`, `Domain`, `Pages` and scenario tests reference no vendor namespace; each adapter references only `Core` and its own vendor; every contract has at least two registered implementations. (2) contract test suites: one abstract test class per contract (`TestReporterContractTests`, `HttpTransportContractTests`, `RetryPolicyContractTests`, `UiSessionContractTests`, …) that each adapter's test class inherits, so the same behaviour is asserted for every implementation.
- **Verify:** deliberately adding a Playwright `using` to `Pages` or a vendor package to `Core` fails the unit tests; each contract suite runs green for every adapter.

---

<a id="r72"></a>
### R72. Allure categories match every test and replace failure triage

- **Status:** Closed, 2026-12-03, after local verification; committed in `8441653` on `docs/allure-report-findings`. `allure-categories.json` now has four non-overlapping failure categories built from one shared pattern list: Timeouts and waits, HTTP and network errors, Assertion failures (failed), Broken tests (broken). README updated. **Verification:** a passing 15-test run has no categories; 11 synthetic failed/broken results each landed in exactly the expected category, including a UI message whose stack trace contains the word `timeout` and a `FileNotFoundException`, which the first drafts misfiled; a real forced timeout (TodoMvc base URL set to a missing page) was categorised as "Timeouts and waits" with its screenshot and trace; a real invalid-URL navigation failure was categorised as "Assertion failures".
- **Pre-commit review follow-up — 2026-12-03 (`code-review`):** a result with no failure message matches no custom category (Allure applies `messageRegex` only to results with a message). Checked with synthetic results: such a failed or broken result falls back to Allure's built-in "Product defects" or "Test defects". Accepted and documented in README rather than changing the rules.
- **Found:** Confirmed defect. Found 2026-12-03 by an owner-requested Allure report check (not one of the six review skills) on `docs/verify-r58-r61-r68` at `287a4d5` (Core code identical to `main` `1603f09`): headed Chromium, Release, `Tests/Tests.csproj` 15/15 passed, Allure 2.33.0 CLI, Allure.Net.Commons/Allure.Xunit 2.15.0.
- **Where:** `allure-categories.json`; copied as `categories.json` by `azure-pipelines.yml` ("Collect Allure Results"), `scripts/unix/_run_playwright_tests.sh:60`, `scripts/windows/_run_playwright_tests.bat:58` and `scripts/unix/run_mobile_ci.sh:47`. Described in `README.md:352`.
- **Problem:** both categories use `matchedLabels`, which Allure does not support. Allure 2.33's `Category` model has only `matchedStatuses`, `messageRegex`, `traceRegex` and `flaky`, so the field is ignored and each category matches every result. Categories are also Allure's failure-triage feature, and a custom file replaces the built-in "Product defects" (failed) and "Test defects" (broken) groups.
- **Evidence:** the generated report lists 15 tests under "UI Tests" and the same 15 under "API Tests", although only 8 are UI. A copy of the results with one synthetic failed and one synthetic broken API result produced the same 17 tests in both categories, with no "Product defects" or "Test defects" entry.
- **Fix:** UI/API grouping already comes from the `parentSuite` labels (Suites tab: UI Web 8, API 7), so use categories for failure classes instead. Use `matchedStatuses` plus message/trace patterns, e.g. assertion failures, timeouts/locator waits, HTTP/network errors and broken setup, then a final failed/broken catch-all. Update the README description to match.
- **Verify:** a passing run shows no categories. Synthetic or controlled failed and broken results land only in their intended category, with nothing double-counted.

</details>

## P4: Nice to have

<details open>
<summary>Show or hide this section</summary>

<a id="r67"></a>
### R67. Log lines are formatted and redacted twice (run log file + console)

- **Implementation / current status — 2026-12-03:** Closed in the uncommitted working tree. `Core/Logging/LogText.cs` centralizes message redaction, metadata redaction/JSON serialization and optional continuation indentation. Console and file keep their existing envelopes and separators. This removes duplicated implementation; both independent sinks still invoke redaction, and no performance improvement is claimed. Existing file/console/redaction regressions pass in the final 288-pass unit run, and the headed application run writes its log normally.

- **Prior status:** Open, 2026-12-03. Optional simplification from `code-review` during the R66 pre-commit review.
- **Where:** `Core/Logging/Files/RunLogFile.cs` (`Write`), `Core/Logging/Console/ConsoleLoggingService.cs` (`Write`).
- **Observation:** both build `<time> <level> [<name>] <message>`, redact the message and serialize redacted metadata, so every line is redacted twice when the console logger is in use. Volume is a few lines per test, so the cost is negligible; the duplicated formatting means a fix has to be made in two places.
- **Fix (optional):** a shared line formatter/redaction step used by both sinks, or redact once in the decorator and pass the redacted text on.
- **Verify:** both sinks keep their current output and redaction tests pass.

<a id="r17"></a>
### R17. `Tests/UI/Mobile/.npmrc` points at a private registry

- **Status:** Closed, 2026-11-14 · `e4691ba`. Removed. Configure a registry in your own ~/.npmrc if you need one.
- **Where:** `Tests/UI/Mobile/.npmrc`.
- **Problem:** it sets a company-internal npm registry with `strict-ssl=false`. Outside that network `npm install` fails, and turning off SSL checking is risky in any case.
- **Fix:** remove it from the repo, and configure the registry in the user's own `~/.npmrc` where it's needed.

<a id="r18"></a>
### R18. No unit tests for the framework itself

- **Status:** Closed, 2026-11-14 · `536694d`. Tests/Unit (Tests.Unit.csproj): 24 tests in about 50 ms covering builders/Mothers, BookingPatch.ApplyTo, SettingsLoader precedence, Elastic URL resolution, ApiException and TestRunner hooks. Built in CI via ci.slnf and run before the Playwright suite.
- **Where:** `Core/`.
- **Problem:** framework logic (`BookingPatch.ApplyTo`, the builders, config providers, `ApiClient` error handling, `TestRunner`) is only tested indirectly, through the end-to-end suites.
- **Fix:** add a small `Core.Tests` project with fast unit tests (no browser, no network) and run it first in CI.

<a id="r19"></a>
### R19. `ITestDataLoader` has one implementation

- **Status:** Closed, 2026-11-14 · `aa1079f`. TestDataLoader is now a static class; the interface and singleton are gone.
- **Where:** `Core/TestData/ITestDataLoader.cs`, `Core/TestData/TestDataLoader.cs`.
- **Problem:** the interface has a single implementation, and the class is only used through its static `Instance` singleton. Since JSON test data is now the exception, nothing currently calls it.
- **Fix:** drop the interface (and possibly the singleton). Bring back an abstraction if a second loader (e.g. CSV, or loading from a database) is ever needed.

<a id="r22"></a>
### R22. `Console.Enabled` in `logging-config.json` does nothing

- **Status:** Closed, 2026-11-14 · `e8ba96d`. Removed ConsoleSection and the Console key from code, logging-config.json and the docs. The console stays on as the fallback when Elastic can't be used (see R21), so a switch to turn it off would only hide problems.
- **Where:** `logging-config.json` (`Console.Enabled`), `Core/Logging/ConsoleSection.cs`.
- **Problem:** the setting is loaded but never read, so `"Enabled": false` doesn't turn console logging off. A setting that looks like it works but doesn't is misleading.
- **Fix:** either honour it (e.g. the console provider logs nothing, or only errors, when disabled) or remove `ConsoleSection` and the key from the file and docs.

<a id="r23"></a>
### R23. Allure results pile up across local runs

- **Status:** Closed, 2026-11-14 · `03cf510`. Each test run clears the folder first (module initializer → Core.Testing.AllureResults.ClearPreviousRun). The pipeline copies results out after every dotnet test, including each nightly browser run. Checked: two local runs give 2 results each (before: 2, then 4); a full run keeps all 15; a chrome/chromium/webkit loop keeps all 6.
- **Where:** `Tests/bin/<Configuration>/net10.0/allure-results/` (written by `Allure.Xunit`).
- **Problem:** `Allure.Xunit` doesn't clear its results folder, so each local `dotnet test` adds to the previous runs' results (checked: 2 results after one run, 4 after two). `allure serve` on that folder then mixes old and new runs. The run scripts delete the folder first, and CI agents start clean, so only plain local `dotnet test` runs are affected.
- **Fix:** clear the folder once at the start of a test run, e.g. a `[ModuleInitializer]` in the test projects calling `AllureLifecycle.Instance.CleanupResultDirectory()`, or document running through the scripts.

<a id="r36"></a>
### R36. No secret-provider abstraction (e.g. Key Vault) behind SettingsLoader

- **Status:** Implemented (verification pending), 2026-11-17. Seam and environment provider in `f0e6b65`; Azure Key Vault add-on in `b97d9c7` (`Core.Secrets.AzureKeyVault`, on when `KEYVAULT_URI` is set, environment variables first; 5 unit tests with a `SecretClient` test double). **Verify:** resolve a `secret://` placeholder from a real vault (needs a vault and an identity with *Get* on secrets; not available here). **2026-11-17 (R40):** Key Vault is now chosen by name: `"Secrets": ["environment", "azure-keyvault"]` in `providers.json` (or `PROVIDERS_Secrets__1=azure-keyvault`) plus `KEYVAULT_URI`; `KEYVAULT_URI` alone no longer switches it on.
- **Source:** external architecture feedback, 2026-11-17.
- **Where:** `Core/Configuration/SettingsLoader.cs`.
- **Problem:** secrets (Elastic and API credentials) come from environment variables (R1, R6). That's fine for CI and local runs, but enterprise setups usually pull credentials at runtime from Azure Key Vault, AWS Secrets Manager or HashiCorp Vault, and there's no seam for that.
- **Fix:** add `Core/Security/ISecretProvider` and let `SettingsLoader` resolve placeholders such as `secret://elastic-password` through it (an environment-variable provider by default, a Key Vault provider via `Azure.Security.KeyVault.Secrets` + `DefaultAzureCredential` when configured). For Azure Pipelines alone, a variable group linked to Key Vault already delivers secrets as environment variables without code changes, so build this when a vault actually exists.

<a id="r37"></a>
### R37. No data / infrastructure helpers (database, message queue) with cleanup tracking

- **Status:** Closed, 2026-11-17 · `8a6dc6d`. Cleanup tracker and database helpers in `292c4c8` (SQLite-verified); message listeners in `8a6dc6d`: `Core/Messaging` (`MessageCollector<T>`) plus `Core.Messaging.RabbitMq` and `Core.Messaging.Kafka` add-ons, verified against RabbitMQ 3.13 and Kafka 3.8 in Docker (3/3 runs, no queues or topics left). Broker tests are skipped unless `RABBITMQ_URI` / `KAFKA_BOOTSTRAP` are set.
- **Source:** external architecture feedback, 2026-11-17.
- **Where:** would be `Core/Data/` (doesn't exist).
- **Problem:** end-to-end tests of an owned system often need to seed state or check persistence in a database or queue. The current apps under test are public demo sites without database or queue access, so nothing needs this today, but there's no pattern ready for it.
- **Fix (when a system under test needs it):** a `DbConnectionFactory` (e.g. Dapper over SQL Server/Postgres) and queue listeners (Kafka/RabbitMQ), with built-in cleanup tracking or transaction rollback, following the same pattern as `ApiTestBase.CreateBookingAsync`, which records created bookings and deletes them after the test (R5).

<a id="r38"></a>
### R38. Mobile driver bootstrapping can't be reused outside the mobile test project

- **Status:** Closed, 2026-11-17 · `cf18aa0`. New Core.Mobile library (settings + provider, driver factory/options, interaction helpers), referenced only by mobile suites, so Core has no Appium/Selenium dependency; page objects and tests stay in Tests/UI/Mobile. Boundary tests check that Core doesn't reference Appium and Core.Mobile doesn't reference Domain/Pages/test projects. Unit 67/67, Playwright 15/15, mobile test discovered.
- **Source:** external architecture feedback, 2026-11-17 (its checklist lists `MobileDriverFactory` among the bootstrapping that belongs in Core).
- **Where:** `Tests/UI/Mobile/Driver/` (`MobileDriverFactory`, `MobileOptionsBuilder`), `Tests/UI/Mobile/Configuration/`.
- **Problem:** the Appium bootstrapping and its settings live inside the mobile test project, so another team or project can't reuse them. Moving them into Core as it is would make every Core consumer depend on Appium and Selenium.
- **Fix:** together with R34's split, move the mobile driver factory, options builder and `MobileSettings` into a separate library (e.g. `Core.Mobile`) that only mobile suites reference.

<a id="r47"></a>
### R47. Only one implementation exists for the UI contract (no second browser or device driver)

- **Status:** Closed, 2026-11-17 · `1d6fdec`. Core.Ui.Selenium adapter (selenium) and the appium UI driver in Core.Mobile (WebDriver session + IMobileGestures); the mobile suite uses the shared page objects and Ui.Expect. Verified: Tests/Contract UI suite 18/18 (Playwright and Selenium); Android smoke passes through the appium driver with the shared Pages.SauceDemo.LoginPage (Allure result identical to the baseline); the web suite passes with PROVIDERS_Ui=selenium BROWSER=chrome. Final check (same day, clean build): the full web suite passes 8/8 on Selenium in 5 consecutive runs. Earlier, SauceDemo's cart link briefly ignored WebDriver's native clicks (3 runs, reproduced with plain Selenium); later, plain Selenium navigated with the same markup, so it was the site. Noted in GETTING_STARTED.
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 6.**
- **Where:** after R42: `Core/Ui/Playwright` only; `Core/Mobile` (Appium) sits outside the UI contract with its own `MobileBasePage`.
- **Problem:** a contract with one implementation hasn't proven it is replaceable; mobile page objects use a different API from web ones.
- **Fix:** a `Core/Ui/Selenium` adapter for web, and Appium as a `Core/Ui/Appium` adapter of the same contract plus `IMobileGestures`; mobile pages move onto the shared page base. Capabilities a driver lacks (e.g. Playwright tracing on Selenium) are simply not offered.
- **Verify:** the migrated web slice passes with `Ui: selenium`; the mobile smoke passes through the shared UI contract; R46's UI contract suite runs for all three adapters.

<a id="r48"></a>
### R48. xUnit-specific code isn't isolated in a thin host layer

- **Status:** Closed, 2026-11-17 · `70afeff`. Test classes use xUnit only through [Fact]/[Theory]/[Trait] and Assert; IClassFixture/IAsyncLifetime only in fixtures and base classes; report labels moved from Allure attributes to [ReportSuite]/[ReportTags]; xUnit and its Allure hook documented as the accepted host layer with the migration path (PLUGIN_ARCHITECTURE §6). Verified: TestHostBoundaryTests (3 checks, metadata only) pass and fail when a test class gets an Allure attribute or an xUnit interface; Allure results incl. labels identical to the baseline. xUnit's Assert is kept in test bodies on purpose (not wrapped).
- **Source:** external architecture feedback on replaceable adapters + owner goal "plug and play: every external library replaceable", 2026-11-17. Roadmap: [Plug-and-play roadmap](#plug-and-play-roadmap). **Phase 7.**
- **Where:** test classes (`[Fact]`, `[Theory]`, `[Trait]`, `IClassFixture`, `IAsyncLifetime`), `Tests/Fixtures/*`, base classes, `RequiresEnvironmentFactAttribute`.
- **Problem:** xUnit discovers and runs tests, so it isn't a plugin like the others, but its types are spread across fixtures and base classes; a later move to xUnit v3 or NUnit would touch more than necessary.
- **Fix:** keep test bodies on framework APIs only (R39–R42 do most of this); confine xUnit types to attributes, fixtures and base classes, and document xUnit as the accepted host in PLUGIN_ARCHITECTURE (R43).
- **Verify:** an architecture test lists the only folders allowed to reference `Xunit` besides test attributes.

<a id="r73"></a>
### R73. Allure test duration includes class setup and teardown

- **Status:** Closed, 2026-12-03, after local verification; committed in `8441653` on `docs/allure-report-findings`. Chosen option: `UiTestBase` and `ApiTestBase` run their `InitializeAsync`/`DisposeAsync` work as `Setup: …` / `Teardown: …` report steps, and README/ARCHITECTURE state that Allure's total includes them while `Duration (s)` is the body. Mobile is unchanged while mobile work is deferred. **Verification:** in the headed run every test had a Setup and a Teardown step, and setup + body + teardown matched the Allure total (e.g. `NewBooking_Should_BeCreated`: 448 ms + 0.773 s + 2,005 ms ≈ 3,369 ms).
- **Found:** Accuracy observation. Found 2026-12-03 by an owner-requested Allure report check (not one of the six review skills) on `docs/verify-r58-r61-r68` at `287a4d5` (Core code identical to `main` `1603f09`): headed Chromium, Release, `Tests/Tests.csproj` 15/15 passed, Allure 2.33.0 CLI, Allure.Net.Commons/Allure.Xunit 2.15.0.
- **Where:** Allure.Xunit's test start/stop for classes using `IAsyncLifetime` (`Tests/Infrastructure/ApiTestBase.cs`, `UiTestBase.cs`); compare `Core/Testing/TestRunner.cs` timing.
- **Problem:** the Allure duration covers constructor, `InitializeAsync` and `DisposeAsync` (browser session setup, API cleanup) as well as the test body. It was 1.0–9.9× the TRX/`TestRunner` duration in this run. `UpdatedBooking_Should_ReplaceAllFields` showed 31.2 s in Allure against 3.1 s for the body, because its cleanup DELETE hit a 27-second network timeout and a retry. The report's timeline, duration trend and slowest-test ordering therefore blame tests for teardown time, while the `Duration (s)` parameter shows the real body time.
- **Fix:** decide which time the report should show. Options: report setup and cleanup as Allure fixtures (befores/afters) or steps so their time is visible separately; or set the test's stop time when `TestRunner` finishes the body; or document that the Allure duration includes per-test setup and teardown. Coordinate with R71 if the timing parameters change.
- **Verify:** for a test with slow cleanup, the report separates body time from cleanup time, or the documentation states what the number includes.

<a id="r74"></a>
### R74. API cleanup treats an unexpected DELETE status as success

- **Status:** Closed, 2026-12-03, after local verification; committed in `8441653` on `docs/allure-report-findings`. New `Domain.Api.RestfulBooker.BookingCleanup`: 2xx/404/405 logged as information, 401/403 retried once with a fresh token, any other final status logged as an error. `ApiTestBase` uses it. **Verification:** 9 new `BookingCleanupTests` cases (expected statuses, token refresh, double rejection, 500) pass; 4 of them fail with the retry and status check disabled. The real runs logged 201 and 405 cleanups at Info with no errors. The original 403 was not reproduced against the live API.
- **Found:** Minor defect (diagnostics). Found 2026-12-03 by an owner-requested Allure report check (not one of the six review skills) on `docs/verify-r58-r61-r68` at `287a4d5` (Core code identical to `main` `1603f09`): headed Chromium, Release, `Tests/Tests.csproj` 15/15 passed, Allure 2.33.0 CLI, Allure.Net.Commons/Allure.Xunit 2.15.0.
- **Where:** `Tests/Infrastructure/ApiTestBase.cs:56-64` (`CreateBookingAsync` cleanup).
- **Problem:** the cleanup logs every DELETE result at Info and never fails or reports a status other than 201/404/405. In this run, booking 5007's cleanup timed out (`read ETIMEDOUT`), was retried, and then got 403. The booking stayed on the shared demo API, and the only trace is an Info line. A cached token rejected by the server also gets no fresh-token retry. The 403 most likely came from the public server, since the retry resent the same cookie; it was not reproduced.
- **Fix:** treat 201/404/405 as expected. For anything else, log at Error and either throw, so `CleanupTracker` reports it, or retry once with a fresh token on 401/403.
- **Verify:** a unit or loopback test where DELETE returns 403 shows an Error-level `[Cleanup]` message (and one fresh-token retry, if chosen); expected statuses stay at Info.

<a id="r76"></a>
### R76. API cleanup reuses a failed token request

- **Status:** Closed, 2026-12-03, after local verification; committed in `8441653` on `docs/allure-report-findings`.
- **Found:** 2026-12-03 by `code-review` during the R71–R75 pre-commit review; pre-existing defect (the cached token task predates R74).
- **Where:** `Tests/Infrastructure/ApiTestBase.cs` (`CreateBookingAsync` cleanup); now `Tests/Infrastructure/CleanupAuth.cs`.
- **Problem:** `_cleanupAuth ??= GetAuthHeadersAsync()` cached the token request task, including a failed one. If `POST /auth` timed out once, every later cleanup in that test rethrew the same failure without trying again, leaving all its bookings on the shared demo API.
- **Fix:** `CleanupAuth` shares one token request across a test's cleanups, requests again when the cached request failed or was cancelled, and always requests again when asked for a fresh token (after a 401/403, R74).
- **Verification:** 3 `CleanupAuthTests` (one request reused; a fresh request replaces the cached one; a failed request isn't reused) pass; the failed-request test fails with the fault check removed. Changed-line coverage: `CleanupAuth.cs` 7/7 lines, 8/8 branches. Headed web + API run 15/15 with cleanups logged at Info.

</details>
