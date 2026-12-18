# Benchmark History

_generated 2026-12-18T04:19:16Z · env `596650fb` · 12th Gen Intel Core i7-12700 · .NET 9.0.19 (9.0.19, 9.0.1926.36724) · 12 cores · BDN 0.15.8_

_Methodology: `docs/bench-methodology.md` (v1)_

> Derived file — **do not edit by hand**. Regenerate with `/bench-report ingest`.
> Interactive view: Atlas Bench tab (`http://127.0.0.1:5190/`), reads `bench-history.json`.

## 2026-12-18

### Prim.Benchmarks.Time.HfClockBench — 04:19:15Z  ·  _micro · env 596650fb · f7115fa_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Time.HfClockBench.StopwatchGetTimestamp` | 11.74 ns | 0.13 ns | 12.06 ns | 0 | ▼ -21.7% |
| `Prim.Benchmarks.Time.HfClockBench.NowTicks` | 11.68 ns | 0.09 ns | 11.84 ns | 0 | ▼ -21.0% |
| `Prim.Benchmarks.Time.HfClockBench.UtcNanos` | 13.34 ns | 0.09 ns | 13.49 ns | 0 | ▼ -11.9% |

## 2026-12-17

### Prim.Benchmarks.Buffers.RelaySpscBatchDisasm — 22:42:19Z  ·  _comparison · env 611b0e15 · 474b0a4_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.RelaySpscBatchDisasm.PublishBatch32` | 54.18 ns | 0.38 ns | 54.64 ns | — | ▼ -6.2% |

### Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm — 22:41:51Z  ·  _comparison · env 611b0e15 · 474b0a4_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm.PublishConsume` | 6.97 ns | 0.03 ns | 7.02 ns | — | ▲ +5.9% |

### Prim.Benchmarks.Buffers.MpscRingContendedBench — 22:41:34Z  ·  _comparison · env 611b0e15 · 474b0a4_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingContendedBench.Drain(Producers: 2)` | 44.33 ns | 1.98 ns | 47.08 ns | 0 | ▲ +16.5% |
| `Prim.Benchmarks.Buffers.MpscRingContendedBench.Drain(Producers: 4)` | 39.51 ns | 4.40 ns | 51.62 ns | 0 | ▲ +5.6% |

### Prim.Benchmarks.Buffers.RelaySpscBatchDisasm — 22:38:09Z  ·  _comparison · env 596650fb · 474b0a4_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.RelaySpscBatchDisasm.PublishBatch32` | 51.52 ns | 2.59 ns | 56.63 ns | — | ≈ +1.9% |

### Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm — 22:37:16Z  ·  _comparison · env 596650fb · 474b0a4_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm.PublishConsume` | 10.19 ns | 0.15 ns | 10.40 ns | — | ▲ +53.7% |

### Prim.Benchmarks.Buffers.MpscRingContendedBench — 22:36:51Z  ·  _comparison · env 596650fb · 474b0a4_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingContendedBench.Drain(Producers: 2)` | 45.03 ns | 1.22 ns | 46.24 ns | 0 | ▲ +23.5% |
| `Prim.Benchmarks.Buffers.MpscRingContendedBench.Drain(Producers: 4)` | 51.51 ns | 1.22 ns | 53.32 ns | 0 | ▲ +45.9% |

