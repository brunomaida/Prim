---
adr: updated
---

### docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26

#### Added
- ADR D3 (`SeqLock` reader takes no full fence on x64), D4 (`MpscRing` zeroes consumed payloads) and D5 (`Unid.NewId` is unique within one process only).
- Roadmap leaf S3.4: Prim 0.2.1 release and local feed publish.

#### Changed
- Correction to the `[0.2.0]` entry: `MpscRing` payload zeroing did not change from 0.1.0. Both releases zero the consumed payload in `TryConsume` and `TryConsumeBatch`; only unreleased code between them did not.
- The S2.5 ring residuals report and the Prim 0.2 plan now point to the evidence that restored payload zeroing.
- `docs/TOPOLOGY.md` names the in-box assemblies referenced since 0.2.0 and the planned consumer ServiceControl.Kit; `CLAUDE.md` names `CpuTopology` and what `bench-history` holds.
- Bench methodology: the ring exception is in spec § 5.5, no longer pending. The Prim 0.2 and S2.7 plans are marked approved.
- Roadmap tracker shows S0.1 and S1.1 to S1.7 under 0.1.0.

#### Perf

Perf: none — docs only.
