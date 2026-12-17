---
adr: none
---

### feature/261216-0-s2-2-sync-text — 2026-12-16

#### Added

- `Prim.Sync.SeqLock`: single-writer sequence lock, 128 B, with a reader that takes no full fence (S2.2).
- `Prim.Text.FixedString16` and `FixedString32`: inline fixed-capacity strings (32 B and 64 B).
- `SeqLockBench`, `FixedStringBench` and the reader fence probes; proof in `docs/reports/2026-12-16-s2-2-seqlock-reader-disasm.md`.

#### Changed

- `SeqLock.BeginWrite` and `EndWrite` are `AggressiveInlining`.
- XML docs: `FixedString*` zero-tail guarantee excludes sources with an embedded `\0`; the `net9.0` load-order note names its evidence.

#### Perf

- Measured (i7-12700, x64, 3x30), `net9.0` / `net10.0`: `PrimRead` 0.44 / 0.45 ns (Wave reader 9.36 / 9.66 ns); `Length16` at most 1.60 / 1.79 ns; 0 B/op; 0 full fences in the reader. `WriteRound` 12.76 / 13.32 ns, measured before the inlining change (re-run pending).
