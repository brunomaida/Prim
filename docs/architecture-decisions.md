---
title: "Architecture Decisions — Prim"
type: adr
solution: Prim
created: 2026-12-15
---

# Architecture Decisions — Prim

Chronological log of decisions with lasting consequences on Prim's public API or hot-path shape. Layout: [topology](TOPOLOGY.md). Budgets: [bench methodology](bench-methodology.md).

The [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.2 holds the original design background. The entries below take precedence where the two differ. Proof for D1: [batch publish disassembly report](reports/2026-12-15-s1-5-trypublishbatch-disasm.md). Proof for D3: [SeqLock reader disassembly report](reports/2026-12-16-s2-2-seqlock-reader-disasm.md). Measurements for D4: [payload zeroing A/B](reports/2026-12-17-s2-6-gate-evidence.md#payload-zeroing-ab). Proof for D6: [0.2.1 hot-path audit](reports/2026-12-26-s3-4-hot-path-audit-delta.md#findings). Measurements for D6: [S3.3 hot-path audit](reports/2026-12-25-s3-3-hot-path-audit-delta.md#measurement-data).

## Index

- D1 — SPSC batch publish has no full fence
- D2 — Resync mode never detects virtualization
- D3 — SeqLock reader takes no full fence on x64
- D4 — MpscRing zeroes consumed payloads
- D5 — Unid.NewId is unique within one process only
- D6 — Unid.NewId detects stalled call through shared epoch

## D1: SPSC batch publish has no full fence

#2026-12-15 D1: W: single producer needs only release store; x64 TSO makes it plain mov, full fence pure cost D: `SpscRing.TryPublishBatch` publishes tail with one `Volatile.Write`, no full fence I: ARM64 correctness rests on Volatile release/acquire contract; disassembly proof covers x64 only X: re-adding `Thread.MemoryBarrier` R: ARM64 run or disassembly shows missing release ordering

## D2: Resync mode never detects virtualization

#2026-12-15 D2: W: no BCL-only virtual-host signal; CPUID hypervisor bit gives false positives under VBS D: `ResyncMode` is `Periodic` or `Never`, no `VirtualOnly` I: consumer that knows host passes `Periodic` or `Never` X: virtualization-detecting mode inside Prim R: BCL gains reliable virtual-host signal

## D3: SeqLock reader takes no full fence on x64

#2026-12-16 D3: W: two full fences per read cost about 9 ns on x64, budget is 2 ns; acquire load alone lets caller's plain data loads sink below second sequence load, so torn copy validates D: `TryEndRead` uses cheapest barrier per target: `net10.0` `Volatile.ReadBarrier()`; `net9.0` off x86/x64 full fence; `net9.0` x86/x64 no barrier I: `net9.0` x64 order rests on TSO plus current RyuJIT load order, checked only in disassembled probes; ARM64 and 32-bit not verified; writer keeps its fences X: full fence in x64 reader; bare acquire load that makes every caller read fields with `Volatile.Read` (one plain struct copy breaks it) R: new runtime or JIT: re-run probes; any data load after second sequence load reopens

## D4: MpscRing zeroes consumed payloads

#2026-12-17 D4: W: zeroing looks like dead store (producer overwrites whole slot before setting flag), yet pinned `net9.0` A/B shows round trip with zeroing faster at capacity 65536 and no difference above noise at 64 and 1024; cause not investigated D: `TryConsume` and `TryConsumeBatch` zero payload before releasing slot I: consumer does same work as Relay ring, so parity ratio compares like with like; `Dispose` does not clear unconsumed payloads; enforced by `tests/Prim.Tests/Buffers/MpscRingTests.cs` X: removing zeroing as optimization without new controlled A/B R: controlled `net10.0` A/B shows loss (only uncontrolled runs exist there, slower at 64 and 65536)

## D5: Unid.NewId is unique within one process only

#2026-12-17 D5: W: 8 B hold 42-bit Unix ms and 22-bit counter, no bits left for process or host id; random 16-bit counter start is no cross-process guarantee D: `Unid.NewId` promises uniqueness inside one process only, and only while injected clock meets conditions in XML doc of `Unid.NewId` (`src/Prim/Identity/Unid.cs`) I: ids from two processes can collide, so merged data needs process key beside id; frozen clock repeats ids X: claiming cross-process uniqueness from random start R: consumer needs ids unique across processes

## D6: Unid.NewId detects stalled call through shared epoch

#2026-12-25 D6: W: 22-bit counter wraps, so call stalled between clock read and increment for one full wrap can pair old ms with reused counter value and repeat id D: id is returned only if its 65,536-value epoch was published before its clock read; else discard value and start again I: order is acquire read of published epoch, clock, counter; published epoch is own padded field, written once per epoch, never ahead of counter; limit in XML doc of `Unid.NewId` must stay <= 4,194,304 - 65,535 - discarded values; restarts have no bound; ARM64 order checked by reading only; owner accepted +23 % p50 against 0.2.0 with `ManualClock` on `net10.0` (cloud VM); `tests/Prim.Tests/Identity/UnidTests.cs` enforces stall detection and flat stack, no test covers padding or limit X: reading live counter before clock plus retry loop inside fast path (measured together, mean +18 % to +91 % against 0.2.0) R: epoch size or counter width changes, or consumer needs more ids per ms than limit
