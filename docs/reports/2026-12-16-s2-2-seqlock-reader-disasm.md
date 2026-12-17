---
type: report
status: approved
solution: Prim
---

# S2.2 proof: `SeqLock` reader has no full fence; SeqLock and FixedString budgets

WriteRound after AggressiveInlining: PENDING

The `WriteRound` rows below were measured before `[MethodImpl(AggressiveInlining)]` was added to `BeginWrite` and `EndWrite`. The controller owns the re-run (both TFMs). The reader code is unchanged by that edit, so the other rows stand.

Run: BDN 0.15.8, i7-12700, Windows 11 10.0.26300, commit `227dfe1` (`git_dirty: true` in bench history). `net9.0` ran on 2026-12-16, `net10.0` on 2026-12-17.
Job for budget rows: 3 launches x 30 iterations. Launch CI: each launch mean is one sample, 95 %, t(0.975, df=2) = 4.303 (see [bench methodology](../bench-methodology.md)).

## Gates

| Gate | `net9.0` | `net10.0` |
|---|---|---|
| `PrimRead` mean <= 2 ns | 0.4398 ns PASS | 0.4531 ns PASS |
| `Length16` <= 3 ns, every `Chars` | max mean 1.6010 ns, max CI upper 1.7504 ns PASS | max mean 1.7887 ns, max CI upper 2.0310 ns PASS |
| Allocated, every 3x30 row = 0 B | 0 B PASS | 0 B PASS |
| Fence count, Prim probe = 0 | 0 PASS | 0 PASS |
| Fence count, looped `PrimRead` = 0 | 0 PASS | 0 PASS |
| Fence count, Wave probe >= 2 (positive control) | 2 PASS | 2 PASS |

Grep command: `grep -cE 'lock or +dword|mfence' <asm file>`. The wider pattern `lock +[a-z]+|mfence|xchg +.*\[` gives the same counts.
Stress (`Category=Stress&FullyQualifiedName~SeqLock`, Release): 2 of 2 passed per TFM.

## Results

| TFM | bench | method | mean (ns) | launch CI (ns) | allocated | verdict |
|---|---|---|---|---|---|---|
| `net9.0` | `SeqLockBench` | `PlainRead` | 0.4166 | [0.4000, 0.4328] | 0 B | record |
| `net9.0` | `SeqLockBench` | `PrimRead` | 0.4398 | [0.4284, 0.4509] | 0 B | PASS |
| `net9.0` | `SeqLockBench` | `WaveRead` | 9.3633 | [9.1478, 9.5769] | 0 B | record |
| `net9.0` | `SeqLockBench` | `WriteRound` | 12.7563 | [12.4953, 13.0187] | 0 B | record |
| `net9.0` | `FixedStringBench` | `Length16 (Chars=0)` | 1.6010 | [1.4512, 1.7504] | 0 B | PASS |
| `net9.0` | `FixedStringBench` | `Length32 (Chars=0)` | 1.5878 | [1.5666, 1.6085] | 0 B | record |
| `net9.0` | `FixedStringBench` | `Equals16 (Chars=0)` | 0.9691 | [0.9392, 1.0004] | 0 B | record |
| `net9.0` | `FixedStringBench` | `Length16 (Chars=8)` | 1.5514 | [1.5028, 1.5989] | 0 B | PASS |
| `net9.0` | `FixedStringBench` | `Length32 (Chars=8)` | 1.4871 | [1.4801, 1.4940] | 0 B | record |
| `net9.0` | `FixedStringBench` | `Equals16 (Chars=8)` | 0.9338 | [0.8600, 1.0070] | 0 B | record |
| `net9.0` | `FixedStringBench` | `Length16 (Chars=16)` | 1.4320 | [1.4229, 1.4412] | 0 B | PASS |
| `net9.0` | `FixedStringBench` | `Length32 (Chars=16)` | 1.9307 | [1.9064, 1.9555] | 0 B | record |
| `net9.0` | `FixedStringBench` | `Equals16 (Chars=16)` | 0.9150 | [0.8525, 0.9789] | 0 B | record |
| `net10.0` | `SeqLockBench` | `PlainRead` | 0.4234 | [0.4028, 0.4438] | 0 B | record |
| `net10.0` | `SeqLockBench` | `PrimRead` | 0.4531 | [0.4423, 0.4639] | 0 B | PASS |
| `net10.0` | `SeqLockBench` | `WaveRead` | 9.6575 | [9.3306, 9.9843] | 0 B | record |
| `net10.0` | `SeqLockBench` | `WriteRound` | 13.3214 | [12.8866, 13.7549] | 0 B | record |
| `net10.0` | `FixedStringBench` | `Length16 (Chars=0)` | 1.7715 | [1.5921, 1.9474] | 0 B | PASS |
| `net10.0` | `FixedStringBench` | `Length32 (Chars=0)` | 1.7724 | [1.6964, 1.8463] | 0 B | record |
| `net10.0` | `FixedStringBench` | `Equals16 (Chars=0)` | 1.0110 | [0.6698, 1.3449] | 0 B | record |
| `net10.0` | `FixedStringBench` | `Length16 (Chars=8)` | 1.7887 | [1.5414, 2.0310] | 0 B | PASS |
| `net10.0` | `FixedStringBench` | `Length32 (Chars=8)` | 1.6999 | [1.6036, 1.7968] | 0 B | record |
| `net10.0` | `FixedStringBench` | `Equals16 (Chars=8)` | 0.9188 | [0.7521, 1.0838] | 0 B | record |
| `net10.0` | `FixedStringBench` | `Length16 (Chars=16)` | 1.5362 | [1.4802, 1.5919] | 0 B | PASS |
| `net10.0` | `FixedStringBench` | `Length32 (Chars=16)` | 2.0154 | [1.7444, 2.2744] | 0 B | record |
| `net10.0` | `FixedStringBench` | `Equals16 (Chars=16)` | 0.9978 | [0.9432, 1.0524] | 0 B | record |

