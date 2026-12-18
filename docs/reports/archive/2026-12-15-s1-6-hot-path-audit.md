---
type: report
status: approved
solution: Prim
---

# Hot-Path Audit — src/Prim (Time, Threading, Buffers)

_2026-12-15 · mode: full + static (measured rows cite BDN and disasm) · range: `develop` at `1624ea6` · baseline: BDN 0.15.8 `docs/reports/bench-history/bench-history.md` (HfClockBench `22c06c4`; SpscRingBench, MpscRingBench, Prim/RelaySpscBatchDisasm `61fc658`; env `596650fb` = net9.0.19, `611b0e15` = net10.0.13) + `docs/reports/2026-12-15-s1-5-trypublishbatch-disasm.md`_

This report extends the Time + Threading pass (PASS, block 0 · warn 0 · info 19) to Buffers. Rows 1-19 are that pass, re-rendered in this layout. Cost rows cite `resource-cost-mapping/references/cost-model-x64.md` §1 (RCM). Hot-path proof and tiers come from the cost map of the same date (`2026-12-15-s1-6-resource-cost-map.md` + `2026-12-15-resource-cost-map-prim.json`, same directory).

## Hot-path justification
| file:line | symbol | frequency | evidence |
|---|---|---|---|
| Time/HfClock.cs:25 | `HfClock.NowTicks` | scenario 1e5/s, HOT@1e5 (library mode, rate unknown) | cost map §1; spec § 5.5 budget row |
| Time/HfClock.cs:37 | `HfClock.UtcNanos` → `UtcAnchor.ReadUtcNanos` (UtcAnchor.cs:64) | scenario 1e5/s, HOT@1e5 | cost map §1; spec budget row |
| Buffers/SpscRing.cs:73 | `SpscRing` publish/consume, single and batch (L89, L108, L162) | scenario 1e5/s, HOT@1e5 | cost map §1; spec budget row (parity with Relay) |
| Buffers/MpscRing.cs:95 | `MpscRing` publish/consume, single and batch (L130, L158, L181) | scenario 1e5/s, HOT@1e5 to ULTRA-HOT@1e5 (batch) | cost map §1; spec budget row |
| Threading/SpinWaiter.cs:31 | `SpinWaiter.Wait` | idle-bound (RCM §3 spin loops) | cost map §3 |
| Time/UtcAnchor.cs:116 | `UtcAnchor.Resync` | 2/s (literal 500 ms, ResyncPolicy.cs:19): cold | cost map §1 |

