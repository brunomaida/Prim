---
type: report
status: approved
solution: Prim
---

# Resource Cost Map — src/Prim

_generated 2026-12-15 · model x64-zen4 v1 · static estimate, not benchmark_

Scope is `src/Prim` on `develop` at `1624ea6` (Time, Threading, Buffers incl. `PaddedLong`). This is library mode, so every entry is scenario-rated. Basis rules for every row: each memory load (plain or `Volatile.Read`) = `L1` 4, each `Volatile.*` adds `Volatile` 1, `movsxd`/`and`/`shl`/`imul`/`cmp+branch` = `ALU` 1, each store = `Store` 1, one 64 B `Entry64` copy = 2×L1 + 2×Store (two `vmovdqu` ymm pairs, per the S1.5 disasm). All ring rows use `T = Entry64` and batch `n = 32`, the shapes of the BDN suites. Static estimates are latency sums. BDN measures single-thread loop throughput, so the two are not expected to agree (section 2a).

## 0. Header
- scope: `src/Prim/Time/*.cs`, `src/Prim/Threading/*.cs`, `src/Prim/Buffers/*.cs` (17 files, `obj/` excluded)
- entry points: 31 public members (hinted: 0, unknown: 29, literal: 2 — resync thread `1/500 ms` from `ResyncPolicy.Default` ResyncPolicy.cs:19, `SpinWaiter` yield `1/256` SpinWaiter.cs:40)
- nodes analyzed: 58 (sibling `2026-12-15-resource-cost-map-prim.json` holds the node set)
- blind subgraphs: `Stopwatch.GetTimestamp` body (QPC), `Thread.SpinWait(n)` normalization, `DateTime.UtcNow`, `NativeMemory.AlignedAlloc` (CRT), MPSC codegen (no disasm), ARM64 codegen (section 8)
- rates: hinted 0 · literal 2 · scenario 1e3/1e5/1e6, tier @1e5
- calibration: `docs/reports/bench-history/bench-history.md` (BDN 0.15.8, runs 2026-12-15T22:05Z to 2026-12-16T00:28Z, env `596650fb` = net9.0.19, env `611b0e15` = net10.0.13, i7-12700) and `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md` (commit `61fc658`) · 4.9 GHz (i7-12700 max turbo, assumed; the BDN env carries no CPU clock, and the 10 MHz QPC frequency is not the CPU clock)
- budget: 4.9e9 cycles/s per core · ULTRA-HOT share limit 30%