### Prim.Benchmarks.Buffers.MpscRingBench — 22:17:18Z  ·  _comparison · env 611b0e15 · 4a0d257_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 64)` | 56.36 ns | 0.94 ns | 57.67 ns | 0 | ▲ +8.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 1024)` | 92.39 ns | 1.04 ns | 94.13 ns | 0 | ≈ +2.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 65536)` | 155.63 ns | 10.48 ns | 173.28 ns | 0 | ▲ +11.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 64)` | 8.08 ns | 0.15 ns | 8.30 ns | 0 | ≈ +3.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 64)` | 7.97 ns | 0.33 ns | 8.58 ns | 0 | ▲ +7.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 1024)` | 7.86 ns | 0.08 ns | 8.00 ns | 0 | ≈ -1.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 1024)` | 7.85 ns | 0.12 ns | 8.01 ns | 0 | ≈ +0.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 65536)` | 9.18 ns | 0.22 ns | 9.52 ns | 0 | ≈ +4.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 65536)` | 9.35 ns | 0.96 ns | 11.41 ns | 0 | ▲ +7.7% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.46 ns | 0.00 ns | 0.47 ns | 0 | ≈ +1.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.37 ns | 0.01 ns | 0.39 ns | 0 | ≈ +0.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.45 ns | 0.00 ns | 0.46 ns | 0 | ≈ +2.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.39 ns | 0.01 ns | 0.42 ns | 0 | ▲ +6.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.46 ns | 0.01 ns | 0.47 ns | 0 | ▲ +5.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.37 ns | 0.01 ns | 0.38 ns | 0 | ≈ +2.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.43 ns | 0.02 ns | 0.48 ns | 0 | ▲ +7.7% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.44 ns | 0.04 ns | 0.52 ns | 0 | ▲ +13.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.48 ns | 0.05 ns | 0.59 ns | 0 | ▲ +23.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.43 ns | 0.02 ns | 0.48 ns | 0 | ▲ +6.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.42 ns | 0.01 ns | 0.43 ns | 0 | ≈ +1.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.44 ns | 0.02 ns | 0.49 ns | 0 | ▲ +9.5% |

### Prim.Benchmarks.Buffers.MpscRingBench — 21:45:40Z  ·  _comparison · env 596650fb · 03c19b5_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 64)` | 54.05 ns | 1.27 ns | 55.96 ns | 0 | ▲ +14.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 1024)` | 96.19 ns | 1.79 ns | 99.14 ns | 0 | ▲ +9.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 65536)` | 133.76 ns | 2.37 ns | 138.87 ns | 0 | ≈ -4.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 64)` | 7.96 ns | 0.06 ns | 8.04 ns | 0 | ≈ -0.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 64)` | 7.72 ns | 0.09 ns | 7.87 ns | 0 | ≈ +3.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 1024)` | 7.84 ns | 0.17 ns | 8.13 ns | 0 | ▼ -7.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 1024)` | 7.83 ns | 0.11 ns | 8.00 ns | 0 | ≈ +2.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 65536)` | 8.91 ns | 0.20 ns | 9.22 ns | 0 | ≈ -0.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 65536)` | 8.32 ns | 0.23 ns | 8.74 ns | 0 | ▼ -6.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.46 ns | 0.01 ns | 0.47 ns | 0 | ≈ +2.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.36 ns | 0.00 ns | 0.37 ns | 0 | ≈ -1.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.44 ns | 0.01 ns | 0.45 ns | 0 | ≈ -3.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.36 ns | 0.01 ns | 0.37 ns | 0 | ≈ +0.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.44 ns | 0.00 ns | 0.45 ns | 0 | ≈ +0.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.36 ns | 0.00 ns | 0.37 ns | 0 | ≈ -3.0% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ▼ -6.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ≈ -0.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.40 ns | 0.00 ns | 0.40 ns | 0 | ≈ -3.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.41 ns | 0.00 ns | 0.41 ns | 0 | ≈ -2.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.40 ns | 0.00 ns | 0.40 ns | 0 | ▼ -17.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.41 ns | 0.01 ns | 0.43 ns | 0 | ▼ -17.8% |

### Prim.Benchmarks.Time.HfClockBench — 20:32:08Z  ·  _micro · env 596650fb · b9e277e_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Time.HfClockBench.StopwatchGetTimestamp` | 15.00 ns | 0.89 ns | 15.75 ns | 0 | ▲ +22.5% |
| `Prim.Benchmarks.Time.HfClockBench.NowTicks` | 14.78 ns | 0.97 ns | 15.92 ns | 0 | ≈ +2.7% |
| `Prim.Benchmarks.Time.HfClockBench.UtcNanos` | 15.13 ns | 0.76 ns | 16.51 ns | 0 | ▲ +10.6% |

