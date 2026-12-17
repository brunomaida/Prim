# Benchmark History

_generated 2026-12-17T13:34:39Z · env `611b0e15` · 12th Gen Intel Core i7-12700 · .NET 10.0.13 (10.0.13, 10.0.1326.50504) · 12 cores · BDN 0.15.8_

> Derived file — **do not edit by hand**. Regenerate with `/bench-report ingest`.
> Interactive view: Atlas Bench tab (`http://127.0.0.1:5190/`), reads `bench-history.json`.

## 2026-12-17

### Prim.Benchmarks.Sync.SeqLockBench — 13:34:39Z  ·  _micro · env 611b0e15 · 63cbf6a · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.SeqLockBench.WriteRound` | 12.74 ns | 0.32 ns | 13.21 ns | 0 | ≈ -4.4% |

### Prim.Benchmarks.Sync.SeqLockBench — 13:32:18Z  ·  _micro · env 596650fb · 63cbf6a · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.SeqLockBench.WriteRound` | 12.61 ns | 0.29 ns | 13.09 ns | 0 | ≈ -1.2% |

### Prim.Benchmarks.Sync.WaveSeqLockReadDisasm — 12:45:16Z  ·  _micro · env 90bb59c2 · 227dfe1 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.WaveSeqLockReadDisasm.Read` | 11.59 ns | 0.82 ns | — | — | new |

### Prim.Benchmarks.Sync.PrimSeqLockReadDisasm — 12:43:30Z  ·  _micro · env 90bb59c2 · 227dfe1 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.PrimSeqLockReadDisasm.Read` | 0.61 ns | 0.09 ns | — | — | new |

### Prim.Benchmarks.Text.FixedStringBench — 12:42:21Z  ·  _micro · env 611b0e15 · 227dfe1 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Text.FixedStringBench.Length16(Chars: 0)` | 1.77 ns | 0.16 ns | 2.19 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length32(Chars: 0)` | 1.77 ns | 0.09 ns | 1.95 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Equals16(Chars: 0)` | 1.01 ns | 0.12 ns | 1.25 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length16(Chars: 8)` | 1.79 ns | 0.16 ns | 2.12 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length32(Chars: 8)` | 1.70 ns | 0.05 ns | 1.79 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Equals16(Chars: 8)` | 0.92 ns | 0.07 ns | 1.05 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length16(Chars: 16)` | 1.54 ns | 0.05 ns | 1.64 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length32(Chars: 16)` | 2.02 ns | 0.19 ns | 2.39 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Equals16(Chars: 16)` | 1.00 ns | 0.07 ns | 1.12 ns | 0 | new |

### Prim.Benchmarks.Sync.SeqLockBench — 12:27:31Z  ·  _micro · env 611b0e15 · 227dfe1 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.SeqLockBench.PlainRead` | 0.42 ns | 0.01 ns | 0.44 ns | 0 | new |
| `Prim.Benchmarks.Sync.SeqLockBench.PrimRead` | 0.45 ns | 0.01 ns | 0.48 ns | 0 | new |
| `Prim.Benchmarks.Sync.SeqLockBench.WaveRead` | 9.66 ns | 0.29 ns | 10.22 ns | 0 | new |
| `Prim.Benchmarks.Sync.SeqLockBench.WriteRound` | 13.32 ns | 0.29 ns | 13.78 ns | 0 | new |

## 2026-12-16

### Prim.Benchmarks.Sync.WaveSeqLockReadDisasm — 19:11:52Z  ·  _micro · env 7d34cb9a · 227dfe1 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.WaveSeqLockReadDisasm.Read` | 7.71 ns | 0.09 ns | — | — | new |

### Prim.Benchmarks.Sync.PrimSeqLockReadDisasm — 19:11:33Z  ·  _micro · env 7d34cb9a · 227dfe1 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.PrimSeqLockReadDisasm.Read` | 0.02 ns | 0.02 ns | — | — | new |