## 1. Per-Entry Cost Table (library mode)
| entry | file:line | cycles/call | bytes/call | basis | w@1e3 | w@1e5 | w@1e6 | tier | drivers |
|---|---|---|---|---|---|---|---|---|---|
| `MpscRing.TryConsumeBatch` (n=32) | Buffers/MpscRing.cs:181 | 3113 ± | 0 | 5 + 32×(4×addr 73 + V-read 5 + copy 10 + zero 2 + flag 2 + ALU 5) + 4 | 3.1e6 | 3.1e8 | 3.1e9 | ULTRA-HOT@1e5 | 4 slot-address recomputes per slot (MpscRing.cs:84,88) |
| `MpscRing.TryPublishBatch` (k=32) | Buffers/MpscRing.cs:130 | 1710 ± | 0 | 46 (incl. CAS 25) + 32×(2×addr 37 + copy 10 + bounds 1 + flag 2 + loop 2) | 1.7e6 | 1.7e8 | 1.7e9 | ULTRA-HOT@1e5 | slot-address recompute (MpscRing.cs:149-150) |
| `SpscRing.TryPublishBatch` (n=32) | Buffers/SpscRing.cs:162 | 924 | 0 | 24 + 32×(2×L1 reload 9 + ALU 6 + bounds 1 + copy 10 + loop 2) + 4 | 9.2e5 | 9.2e7 | 9.2e8 | HOT@1e5 | per-iteration `_basePtr`/`_mask` reload (SpscRing.cs:178) |
| `SpscRing.TryConsumeBatch` (n=32) | Buffers/SpscRing.cs:108 | 923 | 0 | 23 + 32×28 + 4 | 9.2e5 | 9.2e7 | 9.2e8 | HOT@1e5 | same reload (SpscRing.cs:121) |
| `MpscRing.TryConsume` | Buffers/MpscRing.cs:158 | 97 ± | 0 | 4×addr 70 + L1 4 + V-read 5 + 2×V-write 4 + copy 10 + zero 2 + 2×ALU | 9.7e4 | 9.7e6 | 9.7e7 | HOT@1e5 | `PublishedAt`/`ValueAt` ×4 |
| `MpscRing.TryPublish` (uncontended) | Buffers/MpscRing.cs:95 | 89 ± | 0 | 2×V-read 10 + L1 4 + `Interlocked` 25 + 2×addr 35 + copy 10 + flag 2 + ALU 3 | 8.9e4 | 8.9e6 | 8.9e7 | HOT@1e5 | CAS MpscRing.cs:112 |
| `SpscRing.TryConsume` (refresh) | Buffers/SpscRing.cs:89 | 40 | 0 | 6×L1 + 1×V-read 5 + 6×ALU + 4×Store + 1×Volatile | 4.0e4 | 4.0e6 | 4.0e7 | HOT@1e5 | slot copy SpscRing.cs:97 |
| `SpscRing.TryPublish` | Buffers/SpscRing.cs:73 | 38 | 0 | 7×L1 + 6×ALU + 3×Store + 1×Volatile | 3.8e4 | 3.8e6 | 3.8e7 | HOT@1e5 | slot copy SpscRing.cs:82 |
| `IClock.UtcNanos` → `SystemClock` | Time/SystemClock.cs:26 | 35 | 0 | `Interface (GDV)` 4 + `HfClock.UtcNanos` 31 | 3.5e4 | 3.5e6 | 3.5e7 | HOT@1e5 | QPC |
| `HfClock.UtcNanos` | Time/HfClock.cs:37 | 31 | 0 | `SeqLock` 6 + `RDTSC` 20 + 5×ALU | 3.1e4 | 3.1e6 | 3.1e7 | HOT@1e5 | QPC UtcAnchor.cs:71 |
| `HfClock.NowTicks` | Time/HfClock.cs:25 | 20 | 0 | `RDTSC` 20 | 2.0e4 | 2.0e6 | 2.0e7 | HOT@1e5 | QPC |
| `SpscRing.TryReserveTail`+`WriteSlot`+`CommitTail` | Buffers/SpscRing.cs:129 | 39 | 0 | 15 + 21 + 3 | 3.9e4 | 3.9e6 | 3.9e7 | HOT@1e5 | slot copy SpscRing.cs:145 |
| `MpscRing.IsEmpty` | Buffers/MpscRing.cs:61 | 27 | 0 | L1 4 + addr 17 + V-read 5 + ALU 1 | 2.7e4 | 2.7e6 | 2.7e7 | HOT@1e5 | `PublishedAt` |
| `SpscRing.Count` / `MpscRing.Count` | Buffers/SpscRing.cs:37 | 11 ± | 0 | 2×V-read 10 + ALU 1 | 1.1e4 | 1.1e6 | 1.1e7 | HOT@1e5 | cross-core line when off-thread |
| `SpinWaiter.Wait` | Threading/SpinWaiter.cs:31 | 8 + blind | 0 | L1 4 + ALU 1 + call 3 + `SpinWait` body (blind) | idle-bound | idle-bound | idle-bound | IDLE | `Thread.SpinWait` SpinWaiter.cs:35,39 |
| `HfClock.TicksToNanos(long)` | Time/HfClock.cs:62 | 1 | 0 | 1×ALU (`*100`, static readonly folded at tier-1) | 1.0e3 | 1.0e5 | 1.0e6 | WARM@1e5 | — |
| `UtcAnchor.Resync` (thread) | Time/UtcAnchor.cs:116 | 443 + blind | 0 | Sample 5×(2×RDTSC 40 + 3×Store + `UtcNow` blind) 215 + SelectMinGap 4×(4×L1 + 3×ALU) + 5 = 81 + Publish (lock 60 + `Interlocked` 25 for MemoryBarrier + RDTSC 20 + Reanchor (`Integer divide` 20 + 15×ALU) 35 + 3×Store + 2×V-write 4) 147 | 8.9e2 (literal 2/s) | — | — | RARE | `DateTime.UtcNow` UtcAnchor.cs:131 |
| `SpscRing` ctor | Buffers/SpscRing.cs:57 | 60 + Clear | 560 managed + cap×sizeof(T) native | `NativeMemory.Alloc` 60 + `Alloc Gen0` 20 + `NativeMemory.Clear` (bytes/32 stores) | — | — | — | COLD | page faults in Clear NativeBuffer.cs:35 |

