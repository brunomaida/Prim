---
type: report
status: approved
solution: Prim
---

# S2.5 ring residuals: parity, R7 and slot addressing

| Item | Value |
|---|---|
| Code measured | `1ae2fbf` (after); `918ebab` (before, `MpscRing` `Batch32` only) |
| Host | 12th Gen Intel Core i7-12700, 12 physical / 20 logical cores, Windows 11 10.0.26300.10251, no affinity pin |
| Tool | BenchmarkDotNet 0.15.8, .NET SDK 10.0.402 |
| Runtimes | `net9.0` = 9.0.19, `net10.0` = 10.0.13, X64 RyuJIT x86-64-v3 |
| Jobs | full ring run: `DefaultJob`, one run per TFM; A/B: `--launchCount 3` |
| Method | [bench methodology](../bench-methodology.md) |

## Result

| Gate | `net9.0` | `net10.0` |
|---|---|---|
| Parity, 21 `Prim_*` rows | 19 PASS, 1 WARN, 1 inconclusive, 0 FAIL | record only |
| Allocation, ring rows | 0 B/op | 0 B/op |
| R7 fence counts (Prim SPSC / Relay SPSC / Prim MPSC) | 0 / 1 / 0, PASS | 0 / 1 / 0, PASS |
| Stress (`Category=Stress`) | 2 of 2 passed | 2 of 2 passed |

The WARN is `MpscRingBench` `Prim_RoundTrip_NoContention` at capacity 65536 (ratio 1.12, RatioSD 0.10). The owner accepts or reopens it. It does not block.

