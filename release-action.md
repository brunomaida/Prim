# Release Action — v0.2.0

**Date:** 2026-12-18
**Version:** 0.2.0 (confirmed by the owner via `version-bump`; commit 056f0a7)
**Branch:** release/v0.2.0 (cut from develop @ 76d91fe) -> master
**Stack:** .NET `net9.0;net10.0` / Prim.sln (Prim, Prim.Tests, Prim.Benchmarks)
**Summary:** Prim 0.2.0: SeqLock, FixedString16/32, Unid, FixedPoint, CpuTopology and ring residuals.

---

## Pre-merge Checklist

| # | Gate | Status | Notes |
|---|------|--------|-------|
| 2a | Correct branch | PASS (deviation) | Work on `release/v0.2.0` cut from develop @ 76d91fe; develop is never edited directly. |
| 2b | Working tree clean | PASS | Clean at start; only release-prep edits afterwards, all committed. |
| 2c | Synced with remote | PASS | develop == origin/develop == 76d91fe after fetch. `release/v0.2.0` is local only. |
| 2d | No pending branches | PASS | No `feature/*`, `fix/*` or `refactor/*` branches. The S2.8 leaf branch `chore/261218-0-s2-8-release-0-2-0` is excluded: it closes after the publish. |
| 2e | Commit log reviewed | PASS | 121 commits master..release/v0.2.0 before the consolidation commit. |
| 2f | CI green on develop | PASS | https://github.com/brunomaida/Prim/actions/runs/50319444927 = success on 76d91fe. |
| 3a | Build succeeds (zero warnings) | PASS | `dotnet build Prim.sln -c Release -warnaserror --no-incremental`: 0 warnings, 0 errors. |
| 3b | No banned patterns | PASS | No `DateTime.Now/Today/UtcNow` or `System.Linq` in `src/` outside `UtcAnchor.cs`; A3-A6 tests pass. |
| 4 | Tests pass | PASS | 252/252 passed, 0 failed, 0 skipped on net9.0 and net10.0 (filter `Category!=Endurance&Category!=Stress&Category!=Perf`). |
| 4a | Security test coverage | N/A | Owner confirmed when asked on 2026-12-18 (release-1 gate 4a): Prim has no auth/PII/financial/public-internet surface (BCL-only in-process library). |
| 4b | Web surface | N/A | No `web-surface:` declaration. |
| 5.0 | changelog.d fragments consolidated | PASS | 8 fragments folded into `[0.2.0] - 2026-12-18`, archived to `changelog.d/archived/0.2.0/`. The S1.7 publish fragment folds here by design (D6). |
| 5a | CHANGELOG versioned | PASS | `[0.2.0] - 2026-12-18` present; empty `[Unreleased]` above it. |
| 5b | Project docs up-to-date | PASS | TOPOLOGY, bench methodology and README describe 0.2. |
| 5c | CLAUDE.md consistent | PASS | Modified 2026-12-18; referenced paths exist. |
| 5d | README.md current | PASS | Project table lists the 3 `.sln` projects. |
| 5e | TOPOLOGY.md updated | PASS | In the master..release diff. |
| 5e-bis | ADR freshness | WARN | `docs/TOPOLOGY.md` and `Prim.csproj` changed since the last ADR commit (2026-12-16); metadata and key types only, no new decision. Advisory, accepted as for 0.1.0. |
| 5f | Benchmark report present | PASS | `docs/reports/bench-history/`; `bench-history-cli gate`: 12 gated benches, none beyond 15 %. |
| 5g | README API references valid | PASS | No missing `Prim.*` call reference. |
| 5h | Hot-path reports fresh | PASS | S2.7 reports dated 2026-12-18; scoped paths last changed 2026-12-17. |
| 5i | Bench history fresh | N/A | No `docs/perf/bench-history.csv`. |
| 5j | README baseline drift | N/A | No CSV, no markers. |
| 5k | Bench refs inventory | N/A | No CSV data row. |
| 5l | README auto-update | N/A | 5j not triggered. |
| 5m | Declared docs freshness | PASS | `docs/TOPOLOGY.md` committed after `Directory.Build.props` (013a8ef after 056f0a7). |
| 5n | README quality audit | PASS | Overview, Architecture, Getting Started and Performance present; one ASCII diagram. |
| 5o | Doc-taxonomy completeness | PASS | `docs-doctor`: all required files present. |
| 5p | Doc-index freshness | PASS | `retrofit_docs.py --check`: current. |
| 5q | External lib DLL freshness | N/A | No `.claude/config/libs-manifest.json`. |
| 5r | Flow-graph sync check | N/A | No `flow-graph:` declaration. |
| 6 | Version tags set | PASS | `Directory.Build.props` `<Version>0.2.0</Version>`. |
| 7 | No sensitive files | PASS | No match in master..HEAD. |

Additional checks: `docs-linkcheck` 0 broken links (roadmap report links repointed to `changelog.d/archived/0.2.0/`). No benchmark re-run (design D3): `git diff f7115fa..develop -- src/Prim benchmarks` shows only `Prim.csproj` and `PublicAPI.*`, so the S2.6 gate evidence holds.

## Commits in this Release

121 commits master..release/v0.2.0 before consolidation: roadmap leaves S1.7 (0.1.0 publish evidence) and S2.1-S2.7. Release prep on `release/v0.2.0`:

- 056f0a7 chore: prepare release v0.2.0
- 013a8ef docs(topology): record 0.2.0 package metadata
- chore(release): consolidate 0.2.0 fragments and record the gates

## Next Step

All gates are PASS or N/A, except 5e-bis (WARN, advisory: accepted per the Gate index). Nothing blocks.

1. Merge `release/v0.2.0` into develop, then `/release-2-merge-master`, with the owner's explicit consent.
2. `/release-3-execute` (tag and GitHub Release, no external publish), then the local feed publish (plan Task 6).

## Post-release

- [ ] Verify the `release.yml` run on tag `v0.2.0`
- [ ] Publish to the local feed