## 2. Top 20 Offenders (by weight)
| # | Tier | weight/s | cycles/call | basis | measured (Δ%) | calls/s | bytes/call | symbol | file:line | dispatch |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | ULTRA-HOT@1e5 | 3.1e8 | 3113 ± | section 1 | RoundTrip_Batch32 below | scenario | 0 | `MpscRing.TryConsumeBatch` | Buffers/MpscRing.cs:181 | inlined |
| 2 | ULTRA-HOT@1e5 | 1.7e8 | 1710 ± | section 1 | with #1: 4823 cyc vs 82.47 ns net9 cap 64 (+1094%) | scenario | 0 | `MpscRing.TryPublishBatch` | Buffers/MpscRing.cs:130 | inlined |
| 3 | HOT@1e5 | 9.2e7 | 924 | section 1 | with #4: 1847 cyc vs 49.85 ns net9 cap 1024 (+656%) | scenario | 0 | `SpscRing.TryPublishBatch` | Buffers/SpscRing.cs:162 | inlined (disasm) |
| 4 | HOT@1e5 | 9.2e7 | 923 | section 1 | see #3 | scenario | 0 | `SpscRing.TryConsumeBatch` | Buffers/SpscRing.cs:108 | inlined (disasm) |
| 5 | HOT@1e5 | 9.7e6 | 97 ± | section 1 | with #6: 186 cyc vs 6.37 ns net9 cap 64 (+496%) | scenario | 0 | `MpscRing.TryConsume` | Buffers/MpscRing.cs:158 | inlined (assumed) |
| 6 | HOT@1e5 | 8.9e6 | 89 ± | section 1 | see #5 | scenario | 0 | `MpscRing.TryPublish` | Buffers/MpscRing.cs:95 | inlined (assumed) |
| 7 | HOT@1e5 | 4.0e6 | 40 | section 1 | with #8: 78 cyc vs 1.05 ns net9 cap 1024 (+1423%) | scenario | 0 | `SpscRing.TryConsume` | Buffers/SpscRing.cs:89 | inlined |
| 8 | HOT@1e5 | 3.8e6 | 38 | section 1 | see #7 | scenario | 0 | `SpscRing.TryPublish` | Buffers/SpscRing.cs:73 | inlined |
| 9 | HOT@1e5 | 3.5e6 | 35 | `Interface (GDV)` 4 + 31 | — | scenario | 0 | `IClock.UtcNanos` (SystemClock) | Time/IClock.cs:13 | interface, 2 impls |
| 10 | HOT@1e5 | 3.1e6 | 31 | `SeqLock` 6 + `RDTSC` 20 + 5×ALU | 13.72 ns net9 (−53.9%) · 14.07 ns net10 (−55.0%) | scenario | 0 | `HfClock.UtcNanos` | Time/HfClock.cs:37 | inlined |
| 11 | HOT@1e5 | 2.7e6 | 27 | L1 4 + addr 17 + V-read 5 + ALU 1 | 0.44 ns net9 cap 64 (+1142%) | scenario | 0 | `MpscRing.TryConsume` (empty) | Buffers/MpscRing.cs:162 | inlined |
| 12 | HOT@1e5 | 2.4e6 | 24 | 3×V-read 15 + L1 4 + V-write 2 + 3×ALU | 0.40 ns net9 cap 64 (+1117%) | scenario | 0 | `MpscRing.TryPublish` (full) | Buffers/MpscRing.cs:103 | inlined |
| 13 | HOT@1e5 | 2.1e6 | 21 | 3×L1 + V-read 5 + Store 1 + 3×ALU | 0.39 ns net9 cap 1024 (+993%) | scenario | 0 | `SpscRing.TryPublish` (full) | Buffers/SpscRing.cs:77 | inlined |
| 14 | HOT@1e5 | 2.1e6 | 21 | 4×L1 + 3×ALU + 2×Store | — | scenario | 0 | `SpscRing.WriteSlot` | Buffers/SpscRing.cs:143 | inlined |
| 15 | HOT@1e5 | 2.0e6 | 20 | `RDTSC` 20 | 12.16 ns net9 (−66.4%) · 12.32 ns net10 (−66.9%) | scenario | 0 | `HfClock.NowTicks` | Time/HfClock.cs:25 | inlined |
| 16 | HOT@1e5 | 1.6e6 | 16 | 2×L1 + V-read 5 + Store 1 + 2×ALU | 0.33 ns net9 cap 64 (+881%) | scenario | 0 | `SpscRing.TryConsume` (empty) | Buffers/SpscRing.cs:92 | inlined |
| 17 | HOT@1e5 | 1.6e6 | 16 | 2×V-read 10 + L1 4 + 2×ALU | — | scenario | 0 | `MpscRing.IsFull` | Buffers/MpscRing.cs:51 | inlined |
| 18 | HOT@1e5 | 1.5e6 | 15 | 2×L1 + V-read 5 + 2×ALU | — | scenario | 0 | `SpscRing.IsFull` | Buffers/SpscRing.cs:44 | inlined |
| 19 | HOT@1e5 | 1.5e6 | 15 | 3×L1 + 2×ALU + Store 1 | — | scenario | 0 | `SpscRing.TryReserveTail` | Buffers/SpscRing.cs:129 | inlined |
| 20 | HOT@1e5 | 1.1e6 | 11 ± | 2×V-read 10 + ALU 1 | — | scenario | 0 | `SpscRing.Count` | Buffers/SpscRing.cs:37 | inlined |