Treat the capacity-65536 slowdown as one signal, not two: this WARN and the `net9.0` `Batch32` +9.1 % below. The `NoContention` ratio rose on both TFMs. At 0.1 (body not yet looped x1024) it was 0.94 on `net9.0` (7.89 / 8.37 ns) and 1.00 on `net10.0` (7.63 / 7.60 ns); it is now 1.12 and 1.09. `net10.0` `Batch32` at 65536 did not slow down (-8.9 %). The slowdown coincides with [payload-zeroing](#payload-zeroing) Option A, which is reversible. The cause was not investigated.

The methodology's WARN-only noise rule is not applied to it. That rule needs two full runs and an asm comparison against Relay, and there is one full run per TFM and no `NoContention` listing. Under Option A the rule can never fire for an MPSC row: it needs asm identical to Relay except displacements, and Relay zeroes the payload while Prim does not. The rule is not changed here; that is open for the owner or S2.6.

## Parity

Ratio is the BDN `Ratio` column (Prim / Relay, same process).

| TFM | bench | category | ratio 64 / 1024 / 65536 | allocated | verdict 64 / 1024 / 65536 |
|---|---|---|---|---|---|
| `net9.0` | `SpscRingBench` | RoundTrip | 0.97 / 1.04 / 0.82 | - | PASS / PASS / inconclusive |
| `net9.0` | `SpscRingBench` | RoundTrip_Batch32 | 0.70 / 0.73 / 1.00 | - | PASS / PASS / PASS |
| `net9.0` | `SpscRingBench` | TryConsume_Empty | 1.01 / 1.00 / 1.02 | - | PASS / PASS / PASS |
| `net9.0` | `SpscRingBench` | TryPublish_Full | 0.98 / 1.01 / 1.00 | - | PASS / PASS / PASS |
| `net9.0` | `MpscRingBench` | RoundTrip_NoContention | 0.97 / 0.94 / 1.12 | - | PASS / PASS / WARN |
| `net9.0` | `MpscRingBench` | TryConsume_Empty | 0.83 / 0.83 / 0.82 | - | PASS / PASS / PASS |
| `net9.0` | `MpscRingBench` | TryPublish_Full | 1.00 / 0.99 / 1.01 | - | PASS / PASS / PASS |
| `net10.0` | `SpscRingBench` | RoundTrip | 0.64 / 1.02 / 1.11 | - | record only |
| `net10.0` | `SpscRingBench` | RoundTrip_Batch32 | 0.78 / 0.83 / 0.82 | - | record only |
| `net10.0` | `SpscRingBench` | TryConsume_Empty | 1.00 / 1.01 / 0.99 | - | record only |
| `net10.0` | `SpscRingBench` | TryPublish_Full | 0.96 / 1.00 / 1.00 | - | record only |
| `net10.0` | `MpscRingBench` | RoundTrip_NoContention | 0.81 / 0.94 / 1.09 | - | record only |
| `net10.0` | `MpscRingBench` | TryConsume_Empty | 0.83 / 0.86 / 0.81 | - | record only |
| `net10.0` | `MpscRingBench` | TryPublish_Full | 0.99 / 1.04 / 1.03 | - | record only |

`SpscRing` `RoundTrip` at capacity 65536 has a RatioSD of 0.40 on `net9.0` (ratio 0.82) and 0.28 on `net10.0` (ratio 1.11). Read that row with low confidence. The `net9.0` result is inconclusive, not a PASS.

## Record-only rows

| TFM | row | 64 | 1024 | 65536 | allocated |
|---|---|---|---|---|---|
| `net9.0` | `PrimOnly_RoundTrip_Batch32` (full run) | 53.2220 ns | 89.1653 ns | 138.8649 ns | - |
| `net10.0` | `PrimOnly_RoundTrip_Batch32` (full run) | 50.9975 ns | 87.4403 ns | 142.1300 ns | - |

`MpscRingContendedBench` (one consumer, no Relay baseline):

| TFM | producers 2 (ns/item) | producers 4 (ns/item) | allocated |
|---|---|---|---|
| `net9.0` | 36.45 ns | 35.30 ns | - |
| `net10.0` | 38.04 ns | 37.42 ns | - |

The disassembly probes have no `[MemoryDiagnoser]`, so their allocation is not measured.

## `MpscRing` Batch32 before and after (cost-map finding #1)

`PrimOnly_RoundTrip_Batch32`, `--launchCount 3`. Before is `918ebab`, after is `1ae2fbf`.

| TFM | capacity | before mean (StdDev) | before median | after mean (StdDev) | change |
|---|---|---|---|---|---|
| `net9.0` | 64 | 88.01 ns (2.706 ns) | 87.01 ns | 51.22 ns (0.941 ns) | -41.8 % |
| `net9.0` | 1024 | 91.51 ns (2.081 ns) | 91.90 ns | 86.89 ns (1.657 ns) | -5.0 % |
| `net9.0` | 65536 | 127.62 ns (8.705 ns) | 126.02 ns | 139.23 ns (3.007 ns) | +9.1 % |
| `net10.0` | 64 | 92.04 ns (19.081 ns) | 82.58 ns | 47.49 ns (3.795 ns) | -48.4 % |
| `net10.0` | 1024 | 108.03 ns (3.914 ns) | 106.12 ns | 87.05 ns (2.777 ns) | -19.4 % |
| `net10.0` | 65536 | 151.12 ns (12.523 ns) | 146.35 ns | 137.63 ns (2.635 ns) | -8.9 % |

- The pair does not isolate finding #1. The after code also drops the payload zeroing (finding #4).
- `net9.0` capacity 65536 is slower after the edits. The cause was not investigated.
- `net10.0` capacity 64 before is unstable: StdDev 19.081 ns, median 82.58 ns against a mean of 92.04 ns.
- Outlier rule (Task 8 Step 2): the capacity-64 mean never exceeds the capacity-1024 mean in any of these four runs. The 0.1 `net10.0` outlier did not reproduce, so no investigation item is opened.

## R7: full fences

| TFM | listing | `lock or +dword\|mfence` count | required | verdict |
|---|---|---|---|---|
| `net9.0` | `PrimSpscBatchDisasm` | 0 | 0 | PASS |
| `net9.0` | `RelaySpscBatchDisasm` | 1 | >= 1 | PASS |
| `net9.0` | `PrimMpscRoundTripDisasm` | 0 | 0 | PASS |
| `net10.0` | `PrimSpscBatchDisasm` | 0 | 0 | PASS |
| `net10.0` | `RelaySpscBatchDisasm` | 1 | >= 1 | PASS |
| `net10.0` | `PrimMpscRoundTripDisasm` | 0 | 0 | PASS |

Wider pattern from the methodology (`lock +[a-z]+|mfence|xchg +.*\[`), matching lines: `net9.0` `PrimSpscBatchDisasm` 0; `net9.0` `RelaySpscBatchDisasm` 1 (`lock or   dword ptr [rsp],0`); `net9.0` `PrimMpscRoundTripDisasm` 1 (`lock cmpxchg [r10],r9`); `net10.0` `PrimSpscBatchDisasm` 0; `net10.0` `RelaySpscBatchDisasm` 1 (`lock or   dword ptr [rsp],0`); `net10.0` `PrimMpscRoundTripDisasm` 1 (`lock cmpxchg [r10],r9`). The `lock cmpxchg` is the producer claim CAS.

The Prim MPSC listings hold no `_stride` load and no `imul`. The slot scale is `shl ...,7` on both the publish and the consume path. Field offsets, mapped from the listing and `MpscRing.cs`: `+8` `_basePtr`, `+18` `_mask`, `+1C` `Capacity`.

## SPSC probe timing

| TFM | Prim mean | Prim code | Relay mean | Relay code | Prim vs Relay |
|---|---|---|---|---|---|
| `net9.0` | 38.65 ns | 1,078 B | 50.54 ns | 431 B | -23.5 % |
| `net10.0` | 38.25 ns | 1,033 B | 57.74 ns | 570 B | -33.8 % |

At 0.1 `net9.0` Prim was 54.00 ns against Relay 49.81 ns (+8.4 %, [S1.5 R7 report](2026-12-15-s1-5-trypublishbatch-disasm.md)). No gap remains: Prim is faster on both TFMs. The probes are not the gate.

The MPSC probe (`TryPublish` + `TryConsume`) measured 6.633 ns and 206 B on `net9.0`, 6.587 ns and 200 B on `net10.0`. It has no Relay counterpart.

## Segment copies, non-temporal stores and `sfence` (Task 9)

- `SpscRing` batches copy at most two contiguous segments with `CopyTo`, then publish one `Volatile.Write` of the index.
- `SpanHelpers.Memmove` copies up to `0x800` bytes (2048) with ordinary `vmovdqu`. Above that it jumps to `Buffer._Memmove`, a native call (`cmp r8,800` / `ja` in the listing).
- A Batch32 of `Entry64` is exactly 2048 bytes. The benches and probes therefore never reach the native path.
- A large `CopyTo` can reach the native memmove. Its non-temporal stores must be followed by `sfence` for the index release store to order the copied bytes.
- Checked on `coreclr.dll` 9.0.1926.36724 and 10.0.1326.50504 (linker 14.44). Neither imports `vcruntime140.dll` or any memory-copy function, so the copy routine is linked in.
- A byte-pattern scan of `.text` finds two runs of non-temporal stores in each DLL, and an `sfence` after each run.
- Limit of that check: no symbols and no disassembly. It does not prove that those runs belong to memmove, or that every exit path passes through the `sfence`.
- The `sfence` evidence is Windows x64 only. Linux and ARM64 are carried to Libs S1.8.
- The Task 9 idea that a test batch above the native threshold would crash the host if the null check were removed does not hold. The dispose test detects the removal through the throwing method name.

## Second `CopyTo` when `n == first` (deferred minor)

No code change. The measurements do not justify one.

- The listing shows the second `Memmove` call is unconditional, with length 0 when the batch does not wrap.
- Capacities 64, 1024 and 65536 are multiples of 32 and positions advance by 32. Every bench batch has `first == n`, so every measured `Batch32` row already pays for the empty call.
- With that cost included, `SpscRing` `RoundTrip_Batch32` ratios are at most 1.00 on both TFMs.
- No A/B isolates the empty call, so its cost is unknown. A wrapping batch was not benched.

## Payload zeroing

> **Superseded by** S2.6 (`ecec32e`, 2026-12-17): `TryConsume` and `TryConsumeBatch` zero the payload again. Evidence: [payload zeroing A/B](2026-12-17-s2-6-gate-evidence.md#payload-zeroing-ab). Decision: [ADR D4](../architecture-decisions.md). The text below describes the code at `1ae2fbf`.

`mpsc-payload-zeroing` Option A is applied (owner, 2026-12-16): `TryConsume` and `TryConsumeBatch` no longer zero the payload. A consumed payload stays in native memory until it is overwritten; `Dispose` does not clear it. Relay still zeroes, so the Prim parity row does less work.

## Bench history

The full runs are ingested with `--tag comparison --baseline` in [bench history](bench-history/bench-history.md). The before and after A/B runs are not ingested.

`bench-history-cli.py gate` on this history exits 2 with 26 breaches. This is not a Task 10 gate, but the drift gate blocks `pack`.

| Breach group | Count |
|---|---|
| `Relay_*` rows | 12 |
| `Prim_*` parity rows | 12 |
| `RelaySpscBatchDisasm` probe | 1 |
| `PrimOnly_RoundTrip_Batch32`, capacity 65536 | 1 |

- Comparison and probe rows are gated. `docs/bench-methodology.md` has no machine-readable block, so the CLI gates every row of every tag, `Relay_*` and probes included.
- Relay rows are not baselines for Prim rows: the CLI compares each row with the previous run of the same (env, bench id).
- 21 of the 26 breaches are `RoundTrip` / `RoundTrip_NoContention` rows. They keep their 0.1 ids but now loop x1024, so their deltas compare two different benchmark bodies. The unchanged Relay controls moved too.
- The other 5 are `TryPublish_Full` (3 rows), the Relay probe and the `PrimOnly` row.
- Scoping the gate needs a machine-readable block in `docs/bench-methodology.md`. That change is outside Task 10 and is still open.

## `MpscRing` slot addressing asm

### Before (inferred, not measured)

No before listing exists: `PrimMpscRoundTripDisasm` was created with the edit, and the `918ebab` run had no disassembler. The [S1.6 cost map](archive/2026-12-15-s1-6-resource-cost-map.md) finding #1 infers, per slot address, three field loads (`_basePtr`, `_mask`, `_stride`), two `movsxd` and one `imul`.

### After, `net9.0`

```assembly
; Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm.PublishConsume()
;         _ring.TryPublish(in _item);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return _ring.TryConsume(out _);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rax
       mov       rdx,[rcx+8]
       lea       r8,[rcx+10]
       cmp       [rdx],dl
M00_L00:
       mov       rax,[rdx+68]
       movsxd    r10,dword ptr [rdx+1C]
       mov       r9,rax
       sub       r9,r10
       cmp       [rdx+0E8],r9
       jle       near ptr M00_L04
M00_L01:
       lea       r10,[rdx+68]
       lea       r9,[rax+1]
       mov       [rsp],rax
       lock cmpxchg [r10],r9
       mov       r10,[rsp]
       cmp       rax,r10
       jne       short M00_L00
       mov       rax,[rdx+8]
       movsxd    rdx,dword ptr [rdx+18]
       and       rdx,r10
       shl       rdx,7
       add       rax,rdx
       vmovdqu   ymm0,ymmword ptr [r8]
       vmovdqu   ymmword ptr [rax+40],ymm0
       vmovdqu   ymm0,ymmword ptr [r8+20]
       vmovdqu   ymmword ptr [rax+60],ymm0
       mov       dword ptr [rax],1
M00_L02:
       mov       rax,[rcx+8]
       mov       rcx,[rax+168]
       mov       rdx,[rax+8]
       movsxd    r8,dword ptr [rax+18]
       and       r8,rcx
       shl       r8,7
       add       rdx,r8
       cmp       dword ptr [rdx],0
       je        short M00_L05
       movsx     r8,byte ptr [rdx+40]
       xor       r8d,r8d
       mov       [rdx],r8d
       inc       rcx
       mov       [rax+168],rcx
       mov       eax,1
M00_L03:
       vzeroupper
       add       rsp,8
       ret
M00_L04:
       mov       r10,[rdx+168]
       mov       [rdx+0E8],r10
       cmp       r10,r9
       jg        near ptr M00_L01
       jmp       short M00_L02
M00_L05:
       xor       eax,eax
       jmp       short M00_L03
; Total bytes of code 206
```

### After, `net10.0`

```assembly
; Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm.PublishConsume()
;         _ring.TryPublish(in _item);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return _ring.TryConsume(out _);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rax
       mov       rdx,[rcx+8]
       lea       r8,[rcx+10]
       cmp       [rdx],dl
M00_L00:
       mov       rax,[rdx+68]
       movsxd    r10,dword ptr [rdx+1C]
       mov       r9,rax
       sub       r9,r10
       cmp       [rdx+0E8],r9
       jle       near ptr M00_L04
M00_L01:
       lea       r10,[rdx+68]
       lea       r9,[rax+1]
       mov       [rsp],rax
       lock cmpxchg [r10],r9
       mov       r10,[rsp]
       cmp       rax,r10
       jne       short M00_L00
       mov       rax,[rdx+8]
       movsxd    rdx,dword ptr [rdx+18]
       and       rdx,r10
       shl       rdx,7
       add       rax,rdx
       vmovdqu   ymm0,ymmword ptr [r8]
       vmovdqu   ymmword ptr [rax+40],ymm0
       vmovdqu   ymm0,ymmword ptr [r8+20]
       vmovdqu   ymmword ptr [rax+60],ymm0
       mov       dword ptr [rax],1
M00_L02:
       mov       rax,[rcx+8]
       mov       rcx,[rax+168]
       mov       rdx,[rax+8]
       movsxd    r8,dword ptr [rax+18]
       and       r8,rcx
       shl       r8,7
       add       rdx,r8
       cmp       dword ptr [rdx],0
       je        short M00_L05
       xor       r8d,r8d
       mov       [rdx],r8d
       inc       rcx
       mov       [rax+168],rcx
       mov       eax,1
M00_L03:
       vzeroupper
       add       rsp,8
       ret
M00_L04:
       mov       r10,[rdx+168]
       mov       [rdx+0E8],r10
       cmp       r10,r9
       jle       short M00_L02
       jmp       near ptr M00_L01
M00_L05:
       xor       eax,eax
       jmp       short M00_L03
; Total bytes of code 200
```
