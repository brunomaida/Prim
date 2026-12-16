# Release Action — v0.1.0

**Date:** 2026-12-16
**Version:** 0.1.0 (confirmed by the owner via `version-bump`; `<Version>0.1.0</Version>` in `Directory.Build.props`, commit 957d666)
**Branch:** release/v0.1.0 (cut from develop @ 34d7a44) -> master
**Stack:** .NET `net9.0;net10.0` / Prim.sln (Prim, Prim.Tests, Prim.Benchmarks)
**Summary:** First Prim release: `Prim.Time` (`IClock`, `HfClock`, `SystemClock`, `ManualClock`), `Prim.Threading` (`ThreadAffinity`, `SpinWaiter`) and `Prim.Buffers` (`NativeBuffer`, `PaddedLong`, `SpscRing<T>`, `MpscRing<T>`). BCL only, MIT, full 0.1.0 public API in `PublicAPI.Shipped.txt`. Packages go to the local feed only.

---

## Pre-merge Checklist

| # | Gate | Status | Notes |
|---|------|--------|-------|
| 2a | Correct branch | PASS (deviation) | Work on `release/v0.1.0` cut from develop @ 34d7a44; develop is never modified (branch-protection rule). Content identical to develop at the cut. |
| 2b | Working tree clean | PASS | Clean at start; only release-prep edits afterwards, all committed. |
| 2c | Synced with remote | PASS | develop == origin/develop == 34d7a44 (0/0 after fetch). `release/v0.1.0` is local only. |
| 2d | No pending branches | PASS | No `feature/*`, `fix/*` or `refactor/*` branches; only develop, master, release/v0.1.0. |
| 2e | Commit log reviewed | PASS | 79 commits master..release/v0.1.0 |
| 2f | CI green on develop | PASS | Run https://github.com/brunomaida/Prim/actions/runs/49778429189 = success on develop 34d7a44. Hosted CI is non-gating until O1 (C2); the local commit gate is the merge gate. |
| 3a | Build succeeds (zero warnings) | PASS | `dotnet build Prim.sln -c Release -warnaserror --no-incremental`: 0 warnings, 0 errors. `Prim.dll` FileVersion 0.1.0.0. |
| 3b | No banned patterns | PASS | Invariants A3-A6 are enforced by the Architecture tests (148/148 pass). Manual grep: no `DateTime.Now/Today/UtcNow` in `src/` outside `UtcAnchor.cs`. |
| 4 | Tests pass | PASS | 148/148 passed, 0 failed, 0 skipped on net9.0 and on net10.0 (filter `Category!=Endurance&Category!=Stress&Category!=Perf`). |
| 4a | Security test coverage | NEEDS ACTION (owner decision) | No `security-surface:` in CLAUDE.md and no Security-category test. Not confirmed interactively. Owner must confirm "no auth/PII/financial/public-internet surface" (-> N/A) or declare it. Prim is a BCL-only in-process library. |
| 4b | Web surface | N/A | No `web-surface:` declaration. |
| 5.0 | changelog.d fragments consolidated | PASS | 7 fragments folded into `[0.1.0] - 2026-12-16`, archived to `changelog.d/archived/0.1.0/` (commit 55f90fc). `changelog_fold` dropped 2 bullets under the non-standard heading "Audit verdicts" (kept in the archived fragment). |
| 5a | CHANGELOG versioned | PASS | `[0.1.0] - 2026-12-16` present; empty `[Unreleased]` above it. |
| 5b | Project docs up-to-date | PASS | TOPOLOGY and ADR log present; no assembly or dependency-edge change. ADR log records no decisions yet (definition only per CLAUDE.md). |
| 5c | CLAUDE.md consistent | PASS | Modified 2026-12-16; invariants and perf lines match the code. |
| 5d | README.md current | PASS | Project table lists the 3 `.sln` projects; README regenerated via `create-readme` in S1.6 (2026-12-16). |
| 5e | TOPOLOGY.md updated | PASS | Updated in commit 2339678 (this release). |
| 5e-bis | ADR freshness | WARN | 5 manifest files (`Prim.sln`, 3 `.csproj`, `docs/TOPOLOGY.md`) changed since the last ADR entry (2026-12-15). The ADR log has no entries; design decisions live in the framework spec. Advisory, accepted. |
| 5f | Benchmark report present | PASS | Bench-history runs dated 2026-12-16 under `docs/reports/bench-history/runs/`. BDN gate (`bench-history-cli gate`): ok, 100 benches, none beyond 5%. |
| 5g | README API references valid | PASS | No `Prim.*` fully-qualified call reference missing in `src/`. |
| 5h | Hot-path reports fresh | NEEDS ACTION (strict; owner waiver proposed) | Audit and cost-map reports are dated 2026-12-15 at develop 1624ea6; `src/Prim` was touched on 2026-12-16 (dd7aa89, c78999b). The diff 1624ea6..HEAD in `src/Prim/**/*.cs` is two trailing `// [cold-path]` comments in `UtcAnchor.cs`; the rest is `PublicAPI.*.txt` and `Prim.csproj` metadata. No executable change. |
| 5i | Bench history fresh | N/A | No `docs/perf/bench-history.csv`. |
| 5j | README baseline drift | N/A | No CSV, no markers. |
| 5k | Bench refs inventory | N/A | No CSV data row. |
| 5l | README auto-update | N/A | 5j not triggered. |
| 5m | Declared docs freshness | PASS | `doc-scopes:` has the `docs/TOPOLOGY.md:` row. TOPOLOGY was stale against `Prim.csproj` and `Directory.Build.props` metadata edits; patched in 2339678 (one line: version 0.1.0, MIT, TFMs). |
| 5n | README quality audit | PASS | 5n.1 Overview, Architecture, Getting Started present; 5n.2 ASCII diagram in Architecture; 5n.3 Performance heading present. |
| 5o | Doc-taxonomy completeness | PASS | `docs-doctor --strict` exit 0, all required files present (archetype lib-hotpath). |
| 5p | Doc-index freshness | PASS | `retrofit_docs.py --check`: `docs/_index.md` current. |
| 5q | External lib DLL freshness | N/A | No `.claude/config/libs-manifest.json`. |
| 5r | Flow-graph sync check | N/A | No `flow-graph:` declaration. |
| 6 | Version tags set | PASS | `Directory.Build.props` `<Version>0.1.0</Version>`; `Prim.dll` FileVersion 0.1.0.0. |
| 7 | No sensitive files | PASS | No match in master..HEAD diff. |

