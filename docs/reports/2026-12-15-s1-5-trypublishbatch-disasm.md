---
type: report
status: approved
solution: Prim
---

# S1.5 R7 proof: `SpscRing.TryPublishBatch` has no full fence

Rule R7 says batch-publish fence removal needs `DisassemblyDiagnoser` proof. This report holds that proof for both TFMs.

Scope: x64 only; ARM64 was not disassembled and relies on the Volatile.Write release / Volatile.Read acquire contract of .NET (stlr/ldar expected, not verified). The stress tests ran on an x64 TSO host and cannot detect a missing hardware release.

Two probes run the same body, `PublishBatch32` = `TryPublishBatch` of 32 `Entry64` items, then `TryConsumeBatch`, on a ring of capacity 1024:
- `PrimSpscBatchDisasm` runs it on `Prim.Buffers.SpscRing<Entry64>`.
- `RelaySpscBatchDisasm` runs it on the frozen Relay v1.2.0 copy (`benchmarks/Prim.Benchmarks/Baselines/RelaySpscRingBuffer.cs`), which keeps `Thread.MemoryBarrier()`. It is the positive control.

Both use `[DisassemblyDiagnoser(maxDepth: 2, printSource: true)]`. Run: BDN 0.15.8, i7-12700, Windows 11 10.0.26300, High performance power plan, commit `61fc658`.

## Grep counts

Command: `grep -cE 'lock or +dword|mfence' <file>`. The pattern matches instruction syntax only.

| TFM | Runtime | Prim probe | Relay probe (control) | Verdict |
|---|---|---|---|---|
| `net9.0` | .NET 9.0.19 (9.0.19, 9.0.1926.36724), X64 RyuJIT x86-64-v3 (Job: DefaultJob) | 0 | 1 | PASS |
| `net10.0` | .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3 (Job: DefaultJob) | 0 | 1 | PASS |

`TryPublishBatch` is inlined into `PublishBatch32` on both TFMs: the slot copy loop (`vmovdqu` pairs, `shl …,6` = 64 B stride) appears in the method body.
- Relay publishes the tail with `lock or dword ptr [rsp],0` (its `Thread.MemoryBarrier()`), then a plain `mov`.
- Prim publishes the tail with a plain `mov` only. On x64, `Volatile.Write` needs no fence: TSO keeps store-store order.

## Timing of the probes

| TFM | Prim mean | Prim code size | Relay mean | Relay code size |
|---|---|---|---|---|
| `net9.0` | 54.00 ns | 426 B | 49.81 ns | 431 B |
| `net10.0` | 36.48 ns | 570 B | 54.01 ns | 570 B |

These are disasm probes, not the parity gate. The parity rows are `RoundTrip_Batch32` in `SpscRingBench`; see [bench history](bench-history/bench-history.md).

## `net9.0`: Prim `PublishBatch32`

#### .NET 9.0.19 (9.0.19, 9.0.1926.36724), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Buffers.PrimSpscBatchDisasm.PublishBatch32()
;         _ring.TryPublishBatch(_batch);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return _ring.TryConsumeBatch(_scratch);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rdx,[rcx+8]
       mov       rax,[rcx+10]
       test      rax,rax
       je        near ptr M00_L11
       lea       r8,[rax+10]
       mov       r10d,[rax+8]
M00_L00:
       cmp       [rdx],dl
       test      r10d,r10d
       je        near ptr M00_L04
       mov       r9,[rdx+168]
       movsxd    rax,dword ptr [rdx+1C]
       mov       r11,r9
       sub       r11,rax
       mov       eax,r10d
       lea       rax,[r11+rax-1]
       cmp       [rdx+1E8],rax
       jle       near ptr M00_L10
M00_L01:
       mov       rax,[rdx+1E8]
       sub       rax,r11
       mov       r11d,r10d
       cmp       rax,r11
       cmovg     rax,r11
       xor       r11d,r11d
       test      eax,eax
       jle       short M00_L03
