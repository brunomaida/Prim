# Implementation Report — s3-5-unid-stack-test

- **Branch:** `fix/261226-0-s3-5-unid-stack-test`
- **Range:** `51cc341..519af55`
- **Período:** 2026-12-26 08:50 → 2026-12-26 08:50
- **Status:** `final`
- **Gerado em:** 2026-12-26 08:50

## Resumo

`NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth` now fails when `Unid.NewId` grows the stack by one frame per restart. Before, its bound of 20 frames over 19 restarts accepted that growth; the bound is now 10.

## Mudanças

### Added (1)

- `changelog.d/fix-261226-0-s3-5-unid-stack-test.md` (+18/-0, test)

### Changed (8)

- `changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md` (+3/-3, doc)
- `docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md` (+41/-10, doc)
- `docs/roadmap.config.json` (+1/-1, doc)
- `docs/roadmap.data.json` (+35/-4, doc)
- `docs/roadmap.md` (+1/-0, doc)
- `src/Prim/Identity/Unid.cs` (+1/-1, src)
- `src/Prim/Identity/UnidGenerator.cs` (+1/-1, src)
- `tests/Prim.Tests/Identity/UnidTests.cs` (+1/-1, test)

### Changelog fragment

**fix/261226-0-s3-5-unid-stack-test — 2026-12-26:**
- `NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth` now fails when `Unid.NewId` grows the stack by one frame per restart. Before, its bound of 20 frames over 19 restarts accepted that growth; the bound is now 10.
- Root-cause: NA · Regression-test: Prim.Tests.Identity.UnidTests.NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth
- XML docs: the `Unid` counter wraps every 4,194,304 increments and one epoch is 65,536 counter values. A restart discards a value, so neither is a count of ids.
- The S3.3 hot-path audit delta corrects three costs and the ARM64 status, audits inlining (E19) and holds the measurement data behind its `measured` rows.
- The S3.3 fragment states when `Unid.NewId` reads the clock again, and limits its claim on Relay pipe bytes to the measured rows.

## Arquivos tocados

### src (2)

- [`src/Prim/Identity/Unid.cs`](../../../src/Prim/Identity/Unid.cs) — M (+1/-1)
- [`src/Prim/Identity/UnidGenerator.cs`](../../../src/Prim/Identity/UnidGenerator.cs) — M (+1/-1)

### test (2)

- [`changelog.d/fix-261226-0-s3-5-unid-stack-test.md`](../../../changelog.d/fix-261226-0-s3-5-unid-stack-test.md) — A (+18/-0)
- [`tests/Prim.Tests/Identity/UnidTests.cs`](../../../tests/Prim.Tests/Identity/UnidTests.cs) — M (+1/-1)

### doc (5)

- [`changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md`](../../../changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md) — M (+3/-3)
- [`docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md`](../../reports/2026-12-25-s3-3-hot-path-audit-delta.md) — M (+41/-10)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+1/-1)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+35/-4)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-0)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 8

**Arquivos:**
- [`tests/Prim.Tests/Identity/UnidTests.cs`](../../../tests/Prim.Tests/Identity/UnidTests.cs)

## Commits ↔ changelog

- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** `NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth` now fails when `Unid.NewId` grows the stack by one frame per restart. Before, its bound of 20 frames over 19 restarts accepted that growth; the bound is now 10.
  - [`f32c2f3`](https://github.com/brunomaida/Prim/commit/f32c2f384702e3b088c971e22d6a0bcd6cfb680a) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
  - [`aa84d31`](https://github.com/brunomaida/Prim/commit/aa84d316fcf038dd1b11d491670c1eaf3dbdc522) docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
  - [`7ed1d96`](https://github.com/brunomaida/Prim/commit/7ed1d9620fe62cbb5174210aeebcf77274e28772) docs(S3.5): point row S3.5 to its fragment
- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** Root-cause: NA · Regression-test: Prim.Tests.Identity.UnidTests.NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth
  - [`f32c2f3`](https://github.com/brunomaida/Prim/commit/f32c2f384702e3b088c971e22d6a0bcd6cfb680a) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** XML docs: the `Unid` counter wraps every 4,194,304 increments and one epoch is 65,536 counter values. A restart discards a value, so neither is a count of ids.
  - [`de804db`](https://github.com/brunomaida/Prim/commit/de804db943772a6cc1bdd41789deb6cdb8c63eb2) docs(S3.5): open leaf S3.5
  - [`f32c2f3`](https://github.com/brunomaida/Prim/commit/f32c2f384702e3b088c971e22d6a0bcd6cfb680a) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
  - [`aa84d31`](https://github.com/brunomaida/Prim/commit/aa84d316fcf038dd1b11d491670c1eaf3dbdc522) docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
  - [`019ca89`](https://github.com/brunomaida/Prim/commit/019ca893a8c50bb359f2dbbf4bdbfdae5aa5b45e) docs(S3.5): correct the second-read condition and the pipe claim in the S3.3 fragment
  - [`8a0540d`](https://github.com/brunomaida/Prim/commit/8a0540d74a7661118969592321c9f934f8d36c86) docs(S3.5): correct the S3.3 audit costs, audit E19 and add the measurement data
  - [`fa342a3`](https://github.com/brunomaida/Prim/commit/fa342a3b6f51c679444ce7d0cc85820536724b67) docs(S3.5): add the changelog fragment
  - [`7ed1d96`](https://github.com/brunomaida/Prim/commit/7ed1d9620fe62cbb5174210aeebcf77274e28772) docs(S3.5): point row S3.5 to its fragment
  - [`3fad980`](https://github.com/brunomaida/Prim/commit/3fad980e0c5b01d5f18b5d48e3b09716ccd7aa63) docs(S3.5): correct a rounded p95 and the fragment layout
  - [`519af55`](https://github.com/brunomaida/Prim/commit/519af55aa762d7d02c2d30302210ae5f4588208c) docs(S3.5): name the runtimes and the side A commit of the S3.3 measurements
- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** The S3.3 hot-path audit delta corrects three costs and the ARM64 status, audits inlining (E19) and holds the measurement data behind its `measured` rows.
  - [`8a0540d`](https://github.com/brunomaida/Prim/commit/8a0540d74a7661118969592321c9f934f8d36c86) docs(S3.5): correct the S3.3 audit costs, audit E19 and add the measurement data
  - [`7ed1d96`](https://github.com/brunomaida/Prim/commit/7ed1d9620fe62cbb5174210aeebcf77274e28772) docs(S3.5): point row S3.5 to its fragment
- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** The S3.3 fragment states when `Unid.NewId` reads the clock again, and limits its claim on Relay pipe bytes to the measured rows.
  - [`f32c2f3`](https://github.com/brunomaida/Prim/commit/f32c2f384702e3b088c971e22d6a0bcd6cfb680a) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
  - [`aa84d31`](https://github.com/brunomaida/Prim/commit/aa84d316fcf038dd1b11d491670c1eaf3dbdc522) docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
  - [`019ca89`](https://github.com/brunomaida/Prim/commit/019ca893a8c50bb359f2dbbf4bdbfdae5aa5b45e) docs(S3.5): correct the second-read condition and the pipe claim in the S3.3 fragment
  - [`fa342a3`](https://github.com/brunomaida/Prim/commit/fa342a3b6f51c679444ce7d0cc85820536724b67) docs(S3.5): add the changelog fragment
  - [`7ed1d96`](https://github.com/brunomaida/Prim/commit/7ed1d9620fe62cbb5174210aeebcf77274e28772) docs(S3.5): point row S3.5 to its fragment
  - [`3fad980`](https://github.com/brunomaida/Prim/commit/3fad980e0c5b01d5f18b5d48e3b09716ccd7aa63) docs(S3.5): correct a rounded p95 and the fragment layout

### Todos os commits

- [`de804db`](https://github.com/brunomaida/Prim/commit/de804db943772a6cc1bdd41789deb6cdb8c63eb2) docs(S3.5): open leaf S3.5
- [`f32c2f3`](https://github.com/brunomaida/Prim/commit/f32c2f384702e3b088c971e22d6a0bcd6cfb680a) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
- [`aa84d31`](https://github.com/brunomaida/Prim/commit/aa84d316fcf038dd1b11d491670c1eaf3dbdc522) docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
- [`019ca89`](https://github.com/brunomaida/Prim/commit/019ca893a8c50bb359f2dbbf4bdbfdae5aa5b45e) docs(S3.5): correct the second-read condition and the pipe claim in the S3.3 fragment
- [`8a0540d`](https://github.com/brunomaida/Prim/commit/8a0540d74a7661118969592321c9f934f8d36c86) docs(S3.5): correct the S3.3 audit costs, audit E19 and add the measurement data
- [`fa342a3`](https://github.com/brunomaida/Prim/commit/fa342a3b6f51c679444ce7d0cc85820536724b67) docs(S3.5): add the changelog fragment
- [`7ed1d96`](https://github.com/brunomaida/Prim/commit/7ed1d9620fe62cbb5174210aeebcf77274e28772) docs(S3.5): point row S3.5 to its fragment
- [`3fad980`](https://github.com/brunomaida/Prim/commit/3fad980e0c5b01d5f18b5d48e3b09716ccd7aa63) docs(S3.5): correct a rounded p95 and the fragment layout
- [`519af55`](https://github.com/brunomaida/Prim/commit/519af55aa762d7d02c2d30302210ae5f4588208c) docs(S3.5): name the runtimes and the side A commit of the S3.3 measurements

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
