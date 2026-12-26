---
adr: none
---

### fix/261226-0-s3-5-unid-stack-test — 2026-12-26

#### Fixed
- `NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth` now fails when `Unid.NewId` grows the stack by one frame per restart. Before, its bound of 20 frames over 19 restarts accepted that growth; the bound is now 10.
  - Root-cause: NA · Regression-test: Prim.Tests.Identity.UnidTests.NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth
- XML docs: the `Unid` counter wraps every 4,194,304 increments and one epoch is 65,536 counter values. A restart discards a value, so neither is a count of ids.
  - Root-cause: NA · Regression-test: none, documentation only

#### Changed
- The S3.3 hot-path audit delta corrects three costs and the ARM64 status, audits inlining (E19) and holds the measurement data behind its `measured` rows.
- The S3.3 fragment states when `Unid.NewId` reads the clock again, and limits its claim on Relay pipe bytes to the measured rows.

#### Perf

Perf: none — test bound, XML docs and reports only; no generated code changes.
