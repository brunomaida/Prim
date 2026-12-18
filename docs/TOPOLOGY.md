---
title: "Prim — Topology"
type: topology
solution: Prim
created: 2026-12-15
---

# Prim — Topology

Prim is the hot base of the Libs framework. It depends on the BCL only and will be referenced by its planned consumers: Metrics, Relay, KStream.Temporal, Journal, Reply, Wave and Log2. Spec: [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.1 and § 5.2. Peers: [architecture decisions](architecture-decisions.md), [bench methodology](bench-methodology.md).

## Assembly Roles

| Assembly | Role | Latency tier | Key types |
|---|---|---|---|
| `Prim` | Hot base package: clock, affinity, topology, rings, padding, native buffers, sequence lock, fixed strings, ids and fixed-point math. BCL only | hot (ultra-low-latency), zero-alloc on hot paths | `IClock`, `HfClock`, `SystemClock`, `ManualClock`, `ThreadAffinity`, `SpinWaiter`, `NativeBuffer`, `PaddedLong`, `SpscRing<T>`, `MpscRing<T>`, `CpuTopology`, `SeqLock`, `FixedString16`, `FixedString32`, `Unid`, `UnidJsonConverter`, `FixedPoint` |

`tests/Prim.Tests` (xUnit, FluentAssertions) and `benchmarks/Prim.Benchmarks` (BenchmarkDotNet entry point) are cold and not listed as assemblies.

Package metadata: `Prim` version 0.1.0, `PackageLicenseExpression` MIT, targets `net9.0;net10.0`. No dependency edge changed in 0.1.0 or 0.2.0.

## Dependency Direction Graph

```
  planned consumers (Metrics, Relay, KStream.Temporal, Journal, Reply, Wave, Log2)
        │  PackageReference [x.y.z] from the local feed
        ▼
  ┌────────────────────────────┐
  │  src/Prim   (net9.0;net10.0)│   hot base, BCL only
  └────────────────────────────┘
        ▲                  ▲
        │ ProjectReference │ ProjectReference
  tests/Prim.Tests   benchmarks/Prim.Benchmarks
```

Consumer arrows point toward Prim; Prim references no framework assembly.

<!-- doc-links:auto -->
## Related

- [Architecture decisions](architecture-decisions.md)
- [Bench methodology](bench-methodology.md)