M00_L02:
       mov       rbx,[rdx+8]
       movsxd    rsi,r11d
       add       rsi,r9
       movsxd    rdi,dword ptr [rdx+18]
       and       rsi,rdi
       shl       rsi,6
       cmp       r11d,r10d
       jae       near ptr M00_L14
       mov       rdi,r11
       shl       rdi,6
       vmovdqu   ymm0,ymmword ptr [r8+rdi]
       vmovdqu   ymmword ptr [rbx+rsi],ymm0
       vmovdqu   ymm0,ymmword ptr [r8+rdi+20]
       vmovdqu   ymmword ptr [rbx+rsi+20],ymm0
       inc       r11d
       cmp       r11d,eax
       jl        short M00_L02
M00_L03:
       cdqe
       add       rax,r9
       mov       [rdx+168],rax
M00_L04:
       mov       r11,[rcx+8]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L12
       lea       rbx,[rax+10]
       mov       esi,[rax+8]
M00_L05:
       mov       rax,[r11+68]
       cmp       rax,[r11+0E8]
       jl        short M00_L06
       mov       rdx,[r11+168]
       mov       [r11+0E8],rdx
       cmp       rax,rdx
       jge       near ptr M00_L13
M00_L06:
       mov       r8,[r11+0E8]
       sub       r8,rax
       mov       r10d,esi
       cmp       r8,r10
       cmovg     r8,r10
       xor       r9d,r9d
       test      r8d,r8d
       jle       short M00_L08
M00_L07:
       cmp       r9d,esi
       jae       near ptr M00_L14
       mov       rcx,r9
       shl       rcx,6
       mov       rdx,[r11+8]
       movsxd    r10,r9d
       add       r10,rax
       movsxd    rdi,dword ptr [r11+18]
       and       r10,rdi
       shl       r10,6
       vmovdqu   ymm0,ymmword ptr [rdx+r10]
       vmovdqu   ymmword ptr [rbx+rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+r10+20]
       vmovdqu   ymmword ptr [rbx+rcx+20],ymm0
       inc       r9d
       cmp       r9d,r8d
       jl        short M00_L07
M00_L08:
       movsxd    rcx,r8d
       add       rax,rcx
       mov       [r11+68],rax
M00_L09:
       mov       eax,r8d
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L10:
       mov       rax,[rdx+68]
       mov       [rdx+1E8],rax
       cmp       rax,r11
       jle       near ptr M00_L04
       jmp       near ptr M00_L01
M00_L11:
       xor       r8d,r8d
       xor       r10d,r10d
       jmp       near ptr M00_L00
