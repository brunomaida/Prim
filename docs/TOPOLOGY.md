---
title: "Prim — Topology"
type: topology
solution: Prim
created: 2026-12-15
---

# Prim — Topology

Prim is the hot base of the Libs framework. It depends on the BCL only and is referenced by Metrics, Relay, KStream.Temporal, Journal, Reply, Wave and Log2. Spec: [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.1 and § 5.2. Peers: [architecture decisions](architecture-decisions.md), [bench methodology](bench-methodology.md).

## Assembly Roles

| Project | Role | Tier | Allocation |
|---|---|---|---|
| `Prim` | `src/Prim`: package with clock, affinity, rings, padding, native buffers, SeqLock, value types. No types yet (scaffold) | hot (ultra-low-latency) | zero-alloc on hot paths |
| `Prim.Tests` | `tests/Prim.Tests`: xUnit + FluentAssertions; Architecture tests A2-A11 land with S1.3 | cold | managed |
| `Prim.Benchmarks` | `benchmarks/Prim.Benchmarks`: BenchmarkDotNet entry point; no suites yet | cold | managed |

## Dependency Direction Graph

```
  consumers (Metrics, Relay, KStream.Temporal, Journal, Reply, Wave, Log2)
        │  PackageReference [x.y.z] from the local feed
        ▼
  ┌────────────────────────────┐
  │  src/Prim   (net9.0;net10.0)│   hot base, BCL only
  └────────────────────────────┘
        ▲                  ▲
        │ ProjectReference │ ProjectReference
  tests/Prim.Tests   benchmarks/Prim.Benchmarks
```

Arrows point only downward (A1). Prim references no other framework assembly.