### 2a. Estimate vs measurement (every row over 25%)
`static_ns = cycles / 4.9`. `Δ% = (static_ns − measured_ns) / measured_ns`. Parity gate is net9 (`596650fb`); net10 (`611b0e15`) is a recorded baseline.

| bench (BDN mean) | file:line | static cycles | static ns | net9 measured | Δ% net9 | net10 measured | Δ% net10 | direction |
|---|---|---|---|---|---|---|---|---|
| `HfClockBench.NowTicks` | Time/HfClock.cs:25 | 20 | 4.08 | 12.16 | −66.4% | 12.32 | −66.9% | under (QPC ≠ `RDTSC` row) |
| `HfClockBench.UtcNanos` | Time/HfClock.cs:37 | 31 | 6.33 | 13.72 | −53.9% | 14.07 | −55.0% | under (QPC row) |
| `UtcNanos − NowTicks` | Time/UtcAnchor.cs:64 | 11 | 2.24 | 1.56 | +44% | 1.75 | +28% | over |
| `SpscRingBench.*_RoundTrip` cap 64/1024/65536 | Buffers/SpscRing.cs:73 | 78 | 15.92 | 0.79 / 1.05 / 1.69 | +1912% / +1423% / +842% | 0.69 / 1.13 / 1.26 | +2207% / +1311% / +1167% | over |
| `SpscRingBench.*_TryConsume_Empty` | Buffers/SpscRing.cs:92 | 16 | 3.27 | 0.33 to 0.34 | +867% to +884% | 0.34 to 0.35 | +830% to +855% | over |
| `SpscRingBench.*_TryPublish_Full` | Buffers/SpscRing.cs:77 | 21 | 4.29 | 0.39 to 0.40 | +960% to +993% | 0.40 to 0.42 | +924% to +969% | over |
| `SpscRingBench.*_RoundTrip_Batch32` cap 64/1024/65536 | Buffers/SpscRing.cs:162 | 1847 | 376.9 | 38.84 / 49.85 / 65.38 | +870% / +656% / +476% | 35.17 / 39.15 / 57.66 | +972% / +863% / +554% | over |
| `PrimSpscBatchDisasm.PublishBatch32` cap 1024 | Buffers/SpscRing.cs:162 | 1847 | 376.9 | 54.00 | +598% | 36.48 | +933% | over |
| `MpscRingBench.*_RoundTrip_NoContention` cap 64/1024/65536 | Buffers/MpscRing.cs:95 | 186 | 37.96 | 6.37 / 6.94 / 7.89 | +496% / +447% / +381% | 6.27 / 6.47 / 7.63 | +505% / +487% / +398% | over |
| `MpscRingBench.*_TryConsume_Empty` | Buffers/MpscRing.cs:162 | 27 | 5.51 | 0.43 to 0.45 | +1118% to +1186% | 0.43 to 0.46 | +1099% to +1183% | over |
| `MpscRingBench.*_TryPublish_Full` | Buffers/MpscRing.cs:103 | 24 | 4.90 | 0.39 to 0.40 | +1117% to +1161% | 0.39 | +1157% to +1166% | over |
| `MpscRingBench.PrimOnly_RoundTrip_Batch32` cap 64/1024/65536 | Buffers/MpscRing.cs:130 | 4823 | 984.3 | 82.47 / 103.72 / 131.04 | +1094% / +849% / +651% | 173.39 / 112.21 / 134.68 | +468% / +777% / +631% | over |

