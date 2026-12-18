# Changelog

All notable changes to Prim are documented here. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

## [0.2.0] - 2026-12-18

### Added

- Publish evidence for Prim `0.1.0` on the local feed: `docs/reports/2026-12-16-s1-7-publish-0-1-0.md` (S1.7). ([docs-261216-0-s1-7-publish-0-1-0](changelog.d/archived/0.2.0/docs-261216-0-s1-7-publish-0-1-0.md))
- Prim 0.2 implementation plan: 17 tasks for `Prim.Sync.SeqLock`, `Prim.Text.FixedString16/32`, `Prim.Identity.Unid`, `Prim.Numerics.FixedPoint` and `Prim.Threading.CpuTopology`, the 0.1 ring and bench residuals, the clock Endurance evidence, and the 0.2.0 release and local feed publish. ([docs-261216-0-s2-1-prim-0-2-plan](changelog.d/archived/0.2.0/docs-261216-0-s2-1-prim-0-2-plan.md))
- Roadmap macro `S2` with leaves S2.1 to S2.8 (plan, sync and text, identity and numerics, threading, buffers residuals, gate evidence, release preparation, release and feed publish). ([docs-261216-0-s2-1-prim-0-2-plan](changelog.d/archived/0.2.0/docs-261216-0-s2-1-prim-0-2-plan.md))
- `Prim.Sync.SeqLock`: single-writer sequence lock, 128 B, with a reader that takes no full fence (S2.2). ([feature-261216-0-s2-2-sync-text](changelog.d/archived/0.2.0/feature-261216-0-s2-2-sync-text.md))
- `Prim.Text.FixedString16` and `FixedString32`: inline fixed-capacity strings (32 B and 64 B). ([feature-261216-0-s2-2-sync-text](changelog.d/archived/0.2.0/feature-261216-0-s2-2-sync-text.md))
- `SeqLockBench`, `FixedStringBench` and the reader fence probes; proof in `docs/reports/2026-12-16-s2-2-seqlock-reader-disasm.md`. ([feature-261216-0-s2-2-sync-text](changelog.d/archived/0.2.0/feature-261216-0-s2-2-sync-text.md))
- `Prim.Identity.Unid`: 8-byte time-ordered identifier with an injected `IClock` and JSON converter; unique within one process only, under the clock conditions documented on `NewId`. ([feature-261216-0-s2-3-identity-numerics](changelog.d/archived/0.2.0/feature-261216-0-s2-3-identity-numerics.md))
- `Prim.Numerics.FixedPoint`: scale constants, `ScaleOf`, `Multiply`, `Divide`, `ToDouble`, `FromDouble`, `ToDoubleByPower`, `FromDoubleByPower`. ([feature-261216-0-s2-3-identity-numerics](changelog.d/archived/0.2.0/feature-261216-0-s2-3-identity-numerics.md))
- `Prim.Threading.CpuTopology.LogicalCount`: online logical processors across all groups, falling back to `Environment.ProcessorCount`. ([feature-261216-0-s2-4-threading-topology](changelog.d/archived/0.2.0/feature-261216-0-s2-4-threading-topology.md))
- Linux affinity evidence for `ThreadAffinity` from the hosted ubuntu run. ([feature-261216-0-s2-4-threading-topology](changelog.d/archived/0.2.0/feature-261216-0-s2-4-threading-topology.md))
- `MpscRingContendedBench` (2 and 4 producers) and the `PrimMpscRoundTripDisasm` probe. ([feature-261216-0-s2-5-buffers-residuals](changelog.d/archived/0.2.0/feature-261216-0-s2-5-buffers-residuals.md))
- Ring residuals report: `docs/reports/2026-12-16-s2-5-ring-residuals.md`. ([feature-261216-0-s2-5-buffers-residuals](changelog.d/archived/0.2.0/feature-261216-0-s2-5-buffers-residuals.md))
- `HfClock.UtcNanos` endurance test (60 min per TFM, both passed) and `SpinWaiterBench` record-only rows. ([test-261217-0-s2-6-gate-evidence](changelog.d/archived/0.2.0/test-261217-0-s2-6-gate-evidence.md))
- S2.6 gate evidence report: gate passes on `net9.0` and `net10.0` (1 WARN-only ring row; `net10.0` `UtcNanos` PASS-with-noise). ([test-261217-0-s2-6-gate-evidence](changelog.d/archived/0.2.0/test-261217-0-s2-6-gate-evidence.md))

### Changed

- Public API snapshot: the 0.2 lines moved to `PublicAPI.Shipped.txt`; package description names the 0.2 surface. ([chore-261218-0-s2-7-release-0-2-0](changelog.d/archived/0.2.0/chore-261218-0-s2-7-release-0-2-0.md))
- README, `TOPOLOGY.md`, `CLAUDE.md` and bench methodology (SeqLock, FixedString and clock Endurance) describe 0.2. ([chore-261218-0-s2-7-release-0-2-0](changelog.d/archived/0.2.0/chore-261218-0-s2-7-release-0-2-0.md))
- The 0.1 hot-path audit and cost map moved to `docs/reports/archive/`; 0.2 delta reports added (0 block, 1 warn: `FixedPoint` `Int128` path). ([chore-261218-0-s2-7-release-0-2-0](changelog.d/archived/0.2.0/chore-261218-0-s2-7-release-0-2-0.md))
- `SeqLock.BeginWrite` and `EndWrite` are `AggressiveInlining`. ([feature-261216-0-s2-2-sync-text](changelog.d/archived/0.2.0/feature-261216-0-s2-2-sync-text.md))
- XML docs: `FixedString*` zero-tail guarantee excludes sources with an embedded `\0`; the `net9.0` load-order note names its evidence. ([feature-261216-0-s2-2-sync-text](changelog.d/archived/0.2.0/feature-261216-0-s2-2-sync-text.md))
- `MpscRing` computes the slot stride per type and hoists slot addressing in batches. ([feature-261216-0-s2-5-buffers-residuals](changelog.d/archived/0.2.0/feature-261216-0-s2-5-buffers-residuals.md))
- `SpscRing` batches copy at most two contiguous segments. On a disposed ring that still holds items, `TryConsumeBatch` with an empty destination now throws `NullReferenceException` (0.1 returned 0). ([feature-261216-0-s2-5-buffers-residuals](changelog.d/archived/0.2.0/feature-261216-0-s2-5-buffers-residuals.md))
- Sub-ns ring round-trip rows loop x1024; their 0.1 history is not comparable. ([feature-261216-0-s2-5-buffers-residuals](changelog.d/archived/0.2.0/feature-261216-0-s2-5-buffers-residuals.md))
- `MpscRing` `TryConsume` / `TryConsumeBatch` zero the consumed payload again (reverses `mpsc-payload-zeroing` Option A). ([test-261217-0-s2-6-gate-evidence](changelog.d/archived/0.2.0/test-261217-0-s2-6-gate-evidence.md))
- Bench drift gate covers budgeted Prim rows outside the ring suites (15 % fail, 5 % warn, no noise band). Ring suites: in-run Prim/Relay ratio only, by hand. ([test-261217-0-s2-6-gate-evidence](changelog.d/archived/0.2.0/test-261217-0-s2-6-gate-evidence.md))
- Methodology: the noise rule applies to `MpscRing` rows again. ([test-261217-0-s2-6-gate-evidence](changelog.d/archived/0.2.0/test-261217-0-s2-6-gate-evidence.md))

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

