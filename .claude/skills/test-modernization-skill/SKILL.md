---
name: test-modernization-skill
description: Assess a change to this .NET test automation framework against current practice for its stack (.NET, xUnit, Playwright, Selenium, Appium, Polly, Allure, Elastic, CI), using current online sources, and recommend proportionate modernizations. Use before every commit (AGENTS.md gate) and when the user asks whether something is up to date.
---

# Test modernization review

Find where the change (or the scope the user named) uses an outdated pattern, API or version when a better-supported
one is current, **verified against current primary sources**. Recommendations are optional unless they fix a defect;
they never block a commit on their own (AGENTS.md).

## 1. Scope and stack

1. Read `AGENTS.md`. Get the change (`git diff --cached` or branch diff).
2. Identify the technologies the change touches and their pinned versions: `Directory.Packages.props` (central
   package versions), `Directory.Build.props` (`net10.0`, `LangVersion`), `global.json` if present,
   `azure-pipelines.yml` (task versions, images, tool versions), `Tests/UI/Mobile/package.json` (Appium).

## 2. Research (required, proportionate)

For each technology the change actually uses, check current primary sources (official docs, release notes,
GitHub releases, NuGet/npm pages). Use web search/fetch; record the URL and the date checked. Typical questions:

- Is the API used still the recommended one, or deprecated/superseded (e.g. xUnit v2 → v3, Playwright options,
  Selenium Manager, Polly v8 resilience pipelines, Allure adapters, `System.Text.Json` features, C# language
  features available at the pinned `LangVersion`)?
- Is the pinned version current, and are there security advisories (NuGet `dotnet list package --vulnerable
  --include-transitive`, GitHub advisories) for packages the change touches?
- Does current guidance recommend a different pattern for what the change does (e.g. waiting, logging, retries,
  test data, parallelism, CI artifact publishing)?

Keep research proportionate: a docs-only or tiny change needs a brief check of the one relevant area; don't audit the
whole stack. If a source can't be reached, say so; never present memory as verified current fact.

## 3. Assess

For each candidate modernization: what's in the code (file:line), what current practice is (with source), the
benefit, the cost/risk (breaking changes, migration effort, CI impact), and whether it's in scope. Prefer:

- built-in .NET/library features over hand-written code;
- the framework's existing abstractions (provider contracts, `RunAsync`, `Report.Step`, `Poll`, `CleanupTracker`)
  over new ad-hoc ones;
- no new dependencies without the owner's approval.

Classify each as **defect** (deprecated/vulnerable/broken usage), **recommended** (clear benefit, small cost) or
**optional** (nice to have, larger cost). Mobile work is deferred (R16/R32/R33): note, don't change.

## 4. Report

List findings with sources and dates, the classification, priority (P1–P4) and proposed action. If nothing applies,
say what was checked and why it's current. Record findings and a dated summary in `docs/REVIEW.md` per AGENTS.md,
including which sources were checked.
