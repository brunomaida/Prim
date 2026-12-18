# Changelog

All notable changes to Prim are documented here. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

## [0.1.0] - 2026-12-16

### Added

- Prim repo scaffold: solution, `net9.0;net10.0` build props, central package pins with lock files, and the doc tree. ([chore-261215-0-s0-1-repo-scaffold](changelog.d/archived/0.1.0/chore-261215-0-s0-1-repo-scaffold.md))
- Wiring W1-W4 by hand: roadmap row S0.1, TOPOLOGY, bench-history stub, `changelog.d/`. ([chore-261215-0-s0-1-repo-scaffold](changelog.d/archived/0.1.0/chore-261215-0-s0-1-repo-scaffold.md))
- Architecture invariant tests A2-A7, A10, A11 and the `SourceScan` helper. ([chore-261215-0-s1-2-architecture-tests](changelog.d/archived/0.1.0/chore-261215-0-s1-2-architecture-tests.md))
- README for Prim 0.1.0 (via `create-readme`), `docs/bench-methodology.md` sections (Relay v1.2.0 in-run baseline, R7 disasm grep and control, gate summary) and the `TOPOLOGY.md` key types. ([chore-261215-0-s1-6-release-0-1-0](changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md))
- Audit reports: [resource cost map](docs/reports/archive/2026-12-15-s1-6-resource-cost-map.md) (node set in `docs/reports/archive/2026-12-15-resource-cost-map-prim.json`) and [hot-path audit](docs/reports/archive/2026-12-15-s1-6-hot-path-audit.md). ([chore-261215-0-s1-6-release-0-1-0](changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md))
- Prim 0.1 implementation plan: 14 tasks for `Prim.Time`, `Prim.Threading` and `Prim.Buffers`, plus the 0.1.0 release and the local feed publish. ([docs-261215-0-s1-1-prim-0-1-plan](changelog.d/archived/0.1.0/docs-261215-0-s1-1-prim-0-1-plan.md))
- Roadmap macro `S1` with leaves S1.1 to S1.7 (plan, architecture tests, time, threading, buffers, release preparation, feed publish). ([docs-261215-0-s1-1-prim-0-1-plan](changelog.d/archived/0.1.0/docs-261215-0-s1-1-prim-0-1-plan.md))
- `IClock` with `HfClock` (tick source, `UtcNanos` over a seqlock UTC anchor, `ResyncMode` {`Periodic`, `Never`}, `TryConfigure` gate), `ManualClock` and `SystemClock`. ([feature-261215-0-s1-3-time-clock](changelog.d/archived/0.1.0/feature-261215-0-s1-3-time-clock.md))
- `ThreadAffinity.TryPin` with the `AffinityResult` outcome enum. ([feature-261215-0-s1-4-threading-affinity](changelog.d/archived/0.1.0/feature-261215-0-s1-4-threading-affinity.md))
- `SpinWaiter` per-caller wait struct with `SpinPolicy`. ([feature-261215-0-s1-4-threading-affinity](changelog.d/archived/0.1.0/feature-261215-0-s1-4-threading-affinity.md))
- `NativeBuffer`, `PaddedLong`, `SpscRing<T>` (batch publish without a full fence, R7) and `MpscRing<T>` (range-claim `TryPublishBatch`, 4-aligned flags; no reserve/commit in 0.1). ([feature-261215-0-s1-5-buffers-rings](changelog.d/archived/0.1.0/feature-261215-0-s1-5-buffers-rings.md))
- Relay-baseline benches and stress tests. ([feature-261215-0-s1-5-buffers-rings](changelog.d/archived/0.1.0/feature-261215-0-s1-5-buffers-rings.md))

### Changed

- Public API snapshot: every line of `PublicAPI.Unshipped.txt` moves to `PublicAPI.Shipped.txt` at 0.1.0 (decision `api-ship-0-1-0`, Option A). `Unshipped` keeps only `#nullable enable`, so a later removal fails RS0017 against a real baseline. ([chore-261215-0-s1-6-release-0-1-0](changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md))
- `CLAUDE.md` invariants and bench lines are now accurate. ([chore-261215-0-s1-6-release-0-1-0](changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md))
- Package metadata: accurate `Description`, `README.md` packed into the nupkg, `PackageLicenseExpression` MIT. ([chore-261215-0-s1-6-release-0-1-0](changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md))
- `UtcAnchor.cs`: two trailing `// [cold-path]` markers (resync `Thread.Sleep` and `DateTime.UtcNow` in `Sample`); comment-only, no code change. ([chore-261215-0-s1-6-release-0-1-0](changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md))
- Hot-path audit: PASS, block 0, warn 3, info 40. The three warns are the SPSC batch loops reloading `_basePtr` and `_mask` each iteration (`SpscRing.cs:178`), the net9 per-iteration bounds check in the same loops, and `MpscRing._stride` read at run time (`MpscRing.cs:84`). ([chore-261215-0-s1-6-release-0-1-0](changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md))
- Resource cost map: findings ranked by model cycles saved per Batch32 round trip, led by the `MpscRing` slot-address recompute. These are static estimates, not measurements. The optimisation candidates are deferred to 0.2 and each needs a BenchmarkDotNet A/B before any gain is claimed. ([chore-261215-0-s1-6-release-0-1-0](changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md))

### Fixed

- A2 pack test no longer waits on idle build servers; R7 proof in `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md`. ([feature-261215-0-s1-5-buffers-rings](changelog.d/archived/0.1.0/feature-261215-0-s1-5-buffers-rings.md))

