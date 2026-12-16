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
| S0 | 1 | — | Repository setup | new repo, born monitored | | | | | in-progress |
| S0.1 | 2 | S0 | Repo scaffold | spec § 5.7 scaffold; W1-W4 wiring by hand until Phase W lands | | [](../../docs/superpowers/plans/2026-12-15-libs-s0-s1-foundation-plan.md) | [](../changelog.d/archived/0.1.0/chore-261215-0-s0-1-repo-scaffold.md) | | done |
| S1 | 1 | — | Prim 0.1: clock, affinity, SPSC/MPSC rings, padding, native buffers | Libs meta S1.3: first usable package; nothing else codes before it | | | | | registered |
| S1.1 | 2 | S1 | Prim 0.1 implementation plan | Libs meta Task 10: one reviewed plan for the 0.1 lines of work before code | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/docs-261215-0-s1-1-prim-0-1-plan.md) | | done |
| S1.2 | 2 | S1 | Architecture invariant tests A2-A7, A10 and A11 with positive controls | spec § 5.4: invariant gates land first and guard the parallel lines | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/chore-261215-0-s1-2-architecture-tests.md) | | done |
| S1.3 | 2 | S1 | Time: IClock, HfClock seqlock anchor with resync, SystemClock, ManualClock | 8 divergent clock copies (spec § 1); one anchor and one resync thread per process | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/feature-261215-0-s1-3-time-clock.md) | | done |
| S1.4 | 2 | S1 | Threading: ThreadAffinity with enum result and per-caller SpinWaiter | Relay refuses cpu >= 64, Wave pins CPU 0 on core 64; Wave spins on a shared counter | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/feature-261215-0-s1-4-threading-affinity.md) | | done |
| S1.5 | 2 | S1 | Buffers: NativeBuffer, PaddedLong, SPSC and MPSC rings at Relay parity | ring copies diverge (spec § 1); R7 batch-fence removal gated by a disasm proof | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/feature-261215-0-s1-5-buffers-rings.md) | | done |
| S1.6 | 2 | S1 | Prim 0.1.0 release preparation | docs, API snapshot and gates ready before the version bump and tag | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/archived/0.1.0/chore-261215-0-s1-6-release-0-1-0.md) | | done |
| S1.7 | 2 | S1 | Prim 0.1.0 local feed publish | first Prim package on the feed; the tag and the push wait for Libs wave 0 (C3) | [](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) | [](superpowers/plans/2026-12-15-s1-1-prim-0-1-plan.md) | [](../changelog.d/docs-261216-0-s1-7-publish-0-1-0.md) | | done |