### Prim.Benchmarks.Buffers.SpscRingBench — 18:53:46Z  ·  _comparison · env 611b0e15 · b9e277e · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 64)` | 1.34 ns | 0.01 ns | 1.36 ns | 0 | ▼ -36.0% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 64)` | 1.63 ns | 0.02 ns | 1.66 ns | 0 | ▲ +21.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 1024)` | 1.48 ns | 0.02 ns | 1.52 ns | 0 | ≈ +1.0% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 1024)` | 1.52 ns | 0.03 ns | 1.57 ns | 0 | ≈ +1.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 65536)` | 3.28 ns | 0.95 ns | 4.63 ns | 0 | ≈ -4.5% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 65536)` | 3.06 ns | 1.12 ns | 4.84 ns | 0 | ▼ -16.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 64)` | 36.00 ns | 0.80 ns | 36.93 ns | 0 | ≈ +2.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 64)` | 28.30 ns | 0.30 ns | 28.61 ns | 0 | ≈ +2.8% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 1024)` | 45.26 ns | 1.31 ns | 47.39 ns | 0 | ▼ -5.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 1024)` | 38.00 ns | 0.57 ns | 38.95 ns | 0 | ≈ -4.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 65536)` | 67.75 ns | 0.94 ns | 69.17 ns | 0 | ≈ -4.8% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 65536)` | 57.94 ns | 0.50 ns | 58.70 ns | 0 | ≈ -1.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.33 ns | 0.01 ns | 0.34 ns | 0 | ≈ +1.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | ≈ +1.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | ≈ -0.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | ≈ -2.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.33 ns | 0.00 ns | 0.33 ns | 0 | ▼ -6.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | ≈ -4.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.00 ns | 0.41 ns | 0 | ≈ -4.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ≈ -0.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ≈ -2.0% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ≈ -1.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.39 ns | 0.00 ns | 0.39 ns | 0 | ≈ -3.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.39 ns | 0.01 ns | 0.40 ns | 0 | ≈ -1.9% |

### Prim.Benchmarks.Buffers.MpscRingBench — 18:43:21Z  ·  _comparison · env 611b0e15 · b9e277e · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 64)` | 51.75 ns | 0.68 ns | 52.85 ns | 0 | ≈ +1.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 1024)` | 90.40 ns | 2.56 ns | 94.48 ns | 0 | ≈ +3.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 65536)` | 139.48 ns | 3.56 ns | 144.21 ns | 0 | ≈ -1.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 64)` | 7.81 ns | 0.17 ns | 8.11 ns | 0 | ▼ -11.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 64)` | 7.39 ns | 0.12 ns | 7.57 ns | 0 | ≈ +3.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 1024)` | 8.01 ns | 0.13 ns | 8.22 ns | 0 | ≈ -3.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 1024)` | 7.82 ns | 0.30 ns | 8.43 ns | 0 | ≈ +0.0% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 65536)` | 8.81 ns | 0.53 ns | 9.87 ns | 0 | ▲ +5.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 65536)` | 8.68 ns | 0.44 ns | 9.68 ns | 0 | ≈ -4.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.45 ns | 0.00 ns | 0.46 ns | 0 | ≈ +3.0% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.37 ns | 0.00 ns | 0.37 ns | 0 | ≈ +2.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.44 ns | 0.00 ns | 0.45 ns | 0 | ≈ -0.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.37 ns | 0.01 ns | 0.37 ns | 0 | ≈ -4.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.44 ns | 0.01 ns | 0.45 ns | 0 | ≈ -2.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.36 ns | 0.01 ns | 0.37 ns | 0 | ≈ -0.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.00 ns | 0.41 ns | 0 | ≈ -0.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.39 ns | 0.00 ns | 0.39 ns | 0 | ≈ -2.7% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.01 ns | 0.40 ns | 0 | ≈ -4.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.41 ns | 0.01 ns | 0.43 ns | 0 | ≈ -4.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.41 ns | 0.02 ns | 0.46 ns | 0 | ≈ +1.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.41 ns | 0.01 ns | 0.42 ns | 0 | ≈ -2.7% |

### Prim.Benchmarks.Threading.SpinWaiterBench — 18:30:46Z  ·  _micro · env 611b0e15 · b9e277e · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Threading.SpinWaiterBench.BusySpin_Wait` | 39.74 ns | 0.93 ns | 41.26 ns | 0 | new |
| `Prim.Benchmarks.Threading.SpinWaiterBench.SpinThenYield_Wait` | 294.78 ns | 6.04 ns | 303.46 ns | 0 | new |

