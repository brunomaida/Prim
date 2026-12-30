# Implementation Report — s4-4-spsc-small-batch

- **Branch:** `fix/261230-0-s4-4-spsc-small-batch`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-30 18:47 → 2026-12-30 19:15
- **Status:** `final`
- **Gerado em:** 2026-12-30 19:15

## Resumo

`SpscRing<T>.TryPublishBatch` and `TryConsumeBatch`: small batches were slower than on Relay's ring. The second span copy, for the part after the end of the ring, ran even when it was empty. It is now skipped, and batches of up to 8 items are copied with a loop. No public API or behaviour change.

## Mudanças

### Added (2)

- `benchmarks/Prim.Benchmarks/Buffers/SpscSmallBatchBench.cs` (+57/-0, src)
- `changelog.d/fix-261230-0-s4-4-spsc-small-batch.md` (+18/-0, doc)

### Changed (6)

- `docs/bench-methodology.md` (+5/-5, doc)
- `docs/roadmap.config.json` (+1/-1, doc)
- `docs/roadmap.data.json` (+25/-5, doc)
- `docs/roadmap.md` (+2/-1, doc)
- `src/Prim/Buffers/SpscRing.cs` (+30/-10, src)
- `tests/Prim.Tests/Buffers/SpscRingTests.cs` (+59/-0, test)

### Changelog fragment

**fix/261230-0-s4-4-spsc-small-batch — 2026-12-30:**
- `SpscRing<T>.TryPublishBatch` and `TryConsumeBatch`: small batches were slower than on Relay's ring. The second span copy, for the part after the end of the ring, ran even when it was empty. It is now skipped, and batches of up to 8 items are copied with a loop. No public API or behaviour change.
- `SpscSmallBatchBench`: publish plus drain of 1, 4, 8, 9 and 16 items against the frozen Relay ring.
- Shared cloud VM, so indicative only. `SpscSmallBatchBench` on `net9.0`, Prim mean before and after, then the Prim/Relay ratio of each run: 4 items 16.21 to 8.85 ns (1.37 to 0.67), 8 items 22.32 to 17.42 ns (1.11 to 0.86), 9 items 23.60 to 24.44 ns (1.12 to 1.11), 16 items 35.09 to 32.05 ns (1.09 to 0.94). The Relay rows moved by up to 21 % between the two runs, so only the 4-item gain is well above the noise. The 1-item rows are too noisy to compare.
- `net10.0`, record only, one run after the change and none before it: 0.75, 1.03, 1.04, 1.01 and 0.86 for 1, 4, 8, 9 and 16 items.
- Loop limit: two runs each with and without the loop, mean of the Prim rows. `net9.0`: 4 items 14.1 to 11.6 ns, 6 items 16.5 to 14.1 ns, 8 items 20.0 to 16.1 ns. `net10.0`: 13.6 to 12.4 ns, 16.4 to 16.5 ns, 20.2 to 19.0 ns; there 6 items stay about 12 % slower than Relay.
- `RoundTrip_Batch32` on `net9.0` stays ahead of Relay: 0.72, 0.69 and 0.72 at capacity 64, 1024 and 65536.
- 0 B/op. R7: the Prim probe shows 0 full fences and the Relay control 1, on both TFMs. The quiet-host parity run is leaf S4.2.

## Arquivos tocados

### src (2)

- [`benchmarks/Prim.Benchmarks/Buffers/SpscSmallBatchBench.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/SpscSmallBatchBench.cs) — A (+57/-0)
- [`src/Prim/Buffers/SpscRing.cs`](../../../src/Prim/Buffers/SpscRing.cs) — M (+30/-10)

### test (1)

- [`tests/Prim.Tests/Buffers/SpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/SpscRingTests.cs) — M (+59/-0)

### doc (5)

- [`changelog.d/fix-261230-0-s4-4-spsc-small-batch.md`](../../../changelog.d/fix-261230-0-s4-4-spsc-small-batch.md) — A (+18/-0)
- [`docs/bench-methodology.md`](../../bench-methodology.md) — M (+5/-5)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+1/-1)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+25/-5)
- [`docs/roadmap.md`](../../roadmap.md) — M (+2/-1)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 24

