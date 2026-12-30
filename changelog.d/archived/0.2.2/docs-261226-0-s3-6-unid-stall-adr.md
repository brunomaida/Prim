---
adr: updated
---

### docs/261226-0-s3-6-unid-stall-adr — 2026-12-26

#### Changed
- ADR D6: `Unid.NewId` detects a stalled call through a shared epoch. It records the rejected first version and the accepted `ManualClock` cost.
- Phase S3 is closed, with an owner-accepted exception: one merged remote branch waits for S4.1.
- `docs/TOPOLOGY.md` names the planned consumer Relay.Pipes; roadmap phase S3 is named after its content.

#### Perf

Perf: none — docs only.