### Prim.Benchmarks.Time.HfClockBench — 18:28:25Z  ·  _micro · env 611b0e15 · b9e277e_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Time.HfClockBench.StopwatchGetTimestamp` | 12.08 ns | 0.21 ns | 12.43 ns | 0 | ≈ +0.3% |
| `Prim.Benchmarks.Time.HfClockBench.NowTicks` | 12.04 ns | 0.24 ns | 12.42 ns | 0 | ≈ -2.3% |
| `Prim.Benchmarks.Time.HfClockBench.UtcNanos` | 14.01 ns | 0.38 ns | 14.54 ns | 0 | ≈ -0.4% |

### Prim.Benchmarks.Buffers.SpscRingBench — 18:09:07Z  ·  _comparison · env 596650fb · b9e277e · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 64)` | 1.44 ns | 0.09 ns | 1.61 ns | 0 | ▲ +8.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 64)` | 1.84 ns | 0.14 ns | 2.04 ns | 0 | ▲ +43.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 1024)` | 1.56 ns | 0.02 ns | 1.59 ns | 0 | ▲ +12.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 1024)` | 1.63 ns | 0.05 ns | 1.76 ns | 0 | ▲ +13.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 65536)` | 1.78 ns | 0.02 ns | 1.80 ns | 0 | ▼ -55.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 65536)` | 1.84 ns | 0.02 ns | 1.87 ns | 0 | ▼ -40.0% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 64)` | 70.87 ns | 0.67 ns | 71.95 ns | 0 | ▲ +72.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 64)` | 31.61 ns | 0.41 ns | 32.34 ns | 0 | ▲ +9.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 1024)` | 63.16 ns | 4.68 ns | 71.49 ns | 0 | ▲ +18.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 1024)` | 41.18 ns | 0.75 ns | 42.30 ns | 0 | ▲ +5.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 65536)` | 72.50 ns | 1.16 ns | 74.15 ns | 0 | ▲ +20.0% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 65536)` | 63.01 ns | 1.04 ns | 64.65 ns | 0 | ≈ +4.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.36 ns | 0.01 ns | 0.38 ns | 0 | ▲ +8.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | ▲ +5.5% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.43 ns | 0.04 ns | 0.49 ns | 0 | ▲ +29.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.37 ns | 0.02 ns | 0.42 ns | 0 | ▲ +12.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | ▲ +5.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | ≈ +3.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.42 ns | 0.01 ns | 0.44 ns | 0 | ▲ +5.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.41 ns | 0.01 ns | 0.42 ns | 0 | ≈ +4.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.42 ns | 0.00 ns | 0.43 ns | 0 | ▲ +7.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.43 ns | 0.01 ns | 0.44 ns | 0 | ▲ +8.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.45 ns | 0.03 ns | 0.51 ns | 0 | ▲ +17.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.41 ns | 0.01 ns | 0.43 ns | 0 | ▲ +6.6% |

### Prim.Benchmarks.Buffers.MpscRingBench — 17:53:16Z  ·  _comparison · env 596650fb · b9e277e · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 64)` | 47.24 ns | 0.84 ns | 48.40 ns | 0 | ▼ -11.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 1024)` | 87.98 ns | 2.30 ns | 92.23 ns | 0 | ≈ -1.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 65536)` | 140.65 ns | 2.38 ns | 144.64 ns | 0 | ≈ +1.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 64)` | 7.99 ns | 0.10 ns | 8.15 ns | 0 | ▲ +7.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 64)` | 7.47 ns | 0.12 ns | 7.67 ns | 0 | ≈ +3.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 1024)` | 8.44 ns | 0.16 ns | 8.67 ns | 0 | ▲ +9.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 1024)` | 7.68 ns | 0.12 ns | 7.85 ns | 0 | ▲ +5.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 65536)` | 8.94 ns | 0.16 ns | 9.15 ns | 0 | ≈ -1.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 65536)` | 8.90 ns | 0.12 ns | 9.13 ns | 0 | ▼ -11.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.45 ns | 0.01 ns | 0.45 ns | 0 | ≈ +4.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.37 ns | 0.01 ns | 0.38 ns | 0 | ≈ +4.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.45 ns | 0.01 ns | 0.48 ns | 0 | ▲ +5.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | ≈ +0.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.44 ns | 0.00 ns | 0.45 ns | 0 | ≈ +1.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.37 ns | 0.01 ns | 0.39 ns | 0 | ≈ +4.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.42 ns | 0.01 ns | 0.46 ns | 0 | ▲ +7.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ≈ +1.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.41 ns | 0.02 ns | 0.45 ns | 0 | ≈ +4.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.41 ns | 0.01 ns | 0.44 ns | 0 | ▲ +5.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.48 ns | 0.07 ns | 0.62 ns | 0 | ▲ +22.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.50 ns | 0.07 ns | 0.64 ns | 0 | ▲ +27.4% |

