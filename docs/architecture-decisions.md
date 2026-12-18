---
title: "Architecture Decisions — Prim"
type: adr
solution: Prim
created: 2026-12-15
---

# Architecture Decisions — Prim

Chronological log of decisions with lasting consequences on Prim's public API or hot-path shape. Layout: [topology](TOPOLOGY.md). Budgets: [bench methodology](bench-methodology.md).

The [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.2 holds the original design background. The entries below take precedence where the two differ. Proof for D1: [batch publish disassembly report](reports/2026-12-15-s1-5-trypublishbatch-disasm.md).

## Index

- D1 — SPSC batch publish has no full fence
- D2 — Resync mode never detects virtualization

## D1: SPSC batch publish has no full fence

#2026-12-15 D1: W: single producer needs only release store; x64 TSO makes it plain mov, full fence pure cost D: `SpscRing.TryPublishBatch` publishes tail with one `Volatile.Write`, no full fence I: ARM64 correctness rests on Volatile release/acquire contract; disassembly proof covers x64 only X: re-adding `Thread.MemoryBarrier` R: ARM64 run or disassembly shows missing release ordering

## D2: Resync mode never detects virtualization

#2026-12-15 D2: W: no BCL-only virtual-host signal; CPUID hypervisor bit gives false positives under VBS D: `ResyncMode` is `Periodic` or `Never`, no `VirtualOnly` I: consumer that knows host passes `Periodic` or `Never` X: virtualization-detecting mode inside Prim R: BCL gains reliable virtual-host signal