| cause | rows | file:line |
|---|---|---|
| `RDTSC` row 20 cyc models raw `rdtsc`; `Stopwatch.GetTimestamp` on Windows is QPC, measured 12.05-12.52 ns = 59-61 cyc @4.9 GHz. Underestimate: every `UtcNanos` consumer inherits it. | NowTicks, UtcNanos | Time/HfClock.cs:25 |
| Latency sum vs throughput: BDN loops one thread back to back; independent L1 loads overlap (3 load ports), lines stay in L1, store-to-load forwarding. No cross-core transfer is measured. | all ring rows | Buffers/SpscRing.cs:73 |
| CAS serializes the pipeline: MPSC round trip measured 6.37 ns = 31 cyc vs `Interlocked` 25 alone (−20%, inside 25%). The CAS row is the only well-calibrated ring row. | MPSC RoundTrip | Buffers/MpscRing.cs:112 |
| net10 `PrimOnly_RoundTrip_Batch32` cap 64 (173.39 ns) is slower than cap 1024 (112.21 ns); net9 rises monotonically 82.47 → 131.04. Cause assumed (alignment or 4K aliasing between `_batch`/`_scratch` and the 8 KB ring); re-run before using as a baseline. | MPSC Batch32 net10 | Buffers/MpscRing.cs:130 |

## 3. Hot Tree (by thread)
```
Clock reader (any thread) · HfClock.UtcNanos                 HfClock.cs:37      31    scenario  0  HOT@1e5
├─ UtcAnchor.ReadUtcNanos seqlock (4×Volatile.Read)          UtcAnchor.cs:68    6     scenario  0  HOT@1e5
├─ Stopwatch.GetTimestamp (QPC)                              UtcAnchor.cs:71    20    scenario  0  HOT@1e5
├─ Project: sub + Math.Max + TicksToNanos(*100) + add        UtcAnchor.cs:82    5     scenario  0  HOT@1e5
└─ Thread.SpinWait(1) retry (publish in flight only)         UtcAnchor.cs:75    blind ≤2 windows/s 0 RARE
SPSC producer · SpscRing.TryPublish                          SpscRing.cs:73     38    scenario  0  HOT@1e5
├─ full check _tail/Capacity/_cachedHead                     SpscRing.cs:75     14    scenario  0  HOT@1e5
├─ refresh Volatile.Read(_head) (1 per Capacity publishes)   SpscRing.cs:79     7     scenario/cap 0  WARM@1e5
├─ slot copy _basePtr[tail & _mask] = item                   SpscRing.cs:82     21    scenario  0  HOT@1e5
└─ Volatile.Write(_tail) release, plain mov x64              SpscRing.cs:83     3     scenario  0  HOT@1e5
SPSC producer · SpscRing.TryPublishBatch (32)                SpscRing.cs:162    924   scenario  0  HOT@1e5
├─ setup + free range                                        SpscRing.cs:164    24    scenario  0  HOT@1e5
├─ loop ×32: reload _basePtr + _mask (disasm M00_L02)        SpscRing.cs:178    288   scenario  0  HOT@1e5
├─ loop ×32: index ALU + bounds (net9) + loop                SpscRing.cs:177    288   scenario  0  HOT@1e5
├─ loop ×32: 64 B copy                                       SpscRing.cs:178    320   scenario  0  HOT@1e5
└─ Volatile.Write(_tail) once                                SpscRing.cs:180    4     scenario  0  HOT@1e5
SPSC consumer · SpscRing.TryConsume / TryConsumeBatch        SpscRing.cs:89/108 40/923 scenario 0  HOT@1e5
└─ loop ×32 same shape as publish (disasm M00_L07)           SpscRing.cs:121    896   scenario  0  HOT@1e5
MPSC producers (N threads) · MpscRing.TryPublish             MpscRing.cs:95     89 ±  scenario  0  HOT@1e5
├─ Volatile.Read _claimedTail + _headCache                   MpscRing.cs:99     16    scenario  0  HOT@1e5
├─ Interlocked.CompareExchange (retry 200 ± contended)       MpscRing.cs:112    26    scenario  0  HOT@1e5
├─ ValueAt(claimed) = item (_basePtr,_mask,_stride loads)    MpscRing.cs:114    28    scenario  0  HOT@1e5
└─ Volatile.Write(PublishedAt) = 1 (addr recompute)          MpscRing.cs:115    19    scenario  0  HOT@1e5
MPSC consumer · MpscRing.TryConsume                          MpscRing.cs:158    97 ±  scenario  0  HOT@1e5
├─ Volatile.Read(PublishedAt(pos))                           MpscRing.cs:162    26    scenario  0  HOT@1e5
├─ item = ValueAt(pos)                                       MpscRing.cs:168    28    scenario  0  HOT@1e5
├─ InitBlockUnaligned(ValueAt(pos), 0, 64)                   MpscRing.cs:169    20    scenario  0  HOT@1e5
├─ Volatile.Write(PublishedAt(pos), 0)                       MpscRing.cs:170    19    scenario  0  HOT@1e5
└─ Volatile.Write(_head) release                             MpscRing.cs:171    3     scenario  0  HOT@1e5
Resync thread "Prim.HfClock.Resync" · cctor lambda           UtcAnchor.cs:41    443   2/s       0  RARE
├─ Thread.Sleep(s_intervalMs)                                UtcAnchor.cs:45    syscall 2/s 0    RARE
├─ Sample: 5×(QPC, DateTime.UtcNow, QPC) + SelectMinGap      UtcAnchor.cs:125   296+blind 2/s 0  RARE
└─ Publish: lock + MemoryBarrier + Reanchor                  UtcAnchor.cs:139   147   2/s       0  RARE
Waiter (caller loop) · SpinWaiter.Wait                       SpinWaiter.cs:31   8+blind idle 0   IDLE
└─ Thread.Yield (SpinThenYield, 1 per 256 waits)             SpinWaiter.cs:41   syscall idle/256 0 IDLE
```