### Prim.Benchmarks.Text.FixedStringBench — 19:10:38Z  ·  _micro · env 596650fb · 227dfe1 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Text.FixedStringBench.Length16(Chars: 0)` | 1.60 ns | 0.07 ns | 1.73 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length32(Chars: 0)` | 1.59 ns | 0.03 ns | 1.65 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Equals16(Chars: 0)` | 0.97 ns | 0.02 ns | 1.00 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length16(Chars: 8)` | 1.55 ns | 0.03 ns | 1.60 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length32(Chars: 8)` | 1.49 ns | 0.01 ns | 1.50 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Equals16(Chars: 8)` | 0.93 ns | 0.03 ns | 0.99 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length16(Chars: 16)` | 1.43 ns | 0.02 ns | 1.48 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Length32(Chars: 16)` | 1.93 ns | 0.04 ns | 2.00 ns | 0 | new |
| `Prim.Benchmarks.Text.FixedStringBench.Equals16(Chars: 16)` | 0.91 ns | 0.03 ns | 0.96 ns | 0 | new |

### Prim.Benchmarks.Sync.SeqLockBench — 18:56:40Z  ·  _micro · env 596650fb · 227dfe1 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.SeqLockBench.PlainRead` | 0.42 ns | 0.01 ns | 0.43 ns | 0 | new |
| `Prim.Benchmarks.Sync.SeqLockBench.PrimRead` | 0.44 ns | 0.01 ns | 0.45 ns | 0 | new |
| `Prim.Benchmarks.Sync.SeqLockBench.WaveRead` | 9.36 ns | 0.18 ns | 9.65 ns | 0 | new |
| `Prim.Benchmarks.Sync.SeqLockBench.WriteRound` | 12.76 ns | 0.23 ns | 13.14 ns | 0 | new |

### Prim.Benchmarks.Buffers.SpscRingBench — 00:28:41Z  ·  _comparison · env 611b0e15 · 61fc658 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 64)` | 0.92 ns | 0.02 ns | 0.96 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 64)` | 0.69 ns | 0.03 ns | 0.73 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 1024)` | 1.31 ns | 0.08 ns | 1.44 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 1024)` | 1.13 ns | 0.02 ns | 1.15 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 65536)` | 1.15 ns | 0.03 ns | 1.20 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 65536)` | 1.26 ns | 0.03 ns | 1.30 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 64)` | 36.73 ns | 0.23 ns | 37.10 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 64)` | 35.17 ns | 0.47 ns | 35.90 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 1024)` | 47.14 ns | 1.43 ns | 49.06 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 1024)` | 39.15 ns | 1.43 ns | 41.16 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 65536)` | 71.88 ns | 2.50 ns | 76.08 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 65536)` | 57.66 ns | 2.18 ns | 61.85 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.34 ns | 0.00 ns | 0.35 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.35 ns | 0.01 ns | 0.37 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.34 ns | 0.00 ns | 0.35 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.34 ns | 0.01 ns | 0.36 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.41 ns | 0.01 ns | 0.43 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.41 ns | 0.01 ns | 0.42 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.42 ns | 0.01 ns | 0.44 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.42 ns | 0.01 ns | 0.44 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.41 ns | 0.01 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.40 ns | 0.00 ns | 0.40 ns | 0 | new |

### Prim.Benchmarks.Buffers.RelaySpscBatchDisasm — 00:16:27Z  ·  _comparison · env 611b0e15 · 61fc658 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.RelaySpscBatchDisasm.PublishBatch32` | 54.01 ns | 0.22 ns | 54.28 ns | — | new |

### Prim.Benchmarks.Buffers.PrimSpscBatchDisasm — 00:16:03Z  ·  _comparison · env 611b0e15 · 61fc658 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.PrimSpscBatchDisasm.PublishBatch32` | 36.48 ns | 0.13 ns | 36.67 ns | — | new |

### Prim.Benchmarks.Buffers.MpscRingBench — 00:15:44Z  ·  _comparison · env 611b0e15 · 61fc658 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 64)` | 173.39 ns | 2.67 ns | 178.60 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 1024)` | 112.21 ns | 1.23 ns | 114.02 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 65536)` | 134.68 ns | 2.80 ns | 137.68 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 64)` | 6.20 ns | 0.08 ns | 6.33 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 64)` | 6.27 ns | 0.16 ns | 6.53 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 1024)` | 6.60 ns | 0.17 ns | 6.85 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 1024)` | 6.47 ns | 0.18 ns | 6.78 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 65536)` | 7.60 ns | 0.21 ns | 7.96 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 65536)` | 7.63 ns | 0.08 ns | 7.73 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.43 ns | 0.00 ns | 0.44 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.43 ns | 0.01 ns | 0.44 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.43 ns | 0.00 ns | 0.43 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.43 ns | 0.00 ns | 0.44 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.44 ns | 0.02 ns | 0.47 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.46 ns | 0.01 ns | 0.48 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.39 ns | 0.01 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.39 ns | 0.00 ns | 0.39 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.00 ns | 0.39 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.01 ns | 0.40 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.39 ns | 0.00 ns | 0.40 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.39 ns | 0.00 ns | 0.39 ns | 0 | new |