M00_L12:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L05
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L09
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 426
```

## `net9.0`: Relay (control) `PublishBatch32`

#### .NET 9.0.19 (9.0.19, 9.0.1926.36724), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Buffers.RelaySpscBatchDisasm.PublishBatch32()
;         _ring.TryPublishBatch(_batch);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return _ring.TryConsumeBatch(_scratch);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rdx,[rcx+8]
       mov       rax,[rcx+10]
       test      rax,rax
       je        near ptr M00_L11
       lea       r8,[rax+10]
       mov       r10d,[rax+8]
M00_L00:
       cmp       [rdx],dl
       test      r10d,r10d
       je        near ptr M00_L04
       mov       r9,[rdx+160]
       movsxd    rax,dword ptr [rdx+18]
       mov       r11,r9
       sub       r11,rax
       mov       eax,r10d
       lea       rax,[r11+rax-1]
       cmp       [rdx+1E0],rax
       jle       near ptr M00_L10
M00_L01:
       mov       rax,[rdx+1E0]
       sub       rax,r11
       mov       r11d,r10d
       cmp       rax,r11
       cmovg     rax,r11
       xor       r11d,r11d
       test      eax,eax
       jle       short M00_L03
M00_L02:
       mov       rbx,[rdx+8]
       movsxd    rsi,r11d
       add       rsi,r9
       movsxd    rdi,dword ptr [rdx+10]
       and       rsi,rdi
       shl       rsi,6
       cmp       r11d,r10d
       jae       near ptr M00_L14
       mov       rdi,r11
       shl       rdi,6
       vmovdqu   ymm0,ymmword ptr [r8+rdi]
       vmovdqu   ymmword ptr [rbx+rsi],ymm0
       vmovdqu   ymm0,ymmword ptr [r8+rdi+20]
       vmovdqu   ymmword ptr [rbx+rsi+20],ymm0
       inc       r11d
       cmp       r11d,eax
       jl        short M00_L02
M00_L03:
       lock or   dword ptr [rsp],0
       cdqe
       add       rax,r9
       mov       [rdx+160],rax
M00_L04:
       mov       r11,[rcx+8]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L12
       lea       rbx,[rax+10]
       mov       esi,[rax+8]
M00_L05:
       mov       rax,[r11+60]
       cmp       rax,[r11+0E0]
       jl        short M00_L06
       mov       rdx,[r11+160]
       mov       [r11+0E0],rdx
       cmp       rax,rdx
       jge       near ptr M00_L13
M00_L06:
       mov       r8,[r11+0E0]
       sub       r8,rax
       mov       r10d,esi
       cmp       r8,r10
       cmovg     r8,r10
       xor       r9d,r9d
       test      r8d,r8d
       jle       short M00_L08
M00_L07:
       cmp       r9d,esi
       jae       near ptr M00_L14
       mov       rcx,r9
       shl       rcx,6
       mov       rdx,[r11+8]
       movsxd    r10,r9d
       add       r10,rax
       movsxd    rdi,dword ptr [r11+10]
       and       r10,rdi
       shl       r10,6
       vmovdqu   ymm0,ymmword ptr [rdx+r10]
       vmovdqu   ymmword ptr [rbx+rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+r10+20]
       vmovdqu   ymmword ptr [rbx+rcx+20],ymm0
       inc       r9d
       cmp       r9d,r8d
       jl        short M00_L07
M00_L08:
       movsxd    rcx,r8d
       add       rax,rcx
       mov       [r11+60],rax
M00_L09:
       mov       eax,r8d
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L10:
       mov       rax,[rdx+60]
       mov       [rdx+1E0],rax
       cmp       rax,r11
       jle       near ptr M00_L04
       jmp       near ptr M00_L01
M00_L11:
       xor       r8d,r8d
       xor       r10d,r10d
       jmp       near ptr M00_L00
M00_L12:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L05
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L09
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 431
```

## `net10.0`: Prim `PublishBatch32`

#### .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Buffers.PrimSpscBatchDisasm.PublishBatch32()
;         _ring.TryPublishBatch(_batch);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return _ring.TryConsumeBatch(_scratch);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       test      rdx,rdx
       je        near ptr M00_L13
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       cmp       [rax],al
       test      edx,edx
       je        near ptr M00_L04
       mov       r10,[rax+168]
       movsxd    r9,dword ptr [rax+1C]
       mov       r11,r10
       sub       r11,r9
       mov       r9d,edx
       lea       r9,[r11+r9-1]
       cmp       [rax+1E8],r9
       jle       near ptr M00_L11
M00_L01:
       mov       r9,[rax+1E8]
       sub       r9,r11
       mov       r11d,edx
       cmp       r9,r11
       cmovg     r9,r11
       xor       r11d,r11d
       test      r9d,r9d
       jle       short M00_L03
       cmp       r9d,edx
       jg        near ptr M00_L12
M00_L02:
       mov       rdx,[rax+8]
       movsxd    rbx,r11d
       add       rbx,r10
       movsxd    rsi,dword ptr [rax+18]
       and       rbx,rsi
       shl       rbx,6
       mov       esi,r11d
       shl       rsi,6
       vmovdqu   ymm0,ymmword ptr [r8+rsi]
       vmovdqu   ymmword ptr [rdx+rbx],ymm0
       vmovdqu   ymm0,ymmword ptr [r8+rsi+20]
       vmovdqu   ymmword ptr [rdx+rbx+20],ymm0
       inc       r11d
       cmp       r11d,r9d
       jl        short M00_L02
M00_L03:
       movsxd    rdx,r9d
       add       rdx,r10
       mov       [rax+168],rdx
M00_L04:
       mov       rax,[rcx+8]
       mov       rcx,[rcx+18]
       test      rcx,rcx
       je        near ptr M00_L14
       lea       rdx,[rcx+10]
       mov       ecx,[rcx+8]
M00_L05:
       mov       r8,[rax+68]
       cmp       r8,[rax+0E8]
       jl        short M00_L06
       mov       r10,[rax+168]
       mov       [rax+0E8],r10
       cmp       r8,r10
       jge       near ptr M00_L15