## 4. Allocation Map (top 10 by bytes/s)
| # | bytes/s | bytes/call | calls/s | symbol | file:line | kind |
|---|---|---|---|---|---|---|
| 1 | 0 | 0 | scenario | every hot entry of section 1 | Buffers/SpscRing.cs:73 | none (BDN `Alloc B/op` 0 on every ring and clock row) |
| 2 | cold | 560 + cap×sizeof(T) | per ring | `SpscRing` ctor (object size from disasm offsets: last `PaddedLong` ends at 0x228) | Buffers/SpscRing.cs:57 | Gen0 + native |
| 3 | cold | 432 + cap×stride | per ring | `MpscRing` ctor (3 `PaddedLong`, same layout rule, assumed) | Buffers/MpscRing.cs:67 | Gen0 + native; Entry64 stride 128 = 2× SPSC footprint |
| 4 | cold | bytes | per ring | `NativeBuffer.AllocZeroedAligned` (`AlignedAlloc` + `Clear`) | Buffers/NativeBuffer.cs:34 | native |
| 5 | once | 2 objects | 1 | `new Thread` + static lambda delegate (no closure) | Time/UtcAnchor.cs:41 | Gen0 |
| 6 | once | 24 + 24 | 1 | `PolicyGate` + its lock object; `s_writeLock` | Time/PolicyGate.cs:6 | Gen0 |
| 7 | 0 | 0 | 2/s | `Sample` uses `stackalloc` of 5 tuples | Time/UtcAnchor.cs:127 | stack |

## 5. Anti-Pattern Offenders (ULTRA-HOT violations)
Scenario-rated trees: every node checked regardless of tier.

| Severity | Rule | symbol | file:line | evidence |
|---|---|---|---|---|
| info | interface-2-impls | `IClock.NowTicks`/`UtcNanos` | Time/IClock.cs:7 | `SystemClock` + `ManualClock`; injected `IClock` is the tier contract; Dynamic PGO GDV 4 cyc vs vtable 8 |
| info | struct-≥64B-by-value | `T` payload copy (`Entry64` = 64 B) | Buffers/SpscRing.cs:82 | the copy is the ring's payload transfer; `in T`/`out T` avoid extra copies |
| info | Thread.Sleep | resync lambda | Time/UtcAnchor.cs:45 | resync thread only, 2/s; not reachable from any hot entry |
| info | DateTime.UtcNow | `UtcAnchor.Sample` | Time/UtcAnchor.cs:131 | A3 sole site, resync thread only |
| info | lock | `UtcAnchor.Publish`, `PolicyGate` | Time/UtcAnchor.cs:141 | writers only; readers are lock-free |
| info | syscall-unbatched | `Thread.Yield` | Threading/SpinWaiter.cs:41 | batched 1/256 by design |
| none | alloc / LINQ / boxing / async / delegate / reflection / `foreach IEnumerable` | all hot entries | Buffers/MpscRing.cs:95 | none found in `src/Prim` hot members |

