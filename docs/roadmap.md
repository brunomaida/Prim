---
title: "Roadmap — Prim"
type: report
solution: Prim
status: draft
created: 2026-12-15
---

# Roadmap — Prim

Hot-path foundation library for the Libs framework (BCL only, `net9.0;net10.0`). Rows use the 10-column manifest grammar.

| id | level | parent | title | reason | spec | plan | report | issue | status |
|----|----|----|----|----|----|----|----|----|----|
| S0 | 1 | — | Repository setup | new repo, born monitored | | | | | done |
| S0.1 | 2 | S0 | Repo scaffold | spec § 5.7 scaffold; W1-W4 wiring by hand until Phase W lands | | [](../../docs/superpowers/plans/2026-12-15-libs-s0-s1-foundation-plan.md) | [](../changelog.d/archived/0.1.0/chore-261215-0-s0-1-repo-scaffold.md) | | done |
| S1 | 1 | — | Prim 0.1: clock, affinity, SPSC/MPSC rings, padding, native buffers | Libs meta S1.3: first usable package; nothing else codes before it | | | | | done |
| S1.1 | 2 | S1 | Prim 0.1 implementation plan | Libs meta Task 10: one reviewed plan for the 0.1 lines of work before code | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/docs-261215-0-s1-1-prim-0-1-plan.md) | | done |
| S1.2 | 2 | S1 | Architecture invariant tests A2-A7, A10 and A11 with positive controls | spec § 5.4: invariant gates land first and guard the parallel lines | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/chore-261215-0-s1-2-architecture-tests.md) | | done |
| S1.3 | 2 | S1 | Time: IClock, HfClock seqlock anchor with resync, SystemClock, ManualClock | 8 divergent clock copies (spec § 1); one anchor and one resync thread per process | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/feature-261215-0-s1-3-time-clock.md) | | done |
| S1.4 | 2 | S1 | Threading: ThreadAffinity with enum result and per-caller SpinWaiter | Relay refuses cpu >= 64, Wave pins CPU 0 on core 64; Wave spins on a shared counter | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/feature-261215-0-s1-4-threading-affinity.md) | | done |
| S1.5 | 2 | S1 | Buffers: NativeBuffer, PaddedLong, SPSC and MPSC rings at Relay parity | ring copies diverge (spec § 1); R7 batch-fence removal gated by a disasm proof | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/feature-261215-0-s1-5-buffers-rings.md) | | done |
| S1.6 | 2 | S1 | Prim 0.1.0 release preparation | docs, API snapshot and gates ready before the version bump and tag | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md) | | done |
| S1.7 | 2 | S1 | Prim 0.1.0 local feed publish | first Prim package on the feed; the tag and the push wait for Libs wave 0 (C3) | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/docs-261216-0-s1-7-publish-0-1-0.md) | | done |
| S2 | 1 | — | Prim 0.2: SeqLock, FixedString16/32, Unid, FixedPoint, CpuTopology | Libs meta S1.5: value types out of Wave, plus the 0.1 residuals before the Libs S1.8 gate | | | | | in-progress |
| S2.1 | 2 | S2 | Prim 0.2 implementation plan | Libs meta Task 11: one reviewed plan for the 0.2 lines before code; phase-intake auto path: new macro S2 (S1 done, no in-progress parent), owner confirms in the plan's phase-intake callout | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md) | [](../changelog.d/docs-261216-0-s2-1-prim-0-2-plan.md) | | done |
| S2.2 | 2 | S2 | Sync and Text: SeqLock with an acquire-only reader, FixedString16 and FixedString32 | Wave SeqLock pays 2 full fences per read; spec § 5.5 budgets SeqLock read ≤ 2 ns and Length ≤ 3 ns | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md) | [](../changelog.d/feature-261216-0-s2-2-sync-text.md) | | done |
| S2.3 | 2 | S2 | Identity and Numerics: Unid on an injected IClock, FixedPoint | Wave UnidGenerator reads DateTimeOffset.UtcNow; Wave cannot share its value types (spec § 1) | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md) | [](../changelog.d/feature-261216-0-s2-3-identity-numerics.md) | | done |
| S2.4 | 2 | S2 | Threading: CpuTopology and Linux affinity evidence | spec § 5.2 CpuTopology shape was unverified against Metron; Linux ThreadAffinity has hosted-run evidence only | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md) | [](../changelog.d/feature-261216-0-s2-4-threading-topology.md) | | done |
| S2.5 | 2 | S2 | Buffers: ring cost-map fixes and ring bench residuals | 0.1 cost map defers MPSC addressing and SPSC batch loops to 0.2; SPSC RoundTrip is noise-bound | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md) | [](../changelog.d/feature-261216-0-s2-5-buffers-residuals.md) | | done |
| S2.6 | 2 | S2 | Gate evidence: clock Endurance, UtcNanos CI, tail percentiles, record-only rows | Endurance is mandatory before 1.0.0; the 0.1 UtcNanos budget passed on the mean only | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md) | [](../changelog.d/test-261217-0-s2-6-gate-evidence.md) | | done |
| S2.7 | 2 | S2 | Prim 0.2.0 release preparation | docs, API snapshot, cost-map and hot-path deltas ready before the version bump and tag | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-18-s2-7-release-prep.md) | [](../changelog.d/chore-261218-0-s2-7-release-0-2-0.md) | | done |
| S2.8 | 2 | S2 | Prim 0.2.0 release and local feed publish | Libs S1.8 gate needs Prim 0.2 on the feed | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-18-s2-8-release-0-2-0.md) | | | in-progress |