## Findings
| # | dim | sev | file:line | finding | evidence | cost | fix / status |
|---|---|---|---|---|---|---|---|
| 1 | G23 | info | Time/UtcAnchor.cs:131 | `DateTime.UtcNow` ×5 per resync; no hot read calls it; fires Gate 1 WARN `\bDateTime\.UtcNow\b` | derived | resync thread 2/s (RCM §3 maintenance-thread row) | sanctioned (invariant A3 sole site); add a trailing marker on the same line: `long utc = DateTime.UtcNow.Ticks; // [cold-path]`. The hook skips an added line when `'// [cold-path]' in content` (pre-push-banned-api.py:588) on raw `git diff -U0` lines (`cs_added_lines` L416, comments not stripped); a marker on the line above is a trivial comment line and silences nothing. No header marker: it makes `effective_scope` return None and hides `ReadUtcNanos`/`Project` from the scan. The A3 source scan strips `//` and is unaffected |
| 2 | G23 | info | Time/UtcAnchor.cs:45 | `Thread.Sleep(s_intervalMs)` in the resync lambda fires Gate 1 WARN `\bThread\.Sleep\b` | derived | kernel wait 2/s, off the hot path | sanctioned; add a trailing marker on the same line: `Thread.Sleep(s_intervalMs); // [cold-path]` (same mechanics as row 1; L45 + L131 drop the file from `files_with_warn`, so Gate 2 stops escalating while structural lines stay scanned) |
| 3 | E20 | info | Time/UtcAnchor.cs:30 | explicit cctor: type not beforefieldinit; tier-0 code and callers JIT'd before the first `UtcNanos` read keep a class-init check; NativeAOT cannot preinit | assumed | — | keep (cctor seals policy) and the documented composition-root warm read; prove with `DisassemblyDiagnoser` (R7) |
| 4 | C9 | info | Time/UtcAnchor.cs:41 | `new Thread` + static lambda delegate: 1 alloc each, no closure, once | derived | `Alloc Gen0` 20 ×2, once | sanctioned |
| 5 | F21 | info | Time/UtcAnchor.cs:141 | `lock` per resync; readers never take it | derived | 60 cyc/resync (RCM `lock` uncontended) | sanctioned |
| 6 | F21 | info | Time/UtcAnchor.cs:64 | seqlock read: acquire order v1 → data → v2, timer read inside the window; writer odd `Volatile.Write`, `MemoryBarrier` (L145), plain stores, even release. No alloc, LINQ, lock, boxing, delegate, async, `Interlocked` | derived | 6 cyc (RCM `SeqLock` read) | clean |
| 7 | F21 | info | Time/UtcAnchor.cs:75 | `Thread.SpinWait(1)` retry while odd; a writer preempted in the odd window makes readers spin up to a quantum (documented) | assumed | — | accept; optional resync thread `AboveNormal` |
| 8 | E19 | info | Time/UtcAnchor.cs:63 | `AggressiveInlining` on a loop body from a precise-init type: inlining not proven | assumed | — | `DisassemblyDiagnoser` on `HfClock.UtcNanos` |
| 9 | A1 | info | Time/UtcAnchor.cs:82 | `Project`: sub + `Math.Max` + `TicksToNanos` + add, unchecked; long ns wraps after 292 y | derived | 5 cyc (RCM ALU 1 ×5) | clean |
| 10 | H27 | info | Time/HfClock.cs:25 | `NowTicks` ratio vs `Stopwatch.GetTimestamp`: 12.32/12.05 = 1.022 (net10), 12.16/12.52 = 0.971 (net9); budget 1.05; 0 B/op | measured | 12.16 ns net9 | clean |
| 11 | H27 | info | Time/HfClock.cs:37 | `UtcNanos` − `NowTicks` = +1.56 ns (net9), +1.75 ns (net10) vs budget 2 ns; margin 0.25 ns sits below StdDev 0.27-0.35 ns | measured | 13.72 ns net9 | add no work to `ReadUtcNanos`; watch the 5% drift gate |
| 12 | A2 | info | Time/HfClock.cs:62 | `HfClock` is beforefieldinit; `s_is100Ns`/`s_is1Ns` fold at tier-1 to branch-free `*100` or identity; tier-0 keeps 2 predicted branches | derived | 1 cyc tier-1 (RCM ALU) | clean |
| 13 | A1 | info | Time/HfClock.cs:69 | generic `TicksToNanos(ticks, frequency)`: 3 integer divides; tier-1 may lower a constant divisor to mul-shift | assumed | 60 cyc (RCM Integer divide 20 ×3), non-10 MHz/1 GHz hosts only | none (rare hosts) |
| 14 | E19 | info | Time/ManualClock.cs:20 | `NowTicks`/`UtcNanos` (L23): one `Volatile.Read`, 0 alloc; via `IClock` (2 impls) | derived | 4 cyc GDV / 8 cyc vtable + 5 (RCM) | clean |
| 15 | D17 | info | Time/ManualClock.cs:32 | `Advance`: `checked` add → add + `jo`; the two `Volatile.Write` (L34-35) are a non-atomic pair | derived | 1 cyc predicted (RCM ALU) | none; single-writer test clock |
| 16 | A1 | info | Threading/SpinWaiter.cs:35 | BusySpin `Thread.SpinWait(1)` is a runtime call to a normalized pause, not an inline `pause`; idle-bound by design | assumed | — | sanctioned; bench wake latency only if a budget is set |
| 17 | G23 | info | Threading/SpinWaiter.cs:40 | SpinThenYield: `(++_count & 255)` → 1 mispredict per 256 waits; `Thread.Yield` syscall 1/256 by design; `int` wrap unchecked (no `CheckForOverflowUnderflow`) | derived | 15 cyc per 256 waits (RCM Branch mispredict) | sanctioned |
| 18 | F22 | info | Threading/ThreadAffinity.cs:22 | `TryPin`: P/Invoke + `catch (Exception)`, once per thread start; no Gate 1 pattern in the file | derived | 50 cyc + kernel (RCM P/Invoke marshaling) | sanctioned |
| 19 | F21 | info | Time/PolicyGate.cs:13 | `lock` at `TryConfigure` and `Seal` (L25) only | derived | 60 cyc, once (RCM) | sanctioned |
| 20 | A1 | warn | Buffers/SpscRing.cs:178 | `TryPublishBatch` loop reloads `_basePtr` (`mov rbx,[rdx+8]`) and `_mask` (`movsxd rdi,dword ptr [rdx+18]`) every iteration; same in `TryConsumeBatch` L121 (`[r11+8]`, `[r11+18]`). Both TFMs; the Relay control has it too. Cause: both fields are non-readonly and a store through `T*` may alias them | measured (S1.5 disasm) | 9 cyc/iter, 560 cyc per Batch32 round trip (RCM L1 4 ×2 + ALU 1) | hoist `T* basePtr = _basePtr; long mask = _mask;` before each loop; BDN A/B before claiming ns |
| 21 | A4 | warn | Buffers/SpscRing.cs:178 | net9 keeps a bounds check per iteration in both batch loops (`cmp r11d,r10d; jae CORINFO_HELP_RNGCHKFAIL`; L121 `cmp r9d,esi; jae`); net10 removes it by loop cloning. net9 is the gated TFM | measured (S1.5 disasm) | 1 cyc/iter, 64 cyc per Batch32 round trip (RCM ALU) | `items = items[..n]` / `dest = dest[..n]`, loop to `.Length`; or contiguous-segment `CopyTo` (cost map Findings #3) |
| 22 | E20 | warn | Buffers/MpscRing.cs:84 | `_stride` is a `readonly` instance field, so `PublishedAt`/`ValueAt` (L88) load `_basePtr`, `_mask`, `_stride` and `imul` at run time, although `64 + ((sizeof(T)+3)&~3)` is a JIT constant per `T`. The slot address is computed 2× per publish (L114-115, L149-150) and 4× per consume (L162-171, L188-191) | derived; reload after each store assumed from the SPSC disasm rule | 18 cyc per address; 81 cyc per single round trip, 3216 cyc per Batch32 round trip (RCM L1 4 ×3 + ALU) | compute stride from `sizeof(T)` at the use site (128 → `shl 7`), hoist `_basePtr`/`_mask`, one slot base per slot; verify with `DisassemblyDiagnoser` |
| 23 | A1 | info | Buffers/MpscRing.cs:169 | `Unsafe.InitBlockUnaligned` zeroes the payload on every consume (also L190). The flag protocol does not need it. `MpscRing_TryConsume_ZeroesSlotForReuse` (MpscRingTests.cs:160) asserts reuse correctness, not zero bytes. Relay parity | derived | 2 cyc/slot for `Entry64` (RCM Store 1 ×2), scales with sizeof(T)/32 | owner decision: drop it (rename the test) or keep it for Relay parity |
| 24 | F21 | info | Buffers/MpscRing.cs:112 | `TryPublish` CAS loop shape is correct: `Volatile.Read` of `_claimedTail` and `_headCache`, full check, one CAS per success, value write then flag release after the CAS; 64-bit monotonic tail (no ABA). No backoff; a lost CAS re-reads `_claimedTail` instead of reusing the CAS return | derived | 25 cyc uncontended, 200 ± per contended retry (RCM `Interlocked`) | clean; optional: seed the retry from the CAS return (saves 1 L1 load per retry) |
| 25 | F21 | info | Buffers/MpscRing.cs:146 | `TryPublishBatch` range claim: an over-count from a `_headCache` newer than `claimed` fails the CAS (comment L136); `k = min(free, len)`; per-slot flag release (L150); head-of-line stall documented (L126) | derived | 1 CAS per batch | clean |
| 26 | F21 | info | Buffers/MpscRing.cs:162 | consumer order: flag acquire → value read → zero → flag release 0 (L170) → head release (L171); a producer reaches the slot next lap only through the `_head` → `_headCache` release/acquire chain | derived | 2 `Volatile.Write` (RCM 1 each) | clean |
| 27 | F21 | info | Buffers/SpscRing.cs:83 | SPSC release/acquire: `Volatile.Write` of tail (L83, L180) and head (L98, L123) is a plain `mov` on x64; no `lock or`/`mfence` in `PublishBatch32` (0 vs 1 in the Relay control, both TFMs); `_cachedHead`/`_cachedTail` are single-owner plain fields | measured (S1.5 disasm) | 1 cyc per release (RCM Volatile) | clean (R7 proof holds); ARM64 not disassembled |
| 28 | B6 | info | Buffers/PaddedLong.cs:6 | `PaddedLong` 128 B, `Value` at 64. SPSC offsets from disasm: `_head.Value` 0x68, `_cachedTail` 0xE8, `_tail` 0x168, `_cachedHead` 0x1E8; header fields at 0x8-0x1C. Any two `Value`s are 128 B apart, so they never share a 128 B adjacent-line pair | measured (S1.5 disasm offsets) | — | clean |
| 29 | B6 | info | Buffers/MpscRing.cs:74 | stride `64 + sizeof(T)` rounded to 4: when `sizeof(T) % 64 != 0` (e.g. `long`, stride 72), the payload of slot i shares a line with the flag of slot i+1 (documented in remarks L16) | derived | 1 cross-core line transfer per conflicting pair (RCM Load L3 40, ±) | accept for 0.1; document a 64-multiple `T` as the fast case |
| 30 | B5 | info | Buffers/MpscRing.cs:74 | `Entry64` stride 128: flag line + payload line, so 2 lines per item on each side and 2× the SPSC footprint (cap 65536 → 8 MB) | derived | — | none |
| 31 | C9 | info | Buffers/MpscRing.cs:95 | Buffers hot members: no allocation, LINQ, `lock`, boxing, delegate or `async`; `throw new` only in ctors (SpscRing.cs:60, MpscRing.cs:70) and `NativeBuffer.AllocZeroedAligned` (NativeBuffer.cs:30, :32), all cold. BDN `Alloc B/op` 0 on every ring row | measured | 0 B/op | clean |
| 32 | A1 | info | Buffers/SpscRing.cs:64 | `checked` only in the ctors (also MpscRing.cs:75): the byte count overflows only in a 32-bit process; hot counters are unchecked `long` (wrap after 2^63 ops, 292 y at 1e9/s) | derived | 1 cyc, once | clean |
| 33 | G23 | info | Buffers/NativeBuffer.cs:34 | invariant A4 holds: the 4 `NativeMemory.*` sites in `src/Prim` are NativeBuffer.cs:34, :35, :45, :50; one byte-count argument per allocation | derived (grep) | `NativeMemory.Alloc` 60 cyc per ring (RCM) | clean |
| 34 | G23 | info | Buffers/NativeBuffer.cs:58 | `PreFaultAndLock` touch loop is redundant for faulting: `AllocZeroedAligned` already writes every page through `NativeMemory.Clear` (L35). `VirtualLock` (L64) is the remaining effect; Linux gets no `mlock` | derived | 1 L1 load per 4 KiB page, cold | none for 0.1; note it when unlock-on-free lands (0.2) |
| 35 | B5 | info | Buffers/SpscRing.cs:37 | `Count` (also MpscRing.cs:44) reads 2 lines owned by other cores when called off the producer/consumer threads | derived | 11 cyc in L1; cross-core line 40 ± (RCM Load L3) | none (documented approximate) |
| 36 | E19 | info | Buffers/MpscRing.cs:94 | `AggressiveInlining` on the CAS loop and the batch bodies: inlining is not disasm-proven for MPSC (the S1.5 disasm covers SPSC only) | assumed | — | add an MPSC `DisassemblyDiagnoser` probe (also proves row 22) |
| 37 | H27 | info | Buffers/MpscRing.cs:95 | net9 parity gate: worst Prim/Relay ratio is 1.035 (`TryPublish_Full` cap 65536, 0.3975/0.3839 ns, raw means); every other ring row ≤ 1.029; gate PASS ≤ 5% | measured | 0.40 ns | clean |
| 38 | H27 | info | Buffers/SpscRing.cs:73 | net10 baseline (record only): `RoundTrip` cap 65536 is 1.2560 vs Relay 1.1536 ns (+8.9%) | measured | 1.26 ns | record; never compare across TFMs |
| 39 | H27 | info | Buffers/MpscRing.cs:130 | net10 `PrimOnly_RoundTrip_Batch32` is non-monotonic: 173.39 / 112.21 / 134.68 ns (cap 64/1024/65536); net9 rises 82.47 → 131.04. Cause assumed (alignment or 4K aliasing) | measured | 173.39 ns | re-run before keeping it as the net10 baseline |
| 40 | H27 | info | Buffers/SpscRing.cs:162 | disasm probe net9: Prim 54.00 ns vs Relay 49.81 ns (+8.4%) despite the removed fence; the parity row `RoundTrip_Batch32` cap 1024 net9 is Prim 49.85 vs Relay 56.18 ns (−11.3%). The probes are not the gate | measured | 54.00 ns | none |
| 41 | H26 | info | tests/Prim.Tests/Buffers/RingStressTests.cs:16 | ring stress tests are `Category=Stress` (manual, outside the commit gate) and ran on an x64 TSO host, so they cannot detect a missing ARM64 release | derived | — | ARM64 run before any ARM64 consumer |
| 42 | G23 | info | Buffers/MpscRing.cs:112 | Gate 1 over Buffers: 0 hits for the 5 C# warn rules (`DateTime.UtcNow`, `DateTimeOffset`, `Thread.Sleep`, `Encoding.GetString`, `new …Stream(`) and the block rule (`DateTime.Now`). Structural signals present (`AggressiveInlining`, `StructLayout(Explicit)`, `FieldOffset`, `Volatile`, `Interlocked.CompareExchange`, `NativeMemory.AlignedAlloc`); Gate 2 needs structural AND warn in one file (pre-push-banned-api.py:641), so Buffers never escalates | derived | — | no marker needed in Buffers |
| 43 | F21 | info | Buffers/MpscRing.cs:107 | `_headCache` write side: every refresh stores to the shared line (also L141), including refreshes that then return false/0, so N producers retrying on a full ring write it on every attempt and read the consumer's `_head` line too. The store is non-monotonic: a producer holding an older `hc` can overwrite a newer one (benign under-count, extra refreshes). The batch trigger `free < items.Length` (L138) refreshes more often than the single-item full test | derived | contention only: 1 cross-core line per refresh (RCM Load L3 40 ±) | optional: store only when `hc` exceeds the cached value |

## Skipped groups
- No group skipped (full mode). Dimensions skipped inside groups:
  - A3 SIMD: the JIT already emits `vmovdqu` ymm copies (disasm).
  - B7, B8: there is no hash or pointer-chasing access.
  - C10, C12: there are no pools and no managed hot allocations.
  - D13, D18: payload goes through `in T`/`out T`, with no defensive copies.
  - D15, D16: there is no async and no strings.
  - H24, H25: the unit suites exist per area (`tests/Prim.Tests/{Time,Threading,Buffers}`); their contents were not re-audited.

## Verdict
PASS — block 0 · warn 3 · info 40