## 6. Cache-Line Report
| symbol | sizeof | issue | file:line |
|---|---|---|---|
| `PaddedLong` | 128 | none: `Value` at 64, padding 64 each side; any two `Value`s sit 128 B apart, so they never share a 128 B adjacent-line pair even with 8 B GC alignment | Buffers/PaddedLong.cs:6 |
| `SpscRing` fields | 560 object | none: disasm offsets `_head.Value` 0x68, `_cachedTail` 0xE8, `_tail` 0x168, `_cachedHead` 0x1E8; header `_basePtr` 0x8, `_mask` 0x18, `Capacity` 0x1C on its own line | Buffers/SpscRing.cs:20 |
| `SpscRing` producer footprint | 3 lines/publish | `_tail` line, `_cachedHead` line, header line; `_cachedHead` could share `_tail`'s padded block (0 cyc in model, L1 footprint only) | Buffers/SpscRing.cs:22 |
| `MpscRing` slot, `T = Entry64` | stride 128 | flag line + payload line = 2 lines touched per item on each side | Buffers/MpscRing.cs:74 |
| `MpscRing` slot, `sizeof(T) % 64 != 0` (e.g. `long`, stride 72) | stride 72 | slot i payload shares a line with slot i+1 flag: false sharing between adjacent producers and the consumer's flag poll (documented in remarks) | Buffers/MpscRing.cs:16 |
| `MpscRing._headCache` | 128 | multi-writer line: read by every publish; written on every refresh (MpscRing.cs:107, :141), including refreshes that then return false/0, and non-monotonically (an older `hc` can overwrite a newer one). The batch trigger `free < items.Length` (L138) refreshes more often than the single-item full test | Buffers/MpscRing.cs:29 |
| `UtcAnchor` statics | n/a | `s_version`/`s_swOrigin`/`s_utcOriginNs` share the statics block; written 2/s; read-mostly | Time/UtcAnchor.cs:25 |

## 7. Syscalls & Kernel Boundaries
| symbol | file:line | kind | calls/s | cycles |
|---|---|---|---|---|
| `Stopwatch.GetTimestamp` (QPC) | Time/HfClock.cs:25 | user-mode timer read, no kernel transition on invariant TSC (assumed) | scenario | 20 model / 59-61 measured |
| `Thread.Yield` | Threading/SpinWaiter.cs:41 | `SwitchToThread`/`sched_yield` | wait rate / 256 | blind |
| `Thread.Sleep` | Time/UtcAnchor.cs:45 | kernel wait | 2/s | blind |
| `DateTime.UtcNow` | Time/UtcAnchor.cs:131 | `GetSystemTimePreciseAsFileTime` / `clock_gettime` | 10/s | blind |
| `SetThreadAffinityMask` / `sched_setaffinity` | Threading/ThreadAffinity.cs:49 | P/Invoke + kernel | once per thread | `P/Invoke (marshaling)` 50 + kernel blind |
| `VirtualLock` | Buffers/NativeBuffer.cs:72 | P/Invoke + kernel | once per ring | 50 + kernel blind |
| `NativeMemory.AlignedAlloc` + `Clear` page faults | Buffers/NativeBuffer.cs:34 | heap/VirtualAlloc + 1 fault per 4 KiB page | once per ring | 60 + faults blind |

## 8. Blind Subgraphs
| symbol | file:line | reason | hint-key |
|---|---|---|---|
| `Stopwatch.GetTimestamp` | Time/HfClock.cs:25 | BCL → QPC; model row is raw `rdtsc`; calibrated by BDN (section 2a) | `dispatch[].devirtualized_to` n/a; use measured 12.16 ns |
| `Thread.SpinWait(n)` | Threading/SpinWaiter.cs:35 | runtime-normalized `pause` count per CPU | `loops[].iterations` |
| `DateTime.UtcNow` | Time/UtcAnchor.cs:131 | OS precise-time call | — |
| `NativeMemory.AlignedAlloc` | Buffers/NativeBuffer.cs:34 | CRT `_aligned_malloc` / `posix_memalign` | — |
| `MpscRing` slot addressing codegen | Buffers/MpscRing.cs:84 | no `DisassemblyDiagnoser` run; the reload of `_basePtr`/`_mask`/`_stride` after each store is inferred from the SPSC disasm (same JIT rule: stores through a native pointer invalidate heap field values) | — |
| ARM64 codegen of every ring | Buffers/SpscRing.cs:83 | S1.5 disasm is x64 only; `stlr`/`ldar` expected, not verified | — |