M00_L06:
       mov       r10,[rax+0E8]
       sub       r10,r8
       mov       r9d,ecx
       cmp       r10,r9
       cmovg     r10,r9
       xor       r9d,r9d
       test      r10d,r10d
       jle       short M00_L08
       cmp       r10d,ecx
       jg        short M00_L10
       nop       word ptr [rax+rax]
M00_L07:
       mov       ecx,r9d
       shl       rcx,6
       mov       r11,[rax+8]
       movsxd    rbx,r9d
       add       rbx,r8
       movsxd    rsi,dword ptr [rax+18]
       and       rbx,rsi
       shl       rbx,6
       vmovdqu   ymm0,ymmword ptr [r11+rbx]
       vmovdqu   ymmword ptr [rdx+rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [r11+rbx+20]
       vmovdqu   ymmword ptr [rdx+rcx+20],ymm0
       inc       r9d
       cmp       r9d,r10d
       jl        short M00_L07
M00_L08:
       movsxd    rcx,r10d
       add       rcx,r8
       mov       [rax+68],rcx
       mov       eax,r10d
M00_L09:
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L10:
       cmp       r9d,ecx
       jae       near ptr M00_L16
       mov       r11d,r9d
       shl       r11,6
       mov       rbx,[rax+8]
       mov       esi,r9d
       add       rsi,r8
       movsxd    rdi,dword ptr [rax+18]
       and       rsi,rdi
       shl       rsi,6
       vmovdqu   ymm0,ymmword ptr [rbx+rsi]
       vmovdqu   ymmword ptr [rdx+r11],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+rsi+20]
       vmovdqu   ymmword ptr [rdx+r11+20],ymm0
       inc       r9d
       cmp       r9d,r10d
       jl        short M00_L10
       jmp       short M00_L08
M00_L11:
       mov       r9,[rax+68]
       mov       [rax+1E8],r9
       cmp       r9,r11
       jle       near ptr M00_L04
       jmp       near ptr M00_L01
M00_L12:
       mov       rbx,[rax+8]
       movsxd    rsi,r11d
       add       rsi,r10
       movsxd    rdi,dword ptr [rax+18]
       and       rsi,rdi
       shl       rsi,6
       cmp       r11d,edx
       jae       short M00_L16
       mov       edi,r11d
       shl       rdi,6
       vmovdqu   ymm0,ymmword ptr [r8+rdi]
       vmovdqu   ymmword ptr [rbx+rsi],ymm0
       vmovdqu   ymm0,ymmword ptr [r8+rdi+20]
       vmovdqu   ymmword ptr [rbx+rsi+20],ymm0
       inc       r11d
       cmp       r11d,r9d
       jl        short M00_L12
       jmp       near ptr M00_L03
M00_L13:
       xor       r8d,r8d
       xor       edx,edx
       jmp       near ptr M00_L00
M00_L14:
       xor       edx,edx
       xor       ecx,ecx
       jmp       near ptr M00_L05
M00_L15:
       xor       eax,eax
       jmp       near ptr M00_L09
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 570
```

## `net10.0`: Relay (control) `PublishBatch32`

#### .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3 (Job: DefaultJob)

```assembly
; Prim.Benchmarks.Buffers.RelaySpscBatchDisasm.PublishBatch32()
;         _ring.TryPublishBatch(_batch);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return _ring.TryConsumeBatch(_scratch);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       test      rdx,rdx
       je        near ptr M00_L13
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       cmp       [rax],al
       test      edx,edx
       je        near ptr M00_L04
       mov       r10,[rax+160]
       movsxd    r9,dword ptr [rax+18]
       mov       r11,r10
       sub       r11,r9
       mov       r9d,edx
       lea       r9,[r11+r9-1]
       cmp       [rax+1E0],r9
       jle       near ptr M00_L11
M00_L01:
       mov       r9,[rax+1E0]
       sub       r9,r11
       mov       r11d,edx
       cmp       r9,r11
       cmovg     r9,r11
       xor       r11d,r11d
       test      r9d,r9d
       jle       short M00_L03
       cmp       r9d,edx
       jg        near ptr M00_L12
