# Implementation Report — s2-3-identity-numerics

- **Branch:** `feature/261216-0-s2-3-identity-numerics`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-16 13:55 → 2026-12-17 10:27
- **Status:** `final`
- **Gerado em:** 2026-12-17 10:27

## Resumo

`Prim.Identity.Unid`: 8-byte time-ordered identifier with an injected `IClock` and JSON converter; unique within one process only, under the clock conditions documented on `NewId`.

## Mudanças

### Added (14)

- `benchmarks/Prim.Benchmarks/Identity/UnidBench.cs` (+47/-0, src)
- `benchmarks/Prim.Benchmarks/Numerics/FixedPointBench.cs` (+58/-0, src)
- `changelog.d/feature-261216-0-s2-3-identity-numerics.md` (+12/-0, doc)
- `docs/reports/bench-history/runs/20261217T125013Z-Prim.Benchmarks.Identity.UnidBench-363da0a-ad93546f.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261217T125538Z-Prim.Benchmarks.Numerics.FixedPointBench-363da0a-e3cdd450.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261217T125936Z-Prim.Benchmarks.Identity.UnidBench-363da0a-ab567134.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261217T130515Z-Prim.Benchmarks.Numerics.FixedPointBench-363da0a-e8c0d216.json` (+91/-0, doc)
- `src/Prim/Identity/Unid.cs` (+147/-0, src)
- `src/Prim/Identity/UnidGenerator.cs` (+30/-0, src)
- `src/Prim/Identity/UnidJsonConverter.cs` (+50/-0, src)
- `src/Prim/Numerics/FixedPoint.cs` (+160/-0, src)
- `tests/Prim.Tests/Identity/UnidJsonTests.cs` (+52/-0, test)
- `tests/Prim.Tests/Identity/UnidTests.cs` (+96/-0, test)
- `tests/Prim.Tests/Numerics/FixedPointTests.cs` (+145/-0, test)

### Changed (7)

- `docs/reports/bench-history/bench-history.json` (+482/-2, doc)
- `docs/reports/bench-history/bench-history.md` (+35/-1, doc)
- `docs/roadmap.data.json` (+11/-5, doc)
- `docs/roadmap.md` (+1/-1, doc)
- `docs/superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md` (+4/-4, doc)
- `src/Prim/PublicAPI.Unshipped.txt` (+35/-0, other)
- `tests/Prim.Tests/Buffers/LayoutTests.cs` (+8/-0, test)

### Changelog fragment

**feature/261216-0-s2-3-identity-numerics — 2026-12-16:**
- `Prim.Identity.Unid`: 8-byte time-ordered identifier with an injected `IClock` and JSON converter; unique within one process only, under the clock conditions documented on `NewId`.
- `Prim.Numerics.FixedPoint`: scale constants, `ScaleOf`, `Multiply`, `Divide`, `ToDouble`, `FromDouble`, `ToDoubleByPower`, `FromDoubleByPower`.
- Perf: record-only baselines, 0 B allocated on all rows, net9.0 / net10.0 means: `NewId` system clock 24.539 / 24.001 ns, manual clock 6.839 / 7.184 ns; `Multiply` 64-bit path 2.346 / 2.738 ns, `Int128` path 38.268 / 7.423 ns; `Divide` 64-bit path 2.224 / 2.535 ns, `Int128` path 55.325 / 8.182 ns.

## Arquivos tocados

### src (6)

- [`benchmarks/Prim.Benchmarks/Identity/UnidBench.cs`](../../../benchmarks/Prim.Benchmarks/Identity/UnidBench.cs) — A (+47/-0)
- [`benchmarks/Prim.Benchmarks/Numerics/FixedPointBench.cs`](../../../benchmarks/Prim.Benchmarks/Numerics/FixedPointBench.cs) — A (+58/-0)
- [`src/Prim/Identity/Unid.cs`](../../../src/Prim/Identity/Unid.cs) — A (+147/-0)
- [`src/Prim/Identity/UnidGenerator.cs`](../../../src/Prim/Identity/UnidGenerator.cs) — A (+30/-0)
- [`src/Prim/Identity/UnidJsonConverter.cs`](../../../src/Prim/Identity/UnidJsonConverter.cs) — A (+50/-0)
- [`src/Prim/Numerics/FixedPoint.cs`](../../../src/Prim/Numerics/FixedPoint.cs) — A (+160/-0)

