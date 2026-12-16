---
title: "Prim"
type: readme
solution: Prim
created: 2026-12-15
---

<!-- auto:header -->
# Prim

Hot-path primitives for the Libs framework: clock, CPU affinity, SPSC/MPSC rings, padding and native buffers.

![.NET](https://img.shields.io/badge/.NET-9.0%20%7C%2010.0-512BD4) ![Version](https://img.shields.io/badge/version-0.1.0-blue)
<!-- /auto:header -->

<!-- auto:overview -->
## Overview

Prim is the hot base of the Libs framework. It depends on the BCL only (no production dependencies) and targets `net9.0` and `net10.0`. Metrics, Relay, KStream.Temporal, Journal, Reply, Wave and Log2 will reference it, so the clock, the ring buffers and the pinning code exist once instead of in many diverging copies.

Every hot path allocates 0 B/op. Ring parity against the frozen Relay `v1.2.0` rings is measured in-run on `net9.0`: every compared ring row passes at ratios 0.84-1.04. `net10.0` is recorded only (up to 1.09). The SPSC `RoundTrip` row (~1 ns) is noise-bound, and the MPSC batch row has no Relay baseline. Planned for later releases: `SeqLock`, `FixedString16/32`, `Unid`, `FixedPoint` and the wait strategy.

Verified scope: the R7 disassembly proof and the stress tests ran on x64 only. ARM64 was not disassembled and relies on the `Volatile.Write` release / `Volatile.Read` acquire contract. 32-bit was not tested. The `HfClock.UtcNanos` budget (at most `NowTicks` + 2 ns) passes on the mean, and the confidence interval straddles the budget (PASS-with-noise).
<!-- /auto:overview -->

<!-- auto:architecture -->
## Architecture

Prim sits at the bottom of the dependency graph: consumers will reference it as a package, and it references no framework assembly.

```
  consumers, planned (Metrics, Relay, KStream.Temporal, Journal, Reply, Wave, Log2)
        │  PackageReference [x.y.z] from the local feed
        ▼
  ┌────────────────────────────┐
  │  src/Prim   (net9.0;net10.0)│   hot base, BCL only
  └────────────────────────────┘
```

Full graph and assembly roles: `docs/TOPOLOGY.md` in the repository.
<!-- /auto:architecture -->

<!-- auto:project-structure -->
## Project Structure

| Project | Layer | Description |
|---|---|---|
| `src/Prim` | src (hot) | The package: `Prim.Time`, `Prim.Threading`, `Prim.Buffers` |
| `tests/Prim.Tests` | tests (cold) | xUnit and FluentAssertions: unit, `Architecture` invariants, stress |
| `benchmarks/Prim.Benchmarks` | benchmarks (cold) | BenchmarkDotNet suites: clock, ring parity against Relay `v1.2.0`, R7 disassembly probes |

Public types:

| Namespace | Types |
|---|---|
| `Prim.Time` | `IClock`, `HfClock`, `SystemClock`, `ManualClock` |
| `Prim.Threading` | `ThreadAffinity`, `SpinWaiter` |
| `Prim.Buffers` | `NativeBuffer`, `PaddedLong`, `SpscRing<T>`, `MpscRing<T>` |

Supporting types:

| Type | Role |
|---|---|
| `ResyncPolicy` | Record struct `(ResyncMode Mode, int IntervalMs)` passed to `HfClock.TryConfigure`; `Default` is periodic every 500 ms |
| `ResyncMode` | `Periodic` (a background thread re-samples system UTC) or `Never` (one anchor, best of 5 samples, then the tick counter only) |
| `AffinityResult` | Outcome of `ThreadAffinity.TryPin`: `Ok`, `InvalidCpu`, `Unsupported`, `Denied`, `ApiError` |
| `SpinPolicy` | Wait behaviour of a `SpinWaiter`: `BusySpin` (dedicated core only) or `SpinThenYield` (yields once every 256 waits) |
<!-- /auto:project-structure -->

<!-- auto:key-concepts -->
## Key Concepts

- **Time:** hot paths read `HfClock.NowTicks` / `HfClock.UtcNanos`, or an injected `IClock` (`SystemClock` in production, `ManualClock` in tests). `DateTime.Now` and `Today` are never used; `DateTime.UtcNow` appears only in `Time/UtcAnchor.cs`. It runs on the thread that first reads `HfClock.UtcNanos` (the anchor setup takes 5 samples and starts the resync thread, unless the mode is `ResyncMode.Never`) and afterwards, in `Periodic` mode, on the resync thread (`Never` starts none). Call `HfClock.TryConfigure` at the composition root, then read `HfClock.UtcNanos` once right after it.
- **Rings:** `SpscRing<T>` and `MpscRing<T>` require `T : unmanaged`, are allocated through `NativeBuffer` and are `IDisposable`. `Dispose` is mandatory; there are no finalizers.
- **Layout:** `PaddedLong` is 128 B with `Value` at offset 64, so producer and consumer counters never share a cache line.
- **Affinity:** `ThreadAffinity.TryPin` returns an enum result instead of throwing; `SpinWaiter` is per caller and holds no shared counter.
- **Constraints:** no `async`, no LINQ, no finalizers; any `net10.0`-only API sits behind `#if` with a `net9.0` path.
- **Invariants:** A2-A11 are enforced by `Architecture` tests in the commit gate, and the public API is snapshotted in `PublicAPI.Shipped.txt`.
<!-- /auto:key-concepts -->

<!-- auto:getting-started -->
## Getting Started

Prerequisites: .NET SDK 10 (builds both `net9.0` and `net10.0`).

```
git clone https://github.com/brunomaida/Prim.git
cd Prim
dotnet build Prim.sln -c Release
dotnet test Prim.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"
```

Consumers pin Prim by exact version from the local feed (`[0.1.0]`), and versions are immutable. There is no application to run: Prim is a library.

```csharp
using Prim.Buffers;
using Prim.Time;

using var ring = new SpscRing<long>(1024);
ring.TryPublish(HfClock.UtcNanos);
ring.TryConsume(out long stamp);
```
<!-- /auto:getting-started -->

<!-- auto:documentation -->
## Documentation

| Doc | Content |
|---|---|
| `docs/_index.md` | Index of all project docs |
| `docs/TOPOLOGY.md` | Assemblies, roles and dependency direction |
| `docs/architecture-decisions.md` | Architecture decisions |
| `docs/bench-methodology.md` | Benchmark and disassembly gate method |
| `docs/roadmap.md` | Roadmap and leaf status |
| `CHANGELOG.md` | Release notes |
| Framework design | Libs framework v1 design spec, section 5.2 (kept in the Libs meta repo) |
<!-- /auto:documentation -->

<!-- auto:performance -->
## Performance

Benchmarks run with BenchmarkDotNet on both TFMs, one run per TFM, and are never compared across TFMs. The `net9.0` ring rows are in-run ratios against the frozen Relay `v1.2.0` rings; the R7 proof that `SpscRing<T>.TryPublishBatch` carries no full fence on x64 is in `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md`. Results and baselines: `docs/reports/bench-history/bench-history.md`. Method: `docs/bench-methodology.md`.
<!-- /auto:performance -->

<!-- auto:development -->
## Development

- Branches: `<type>/<yyMMdd>-<ref>-<slug>` off `develop`; `develop` and `master` are never edited directly.
- Commits: Conventional Commits (`feat:`, `fix:`, `refactor:`, `chore:`, `docs:`, `test:`).
- Every branch carries a `changelog.d/<slug>.md` fragment with a `Perf` block.
- Commit gate (both TFMs): `dotnet test Prim.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"`.
- Stress and perf tests are manual: `Category=Stress`, `Category=Perf`, `Category=Endurance`.
<!-- /auto:development -->

<!-- auto:resumo-ptbr -->
## Resumo (PT-BR)

Prim é a base de caminho quente do framework Libs: relógio (`HfClock`, `IClock`), afinidade de CPU (`ThreadAffinity`, `SpinWaiter`), anéis SPSC/MPSC (`SpscRing<T>`, `MpscRing<T>`), preenchimento de cache line (`PaddedLong`) e buffers nativos (`NativeBuffer`). Usa apenas a BCL e tem como alvo `net9.0` e `net10.0`.

Conceitos: todo caminho quente tem 0 B/op; `DateTime.Now` nunca é usado e `DateTime.UtcNow` só aparece em `Time/UtcAnchor.cs` (na primeira thread que lê `HfClock.UtcNanos` e depois na thread de resync; leia `UtcNanos` uma vez na raiz de composição, logo após `TryConfigure`); os anéis exigem `T : unmanaged` e `Dispose` é obrigatório; as invariantes A2-A11 são verificadas pelos testes `Architecture`.

Para começar: `dotnet build Prim.sln -c Release`, depois o commit gate com `dotnet test Prim.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"`. Os consumidores fixam a versão exata (`[0.1.0]`) a partir do feed local.

Paridade com o Relay `v1.2.0`: medida em `net9.0`, todas as linhas de anel comparadas passam com razões de 0,84 a 1,04; `net10.0` é apenas registrado (até 1,09). A linha SPSC `RoundTrip` (~1 ns) é limitada por ruído e o lote MPSC não tem baseline do Relay. Escopo verificado: a prova R7 (disassembly) e os testes de estresse rodaram só em x64, ARM64 não foi desassemblado, 32-bit não foi testado, e o orçamento de `HfClock.UtcNanos` passa com ruído (PASS-with-noise). Com `ResyncMode.Never` nenhuma thread de resync é iniciada.
<!-- /auto:resumo-ptbr -->

<!-- doc-links:auto -->
## Related

- Docs index: `docs/_index.md`
