---
adr: none
---

### fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25

#### Fixed
- `SpscRing<T>` derives its byte length instead of storing it: the object is 552 B on x64, was 560 B, the size of Relay's ring.
- `Unid.NewId` reads the clock again when a call stalls while other calls mint more than 65,536 ids. Before, the late id could repeat one from an earlier counter wrap.

#### Perf
- Relay pipes on this ring allocate the same bytes as on Relay's own ring in the fast SPSC rows (cloud VM, `net9.0`).
- `Unid.NewId` cost: measurement in progress.