### Prim.Benchmarks.Threading.SpinWaiterBench — 17:25:56Z  ·  _micro · env 596650fb · b9e277e · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Threading.SpinWaiterBench.BusySpin_Wait` | 40.71 ns | 0.61 ns | 41.60 ns | 0 | new |
| `Prim.Benchmarks.Threading.SpinWaiterBench.SpinThenYield_Wait` | 288.23 ns | 2.20 ns | 291.77 ns | 0 | new |

### Prim.Benchmarks.Time.HfClockBench — 17:22:07Z  ·  _micro · env 596650fb · b9e277e_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Time.HfClockBench.StopwatchGetTimestamp` | 12.24 ns | 0.29 ns | 12.69 ns | 0 | ≈ -2.2% |
| `Prim.Benchmarks.Time.HfClockBench.NowTicks` | 14.40 ns | 2.26 ns | 17.29 ns | 0 | ▲ +18.4% |
| `Prim.Benchmarks.Time.HfClockBench.UtcNanos` | 13.68 ns | 0.35 ns | 14.27 ns | 0 | ≈ -0.3% |

### Prim.Benchmarks.Sync.SeqLockBench — 13:34:39Z  ·  _micro · env 611b0e15 · 63cbf6a · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.SeqLockBench.WriteRound` | 12.74 ns | 0.32 ns | 13.21 ns | 0 | ≈ -4.4% |

### Prim.Benchmarks.Sync.SeqLockBench — 13:32:18Z  ·  _micro · env 596650fb · 63cbf6a · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Sync.SeqLockBench.WriteRound` | 12.61 ns | 0.29 ns | 13.09 ns | 0 | ≈ -1.2% |

### Prim.Benchmarks.Numerics.FixedPointBench — 13:05:15Z  ·  _micro · env 611b0e15 · 363da0a · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Numerics.FixedPointBench.Multiply_FastPath` | 2.74 ns | 0.07 ns | 2.87 ns | 0 | new |
| `Prim.Benchmarks.Numerics.FixedPointBench.Multiply_Int128Path` | 7.42 ns | 0.94 ns | 8.76 ns | 0 | new |
| `Prim.Benchmarks.Numerics.FixedPointBench.Divide_FastPath` | 2.53 ns | 0.14 ns | 2.76 ns | 0 | new |
| `Prim.Benchmarks.Numerics.FixedPointBench.Divide_Int128Path` | 8.18 ns | 0.84 ns | 9.06 ns | 0 | new |

### Prim.Benchmarks.Identity.UnidBench — 12:59:36Z  ·  _micro · env 611b0e15 · 363da0a · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Identity.UnidBench.NewId_SystemClock` | 24.00 ns | 0.94 ns | 24.76 ns | 0 | new |
| `Prim.Benchmarks.Identity.UnidBench.NewId_ManualClock` | 7.18 ns | 0.08 ns | 7.33 ns | 0 | new |

### Prim.Benchmarks.Numerics.FixedPointBench — 12:55:38Z  ·  _micro · env 596650fb · 363da0a · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Numerics.FixedPointBench.Multiply_FastPath` | 2.35 ns | 0.10 ns | 2.59 ns | 0 | new |
| `Prim.Benchmarks.Numerics.FixedPointBench.Multiply_Int128Path` | 38.27 ns | 1.21 ns | 40.88 ns | 0 | new |
| `Prim.Benchmarks.Numerics.FixedPointBench.Divide_FastPath` | 2.22 ns | 0.03 ns | 2.29 ns | 0 | new |
| `Prim.Benchmarks.Numerics.FixedPointBench.Divide_Int128Path` | 55.33 ns | 10.47 ns | 65.10 ns | 0 | new |

