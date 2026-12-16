# Implementation Report — s1-5-buffers-rings

- **Branch:** `feature/261215-0-s1-5-buffers-rings`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-15 17:42 → 2026-12-15 22:07
- **Status:** `final`
- **Gerado em:** 2026-12-15 22:07

## Resumo

`NativeBuffer`, `PaddedLong`, `SpscRing<T>` (batch publish without a full fence, R7) and `MpscRing<T>` (range-claim `TryPublishBatch`, 4-aligned flags; no reserve/commit in 0.1).

## Mudanças

### Added (27)

- `benchmarks/Prim.Benchmarks/Baselines/RelayMpscRingBuffer.cs` (+183/-0, src)
- `benchmarks/Prim.Benchmarks/Baselines/RelaySpscRingBuffer.cs` (+208/-0, src)
- `benchmarks/Prim.Benchmarks/Buffers/Entry64.cs` (+13/-0, src)
- `benchmarks/Prim.Benchmarks/Buffers/MpscRingBench.cs` (+131/-0, src)
- `benchmarks/Prim.Benchmarks/Buffers/PrimSpscBatchDisasm.cs` (+40/-0, src)
- `benchmarks/Prim.Benchmarks/Buffers/RelaySpscBatchDisasm.cs` (+40/-0, src)
- `benchmarks/Prim.Benchmarks/Buffers/SpscRingBench.cs` (+137/-0, src)
- `changelog.d/feature-261215-0-s1-5-buffers-rings.md` (+15/-0, doc)
- `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md` (+679/-0, doc)
- `docs/reports/bench-history/runs/20261215T235139Z-Prim.Benchmarks.Buffers.MpscRingBench-61fc658-3bb30777.json` (+380/-0, doc)
- `docs/reports/bench-history/runs/20261215T235203Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-61fc658-948ad15e.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261215T235249Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-61fc658-4d4a106a.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T000639Z-Prim.Benchmarks.Buffers.SpscRingBench-61fc658-f1d28176.json` (+431/-0, doc)
- `docs/reports/bench-history/runs/20261216T001544Z-Prim.Benchmarks.Buffers.MpscRingBench-61fc658-22b8d5aa.json` (+380/-0, doc)
- `docs/reports/bench-history/runs/20261216T001603Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-61fc658-2e2d747e.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T001627Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-61fc658-07d54600.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T002841Z-Prim.Benchmarks.Buffers.SpscRingBench-61fc658-55dde5a8.json` (+431/-0, doc)
- `src/Prim/Buffers/MpscRing.cs` (+227/-0, src)
- `src/Prim/Buffers/NativeBuffer.cs` (+73/-0, src)
- `src/Prim/Buffers/PaddedLong.cs` (+11/-0, src)
- `src/Prim/Buffers/SpscRing.cs` (+205/-0, src)
- `tests/Prim.Tests/Buffers/LayoutTests.cs` (+18/-0, test)
- `tests/Prim.Tests/Buffers/MpscRingTests.cs` (+324/-0, test)
- `tests/Prim.Tests/Buffers/NativeBufferTests.cs` (+95/-0, test)
- `tests/Prim.Tests/Buffers/RingConstraintTests.cs` (+22/-0, test)
- `tests/Prim.Tests/Buffers/RingStressTests.cs` (+217/-0, test)
- `tests/Prim.Tests/Buffers/SpscRingTests.cs` (+288/-0, test)

### Changed (7)

- `docs/_index.md` (+1/-0, doc)
- `docs/reports/bench-history/bench-history.json` (+3222/-22, doc)
- `docs/reports/bench-history/bench-history.md` (+137/-1, doc)
- `docs/roadmap.data.json` (+16/-4, doc)
- `docs/roadmap.md` (+1/-1, doc)
- `src/Prim/PublicAPI.Unshipped.txt` (+36/-0, other)
- `tests/Prim.Tests/Architecture/ArchitectureTests.cs` (+5/-1, test)

### Changelog fragment

**feature/261215-0-s1-5-buffers-rings — 2026-12-15:**
- `NativeBuffer`, `PaddedLong`, `SpscRing<T>` (batch publish without a full fence, R7) and `MpscRing<T>` (range-claim `TryPublishBatch`, 4-aligned flags; no reserve/commit in 0.1).
- Relay-baseline benches and stress tests.
- A2 pack test no longer waits on idle build servers; R7 proof in `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md`.

