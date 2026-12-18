---
adr: none
---

### feature/261216-0-s2-3-identity-numerics — 2026-12-16

#### Added
- `Prim.Identity.Unid`: 8-byte time-ordered identifier with an injected `IClock` and JSON converter; unique within one process only, under the clock conditions documented on `NewId`.
- `Prim.Numerics.FixedPoint`: scale constants, `ScaleOf`, `Multiply`, `Divide`, `ToDouble`, `FromDouble`, `ToDoubleByPower`, `FromDoubleByPower`.

#### Perf
- Perf: record-only baselines, 0 B allocated on all rows, net9.0 / net10.0 means: `NewId` system clock 24.539 / 24.001 ns, manual clock 6.839 / 7.184 ns; `Multiply` 64-bit path 2.346 / 2.738 ns, `Int128` path 38.268 / 7.423 ns; `Divide` 64-bit path 2.224 / 2.535 ns, `Int128` path 55.325 / 8.182 ns.