### Prim.Benchmarks.Identity.UnidBench — 12:50:13Z  ·  _micro · env 596650fb · 363da0a · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Identity.UnidBench.NewId_SystemClock` | 24.54 ns | 0.36 ns | 25.15 ns | 0 | new |
| `Prim.Benchmarks.Identity.UnidBench.NewId_ManualClock` | 6.84 ns | 0.26 ns | 7.17 ns | 0 | new |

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

### Prim.Benchmarks.Buffers.SpscRingBench — 18:42:58Z  ·  _comparison · env 611b0e15 · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 64)` | 2.10 ns | 0.03 ns | 2.15 ns | 0 | ▲ +127.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 64)` | 1.34 ns | 0.02 ns | 1.37 ns | 0 | ▲ +94.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 1024)` | 1.47 ns | 0.02 ns | 1.51 ns | 0 | ▲ +12.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 1024)` | 1.49 ns | 0.04 ns | 1.57 ns | 0 | ▲ +32.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 65536)` | 3.44 ns | 0.63 ns | 4.41 ns | 0 | ▲ +197.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 65536)` | 3.66 ns | 0.43 ns | 4.36 ns | 0 | ▲ +191.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 64)` | 35.22 ns | 0.62 ns | 36.15 ns | 0 | ≈ -4.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 64)` | 27.54 ns | 0.54 ns | 28.35 ns | 0 | ▼ -21.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 1024)` | 47.87 ns | 0.83 ns | 49.22 ns | 0 | ≈ +1.5% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 1024)` | 39.69 ns | 1.19 ns | 41.73 ns | 0 | ≈ +1.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 65536)` | 71.20 ns | 0.92 ns | 72.48 ns | 0 | ≈ -0.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 65536)` | 58.67 ns | 0.95 ns | 60.31 ns | 0 | ≈ +1.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.33 ns | 0.00 ns | 0.33 ns | 0 | ≈ -4.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.33 ns | 0.00 ns | 0.33 ns | 0 | ≈ -4.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | ≈ -3.8% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.34 ns | 0.01 ns | 0.35 ns | 0 | ≈ -3.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.35 ns | 0.01 ns | 0.36 ns | 0 | ≈ +1.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.34 ns | 0.01 ns | 0.35 ns | 0 | ≈ +0.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.42 ns | 0.01 ns | 0.45 ns | 0 | ≈ +3.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ≈ -2.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.41 ns | 0.00 ns | 0.41 ns | 0 | ≈ -2.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.40 ns | 0.01 ns | 0.42 ns | 0 | ≈ -3.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ≈ -1.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.40 ns | 0.00 ns | 0.41 ns | 0 | ≈ +0.3% |

### Prim.Benchmarks.Buffers.RelaySpscBatchDisasm — 18:31:59Z  ·  _comparison · env 611b0e15 · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.RelaySpscBatchDisasm.PublishBatch32` | 57.74 ns | 1.09 ns | 59.76 ns | — | ▲ +6.9% |

### Prim.Benchmarks.Buffers.PrimSpscBatchDisasm — 18:31:34Z  ·  _comparison · env 611b0e15 · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.PrimSpscBatchDisasm.PublishBatch32` | 38.25 ns | 2.06 ns | 41.83 ns | — | ≈ +4.9% |

### Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm — 18:30:29Z  ·  _comparison · env 611b0e15 · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm.PublishConsume` | 6.59 ns | 0.04 ns | 6.64 ns | — | new |

### Prim.Benchmarks.Buffers.MpscRingContendedBench — 18:30:12Z  ·  _comparison · env 611b0e15 · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingContendedBench.Drain(Producers: 2)` | 38.04 ns | 0.69 ns | 38.63 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingContendedBench.Drain(Producers: 4)` | 37.42 ns | 0.50 ns | 38.12 ns | 0 | new |