Additional checks run: `docs-linkcheck` 0 broken links (13 docs; roadmap links repointed to `changelog.d/archived/0.1.0/`); `docs-doctor --strict` exit 0.

## Commits in this Release

79 commits master..release/v0.1.0. Roadmap leaves S0.1 (repo scaffold), S1.1 (plan), S1.2 (architecture tests), S1.3 (time/clock), S1.4 (threading), S1.5 (buffers, rings), S1.6 (release preparation). Release prep on `release/v0.1.0`:

- 957d666 chore: prepare release v0.1.0
- 55f90fc chore(changelog): consolidate fragments into 0.1.0
- 2339678 docs(topology): record 0.1.0 package metadata

## Next Step

Not all gates are PASS or N/A. Gates that block per the Gate index: 4a (NEEDS ACTION), 5h (NEEDS ACTION, strict). Advisory, accepted: 5e-bis WARN.

1. Owner: decide 4a (confirm no security surface -> N/A, or declare `security-surface:`).
2. Owner: decide 5h (waive: only comment markers changed in `src/Prim/**/*.cs` since the audit, or rerun `/hot-path-audit` and `/resource-cost-mapping`).
3. Then `/release-2-merge-master` (merge to master, push) and `/release-3-execute` (pack into the local feed, tag, GitHub Release) - NOT run here. Packages go to the local feed only; NuGet.org and GitHub Packages gates are N/A.

## Post-release

- [ ] Verify CI/CD pipeline (if applicable)
- [ ] Notify stakeholders