## Arquivos tocados

### src (11)

- [`benchmarks/Prim.Benchmarks/Baselines/RelayMpscRingBuffer.cs`](../../../benchmarks/Prim.Benchmarks/Baselines/RelayMpscRingBuffer.cs) — A (+183/-0)
- [`benchmarks/Prim.Benchmarks/Baselines/RelaySpscRingBuffer.cs`](../../../benchmarks/Prim.Benchmarks/Baselines/RelaySpscRingBuffer.cs) — A (+208/-0)
- [`benchmarks/Prim.Benchmarks/Buffers/Entry64.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/Entry64.cs) — A (+13/-0)
- [`benchmarks/Prim.Benchmarks/Buffers/MpscRingBench.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/MpscRingBench.cs) — A (+131/-0)
- [`benchmarks/Prim.Benchmarks/Buffers/PrimSpscBatchDisasm.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/PrimSpscBatchDisasm.cs) — A (+40/-0)
- [`benchmarks/Prim.Benchmarks/Buffers/RelaySpscBatchDisasm.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/RelaySpscBatchDisasm.cs) — A (+40/-0)
- [`benchmarks/Prim.Benchmarks/Buffers/SpscRingBench.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/SpscRingBench.cs) — A (+137/-0)
- [`src/Prim/Buffers/MpscRing.cs`](../../../src/Prim/Buffers/MpscRing.cs) — A (+227/-0)
- [`src/Prim/Buffers/NativeBuffer.cs`](../../../src/Prim/Buffers/NativeBuffer.cs) — A (+73/-0)
- [`src/Prim/Buffers/PaddedLong.cs`](../../../src/Prim/Buffers/PaddedLong.cs) — A (+11/-0)
- [`src/Prim/Buffers/SpscRing.cs`](../../../src/Prim/Buffers/SpscRing.cs) — A (+205/-0)

### test (7)

- [`tests/Prim.Tests/Architecture/ArchitectureTests.cs`](../../../tests/Prim.Tests/Architecture/ArchitectureTests.cs) — M (+5/-1)
- [`tests/Prim.Tests/Buffers/LayoutTests.cs`](../../../tests/Prim.Tests/Buffers/LayoutTests.cs) — A (+18/-0)
- [`tests/Prim.Tests/Buffers/MpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/MpscRingTests.cs) — A (+324/-0)
- [`tests/Prim.Tests/Buffers/NativeBufferTests.cs`](../../../tests/Prim.Tests/Buffers/NativeBufferTests.cs) — A (+95/-0)
- [`tests/Prim.Tests/Buffers/RingConstraintTests.cs`](../../../tests/Prim.Tests/Buffers/RingConstraintTests.cs) — A (+22/-0)
- [`tests/Prim.Tests/Buffers/RingStressTests.cs`](../../../tests/Prim.Tests/Buffers/RingStressTests.cs) — A (+217/-0)
- [`tests/Prim.Tests/Buffers/SpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/SpscRingTests.cs) — A (+288/-0)

### doc (15)

- [`changelog.d/feature-261215-0-s1-5-buffers-rings.md`](../../../changelog.d/feature-261215-0-s1-5-buffers-rings.md) — A (+15/-0)
- [`docs/_index.md`](../../_index.md) — M (+1/-0)
- [`docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md`](../../reports/2026-12-15-s1-5-trypublishbatch-disasm.md) — A (+679/-0)
- [`docs/reports/bench-history/bench-history.json`](../../reports/bench-history/bench-history.json) — M (+3222/-22)
- [`docs/reports/bench-history/bench-history.md`](../../reports/bench-history/bench-history.md) — M (+137/-1)
- [`docs/reports/bench-history/runs/20261215T235139Z-Prim.Benchmarks.Buffers.MpscRingBench-61fc658-3bb30777.json`](../../reports/bench-history/runs/20261215T235139Z-Prim.Benchmarks.Buffers.MpscRingBench-61fc658-3bb30777.json) — A (+380/-0)
- [`docs/reports/bench-history/runs/20261215T235203Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-61fc658-948ad15e.json`](../../reports/bench-history/runs/20261215T235203Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-61fc658-948ad15e.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261215T235249Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-61fc658-4d4a106a.json`](../../reports/bench-history/runs/20261215T235249Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-61fc658-4d4a106a.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T000639Z-Prim.Benchmarks.Buffers.SpscRingBench-61fc658-f1d28176.json`](../../reports/bench-history/runs/20261216T000639Z-Prim.Benchmarks.Buffers.SpscRingBench-61fc658-f1d28176.json) — A (+431/-0)
- [`docs/reports/bench-history/runs/20261216T001544Z-Prim.Benchmarks.Buffers.MpscRingBench-61fc658-22b8d5aa.json`](../../reports/bench-history/runs/20261216T001544Z-Prim.Benchmarks.Buffers.MpscRingBench-61fc658-22b8d5aa.json) — A (+380/-0)
- [`docs/reports/bench-history/runs/20261216T001603Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-61fc658-2e2d747e.json`](../../reports/bench-history/runs/20261216T001603Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-61fc658-2e2d747e.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T001627Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-61fc658-07d54600.json`](../../reports/bench-history/runs/20261216T001627Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-61fc658-07d54600.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T002841Z-Prim.Benchmarks.Buffers.SpscRingBench-61fc658-55dde5a8.json`](../../reports/bench-history/runs/20261216T002841Z-Prim.Benchmarks.Buffers.SpscRingBench-61fc658-55dde5a8.json) — A (+431/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+16/-4)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-1)

### other (1)

- [`src/Prim/PublicAPI.Unshipped.txt`](../../../src/Prim/PublicAPI.Unshipped.txt) — M (+36/-0)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 61

**Arquivos:**
- [`tests/Prim.Tests/Architecture/ArchitectureTests.cs`](../../../tests/Prim.Tests/Architecture/ArchitectureTests.cs)
- [`tests/Prim.Tests/Buffers/LayoutTests.cs`](../../../tests/Prim.Tests/Buffers/LayoutTests.cs)
- [`tests/Prim.Tests/Buffers/MpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/MpscRingTests.cs)
- [`tests/Prim.Tests/Buffers/NativeBufferTests.cs`](../../../tests/Prim.Tests/Buffers/NativeBufferTests.cs)
- [`tests/Prim.Tests/Buffers/RingConstraintTests.cs`](../../../tests/Prim.Tests/Buffers/RingConstraintTests.cs)
- [`tests/Prim.Tests/Buffers/RingStressTests.cs`](../../../tests/Prim.Tests/Buffers/RingStressTests.cs)
- [`tests/Prim.Tests/Buffers/SpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/SpscRingTests.cs)

## Benchmarks

### `BenchmarkDotNet.Artifacts\results\Prim.Benchmarks.Buffers.SpscRingBench-report-github.md`

| Method | Mean (ns) |
|---|---:|
| `Prim_RoundTrip` | 0.7 |
| `Prim_RoundTrip` | 1.1 |
| `Prim_RoundTrip` | 1.3 |
| `Prim_RoundTrip_Batch32` | 35.2 |
| `Prim_RoundTrip_Batch32` | 39.1 |
| `Prim_RoundTrip_Batch32` | 57.7 |
| `Prim_TryConsume_Empty` | 0.3 |
| `Prim_TryConsume_Empty` | 0.4 |
| `Prim_TryConsume_Empty` | 0.3 |
| `Prim_TryPublish_Full` | 0.4 |
| `Prim_TryPublish_Full` | 0.4 |
| `Prim_TryPublish_Full` | 0.4 |

### `BenchmarkDotNet.Artifacts\results\Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-report-github.md`

| Method | Mean (ns) |
|---|---:|
| `PublishBatch32` | 54.0 |

### `BenchmarkDotNet.Artifacts\results\Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-report-github.md`

| Method | Mean (ns) |
|---|---:|
| `PublishBatch32` | 36.5 |

## Commits ↔ changelog

- **feature/261215-0-s1-5-buffers-rings — 2026-12-15:** `NativeBuffer`, `PaddedLong`, `SpscRing<T>` (batch publish without a full fence, R7) and `MpscRing<T>` (range-claim `TryPublishBatch`, 4-aligned flags; no reserve/commit in 0.1).
  - [`b7dfe99`](https://github.com/brunomaida/Prim/commit/b7dfe99abf27a3db8de6c17e64dedc84ba497bef) feat(S1.5): add NativeBuffer and PaddedLong (S1.5 Task 7)
  - [`0d43442`](https://github.com/brunomaida/Prim/commit/0d434420751baf723939a912261a9bf8b4ab6fdc) feat(S1.5): port SpscRing from Relay without the batch fence (S1.5 Task 8)
  - [`9fa6a80`](https://github.com/brunomaida/Prim/commit/9fa6a80973f157dd11f49414cb42a88f0aa6fc81) fix(S1.5): guard NativeBuffer.FreeAligned against null and close Task 7 review minors (S1.5 Task 8)
  - [`2545a24`](https://github.com/brunomaida/Prim/commit/2545a24a3a2d64efbc1677d6c52d7df7a71933cf) test(S1.5): size SpscRing PreFaultAndLock test below one page (S1.5 Task 8)
  - [`5e9f664`](https://github.com/brunomaida/Prim/commit/5e9f66430929d08b223a2bc63f5eba952eecf8d6) fix(S1.5): harden SpscRing dispose and docs, cover full-path batches (S1.5 Task 8)
  - [`d39adc7`](https://github.com/brunomaida/Prim/commit/d39adc754a13ad02d82daa39d93903637515a41f) feat(S1.5): add MpscRing with range-claim batch publish (S1.5 Task 9)
  - [`8c51ffd`](https://github.com/brunomaida/Prim/commit/8c51ffd87df7f06bfd8670f2f89341e8313ef36c) fix(S1.5): align MpscRing flags, make head cache tear-free, document stalls (S1.5 Task 9)
- **feature/261215-0-s1-5-buffers-rings — 2026-12-15:** Relay-baseline benches and stress tests.
  - [`0d43442`](https://github.com/brunomaida/Prim/commit/0d434420751baf723939a912261a9bf8b4ab6fdc) feat(S1.5): port SpscRing from Relay without the batch fence (S1.5 Task 8)
  - [`59c6010`](https://github.com/brunomaida/Prim/commit/59c6010adef9f6d5f868058646cdd9286e4286d0) perf(S1.5): add Relay-baseline ring benches, disasm probes and stress tests (S1.5 Task 10)
  - [`61fc658`](https://github.com/brunomaida/Prim/commit/61fc658f6f944a6cba30f26f894160a883efdc3e) perf(S1.5): amplify sub-ns ring benches with OperationsPerInvoke (S1.5 Task 10)
- **feature/261215-0-s1-5-buffers-rings — 2026-12-15:** A2 pack test no longer waits on idle build servers; R7 proof in `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md`.
  - [`7d1020a`](https://github.com/brunomaida/Prim/commit/7d1020a9c4da209c1f47166dbda0a3571a3cde3b) docs(S1.5): open row (S1.5 Task 7)
  - [`2545a24`](https://github.com/brunomaida/Prim/commit/2545a24a3a2d64efbc1677d6c52d7df7a71933cf) test(S1.5): size SpscRing PreFaultAndLock test below one page (S1.5 Task 8)
  - [`5e9f664`](https://github.com/brunomaida/Prim/commit/5e9f66430929d08b223a2bc63f5eba952eecf8d6) fix(S1.5): harden SpscRing dispose and docs, cover full-path batches (S1.5 Task 8)
  - [`59c6010`](https://github.com/brunomaida/Prim/commit/59c6010adef9f6d5f868058646cdd9286e4286d0) perf(S1.5): add Relay-baseline ring benches, disasm probes and stress tests (S1.5 Task 10)
  - [`84e7fa8`](https://github.com/brunomaida/Prim/commit/84e7fa8016cd0308b4acc6c3477f61f6a8b856fa) perf(S1.5): record ring parity and R7 disasm proof (S1.5 Task 10)
  - [`381cd6c`](https://github.com/brunomaida/Prim/commit/381cd6ceec85dce4db85783ede9dbc927db70b78) fix(S1.5): stop A2 pack test waiting on idle build servers (S1.5 Task 10)
  - [`42772e9`](https://github.com/brunomaida/Prim/commit/42772e934fa3c59390fbcd46b7ab4df7d36dcdeb) docs(S1.5): scope the R7 report and Dispose docs, bound A2 stream wait (S1.5 Task 10)
  - [`7f44fd7`](https://github.com/brunomaida/Prim/commit/7f44fd7e06cb52dcbb4b6a296595eb1d69ec91b4) docs(S1.5): add changelog fragment (S1.5)

### Todos os commits

- [`7d1020a`](https://github.com/brunomaida/Prim/commit/7d1020a9c4da209c1f47166dbda0a3571a3cde3b) docs(S1.5): open row (S1.5 Task 7)
- [`b7dfe99`](https://github.com/brunomaida/Prim/commit/b7dfe99abf27a3db8de6c17e64dedc84ba497bef) feat(S1.5): add NativeBuffer and PaddedLong (S1.5 Task 7)
- [`0d43442`](https://github.com/brunomaida/Prim/commit/0d434420751baf723939a912261a9bf8b4ab6fdc) feat(S1.5): port SpscRing from Relay without the batch fence (S1.5 Task 8)
- [`9fa6a80`](https://github.com/brunomaida/Prim/commit/9fa6a80973f157dd11f49414cb42a88f0aa6fc81) fix(S1.5): guard NativeBuffer.FreeAligned against null and close Task 7 review minors (S1.5 Task 8)
- [`2545a24`](https://github.com/brunomaida/Prim/commit/2545a24a3a2d64efbc1677d6c52d7df7a71933cf) test(S1.5): size SpscRing PreFaultAndLock test below one page (S1.5 Task 8)
- [`5e9f664`](https://github.com/brunomaida/Prim/commit/5e9f66430929d08b223a2bc63f5eba952eecf8d6) fix(S1.5): harden SpscRing dispose and docs, cover full-path batches (S1.5 Task 8)
- [`63f318d`](https://github.com/brunomaida/Prim/commit/63f318de79c65597ca62f41b4e92dd872fc262de) Merge branch 'develop' into feature/261215-0-s1-5-buffers-rings
- [`d39adc7`](https://github.com/brunomaida/Prim/commit/d39adc754a13ad02d82daa39d93903637515a41f) feat(S1.5): add MpscRing with range-claim batch publish (S1.5 Task 9)
- [`8c51ffd`](https://github.com/brunomaida/Prim/commit/8c51ffd87df7f06bfd8670f2f89341e8313ef36c) fix(S1.5): align MpscRing flags, make head cache tear-free, document stalls (S1.5 Task 9)
- [`59c6010`](https://github.com/brunomaida/Prim/commit/59c6010adef9f6d5f868058646cdd9286e4286d0) perf(S1.5): add Relay-baseline ring benches, disasm probes and stress tests (S1.5 Task 10)
- [`61fc658`](https://github.com/brunomaida/Prim/commit/61fc658f6f944a6cba30f26f894160a883efdc3e) perf(S1.5): amplify sub-ns ring benches with OperationsPerInvoke (S1.5 Task 10)
- [`84e7fa8`](https://github.com/brunomaida/Prim/commit/84e7fa8016cd0308b4acc6c3477f61f6a8b856fa) perf(S1.5): record ring parity and R7 disasm proof (S1.5 Task 10)
- [`3651944`](https://github.com/brunomaida/Prim/commit/3651944ff812c722d47172872a4200feb534745d) Merge branch 'develop' into feature/261215-0-s1-5-buffers-rings
- [`381cd6c`](https://github.com/brunomaida/Prim/commit/381cd6ceec85dce4db85783ede9dbc927db70b78) fix(S1.5): stop A2 pack test waiting on idle build servers (S1.5 Task 10)
- [`42772e9`](https://github.com/brunomaida/Prim/commit/42772e934fa3c59390fbcd46b7ab4df7d36dcdeb) docs(S1.5): scope the R7 report and Dispose docs, bound A2 stream wait (S1.5 Task 10)
- [`7f44fd7`](https://github.com/brunomaida/Prim/commit/7f44fd7e06cb52dcbb4b6a296595eb1d69ec91b4) docs(S1.5): add changelog fragment (S1.5)

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