### Prim.Benchmarks.Buffers.MpscRingBench — 18:29:30Z  ·  _comparison · env 611b0e15 · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 64)` | 51.00 ns | 1.01 ns | 52.89 ns | 0 | ▼ -70.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 1024)` | 87.44 ns | 1.32 ns | 89.18 ns | 0 | ▼ -22.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 65536)` | 142.13 ns | 2.04 ns | 145.14 ns | 0 | ▲ +5.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 64)` | 8.82 ns | 0.07 ns | 8.91 ns | 0 | ▲ +42.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 64)` | 7.17 ns | 0.02 ns | 7.19 ns | 0 | ▲ +14.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 1024)` | 8.30 ns | 0.14 ns | 8.51 ns | 0 | ▲ +25.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 1024)` | 7.82 ns | 0.26 ns | 8.20 ns | 0 | ▲ +20.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 65536)` | 8.32 ns | 0.29 ns | 8.78 ns | 0 | ▲ +9.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 65536)` | 9.07 ns | 0.21 ns | 9.43 ns | 0 | ▲ +18.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.44 ns | 0.01 ns | 0.45 ns | 0 | ≈ +1.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.36 ns | 0.00 ns | 0.37 ns | 0 | ▼ -16.0% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.45 ns | 0.01 ns | 0.46 ns | 0 | ≈ +4.7% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.38 ns | 0.01 ns | 0.41 ns | 0 | ▼ -10.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.45 ns | 0.01 ns | 0.47 ns | 0 | ≈ +1.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.36 ns | 0.01 ns | 0.37 ns | 0 | ▼ -21.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.41 ns | 0 | ≈ +2.7% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.42 ns | 0 | ≈ +3.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.41 ns | 0.01 ns | 0.42 ns | 0 | ▲ +5.6% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.43 ns | 0.01 ns | 0.45 ns | 0 | ▲ +9.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.41 ns | 0.00 ns | 0.41 ns | 0 | ≈ +4.0% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.42 ns | 0.00 ns | 0.42 ns | 0 | ▲ +7.7% |

### Prim.Benchmarks.Buffers.SpscRingBench — 18:20:09Z  ·  _comparison · env 596650fb · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 64)` | 1.33 ns | 0.02 ns | 1.37 ns | 0 | ▲ +41.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 64)` | 1.28 ns | 0.01 ns | 1.29 ns | 0 | ▲ +62.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 1024)` | 1.38 ns | 0.01 ns | 1.40 ns | 0 | ▲ +19.0% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 1024)` | 1.44 ns | 0.04 ns | 1.51 ns | 0 | ▲ +38.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip(Capacity: 65536)` | 4.01 ns | 0.92 ns | 5.44 ns | 0 | ▲ +135.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip(Capacity: 65536)` | 3.06 ns | 1.11 ns | 4.86 ns | 0 | ▲ +80.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 64)` | 41.14 ns | 0.10 ns | 41.30 ns | 0 | ≈ -2.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 64)` | 28.94 ns | 0.19 ns | 29.22 ns | 0 | ▼ -25.5% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 1024)` | 53.38 ns | 0.99 ns | 55.66 ns | 0 | ≈ -5.0% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 1024)` | 38.94 ns | 0.53 ns | 39.78 ns | 0 | ▼ -21.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_RoundTrip_Batch32(Capacity: 65536)` | 60.41 ns | 0.45 ns | 61.11 ns | 0 | ▼ -5.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_RoundTrip_Batch32(Capacity: 65536)` | 60.42 ns | 0.80 ns | 61.56 ns | 0 | ▼ -7.6% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.33 ns | 0.01 ns | 0.35 ns | 0 | ≈ -0.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.34 ns | 0.01 ns | 0.34 ns | 0 | ≈ +0.7% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.33 ns | 0.00 ns | 0.33 ns | 0 | ≈ -2.1% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.33 ns | 0.00 ns | 0.34 ns | 0 | ≈ -2.8% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.33 ns | 0.00 ns | 0.33 ns | 0 | ≈ -1.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.34 ns | 0.01 ns | 0.34 ns | 0 | ≈ +1.2% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.40 ns | 0.01 ns | 0.42 ns | 0 | ≈ -0.4% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.39 ns | 0.00 ns | 0.39 ns | 0 | ≈ -3.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.01 ns | 0.40 ns | 0 | ≈ -2.9% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.01 ns | 0.40 ns | 0 | ≈ +0.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.38 ns | 0.00 ns | 0.38 ns | 0 | ≈ -3.3% |
| `Prim.Benchmarks.Buffers.SpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.38 ns | 0.00 ns | 0.39 ns | 0 | ≈ -3.2% |

### Prim.Benchmarks.Buffers.RelaySpscBatchDisasm — 18:09:10Z  ·  _comparison · env 596650fb · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.RelaySpscBatchDisasm.PublishBatch32` | 50.54 ns | 1.70 ns | 52.70 ns | — | ≈ +1.5% |