## Findings
Ranked by model cycles saved per Batch32 round trip (publish 32 + consume 32, `Entry64`), the unit of the BDN batch rows. "Measured ceiling" bounds the real gain. Every ns figure needs a BDN A/B before it is claimed.

| # | finding | file:line | evidence | model cycles saved | measured ceiling | fix |
|---|---|---|---|---|---|---|
| 1 | `_stride` is a `readonly` instance field: every `PublishedAt`/`ValueAt` does 3 field loads (`_basePtr`, `_mask`, `_stride`) + `movsxd`×2 + `imul`. Publish computes the slot address 2× per slot, consume 4× per slot. | Buffers/MpscRing.cs:84, :88 (callers :114-115, :149-150, :162-170, :188-191) | derived; reload after stores inferred from SPSC disasm (section 8) | 3216 per Batch32 RT (publish 32/slot, consume 69/slot); 81 per single RT (TryPublish 23, TryConsume 58) | MPSC − SPSC Batch32, net9: 214 / 264 / 322 cyc (cap 64/1024/65536). Single RT: 27 cyc, of which CAS is 25, so the single-op gain is near 0 measured | compute stride from `sizeof(T)` at the use site (a JIT constant per `T`; 128 → `shl 7`), hoist `_basePtr`/`_mask` to locals, compute one slot base per slot and derive flag/value refs from it; confirm with `DisassemblyDiagnoser` |
| 2 | Both SPSC batch loops reload `_basePtr` and `_mask` (+`movsxd`) on every iteration: `mov rbx,[rdx+8]` and `movsxd rdi,dword ptr [rdx+18]` inside `M00_L02`, `[r11+8]`/`[r11+18]` inside `M00_L07`. Both TFMs. The Relay control has the same codegen. | Buffers/SpscRing.cs:178, :121 | measured (S1.5 disasm, net9 + net10) | 560 per Batch32 RT (9/iter × 64 − 16 hoist) | whole RT measures 244 cyc (49.85 ns net9 cap 1024): the model saving exceeds the total, so the real gain is a fraction of 244 | `T* basePtr = _basePtr; long mask = _mask;` before each loop |
| 3 | Per-element index math (`movsxd`, `add`, `and`, `shl`, index `shl`, loop branch) on contiguous runs that split at most once at the wrap | Buffers/SpscRing.cs:177-178, :120-121 | measured (disasm instruction count) | 420 per Batch32 RT, after #2 (7/iter × 64 − 2×14 call + split) | same 244 cyc RT bound | copy ≤2 contiguous segments with `ReadOnlySpan<T>.CopyTo` (vectorized memmove); subsumes #5 |
| 4 | `Unsafe.InitBlockUnaligned` zeroes the payload on every consume. The flag protocol does not need it, and `MpscRing_TryConsume_ZeroesSlotForReuse` asserts only reuse correctness (MpscRingTests.cs:160), not zero bytes. Relay parity keeps it. | Buffers/MpscRing.cs:169, :190 | derived | 64 per Batch32 RT after #1 (2 stores/slot for `Entry64`, scales sizeof(T)/32); 672 without #1 (it also drops one `ValueAt`) | inside #1's ceiling | owner decision: drop the zeroing (and rename the test) or keep it for Relay parity |
| 5 | net9 keeps a bounds check per iteration in both SPSC batch loops (`cmp r11d,r10d; jae CORINFO_HELP_RNGCHKFAIL`, `cmp r9d,esi; jae`). net10 removes it by loop cloning. net9 is the gated TFM. | Buffers/SpscRing.cs:178, :121 | measured (S1.5 disasm) | 64 per Batch32 RT (net9 only) | same 244 cyc RT bound | `items = items[..n]`, `dest = dest[..n]`, loop to `.Length`; not needed if #3 lands |