### test (4)

- [`tests/Prim.Tests/Buffers/LayoutTests.cs`](../../../tests/Prim.Tests/Buffers/LayoutTests.cs) — M (+8/-0)
- [`tests/Prim.Tests/Identity/UnidJsonTests.cs`](../../../tests/Prim.Tests/Identity/UnidJsonTests.cs) — A (+52/-0)
- [`tests/Prim.Tests/Identity/UnidTests.cs`](../../../tests/Prim.Tests/Identity/UnidTests.cs) — A (+96/-0)
- [`tests/Prim.Tests/Numerics/FixedPointTests.cs`](../../../tests/Prim.Tests/Numerics/FixedPointTests.cs) — A (+145/-0)

### doc (10)

- [`changelog.d/feature-261216-0-s2-3-identity-numerics.md`](../../../changelog.d/feature-261216-0-s2-3-identity-numerics.md) — A (+12/-0)
- [`docs/reports/bench-history/bench-history.json`](../../reports/bench-history/bench-history.json) — M (+482/-2)
- [`docs/reports/bench-history/bench-history.md`](../../reports/bench-history/bench-history.md) — M (+35/-1)
- [`docs/reports/bench-history/runs/20261217T125013Z-Prim.Benchmarks.Identity.UnidBench-363da0a-ad93546f.json`](../../reports/bench-history/runs/20261217T125013Z-Prim.Benchmarks.Identity.UnidBench-363da0a-ad93546f.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261217T125538Z-Prim.Benchmarks.Numerics.FixedPointBench-363da0a-e3cdd450.json`](../../reports/bench-history/runs/20261217T125538Z-Prim.Benchmarks.Numerics.FixedPointBench-363da0a-e3cdd450.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261217T125936Z-Prim.Benchmarks.Identity.UnidBench-363da0a-ab567134.json`](../../reports/bench-history/runs/20261217T125936Z-Prim.Benchmarks.Identity.UnidBench-363da0a-ab567134.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261217T130515Z-Prim.Benchmarks.Numerics.FixedPointBench-363da0a-e8c0d216.json`](../../reports/bench-history/runs/20261217T130515Z-Prim.Benchmarks.Numerics.FixedPointBench-363da0a-e8c0d216.json) — A (+91/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+11/-5)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-1)
- [`docs/superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md`](../plans/2026-12-16-s2-1-prim-0-2-plan.md) — M (+4/-4)

### other (1)

- [`src/Prim/PublicAPI.Unshipped.txt`](../../../src/Prim/PublicAPI.Unshipped.txt) — M (+35/-0)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 25

**Arquivos:**
- [`tests/Prim.Tests/Buffers/LayoutTests.cs`](../../../tests/Prim.Tests/Buffers/LayoutTests.cs)
- [`tests/Prim.Tests/Identity/UnidJsonTests.cs`](../../../tests/Prim.Tests/Identity/UnidJsonTests.cs)
- [`tests/Prim.Tests/Identity/UnidTests.cs`](../../../tests/Prim.Tests/Identity/UnidTests.cs)
- [`tests/Prim.Tests/Numerics/FixedPointTests.cs`](../../../tests/Prim.Tests/Numerics/FixedPointTests.cs)

## Benchmarks

### `BenchmarkDotNet.Artifacts\results\Prim.Benchmarks.Numerics.FixedPointBench-report-github.md`

| Method | Mean (ns) |
|---|---:|
| `Multiply_FastPath` | 2.7 |
| `Multiply_Int128Path` | 7.4 |
| `Divide_FastPath` | 2.5 |
| `Divide_Int128Path` | 8.2 |

### `BenchmarkDotNet.Artifacts\results\Prim.Benchmarks.Identity.UnidBench-report-github.md`

| Method | Mean (ns) |
|---|---:|
| `NewId_SystemClock` | 24.0 |
| `NewId_ManualClock` | 7.2 |

## Commits ↔ changelog

- **feature/261216-0-s2-3-identity-numerics — 2026-12-16:** `Prim.Identity.Unid`: 8-byte time-ordered identifier with an injected `IClock` and JSON converter; unique within one process only, under the clock conditions documented on `NewId`.
  - [`a1539c6`](https://github.com/brunomaida/Prim/commit/a1539c610e96c6fd90f8934b5f33276d8d98b749) feat(S2.3): add Unid with an injected clock and Wave JSON parity (S2.3 Task 5)
  - [`619d9ca`](https://github.com/brunomaida/Prim/commit/619d9ca15f027ae9e1fb2be7648669434c212766) perf(S2.3): add Unid and FixedPoint benchmarks (S2.3 Task 6)
  - [`6881450`](https://github.com/brunomaida/Prim/commit/68814500f769e721d9a8a1b74a584680f948b433) perf(S2.3): record Unid and FixedPoint baselines (S2.3 Task 6)
  - [`db85bd3`](https://github.com/brunomaida/Prim/commit/db85bd30a706d9313bab2dcdc3e55af915aebcc9) docs(S2.3): state Unid uniqueness limits and FixedPoint exceptions
  - [`07f7efc`](https://github.com/brunomaida/Prim/commit/07f7efc39d3bf4f04ac53f352b77e6829fb10d58) test(S2.3): pin FixedPoint rounding edges and Unid concurrency
  - [`f9c5625`](https://github.com/brunomaida/Prim/commit/f9c56256a68d6bb4e604ecbfe757b1441f44c597) docs: changelog fragment for feature-261216-0-s2-3-identity-numerics
  - [`f24f901`](https://github.com/brunomaida/Prim/commit/f24f9015ce3c16c1dbde9ab84586bacccb9fe0af) Merge branch 'develop' into feature/261216-0-s2-3-identity-numerics
- **feature/261216-0-s2-3-identity-numerics — 2026-12-16:** `Prim.Numerics.FixedPoint`: scale constants, `ScaleOf`, `Multiply`, `Divide`, `ToDouble`, `FromDouble`, `ToDoubleByPower`, `FromDoubleByPower`.
  - [`06b80cd`](https://github.com/brunomaida/Prim/commit/06b80cdd317368d9c4a58e965744353080a2ea64) feat(S2.3): add FixedPoint (S2.3 Task 4)
  - [`914cd1a`](https://github.com/brunomaida/Prim/commit/914cd1a60776488af5727b1b13364d5950a09e08) docs(S2.3): neutralise FixedPoint XML docs (S2.3 Task 4)
  - [`61a6f1a`](https://github.com/brunomaida/Prim/commit/61a6f1a30cd3b8eb79328774db3d7482dd9328ec) docs(S2.3): state FixedPoint truncation on public members (S2.3 Task 5)
  - [`619d9ca`](https://github.com/brunomaida/Prim/commit/619d9ca15f027ae9e1fb2be7648669434c212766) perf(S2.3): add Unid and FixedPoint benchmarks (S2.3 Task 6)
  - [`363da0a`](https://github.com/brunomaida/Prim/commit/363da0a1c7eba5bb534a048c40c0f228a466a6b6) feat(S2.3): rename FixedPoint power overloads (S2.3 Task 4)
  - [`6881450`](https://github.com/brunomaida/Prim/commit/68814500f769e721d9a8a1b74a584680f948b433) perf(S2.3): record Unid and FixedPoint baselines (S2.3 Task 6)
  - [`db85bd3`](https://github.com/brunomaida/Prim/commit/db85bd30a706d9313bab2dcdc3e55af915aebcc9) docs(S2.3): state Unid uniqueness limits and FixedPoint exceptions
  - [`07f7efc`](https://github.com/brunomaida/Prim/commit/07f7efc39d3bf4f04ac53f352b77e6829fb10d58) test(S2.3): pin FixedPoint rounding edges and Unid concurrency
  - [`f9c5625`](https://github.com/brunomaida/Prim/commit/f9c56256a68d6bb4e604ecbfe757b1441f44c597) docs: changelog fragment for feature-261216-0-s2-3-identity-numerics
  - [`f24f901`](https://github.com/brunomaida/Prim/commit/f24f9015ce3c16c1dbde9ab84586bacccb9fe0af) Merge branch 'develop' into feature/261216-0-s2-3-identity-numerics
- **feature/261216-0-s2-3-identity-numerics — 2026-12-16:** Perf: record-only baselines, 0 B allocated on all rows, net9.0 / net10.0 means: `NewId` system clock 24.539 / 24.001 ns, manual clock 6.839 / 7.184 ns; `Multiply` 64-bit path 2.346 / 2.738 ns, `Int128` path 38.268 / 7.423 ns; `Divide` 64-bit path 2.224 / 2.535 ns, `Int128` path 55.325 / 8.182 ns.
  - [`a1539c6`](https://github.com/brunomaida/Prim/commit/a1539c610e96c6fd90f8934b5f33276d8d98b749) feat(S2.3): add Unid with an injected clock and Wave JSON parity (S2.3 Task 5)
  - [`619d9ca`](https://github.com/brunomaida/Prim/commit/619d9ca15f027ae9e1fb2be7648669434c212766) perf(S2.3): add Unid and FixedPoint benchmarks (S2.3 Task 6)
  - [`6881450`](https://github.com/brunomaida/Prim/commit/68814500f769e721d9a8a1b74a584680f948b433) perf(S2.3): record Unid and FixedPoint baselines (S2.3 Task 6)

### Todos os commits

- [`842f3e5`](https://github.com/brunomaida/Prim/commit/842f3e5f65ed34106898f70c725b26e934b6c801) docs(S2.3): open row (S2.3 Task 4)
- [`06b80cd`](https://github.com/brunomaida/Prim/commit/06b80cdd317368d9c4a58e965744353080a2ea64) feat(S2.3): add FixedPoint (S2.3 Task 4)
- [`914cd1a`](https://github.com/brunomaida/Prim/commit/914cd1a60776488af5727b1b13364d5950a09e08) docs(S2.3): neutralise FixedPoint XML docs (S2.3 Task 4)
- [`a1539c6`](https://github.com/brunomaida/Prim/commit/a1539c610e96c6fd90f8934b5f33276d8d98b749) feat(S2.3): add Unid with an injected clock and Wave JSON parity (S2.3 Task 5)
- [`61a6f1a`](https://github.com/brunomaida/Prim/commit/61a6f1a30cd3b8eb79328774db3d7482dd9328ec) docs(S2.3): state FixedPoint truncation on public members (S2.3 Task 5)
- [`619d9ca`](https://github.com/brunomaida/Prim/commit/619d9ca15f027ae9e1fb2be7648669434c212766) perf(S2.3): add Unid and FixedPoint benchmarks (S2.3 Task 6)
- [`363da0a`](https://github.com/brunomaida/Prim/commit/363da0a1c7eba5bb534a048c40c0f228a466a6b6) feat(S2.3): rename FixedPoint power overloads (S2.3 Task 4)
- [`6881450`](https://github.com/brunomaida/Prim/commit/68814500f769e721d9a8a1b74a584680f948b433) perf(S2.3): record Unid and FixedPoint baselines (S2.3 Task 6)
- [`db85bd3`](https://github.com/brunomaida/Prim/commit/db85bd30a706d9313bab2dcdc3e55af915aebcc9) docs(S2.3): state Unid uniqueness limits and FixedPoint exceptions
- [`07f7efc`](https://github.com/brunomaida/Prim/commit/07f7efc39d3bf4f04ac53f352b77e6829fb10d58) test(S2.3): pin FixedPoint rounding edges and Unid concurrency
- [`f9c5625`](https://github.com/brunomaida/Prim/commit/f9c56256a68d6bb4e604ecbfe757b1441f44c597) docs: changelog fragment for feature-261216-0-s2-3-identity-numerics
- [`f24f901`](https://github.com/brunomaida/Prim/commit/f24f9015ce3c16c1dbde9ab84586bacccb9fe0af) Merge branch 'develop' into feature/261216-0-s2-3-identity-numerics

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