### Prim.Benchmarks.Buffers.PrimSpscBatchDisasm — 18:08:29Z  ·  _comparison · env 596650fb · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.PrimSpscBatchDisasm.PublishBatch32` | 38.65 ns | 0.46 ns | 39.27 ns | — | ▼ -28.4% |

### Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm — 18:08:12Z  ·  _comparison · env 596650fb · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm.PublishConsume` | 6.63 ns | 0.05 ns | 6.73 ns | — | new |

### Prim.Benchmarks.Buffers.MpscRingContendedBench — 18:07:56Z  ·  _comparison · env 596650fb · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingContendedBench.Drain(Producers: 2)` | 36.45 ns | 0.59 ns | 37.39 ns | 0 | new |
| `Prim.Benchmarks.Buffers.MpscRingContendedBench.Drain(Producers: 4)` | 35.30 ns | 0.50 ns | 36.09 ns | 0 | new |

### Prim.Benchmarks.Buffers.MpscRingBench — 18:07:09Z  ·  _comparison · env 596650fb · 1ae2fbf · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 64)` | 53.22 ns | 2.14 ns | 56.61 ns | 0 | ▼ -35.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 1024)` | 89.17 ns | 1.66 ns | 92.01 ns | 0 | ▼ -14.0% |
| `Prim.Benchmarks.Buffers.MpscRingBench.PrimOnly_RoundTrip_Batch32(Capacity: 65536)` | 138.86 ns | 5.68 ns | 144.85 ns | 0 | ▲ +6.0% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 64)` | 7.41 ns | 0.03 ns | 7.45 ns | 0 | ▲ +13.7% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 64)` | 7.19 ns | 0.04 ns | 7.25 ns | 0 | ▲ +12.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 1024)` | 7.71 ns | 0.08 ns | 7.82 ns | 0 | ▲ +9.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 1024)` | 7.28 ns | 0.03 ns | 7.33 ns | 0 | ≈ +4.8% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_RoundTrip_NoContention(Capacity: 65536)` | 9.07 ns | 0.73 ns | 10.31 ns | 0 | ▲ +8.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_RoundTrip_NoContention(Capacity: 65536)` | 10.09 ns | 0.46 ns | 10.75 ns | 0 | ▲ +27.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 64)` | 0.43 ns | 0.00 ns | 0.43 ns | 0 | ≈ -1.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 64)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | ▼ -19.9% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 1024)` | 0.43 ns | 0.00 ns | 0.43 ns | 0 | ≈ -2.0% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 1024)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | ▼ -21.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryConsume_Empty(Capacity: 65536)` | 0.43 ns | 0.00 ns | 0.44 ns | 0 | ≈ +0.4% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryConsume_Empty(Capacity: 65536)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | ▼ -16.5% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 64)` | 0.39 ns | 0.00 ns | 0.40 ns | 0 | ≈ -2.2% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 64)` | 0.39 ns | 0.00 ns | 0.40 ns | 0 | ≈ -2.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 1024)` | 0.40 ns | 0.00 ns | 0.40 ns | 0 | ≈ +2.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 1024)` | 0.39 ns | 0.00 ns | 0.40 ns | 0 | ≈ +1.1% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Relay_TryPublish_Full(Capacity: 65536)` | 0.39 ns | 0.00 ns | 0.39 ns | 0 | ≈ +1.3% |
| `Prim.Benchmarks.Buffers.MpscRingBench.Prim_TryPublish_Full(Capacity: 65536)` | 0.39 ns | 0.01 ns | 0.40 ns | 0 | ≈ -1.2% |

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
