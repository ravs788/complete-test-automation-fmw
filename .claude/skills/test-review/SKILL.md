---
name: test-review
description: Review the tests in a change (or a named scope) of this .NET/xUnit test automation framework for weak assertions, flakiness, isolation, naming and missing cases. Use before every commit (AGENTS.md gate) and whenever the user asks to review tests.
---

# Test review

Review the **tests** that a change adds or touches, and the tests a code change *should* have added. Findings go to
`docs/REVIEW.md` (see AGENTS.md "Required review records"). This skill reviews; it does not rewrite tests unless the
user asked for fixes.

## 1. Establish the scope

1. Read `AGENTS.md`. Then get the change: `git diff --cached` (pre-commit gate) or `git diff <merge-base>` for a
   branch, or the paths the user named.
2. List changed production files and changed test files separately. For each production change, find the tests
   that exercise it (`grep` for the type/method in `Tests/Unit`, `Tests/Contract`, `Tests/`, `Tests/UI/Mobile`).
3. Note the project of each test: `Tests/Unit` (fast, no browser/network), `Tests/Contract` (driver contract,
   needs a browser), `Tests` (API + web, live demo sites), `Tests/UI/Mobile` (Appium; deferred, don't change).

## 2. Check each changed or relevant test

For every test, answer these and record only real problems:

| Area | What to check |
|---|---|
| **Asserts the behaviour** | The assertion would fail if the feature broke. No assertion-free tests, no `Assert.True(true)`, no asserting only "didn't throw" when a result is observable. Failure messages identify what was expected. |
| **Arrange / Act / Assert** | One behaviour per test; AAA comments as used elsewhere in the repo; no logic (loops/ifs) in the assert phase that can silently pass. |
| **Naming** | `Subject_Should_Outcome[_When_Condition]`, matching the repo convention (R10). |
| **Isolation** | No shared mutable static state between tests; temp files/dirs are unique and deleted; data created on shared demo APIs is registered with `CleanupTracker`; database work uses `DbTestScope`. Process-wide singletons (`Framework`, `RunLog`, loggers) are not mutated in a way that leaks into other tests. |
| **Determinism / flakiness** | No `Thread.Sleep`/fixed `Task.Delay` used as synchronisation (use `Poll`, `Ui.Expect`, auto-waiting); no reliance on wall-clock timing margins that CI can miss; no order dependence; parallel-safety under xUnit's class-level parallelism. |
| **Test data** | Builders/Mothers from `Domain/TestData`, unique values where collisions matter, no secrets or real personal data in theory arguments or names. |
| **Boundaries** | Unit tests don't hit the network or a browser; integration tests that need external services are skipped cleanly (`[SkippableFact]`/category) when the service is absent, and are labelled. |
| **Failure paths** | Error handling added by the change (exceptions, fallbacks, "never fails the test" promises, redaction) has a test that forces the failure. |
| **Contract parity** | A change to a contract (`IUiDriver`, `IHttpTransport`, `IRetryPolicy`, `ILoggingService`, reporters, secrets) is covered by the shared contract suite for every implementation, not only one adapter. |
| **Reporting** | UI/API tests run through `RunAsync`, use `Report.Step` around assertions and framework attributes (`[ReportSuite]`, `[ReportTags]`) rather than vendor attributes (checked by `TestHostBoundaryTests`). |

## 3. Look for missing tests

For each production change, list behaviours with **no** test: new branches, error handling, configuration
switches (on/off, overrides), concurrency claims, and documented guarantees. Prefer a concrete proposed test
(name + arrange/act/assert in one line) over a general "add more tests".

## 4. Verify, don't assume

- Run the affected tests: `dotnet test Tests/Unit/Tests.Unit.csproj --filter "FullyQualifiedName~<Class>"`;
  browser tests per AGENTS.md (headed unless an exception was granted). Report the actual pass/fail/skip counts.
- When claiming a test is weak, show it: describe (or briefly try in a scratch copy) the code change that would still
  pass it.
- Never claim a run that didn't happen; label reused evidence with its date and revision.

## 5. Report

Per finding: file:line, the problem, the consequence (what bug would slip through), the proposed fix, priority
(P1–P4 as in `docs/REVIEW.md`) and whether it's a defect, a verification gap or an optional improvement. If nothing
applies (e.g. a docs-only change), say so with the reason. Record in `docs/REVIEW.md` per AGENTS.md.