M00_L02:
       mov       rdx,[rax+8]
       movsxd    rbx,r11d
       add       rbx,r10
       movsxd    rsi,dword ptr [rax+10]
       and       rbx,rsi
       shl       rbx,6
       mov       esi,r11d
       shl       rsi,6
       vmovdqu   ymm0,ymmword ptr [r8+rsi]
       vmovdqu   ymmword ptr [rdx+rbx],ymm0
       vmovdqu   ymm0,ymmword ptr [r8+rsi+20]
       vmovdqu   ymmword ptr [rdx+rbx+20],ymm0
       inc       r11d
       cmp       r11d,r9d
       jl        short M00_L02
M00_L03:
       lock or   dword ptr [rsp],0
       movsxd    rdx,r9d
       add       rdx,r10
       mov       [rax+160],rdx
M00_L04:
       mov       rax,[rcx+8]
       mov       rcx,[rcx+18]
       test      rcx,rcx
       je        near ptr M00_L14
       lea       rdx,[rcx+10]
       mov       ecx,[rcx+8]
M00_L05:
       mov       r8,[rax+60]
       cmp       r8,[rax+0E0]
       jl        short M00_L06
       mov       r10,[rax+160]
       mov       [rax+0E0],r10
       cmp       r8,r10
       jge       near ptr M00_L15
M00_L06:
       mov       r10,[rax+0E0]
       sub       r10,r8
       mov       r9d,ecx
       cmp       r10,r9
       cmovg     r10,r9
       xor       r9d,r9d
       test      r10d,r10d
       jle       short M00_L08
       cmp       r10d,ecx
       jg        short M00_L10
       nop
M00_L07:
       mov       ecx,r9d
       shl       rcx,6
       mov       r11,[rax+8]
       movsxd    rbx,r9d
       add       rbx,r8
       movsxd    rsi,dword ptr [rax+10]
       and       rbx,rsi
       shl       rbx,6
       vmovdqu   ymm0,ymmword ptr [r11+rbx]
       vmovdqu   ymmword ptr [rdx+rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [r11+rbx+20]
       vmovdqu   ymmword ptr [rdx+rcx+20],ymm0
       inc       r9d
       cmp       r9d,r10d
       jl        short M00_L07
M00_L08:
       movsxd    rcx,r10d
       add       rcx,r8
       mov       [rax+60],rcx
       mov       eax,r10d
M00_L09:
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L10:
       cmp       r9d,ecx
       jae       near ptr M00_L16
       mov       r11d,r9d
       shl       r11,6
       mov       rbx,[rax+8]
       mov       esi,r9d
       add       rsi,r8
       movsxd    rdi,dword ptr [rax+10]
       and       rsi,rdi
       shl       rsi,6
       vmovdqu   ymm0,ymmword ptr [rbx+rsi]
       vmovdqu   ymmword ptr [rdx+r11],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+rsi+20]
       vmovdqu   ymmword ptr [rdx+r11+20],ymm0
       inc       r9d
       cmp       r9d,r10d
       jl        short M00_L10
       jmp       short M00_L08
M00_L11:
       mov       r9,[rax+60]
       mov       [rax+1E0],r9
       cmp       r9,r11
       jle       near ptr M00_L04
       jmp       near ptr M00_L01
M00_L12:
       mov       rbx,[rax+8]
       movsxd    rsi,r11d
       add       rsi,r10
       movsxd    rdi,dword ptr [rax+10]
       and       rsi,rdi
       shl       rsi,6
       cmp       r11d,edx
       jae       short M00_L16
       mov       edi,r11d
       shl       rdi,6
       vmovdqu   ymm0,ymmword ptr [r8+rdi]
       vmovdqu   ymmword ptr [rbx+rsi],ymm0
       vmovdqu   ymm0,ymmword ptr [r8+rdi+20]
       vmovdqu   ymmword ptr [rbx+rsi+20],ymm0
       inc       r11d
       cmp       r11d,r9d
       jl        short M00_L12
       jmp       near ptr M00_L03
M00_L13:
       xor       r8d,r8d
       xor       edx,edx
       jmp       near ptr M00_L00
M00_L14:
       xor       edx,edx
       xor       ecx,ecx
       jmp       near ptr M00_L05
M00_L15:
       xor       eax,eax
       jmp       near ptr M00_L09
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 570
```
