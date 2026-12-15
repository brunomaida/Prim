---
title: "Prim — Topology"
type: topology
solution: Prim
created: 2026-12-15
---

# Prim — Topology

Prim is the hot base of the Libs framework. It depends on the BCL only and is referenced by Metrics, Relay, KStream.Temporal, Journal, Reply, Wave and Log2. Spec: [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.1 and § 5.2. Peers: [architecture decisions](architecture-decisions.md), [bench methodology](bench-methodology.md).

## Assembly Roles

| Assembly | Role | Latency tier | Key types |
|---|---|---|---|
| `Prim` | Hot base package: clock, affinity, rings, padding, native buffers, SeqLock, value types. BCL only. No types yet (scaffold) | hot (ultra-low-latency), zero-alloc on hot paths | none yet |

`tests/Prim.Tests` (xUnit, FluentAssertions) and `benchmarks/Prim.Benchmarks` (BenchmarkDotNet entry point) are cold and not listed as assemblies.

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
