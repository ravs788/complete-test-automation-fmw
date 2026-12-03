---
name: documentation-review
description: Check that this repository's documentation (README, docs/*.md, CHANGELOG, XML doc comments, code comments, pipeline comments) matches a change and the actual code, with nothing stale, missing or contradictory. Use before every commit (AGENTS.md gate) and before any push or merge.
---

# Documentation review

Docs in this repo are a deliverable: the owner's rule is "update every affected doc before pushing or merging".
This review finds docs that are **wrong, stale, missing or inconsistent** with the change and the code.

## 1. Inventory

1. Read `AGENTS.md`. Get the change (`git diff --cached`, or the branch diff).
2. Documents to consider: `README.md`, `CHANGELOG.md`, `docs/ARCHITECTURE.md`, `docs/DIAGRAMS.md` (Mermaid),
   `docs/GETTING_STARTED.md`, `docs/CONTRIBUTING.md`, `docs/PLUGIN_ARCHITECTURE.md`, `docs/MOBILE_ARCHITECTURE.md`,
   `docs/SECURITY.md`, `docs/REVIEW.md`, `docs/INTERVIEW_GUIDE.md` if present, comments in `azure-pipelines.yml`
   and `scripts/`, XML `<summary>` comments and inline comments in changed code, and config file comments
   (`providers.json`, `testsettings.json`).

## 2. Find what the change affects

For every changed public type, member, setting, file/folder, command, CI step, default or behaviour:

```bash
grep -rn "<name or key>" README.md CHANGELOG.md docs/ azure-pipelines.yml scripts/ --include=*.md --include=*.yml --include=*.sh
```

Check each hit is still true. Also search for the *old* names/behaviour the change replaced.

## 3. Check

| Check | Detail |
|---|---|
| **Accuracy** | Every claim matches the code now: names, paths, defaults, env var names (`TESTS_`, `LOGGING_`, `PROVIDERS_`, `MOBILE_`, `__` nesting), commands, counts. Run or inspect to confirm when cheap. |
| **Completeness** | New settings, files, artifacts, behaviours and limits are documented where a reader would look (README section, architecture, getting started/troubleshooting, CHANGELOG entry with date and R-number). |
| **Consistency** | The same fact is stated the same way everywhere (tables, diagrams, folder trees, CHANGELOG, REVIEW). Diagrams in `docs/DIAGRAMS.md` still match the flow. |
| **Review ledger** | `docs/REVIEW.md`: new findings have the next free R-number, the sorted table and detail section agree, statuses follow the rules (no invented commit references; "Implemented (verification pending)" until verified). |
| **Code comments** | XML docs on changed members describe current behaviour, parameters and failure modes; no stale TODOs; comments explain why, not what. |
| **Links** | Relative links and anchors resolve (`#section-anchor` matches a heading). |
| **Claims of verification** | CHANGELOG/REVIEW validation lines state what actually ran, with counts; nothing claimed that didn't run. |
| **Audience and tone** | Plain, direct English; short sentences; consistent with the existing docs. No secrets, personal data or machine-specific paths. |

## 4. Report

List each problem as file:line → what's wrong → the correct text (or where the missing doc belongs), with priority.
Fix them when the task authorizes doc updates (the owner's "docs before push" rule usually does). If the change has
no documentation impact, say why. Record findings and a dated summary in `docs/REVIEW.md` per AGENTS.md.