### Prim.Benchmarks.Buffers.SpscRingBench — 00:06:39Z  ·  _comparison · env 596650fb · 61fc658 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 64)` | 0.94 ns | 0.05 ns | 1.03 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 64)` | 0.79 ns | 0.03 ns | 0.83 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 1024)` | 1.16 ns | 0.04 ns | 1.22 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 1024)` | 1.05 ns | 0.01 ns | 1.06 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 65536)` | 1.70 ns | 0.19 ns | 1.91 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 65536)` | 1.69 ns | 0.20 ns | 1.99 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 64)` | 42.17 ns | 0.40 ns | 42.63 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 64)` | 38.84 ns | 0.48 ns | 39.58 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 1024)` | 56.18 ns | 2.75 ns | 61.45 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 1024)` | 49.85 ns | 0.40 ns | 50.50 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 65536)` | 63.71 ns | 1.79 ns | 67.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 65536)` | 65.38 ns | 1.38 ns | 67.68 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.34 ns | 0.01 ns | 0.35 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.34 ns | 0.01 ns | 0.34 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.34 ns | 0.01 ns | 0.35 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.01 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.39 ns | 0.01 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | new |

## 2026-12-15

### Prim.Benchmarks.Buffers.RelaySpscBatchDisasm — 23:52:49Z  ·  _comparison · env 596650fb · 61fc658 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.RelaySpscBatchDisasm.PublishBatch32` | 49.81 ns | 1.90 ns | 53.30 ns | — | new |

### Prim.Benchmarks.Buffers.PrimSpscBatchDisasm — 23:52:03Z  ·  _comparison · env 596650fb · 61fc658 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.PrimSpscBatchDisasm.PublishBatch32` | 54.00 ns | 0.60 ns | 54.75 ns | — | new |

### Prim.Benchmarks.Buffers.MpscRingBench — 23:51:39Z  ·  _comparison · env 596650fb · 61fc658 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 64)` | 82.47 ns | 1.77 ns | 85.31 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 1024)` | 103.72 ns | 1.00 ns | 105.03 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 65536)` | 131.04 ns | 1.39 ns | 132.79 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 64)` | 6.52 ns | 0.08 ns | 6.63 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 64)` | 6.37 ns | 0.09 ns | 6.48 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 1024)` | 7.01 ns | 0.11 ns | 7.19 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 1024)` | 6.94 ns | 0.17 ns | 7.26 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 65536)` | 8.37 ns | 0.25 ns | 8.74 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 65536)` | 7.89 ns | 0.14 ns | 8.05 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.43 ns | 0.01 ns | 0.45 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.44 ns | 0.01 ns | 0.47 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.44 ns | 0.01 ns | 0.45 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.45 ns | 0.01 ns | 0.48 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.43 ns | 0.00 ns | 0.44 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.43 ns | 0.00 ns | 0.43 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.00 ns | 0.41 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.01 ns | 0.40 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.01 ns | 0.40 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.38 ns | 0.01 ns | 0.39 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.40 ns | 0.00 ns | 0.40 ns | 0 | new |

### Prim.Benchmarks.Time.HfClockBench — 22:11:11Z  ·  _micro · env 611b0e15 · 22c06c4 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Time.HfClockBench.StopwatchGetTimestamp` | 12.05 ns | 0.38 ns | 12.78 ns | 0 | new |
| `Prim.Benchmarks.Time.HfClockBench.NowTicks` | 12.32 ns | 0.35 ns | 12.98 ns | 0 | new |
| `Prim.Benchmarks.Time.HfClockBench.UtcNanos` | 14.07 ns | 0.27 ns | 14.50 ns | 0 | new |

### Prim.Benchmarks.Time.HfClockBench — 22:05:13Z  ·  _micro · env 596650fb · 22c06c4 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Time.HfClockBench.StopwatchGetTimestamp` | 12.52 ns | 0.37 ns | 13.25 ns | 0 | new |
| `Prim.Benchmarks.Time.HfClockBench.NowTicks` | 12.16 ns | 0.33 ns | 12.83 ns | 0 | new |
| `Prim.Benchmarks.Time.HfClockBench.UtcNanos` | 13.72 ns | 0.33 ns | 14.32 ns | 0 | new |
