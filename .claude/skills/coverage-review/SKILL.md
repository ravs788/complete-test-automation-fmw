---
name: coverage-review
description: Measure and review code coverage for the code a change touches in this .NET test framework (coverlet "XPlat Code Coverage"), and name the untested lines and branches that matter. Use before every commit (AGENTS.md gate) and when the user asks about coverage.
---

# Coverage review

Answer one question with evidence: **are the lines and branches this change adds or modifies executed by tests,
and do the uncovered ones matter?** Coverage percentage alone is not the goal; untested risky branches are.

## 1. Scope

1. Read `AGENTS.md`. Get the changed production files from the staged diff (`git diff --cached --name-only`) or the
   requested scope. Ignore tests, docs and generated files for measurement (but note docs-only changes as
   "not applicable" with the reason).
2. Map each changed file to the test project that exercises it: Core/Domain logic → `Tests/Unit`; UI adapters →
   `Tests/Contract` (+ `Tests`); API/HTTP → `Tests/Unit` contract tests + `Tests`.

## 2. Measure (preferred)

Both `Tests/Unit` and `Tests` reference `coverlet.collector`. Collect Cobertura output into the scratchpad or
`TestResults/` (ignored by Git):

```bash
dotnet test Tests/Unit/Tests.Unit.csproj --collect "XPlat Code Coverage" --results-directory TestResults/coverage
# browser/API suites when the change needs them (headed per AGENTS.md):
HEADLESS=false dotnet test Tests/Tests.csproj --collect "XPlat Code Coverage" --results-directory TestResults/coverage
```

Then read `TestResults/coverage/*/coverage.cobertura.xml`. For each changed file, extract the `<class filename=…>`
entries and, for the **changed line ranges only** (from `git diff -U0`), report lines with `hits="0"` and branch
conditions with `condition-coverage` below 100%. A short Python script over the XML is fine; keep it in the
scratchpad, not the repo.

If `reportgenerator` is installed, an HTML report is optional; don't install tools without the user's approval.

## 3. Judge what's uncovered

For each uncovered line/branch in the change, classify:

- **Risky:** error handling, fallbacks, security/redaction, concurrency, configuration switches, cleanup/dispose
  paths, anything a doc promises ("never fails a test", "rolled back by default"). → finding with a concrete test
  to add.
- **Acceptable:** trivial guards, logging-only lines, paths only reachable with real external services that are
  covered by skipped integration tests (say which). → mention, no finding.
- **Unreachable/dead:** code that can't execute. → finding to delete or fix.

Also check that a coverage number isn't misleading: code executed by a test that asserts nothing about it (cross-check
with `test-review`).

## 4. When measurement isn't possible

If coverage can't be collected (no browser, external service, time), say exactly what wasn't measured and do a
**manual trace**: for each changed branch, name the test that reaches it or state that none does. Never present a
manual trace as measured coverage.

## 5. Report

Give: the command(s) run and their result, per changed file the covered/total changed lines and branches, the risky
gaps (file:line, why it matters, test to add) and limits. Record findings and a dated summary in `docs/REVIEW.md`
per AGENTS.md. Coverage numbers must come from an actual run in this revision; label anything reused.