Disassembly probe timings (single `DefaultJob` launch, record only, no budget):

| TFM | probe | mean | code size |
|---|---|---|---|
| `net9.0` | `PrimSeqLockReadDisasm.Read` | 0.0196 ns | 61 B |
| `net9.0` | `WaveSeqLockReadDisasm.Read` | 7.715 ns | 76 B |
| `net9.0` | `SeqLockBench.PrimRead` (`--disasm`) | 0.4307 ns | 84 B |
| `net10.0` | `PrimSeqLockReadDisasm.Read` | 0.6126 ns | 79 B |
| `net10.0` | `WaveSeqLockReadDisasm.Read` | 11.59 ns | 89 B |
| `net10.0` | `SeqLockBench.PrimRead` (`--disasm`) | 0.7594 ns | 107 B |

The sub-ns `PrimSeqLockReadDisasm.Read` mean on `net9.0` is below what a single un-looped invoke can resolve. Use the x1024 `PrimRead` rows for timing.

## Load order

| TFM | Listing | Data loads `[rbx+8]`, `[rbx+10]` between the two `_sequence` loads | Verdict |
|---|---|---|---|
| `net9.0` | `PrimSeqLockReadDisasm.Read` | yes: `mov rax,[rsi+40]`, two loads, `cmp [rbx+58],rax` (same address) | PASS |
| `net10.0` | `PrimSeqLockReadDisasm.Read` | yes: `mov rbp,[rdi+40]`, two loads, `cmp [rsi+40],rbp` | PASS |
| `net9.0` | `SeqLockBench.PrimRead` (looped) | yes, and both loads stay inside the 1024-iteration loop | PASS |
| `net10.0` | `SeqLockBench.PrimRead` (looped) | yes, and both loads stay inside the 1024-iteration loop | PASS |

The write-in-progress path reloads `_sequence` before it returns to the data loads on both TFMs.

## Bench history: probe rows are gating baselines

`bench-history.json` has no `methodology` block, so every ingested row is gated. `PrimSeqLockReadDisasm.Read`, `WaveSeqLockReadDisasm.Read` and `SeqLockBench.WaveRead` are all in `gate_candidates` and in runs marked `baseline: true`, for both environments. The two `*Disasm` rows come from a single launch and will flap under a 5 % drift gate. Excluding them needs the `docs/bench-methodology.md` machine block, deferred to leaf S2.6.

## Scope

x64 only. ARM64 was not disassembled and relies on the `Volatile.ReadBarrier` / `Thread.MemoryBarrier` and `Volatile` acquire contracts (not verified). The stress tests ran on an x64 TSO host. On `net9.0` x64 the plain-load order relies on current RyuJIT behaviour and is verified only for the listings below.

## `net9.0`: Prim `Read`

Runtime: .NET 9.0.19 (9.0.19, 9.0.1926.36724), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Sync.PrimSeqLockReadDisasm.Read()
;             sequence = _lock.BeginRead();
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             first = _first;
;             ^^^^^^^^^^^^^^^
;             second = _second;
;             ^^^^^^^^^^^^^^^^^
;         while (!_lock.TryEndRead(sequence));
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return first + second;
;         ^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       cmp       [rbx],bl
M00_L00:
       lea       rsi,[rbx+18]
M00_L01:
       mov       rax,[rsi+40]
       test      al,1
       jne       short M00_L02
       mov       rcx,[rbx+8]
       mov       rdx,[rbx+10]
       cmp       [rbx+58],rax
       jne       short M00_L00
       lea       rax,[rcx+rdx]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L02:
       mov       ecx,4
       call      qword ptr [7FF8B5334E10]
       jmp       short M00_L01
