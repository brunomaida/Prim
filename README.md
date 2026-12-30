---
title: "Prim"
type: readme
solution: Prim
created: 2026-12-15
---

<!-- auto:header -->
# Prim

Hot-path primitives for the Libs framework: clock, CPU affinity and topology, SPSC/MPSC rings, padding, native buffers, sequence lock, fixed strings, process-local ids and fixed-point math.

![.NET](https://img.shields.io/badge/.NET-9.0%20%7C%2010.0-512BD4) ![Version](https://img.shields.io/badge/version-0.2.2-blue)
<!-- /auto:header -->

<!-- auto:overview -->
## Overview

Prim is the hot base of the Libs framework. It depends on the BCL only (no production dependencies) and targets `net9.0` and `net10.0`. It holds the clock, the pinning code, the ring buffers, a sequence lock (`SeqLock`), fixed-capacity strings (`FixedString16`, `FixedString32`), an 8-byte id (`Unid`, `UnidJsonConverter`), fixed-point math (`FixedPoint`) and the CPU topology query (`CpuTopology`), so this code exists once instead of in many diverging copies. Metrics references it; Relay, KStream.Temporal, Journal, Reply, ServiceControl.Kit, Wave and Log2 are planned consumers.

Benchmarked rows with a memory diagnoser report 0 B/op; `ToString` and JSON reads allocate and belong on cold paths. Ring parity against the frozen Relay `v1.2.0` rings was measured in-run on the 0.2.0 code: on `net9.0`, 20 of 21 compared rows pass and 1 is WARN-only (`SpscRing<T>` `RoundTrip`, capacity 64, ratio 1.275). `net10.0` is recorded only. The MPSC batch row has no Relay baseline.

Verified scope: the R7 disassembly proofs (rings and `SeqLock`) and the stress tests ran on x64 only. ARM64 was not disassembled and relies on the `Volatile` release / acquire contract and the explicit barriers in the code. 32-bit was not tested. The `HfClock.UtcNanos` budget (at most `NowTicks` + 2 ns) passes on `net9.0` (+1.656 ns) and is PASS-with-noise on `net10.0`: the mean passes and the confidence interval straddles the budget.
<!-- /auto:overview -->

<!-- auto:architecture -->
## Architecture

Prim sits at the bottom of the dependency graph: consumers reference it as a package, and it references no other Libs framework assembly. It has no package dependency. Since 0.2.0 it also references, from the .NET shared framework, the in-box `System.Text.Json` (`Unid`, `UnidJsonConverter`), `System.Security.Cryptography` (`Unid.FromGuidHash`), `System.Memory` and, on `net9.0`, `System.Runtime.Intrinsics` (`SeqLock`).

```
  consumers: Metrics; planned: Relay, Relay.Pipes, KStream.Temporal, Journal, Reply, ServiceControl.Kit, Wave, Log2
        │  PackageReference [x.y.z] from the feed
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
| `src/Prim` | src (hot) | The package: `Prim.Time`, `Prim.Threading`, `Prim.Buffers`, `Prim.Sync`, `Prim.Text`, `Prim.Identity`, `Prim.Numerics` |
| `tests/Prim.Tests` | tests (cold) | xUnit and FluentAssertions: unit, `Architecture` invariants, stress |
| `benchmarks/Prim.Benchmarks` | benchmarks (cold) | BenchmarkDotNet suites: clock, wait strategy, ring parity against Relay `v1.2.0`, `SeqLock`, `FixedString16` / `FixedString32`, `Unid`, `FixedPoint`, R7 disassembly probes |

Public types:

| Namespace | Types |
|---|---|
| `Prim.Time` | `IClock`, `HfClock`, `SystemClock`, `ManualClock` |
| `Prim.Threading` | `ThreadAffinity`, `CpuTopology`, `SpinWaiter` |
| `Prim.Buffers` | `NativeBuffer`, `PaddedLong`, `SpscRing<T>`, `MpscRing<T>` |
| `Prim.Sync` | `SeqLock` |
| `Prim.Text` | `FixedString16`, `FixedString32` |
| `Prim.Identity` | `Unid`, `UnidJsonConverter` |
| `Prim.Numerics` | `FixedPoint` |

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
- **Rings:** `SpscRing<T>` takes one producer thread and one consumer thread; `MpscRing<T>` takes any number of producers and one consumer. Both require `T : unmanaged` and a power-of-two capacity, are allocated through `NativeBuffer` and are `IDisposable`. `Dispose` is mandatory (there are no finalizers) and is not thread-safe: call it only after producers and consumer have stopped. In `MpscRing<T>`, a producer paused between its claim and its flag write stalls delivery for all producers until it resumes.
- **Sequence lock:** `SeqLock` is a mutable struct for one writer and many readers. The writer brackets its stores with `BeginWrite` / `EndWrite`, each with a full fence. A reader calls `BeginRead` (which spins while a write is in progress), copies the data and keeps the copy only if `TryEndRead` returns `true`; otherwise it retries. Never copy a `SeqLock` or keep it in a `readonly` field, because torn reads would then validate. The read path has no full fence on x64. On `net9.0` x64 the read order relies on current RyuJIT behaviour, verified only at the benchmark probe.
- **Fixed strings:** `FixedString16` and `FixedString32` are mutable unmanaged structs that hold up to 16 or 32 UTF-16 chars inline, with no synchronization. The length ends at the first `\0`. `Write` truncates silently, returns the count written and zero-fills the tail. Equality compares all chars, so do not write a source with an embedded `\0`. The `AsSpan` result aliases the instance, and `ToString` allocates.
- **Ids:** `Unid` holds 42 bits of Unix milliseconds and a 22-bit process-wide counter. `Unid.NewId(IClock)` is thread-safe and ids order by millisecond. Ids are unique within one process only, and only while the clock never steps back and advances at least 1 ms every 4,000,000 calls (a frozen clock repeats ids). `Unid.FromGuidHash` derives a deterministic id from a legacy `Guid`, without time order. `UnidJsonConverter`, applied by attribute on `Unid`, writes 16 lowercase hex chars and reads that form or a legacy GUID string; reading allocates.
- **Fixed point:** `FixedPoint` works on `long` values scaled by 10^N. `Multiply` and `Divide` use a 128-bit intermediate and round half away from zero. A result outside `long` is truncated without an error, and a zero divisor throws. `ScaleOf` accepts exponents 0 to 17. Only a non-negative product below 2^63 with a positive divisor takes the 64-bit fast path; negative products, larger products and negative divisors take the slower `Int128` path. The `double` conversions are for display, not for hot paths.
- **Layout:** `PaddedLong` is 128 B with `Value` at offset 64, so producer and consumer counters never share a cache line. `SeqLock` is 128 B, `FixedString16` 32 B, `FixedString32` 64 B and `Unid` 8 B.
- **Affinity and topology:** `ThreadAffinity.TryPin` returns an enum result instead of throwing and accepts CPU indexes 0-63 only. `CpuTopology.LogicalCount` is the number of active logical processors in the system, read once. It is not the count this process may use: that is `Environment.ProcessorCount`, which is also the fallback. `SpinWaiter` is per caller and holds no shared counter.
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

Consumers pin Prim by exact version from GitHub Packages or the local feed (`[0.2.2]`), and versions are immutable. There is no application to run: Prim is a library.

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
| `docs/reports/2026-12-17-s2-6-gate-evidence.md` | Performance gate evidence for the 0.2 surface |
| `docs/roadmap.md` | Roadmap and leaf status |
| `CHANGELOG.md` | Release notes |
| Framework design | Libs framework v1 design spec, section 5.2 (kept in the Libs meta repo) |
<!-- /auto:documentation -->

<!-- auto:performance -->
## Performance

Benchmarks run with BenchmarkDotNet on both TFMs, one run per TFM, and are never compared across TFMs. Gate results, from `docs/reports/2026-12-17-s2-6-gate-evidence.md` (x64, one host, 0.2.0 code). 0.2.1 changes `SpscRing<T>` (8 B smaller object, same publish and consume code) and `Unid.NewId`. 0.2.2 changes the batch copy of `SpscRing<T>`: on a shared cloud VM, so indicative only, publishing and draining 4 items on `net9.0` took 1.37 times the Relay time before the change (one run) and 0.67 to 1.01 times after it (three runs). The gate rows below were not measured again on a quiet host:

| Gate | `net9.0` | `net10.0` |
|---|---|---|
| Ring parity against Relay `v1.2.0`, 21 rows | 20 PASS, 1 WARN-only | recorded only |
| `SeqLock` uncontended read (budget 2 ns) | 0.440 ns | 0.453 ns |
| `FixedString16.Length` (budget 3 ns) | 1.601 ns (largest mean) | 1.789 ns (largest mean) |
| `HfClock.UtcNanos` − `NowTicks` (budget 2 ns) | PASS (+1.656 ns) | PASS-with-noise |

The WARN-only row is `SpscRing<T>` `RoundTrip` at capacity 64 (ratio 1.275); its disassembly matches Relay except for field displacements. The `SeqLock` and `FixedString16` values are carried from the S2.2 run, not measured again.

The `net9.0` ring rows are in-run ratios against the frozen Relay `v1.2.0` rings; the R7 proof that `SpscRing<T>.TryPublishBatch` carries no full fence on x64 is in `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md`, repeated for the 0.2.2 copy path in `docs/reports/2026-12-30-s4-5-hot-path-audit-delta.md`, and the `SeqLock` reader proof is in `docs/reports/2026-12-16-s2-2-seqlock-reader-disasm.md`. Results and baselines: `docs/reports/bench-history/bench-history.md`. Method: `docs/bench-methodology.md`.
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

Prim é a base de caminho quente do framework Libs: relógio (`HfClock`, `IClock`), afinidade e topologia de CPU (`ThreadAffinity`, `CpuTopology`, `SpinWaiter`), anéis SPSC/MPSC (`SpscRing<T>`, `MpscRing<T>`), preenchimento de cache line (`PaddedLong`), buffers nativos (`NativeBuffer`), sequence lock (`SeqLock`), strings de capacidade fixa (`FixedString16`, `FixedString32`), identificador de 8 bytes (`Unid`, `UnidJsonConverter`) e matemática de ponto fixo (`FixedPoint`). Usa apenas a BCL e tem como alvo `net9.0` e `net10.0`.

Conceitos: as linhas de benchmark com diagnóstico de memória têm 0 B/op (`ToString` e a leitura JSON alocam); `DateTime.Now` nunca é usado e `DateTime.UtcNow` só aparece em `Time/UtcAnchor.cs` (na primeira thread que lê `HfClock.UtcNanos` e depois na thread de resync; leia `UtcNanos` uma vez na raiz de composição, logo após `TryConfigure`; com `ResyncMode.Never` nenhuma thread de resync é iniciada); os anéis exigem `T : unmanaged` e `Dispose` é obrigatório; as invariantes A2-A11 são verificadas pelos testes `Architecture`.

- `SeqLock`: um escritor e vários leitores; nunca copie a struct nem a guarde em campo `readonly`. Em `net9.0` x64 a ordem de leitura depende do comportamento atual do RyuJIT.
- `FixedString16` / `FixedString32`: `Write` trunca sem erro e não há sincronização.
- `Unid`: único apenas dentro de um processo, e enquanto o relógio não retrocede e avança ao menos 1 ms a cada 4.000.000 chamadas. `UnidJsonConverter` grava 16 caracteres hexadecimais.
- `FixedPoint`: intermediário de 128 bits; um resultado fora de `long` é truncado sem erro. Só produto não negativo abaixo de 2^63 com divisor positivo usa o caminho rápido de 64 bits; o resto vai por `Int128`, mais lento.
- `CpuTopology.LogicalCount`: processadores lógicos ativos no sistema, não os disponíveis ao processo.

Para começar: `dotnet build Prim.sln -c Release`, depois o commit gate com `dotnet test Prim.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"`. Os consumidores fixam a versão exata (`[0.2.2]`) a partir do GitHub Packages ou do feed local.

Desempenho (S2.6, código da 0.2.0; os anéis não foram medidos de novo em máquina dedicada na 0.2.1 nem na 0.2.2): paridade com o Relay `v1.2.0` em `net9.0` com 20 linhas PASS e 1 apenas WARN (`SpscRing<T>` `RoundTrip`, capacidade 64, razão 1,275); `net10.0` é apenas registrado. Leitura do `SeqLock`: 0,440 / 0,453 ns (`net9.0` / `net10.0`). `FixedString16.Length`: no máximo 1,601 / 1,789 ns. `HfClock.UtcNanos` − `NowTicks`: PASS em `net9.0` (+1,656 ns) e PASS-with-noise em `net10.0`. Escopo verificado: as provas R7 (disassembly) e os testes de estresse rodaram só em x64, ARM64 não foi desassemblado e 32-bit não foi testado. A 0.2.2 muda a cópia em lote do `SpscRing<T>`: em VM de nuvem compartilhada, só como indicação, publicar e drenar 4 itens em `net9.0` levava 1,37 vez o tempo do Relay antes (uma execução) e passou a 0,67 a 1,01 vez (três execuções).
<!-- /auto:resumo-ptbr -->

<!-- doc-links:auto -->
## Related

- Docs index: `docs/_index.md`
