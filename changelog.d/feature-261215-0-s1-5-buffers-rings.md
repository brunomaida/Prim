---
adr: none
---

### feature/261215-0-s1-5-buffers-rings — 2026-12-15

#### Added
- `NativeBuffer`, `PaddedLong`, `SpscRing<T>` (batch publish without a full fence, R7) and `MpscRing<T>` (range-claim `TryPublishBatch`, 4-aligned flags; no reserve/commit in 0.1).
- Relay-baseline benches and stress tests.

#### Fixed
- A2 pack test no longer waits on idle build servers; R7 proof in `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md`.

#### Perf
Perf: measured — BDN 0.15.8, i7-12700, Windows 11 10.0.26300, High performance plan, DefaultJob, sha 61fc658, in-run frozen Relay v1.2.0 baseline, payload Entry64, Capacity 64/1024/65536. net9.0 parity: every Prim row PASS, ratios 0.84-1.04, 0 B/op on every row. TryConsume_Empty and TryPublish_Full are looped x1024 with OperationsPerInvoke on both sides. net10.0 is record only, ratios 0.75-1.09 (max SPSC RoundTrip@65536); never compared across TFMs. MPSC RoundTrip_Batch32 is Prim-only and record only: net9.0 82.5/103.7/131.0 ns, net10.0 173.4/112.2/134.7 ns. SPSC RoundTrip (~1 ns, not amplified) is noise-bound: an earlier run gave 1.35 at @1024 with asm identical to Relay except displacements, and a cross-process A/B gave 0.79-1.11. R7: x64 disassembly on both TFMs shows 0 full fences in Prim TryPublishBatch against 1 in the Relay control (lock or dword ptr [rsp],0). ARM64 was not disassembled and relies on Volatile.Write release / Volatile.Read acquire semantics. The stress tests (SPSC 10M batched, MPSC 4x1M) ran on x64 only, so they cannot detect a missing hardware release. No measured speedup is claimed for the fence removal. First baseline, no regression comparison.