**Arquivos:**
- [`tests/Prim.Tests/Buffers/SpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/SpscRingTests.cs)

## Commits ↔ changelog

- **fix/261230-0-s4-4-spsc-small-batch — 2026-12-30:** `SpscRing<T>.TryPublishBatch` and `TryConsumeBatch`: small batches were slower than on Relay's ring. The second span copy, for the part after the end of the ring, ran even when it was empty. It is now skipped, and batches of up to 8 items are copied with a loop. No public API or behaviour change.
  - [`2ea946d`](https://github.com/brunomaida/Prim/commit/2ea946d8feacd8aa0056b3d656c24950e35302db) fix(S4.4): skip the empty second copy in SpscRing batch calls
  - [`8ec81ea`](https://github.com/brunomaida/Prim/commit/8ec81ea1c06816b96e6cdfcc531c492cd559177b) fix: hoist the ring mask and cover limited large batches in SpscRing
- **fix/261230-0-s4-4-spsc-small-batch — 2026-12-30:** `SpscSmallBatchBench`: publish plus drain of 1, 4, 8, 9 and 16 items against the frozen Relay ring.
  - [`8ec81ea`](https://github.com/brunomaida/Prim/commit/8ec81ea1c06816b96e6cdfcc531c492cd559177b) fix: hoist the ring mask and cover limited large batches in SpscRing
- **fix/261230-0-s4-4-spsc-small-batch — 2026-12-30:** Shared cloud VM, so indicative only. `SpscSmallBatchBench` on `net9.0`, Prim mean before and after, then the Prim/Relay ratio of each run: 4 items 16.21 to 8.85 ns (1.37 to 0.67), 8 items 22.32 to 17.42 ns (1.11 to 0.86), 9 items 23.60 to 24.44 ns (1.12 to 1.11), 16 items 35.09 to 32.05 ns (1.09 to 0.94). The Relay rows moved by up to 21 % between the two runs, so only the 4-item gain is well above the noise. The 1-item rows are too noisy to compare.
  - [`8a30545`](https://github.com/brunomaida/Prim/commit/8a305451b49d5254f8f03bb750ee265181846b77) docs(S4.4): open leaf S4.4
  - [`2ea946d`](https://github.com/brunomaida/Prim/commit/2ea946d8feacd8aa0056b3d656c24950e35302db) fix(S4.4): skip the empty second copy in SpscRing batch calls
  - [`8ec81ea`](https://github.com/brunomaida/Prim/commit/8ec81ea1c06816b96e6cdfcc531c492cd559177b) fix: hoist the ring mask and cover limited large batches in SpscRing
- **fix/261230-0-s4-4-spsc-small-batch — 2026-12-30:** `net10.0`, record only, one run after the change and none before it: 0.75, 1.03, 1.04, 1.01 and 0.86 for 1, 4, 8, 9 and 16 items.
  - [`8a30545`](https://github.com/brunomaida/Prim/commit/8a305451b49d5254f8f03bb750ee265181846b77) docs(S4.4): open leaf S4.4
  - [`2ea946d`](https://github.com/brunomaida/Prim/commit/2ea946d8feacd8aa0056b3d656c24950e35302db) fix(S4.4): skip the empty second copy in SpscRing batch calls
  - [`8ec81ea`](https://github.com/brunomaida/Prim/commit/8ec81ea1c06816b96e6cdfcc531c492cd559177b) fix: hoist the ring mask and cover limited large batches in SpscRing
- **fix/261230-0-s4-4-spsc-small-batch — 2026-12-30:** Loop limit: two runs each with and without the loop, mean of the Prim rows. `net9.0`: 4 items 14.1 to 11.6 ns, 6 items 16.5 to 14.1 ns, 8 items 20.0 to 16.1 ns. `net10.0`: 13.6 to 12.4 ns, 16.4 to 16.5 ns, 20.2 to 19.0 ns; there 6 items stay about 12 % slower than Relay.
  - [`8a30545`](https://github.com/brunomaida/Prim/commit/8a305451b49d5254f8f03bb750ee265181846b77) docs(S4.4): open leaf S4.4
  - [`2ea946d`](https://github.com/brunomaida/Prim/commit/2ea946d8feacd8aa0056b3d656c24950e35302db) fix(S4.4): skip the empty second copy in SpscRing batch calls
  - [`8ec81ea`](https://github.com/brunomaida/Prim/commit/8ec81ea1c06816b96e6cdfcc531c492cd559177b) fix: hoist the ring mask and cover limited large batches in SpscRing
- **fix/261230-0-s4-4-spsc-small-batch — 2026-12-30:** `RoundTrip_Batch32` on `net9.0` stays ahead of Relay: 0.72, 0.69 and 0.72 at capacity 64, 1024 and 65536.
  - [`8a30545`](https://github.com/brunomaida/Prim/commit/8a305451b49d5254f8f03bb750ee265181846b77) docs(S4.4): open leaf S4.4
  - [`2ea946d`](https://github.com/brunomaida/Prim/commit/2ea946d8feacd8aa0056b3d656c24950e35302db) fix(S4.4): skip the empty second copy in SpscRing batch calls
  - [`8ec81ea`](https://github.com/brunomaida/Prim/commit/8ec81ea1c06816b96e6cdfcc531c492cd559177b) fix: hoist the ring mask and cover limited large batches in SpscRing
- **fix/261230-0-s4-4-spsc-small-batch — 2026-12-30:** 0 B/op. R7: the Prim probe shows 0 full fences and the Relay control 1, on both TFMs. The quiet-host parity run is leaf S4.2.
  - [`8a30545`](https://github.com/brunomaida/Prim/commit/8a305451b49d5254f8f03bb750ee265181846b77) docs(S4.4): open leaf S4.4

### Todos os commits

- [`8a30545`](https://github.com/brunomaida/Prim/commit/8a305451b49d5254f8f03bb750ee265181846b77) docs(S4.4): open leaf S4.4
- [`2ea946d`](https://github.com/brunomaida/Prim/commit/2ea946d8feacd8aa0056b3d656c24950e35302db) fix(S4.4): skip the empty second copy in SpscRing batch calls
- [`8ec81ea`](https://github.com/brunomaida/Prim/commit/8ec81ea1c06816b96e6cdfcc531c492cd559177b) fix: hoist the ring mask and cover limited large batches in SpscRing

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