; Total bytes of code 61
```

## `net9.0`: Wave `Read` (positive control)

Runtime: .NET 9.0.19 (9.0.19, 9.0.1926.36724), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Sync.WaveSeqLockReadDisasm.Read()
;             sequence = _lock.BeginRead();
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             first = _first;
;             ^^^^^^^^^^^^^^^
;             second = _second;
;             ^^^^^^^^^^^^^^^^^
;         while (!_lock.TryEndRead(sequence));
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return first + second;
;         ^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       cmp       [rbx],bl
M00_L00:
       lea       rsi,[rbx+18]
       mov       rdi,rsi
M00_L01:
       mov       rax,[rdi+40]
       test      al,1
       jne       short M00_L02
       lock or   dword ptr [rsp],0
       mov       rcx,[rbx+8]
       mov       rdx,[rbx+10]
       lock or   dword ptr [rsp],0
       cmp       [rsi+40],rax
       jne       short M00_L00
       lea       rax,[rcx+rdx]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L02:
       mov       ecx,4
       call      qword ptr [7FF8B5364D38]
       jmp       short M00_L01
; Total bytes of code 76
```

## `net9.0`: looped `SeqLockBench.PrimRead`

Runtime: .NET 9.0.19 (9.0.19, 9.0.1926.36724), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Sync.SeqLockBench.PrimRead()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       xor       esi,esi
       xor       edi,edi
M00_L00:
       cmp       [rbx],bl
       lea       rbp,[rbx+18]
M00_L01:
       mov       rax,[rbp+40]
       test      al,1
       jne       short M00_L02
       mov       rcx,[rbx+8]
       mov       rdx,[rbx+10]
       cmp       [rbx+58],rax
       jne       short M00_L00
       add       rsi,rcx
       add       rsi,rdx
       inc       edi
       cmp       edi,400
       jl        short M00_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L02:
       mov       ecx,4
       call      qword ptr [7FF8B5344CF0]
       jmp       short M00_L01
; Total bytes of code 84
```

## `net10.0`: Prim `Read`

Runtime: .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Sync.PrimSeqLockReadDisasm.Read()
;             sequence = _lock.BeginRead();
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             first = _first;
;             ^^^^^^^^^^^^^^^
;             second = _second;
;             ^^^^^^^^^^^^^^^^^
;         while (!_lock.TryEndRead(sequence));
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return first + second;
;         ^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       cmp       [rbx],bl
M00_L00:
       lea       rsi,[rbx+18]
       mov       rdi,rsi
       mov       rbp,[rdi+40]
       test      bpl,1
       jne       short M00_L02
M00_L01:
       mov       rax,[rbx+8]
       mov       rcx,[rbx+10]
       cmp       [rsi+40],rbp
       jne       short M00_L00
       add       rax,rcx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L02:
       mov       ecx,4
       call      qword ptr [7FF8B7235E30]
       mov       rbp,[rdi+40]
       test      bpl,1
       jne       short M00_L02
       jmp       short M00_L01
; Total bytes of code 79
```

## `net10.0`: Wave `Read` (positive control)

Runtime: .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Sync.WaveSeqLockReadDisasm.Read()
;             sequence = _lock.BeginRead();
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             first = _first;
;             ^^^^^^^^^^^^^^^
;             second = _second;
;             ^^^^^^^^^^^^^^^^^
;         while (!_lock.TryEndRead(sequence));
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return first + second;
;         ^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       cmp       [rbx],bl
M00_L00:
       lea       rsi,[rbx+18]
       mov       rdi,rsi
       mov       rbp,[rdi+40]
       test      bpl,1
       jne       short M00_L02
M00_L01:
       lock or   dword ptr [rsp],0
       mov       rax,[rbx+8]
       mov       rcx,[rbx+10]
       lock or   dword ptr [rsp],0
       cmp       [rsi+40],rbp
       jne       short M00_L00
       add       rax,rcx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L02:
       mov       ecx,4
       call      qword ptr [7FF8B71F5F20]
       mov       rbp,[rdi+40]
       test      bpl,1
       je        short M00_L01
       jmp       short M00_L02
; Total bytes of code 89
```

## `net10.0`: looped `SeqLockBench.PrimRead`

Runtime: .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Sync.SeqLockBench.PrimRead()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       xor       esi,esi
       xor       edi,edi
M00_L00:
       cmp       [rbx],bl
       lea       rbp,[rbx+18]
       mov       r14,rbp
       mov       r15,[r14+40]
       test      r15b,1
       jne       short M00_L02
M00_L01:
       mov       rax,[rbx+8]
       mov       rcx,[rbx+10]
       cmp       [rbp+40],r15
       jne       short M00_L00
       add       rsi,rax
       add       rsi,rcx
       inc       edi
       cmp       edi,400
       jl        short M00_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       ecx,4
       call      qword ptr [7FF8B7225DA0]
       mov       r15,[r14+40]
       test      r15b,1
       jne       short M00_L02
       jmp       short M00_L01
; Total bytes of code 107
```
