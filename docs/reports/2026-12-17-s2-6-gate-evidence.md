---
type: report
status: approved
solution: Prim
---

# S2.6 gate evidence: Prim 0.2

| Item | Value |
|---|---|
| Code measured | `b9e277e` (rows carried from earlier leaves name their own SHA) |
| Host | Intel Core i7-12700 (12 physical / 20 logical), Windows 11 10.0.26300.10251 |
| Runtimes | `net9.0` = 9.0.19, `net10.0` = 10.0.13, X64 RyuJIT x86-64-v3, SDK 10.0.402, BDN 0.15.8 |
| Env keys | `596650fb` (`net9.0`), `611b0e15` (`net10.0`), the same as 0.1 |
| References | [plan Task 13](../superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md), [bench methodology](../bench-methodology.md), [S2.5 ring report](2026-12-16-s2-5-ring-residuals.md) |

## Summary

**Read first: the zeroing A/B contradicts the premise for dropping payload zeroing.** At capacity 65536, pinned, the arm that zeroes is faster than the shipped arm that does not. This is an open owner decision ([A/B](#payload-zeroing-ab)).

| Gate | `net9.0` | `net10.0` |
|---|---|---|
| Endurance, 60 min | PASS | PASS |
| `UtcNanos` <= `NowTicks` + 2 ns | INCONCLUSIVE (no quiet-host run) | PASS-with-noise |
| `NowTicks` <= 1.05 x `Stopwatch` | INCONCLUSIVE (no quiet-host run) | PASS (0.996) |
| Ring parity vs Relay, 21 rows | **FAIL** (20 PASS, 0 WARN, 1 FAIL) | record only |
| Drift CLI (`gate`, rc=2) | **FAIL**, 2 breaches, plus `NowTicks` by hand (host) | **FAIL**, 1 breach |
| Allocation, rows with `MemoryDiagnoser` | PASS, 0 B/op | PASS, 0 B/op |
| `SeqLock` read <= 2 ns (carried, S2.2) | PASS (0.440 ns) | PASS (0.453 ns) |
| `FixedString16.Length` <= 3 ns (carried, S2.2) | PASS (max 1.601 ns) | PASS (max 1.789 ns) |
| R7 fences (carried, S2.2 and S2.5) | PASS | PASS |
| `metron coverage` | N/A | N/A |
| **Overall** | **FAIL** | **FAIL** |

Carried, not re-run for this report:
- `SeqLock` and `FixedString`: measured at `227dfe1` ([S2.2](2026-12-16-s2-2-seqlock-reader-disasm.md)). Since then `src/Prim/Sync` and `src/Prim/Text` gained comments and `AggressiveInlining` on the two writer methods.
- R7: `SeqLock` from S2.2, rings from S2.5 (`1ae2fbf`; ring code differs only in XML docs since).
- Commit gate 248/248 and `Architecture` 19/19 per TFM: from the Task 12 run on this branch (the Endurance test has one assert moved after these runs). `Category=Stress` was last run in S2.5.

## Open decisions

1. **MPSC payload zeroing.** Keep Option A (no zeroing, shipped) or restore zeroing. The [A/B](#payload-zeroing-ab) shows no gain above noise from dropping it at any capacity, and a loss at 65536 in the pinned config. Unpinned full runs of the shipped code give 1.12 (S2.5, BDN column, WARN) and 0.995 (this run) on that row.
2. **`net9.0` `SpscRing` `RoundTrip` 64 parity FAIL** (ratio 1.275). Accept, or reopen with a `RoundTrip` disassembly against Relay, the missing Noise rule condition. Its "swings above 1.05 between two full runs" is read here as one run above and one below (0.97, 1.28); if it means both runs above, that condition is not met either.
3. **Drift gate on noise-bound rows.** The CLI compares absolute ns between two runs with `noiseSigma` 0. Between `1ae2fbf` and `b9e277e`, 8 of 42 frozen Relay ring rows moved more than 15 % (7 on `net9.0`, 1 on `net10.0`; 6 of the 8 upward). Options: keep as is; add a noise band; leave sub-2 ns rows out of `gateBenchIds`; or gate ring rows on the in-run Relay ratio only.
4. **Ratio definition.** The methodology says Prim mean / Relay mean; S2.5 used the BDN `Ratio` column. They disagree on one tier: `net9.0` `MpscRing` `TryPublish_Full` 65536 is 1.046 (PASS) by means and 1.07 (WARN, RatioSD 0.21) by BDN. This report uses means.
5. **`net10.0` `UtcNanos` PASS-with-noise.** A persistent PASS-with-noise goes to Libs S1.8 as an owner item (plan Step 2b).
6. **Noise rule and MPSC rows.** Under zeroing Option A the rule can never apply to an `MpscRing` row (methodology). This follows decision 1.

## Endurance

`HfClock_UtcNanos_NeverDecreases_LongRun`, policy `Periodic`/500 ms, 4 readers.

| TFM | duration | reads | publishes | decreases | longest flat run | max deviation vs `DateTime.UtcNow` | verdict |
|---|---|---|---|---|---|---|---|
| `net9.0` | 60 min | 422,257,903,238 | 7,090 | 0 | 3.0 us | 95.7 us | PASS |
| `net10.0` | 60 min | 410,508,267,295 | 7,094 | 0 | 2.9 us | 63.1 us | PASS |

- Asserted: 0 decreases; version delta >= 7200 (3600 publishes); longest flat run <= 600 ms.
- Maximum deviation is recorded only; no assertion covers it.

## Clock CI

Job: `--launchCount 10 --iterationCount 30`, no affinity pin. Each launch mean is one sample; two-sample Welch interval, fractional df.

| TFM | `StopwatchGetTimestamp` ns (sd) | `NowTicks` ns (sd) | `UtcNanos` ns (sd) |
|---|---|---|---|
| `net9.0` (first run, rejected) | 12.243 (0.145) | 14.336 (2.329) | 13.679 (0.256) |
| `net9.0` (re-run) | 14.977 (0.904) | 14.774 (0.889) | 15.113 (0.483) |
| `net10.0` | 12.082 (0.097) | 12.035 (0.109) | 14.020 (0.270) |

| TFM | difference | d ns | 95 % CI | df | verdict |
|---|---|---|---|---|---|
| `net9.0` (first run) | `UtcNanos` - `NowTicks` | -0.658 | [-2.327, 1.012] | 9.22 | INCONCLUSIVE |
| `net9.0` (re-run) | `UtcNanos` - `NowTicks` | 0.339 | [-0.348, 1.026] | 13.89 | INCONCLUSIVE |
| `net10.0` | `UtcNanos` - `NowTicks` | 1.986 | [1.785, 2.186] | 11.86 | PASS-with-noise |
| `net9.0` (first run) | `NowTicks` - `Stopwatch` (control) | 2.093 | [0.426, 3.761] | 9.07 | ratio 1.171, INCONCLUSIVE |
| `net9.0` (re-run) | `NowTicks` - `Stopwatch` (control) | -0.203 | [-1.045, 0.640] | 18.00 | ratio 0.986, INCONCLUSIVE |
| `net10.0` | `NowTicks` - `Stopwatch` (control) | -0.048 | [-0.145, 0.049] | 17.77 | ratio 0.996, PASS |

Why the first `net9.0` run is rejected:
- `NowTicks` launch means are bimodal: 12.29, 12.23, 12.06, 12.15, 14.84, 16.74, 16.86, 17.04, 16.85, 12.28.
- The identical-code control `StopwatchGetTimestamp` stayed tight (11.96 to 12.45).
- Read literally, the rules give PASS for `UtcNanos` (CI upper bound below 2 ns) and FAIL for the `NowTicks` ratio. Neither holds: `UtcNanos` reads the timer and then does more work, so it cannot be cheaper than `NowTicks`.
- Likely cause, not proven: another session's browser test run was using memory and CPU in that window.

`net9.0` re-run (same job, 2026-12-17, ended 17:32): **INCONCLUSIVE**, not admissible.
- The host was not quiet, against the methodology Host rule. CPU read 71 % while the run was queued, 16 % at its start and 43 % at its end (`pace.log`, `all.txt`).
- BDN runs all launches of one method, then all of the next, each in its own window of about 4 minutes. A change in load therefore does **not** cancel between rows.
- The slowdown is uneven: against the first run `Stopwatch` is +22.3 % (12.243 to 14.977), `UtcNanos` +10.5 % (13.679 to 15.113), `NowTicks` +3.1 % (+21 % against its quiet launches at 12.20).
- That unevenness shrinks `UtcNanos` - `NowTicks` to 0.339 ns. The cleaner measurements of the same hot code give 1.5 to 2.0 ns (0.1: 1.557 `net9.0`, 1.750 `net10.0`; this run `net10.0`: 1.986).
- Read literally the numbers give PASS for both gates; neither is claimed. Both `net9.0` clock gates stay open until a quiet-host 10x30 run exists.
- Both runs are kept in the bench history.

`net10.0`: the mean passes and the CI straddles 2.0 ns. `ReadUtcNanos` is not changed to meet the budget.

One-off used (`python -X utf8`):

```python
import json, math, statistics as st
S = 'C:/Development/Libs/.scratch/prim-0-2'

def tq(df, p=0.975):                      # Student t quantile: Simpson integration + bisection
    def cdf(t):
        n = 4000; c = math.gamma((df+1)/2) / (math.sqrt(df*math.pi) * math.gamma(df/2))
        f = lambda x: c * (1 + x*x/df) ** (-(df+1)/2); h = t/n
        return 0.5 + h/3 * (f(0) + f(t) + sum((4 if i % 2 else 2) * f(i*h) for i in range(1, n)))
    a, b = 0, 20
    for _ in range(60):
        m = (a+b)/2
        a, b = (m, b) if cdf(m) < p else (a, m)
    return a

def launches(b):
    g = {}
    for m in b['Measurements']:
        if m['IterationMode'] == 'Workload' and m['IterationStage'] == 'Result':
            g.setdefault(m['LaunchIndex'], []).append(m['Nanoseconds'] / m['Operations'])
    return [st.mean(g[k]) for k in sorted(g)]

def welch(a, b):
    d = st.mean(a) - st.mean(b); va = st.variance(a)/len(a); vb = st.variance(b)/len(b)
    se = math.sqrt(va+vb); df = (va+vb)**2 / (va**2/(len(a)-1) + vb**2/(len(b)-1)); h = tq(df)*se
    return d, d-h, d+h, df

for t, d in [('net9.0', 'net9.0-hfclock'), ('net9.0 re-run', 'net9.0-hfclock-rerun'), ('net10.0', 'net10.0-hfclock')]:
    j = json.load(open(f'{S}/s2-6/{d}/Prim.Benchmarks.Time.HfClockBench-report-full.json', encoding='utf-8-sig'))
    L = {b['Method']: launches(b) for b in j['Benchmarks']}
    for m, v in L.items():
        print(t, m, st.mean(v), st.stdev(v))
    for a, c in [('UtcNanos', 'NowTicks'), ('NowTicks', 'StopwatchGetTimestamp')]:
        print(t, a, c, welch(L[a], L[c]))
```

## Ring parity

Job: `DefaultJob`, one run per TFM, no affinity pin. Ratio = Prim mean / Relay mean; BDN `Ratio` (RatioSD) beside it. Gate on `net9.0`: <= 1.05 PASS, <= 1.15 WARN, above FAIL.

| row | capacity | `net9.0` Prim ns | `net9.0` Relay ns | `net9.0` ratio | `net9.0` BDN (SD) | `net9.0` verdict | `net10.0` ratio | `net10.0` BDN (SD) |
|---|---|---|---|---|---|---|---|---|
| `SpscRing` `RoundTrip` | 64 | 1.842 | 1.444 | 1.275 | 1.28 (0.12) | **FAIL** | 1.211 | 1.21 (0.02) |
| `SpscRing` `RoundTrip` | 1024 | 1.632 | 1.556 | 1.049 | 1.05 (0.04) | PASS | 1.023 | 1.02 (0.02) |
| `SpscRing` `RoundTrip` | 65536 | 1.835 | 1.781 | 1.030 | 1.03 (0.02) | PASS | 0.934 | 1.02 (0.51) |
| `SpscRing` `RoundTrip_Batch32` | 64 | 31.61 | 70.87 | 0.446 | 0.45 (0.01) | PASS | 0.786 | 0.79 (0.02) |
| `SpscRing` `RoundTrip_Batch32` | 1024 | 41.18 | 63.16 | 0.652 | 0.66 (0.05) | PASS | 0.839 | 0.84 (0.03) |
| `SpscRing` `RoundTrip_Batch32` | 65536 | 63.01 | 72.50 | 0.869 | 0.87 (0.02) | PASS | 0.855 | 0.86 (0.01) |
| `SpscRing` `TryConsume_Empty` | 64 | 0.354 | 0.361 | 0.981 | 0.98 (0.03) | PASS | 1.001 | 1.00 (0.02) |
| `SpscRing` `TryConsume_Empty` | 1024 | 0.371 | 0.426 | 0.871 | 0.88 (0.10) | PASS | 0.995 | 0.99 (0.01) |
| `SpscRing` `TryConsume_Empty` | 65536 | 0.346 | 0.347 | 0.999 | 1.00 (0.01) | PASS | 1.009 | 1.01 (0.02) |
| `SpscRing` `TryPublish_Full` | 64 | 0.407 | 0.419 | 0.971 | 0.97 (0.03) | PASS | 0.999 | 1.00 (0.02) |
| `SpscRing` `TryPublish_Full` | 1024 | 0.427 | 0.419 | 1.020 | 1.02 (0.02) | PASS | 0.996 | 1.00 (0.02) |
| `SpscRing` `TryPublish_Full` | 65536 | 0.408 | 0.447 | 0.913 | 0.92 (0.07) | PASS | 1.016 | 1.02 (0.02) |
| `MpscRing` `RoundTrip_NoContention` | 64 | 7.469 | 7.988 | 0.935 | 0.94 (0.02) | PASS | 0.946 | 0.95 (0.02) |
| `MpscRing` `RoundTrip_NoContention` | 1024 | 7.676 | 8.435 | 0.910 | 0.91 (0.02) | PASS | 0.976 | 0.98 (0.04) |
| `MpscRing` `RoundTrip_NoContention` | 65536 | 8.900 | 8.944 | 0.995 | 1.00 (0.02) | PASS | 0.986 | 0.99 (0.08) |
| `MpscRing` `TryConsume_Empty` | 64 | 0.370 | 0.446 | 0.830 | 0.83 (0.02) | PASS | 0.825 | 0.83 (0.01) |
| `MpscRing` `TryConsume_Empty` | 1024 | 0.357 | 0.454 | 0.787 | 0.79 (0.02) | PASS | 0.828 | 0.83 (0.01) |
| `MpscRing` `TryConsume_Empty` | 65536 | 0.373 | 0.442 | 0.844 | 0.84 (0.02) | PASS | 0.824 | 0.82 (0.02) |
| `MpscRing` `TryPublish_Full` | 64 | 0.401 | 0.423 | 0.949 | 0.95 (0.04) | PASS | 0.969 | 0.97 (0.01) |
| `MpscRing` `TryPublish_Full` | 1024 | 0.415 | 0.414 | 1.002 | 1.00 (0.05) | PASS | 1.043 | 1.04 (0.03) |
| `MpscRing` `TryPublish_Full` | 65536 | 0.500 | 0.478 | 1.046 | 1.07 (0.21) | PASS | 0.981 | 0.98 (0.04) |

- `SpscRing` `RoundTrip_Batch32` 64 (0.446): the Relay comparator moved +72 % since `1ae2fbf` (41.14 to 70.87 ns) while Prim moved +9 %. The PASS holds (0.77 against the S2.5 Relay value), but 0.446 is not evidence of the real ratio.
- **FAIL row:** `net9.0` `SpscRing` `RoundTrip` 64, 1.842 ns against 1.444 ns. `net10.0` shows 1.211 on the same row (record only).
- The S2.5 full run gave 0.97 (`net9.0`) and 0.64 (`net10.0`) on this row (BDN column). Ring code is the same apart from XML docs, so the ratio is not stable run to run.
- **Noise rule: not applied.**
  - Two full runs, one above 1.05: available (0.97 at `1ae2fbf`, 1.28 at `b9e277e`).
  - Asm identical to Relay except displacements: **not verified**. No report in `docs/reports` holds a `SpscRing` `RoundTrip` listing.
- `SpscRing` `RoundTrip` 1024 (1.0489) passes at the line.
- `net9.0` `MpscRing` `RoundTrip_NoContention` 65536, the S2.5 WARN (1.12), reads 0.995 here.
- A first `net9.0` ring attempt started at 14:27 and was restarted at 14:41; it left an empty results folder. All numbers come from the 14:41 run.

## Payload zeroing A/B

Job for every number in this section: `net9.0`, `--launchCount 3 --affinity 4` (logical CPU 2), runs interleaved `nozero-1`, `zero-1`, `nozero-2`, `zero-2`. `nozero` is the shipped `MpscRing.cs` (`b9e277e`, Option A). `zero` adds the two `Unsafe.InitBlockUnaligned` lines in `TryConsume` and `TryConsumeBatch`.

Means in ns. The last column is nozero - zero on 6 launch means per arm (both runs pooled), Welch 95 % CI.

| Row | Capacity | nozero-1 | zero-1 | nozero-2 | zero-2 | nozero - zero |
|---|---|---|---|---|---|---|
| Prim `RoundTrip_NoContention` | 64 | 7.358 | 7.518 | 7.440 | 7.431 | -0.07 [-0.24, 0.11] |
| Prim `RoundTrip_NoContention` | 1024 | 7.416 | 7.551 | 7.425 | 7.569 | -0.14 [-0.26, -0.02] |
| Prim `RoundTrip_NoContention` | 65536 | 9.625 | 8.426 | 9.539 | 8.045 | **+1.42 [1.04, 1.79]** |
| `PrimOnly_RoundTrip_Batch32` | 64 | 43.29 | 47.20 | 47.73 | 47.62 | -1.94 [-8.87, 5.00] |
| `PrimOnly_RoundTrip_Batch32` | 1024 | 76.99 | 82.66 | 84.42 | 83.38 | -2.29 [-8.20, 3.62] |
| `PrimOnly_RoundTrip_Batch32` | 65536 | 145.55 | 131.40 | 141.27 | 128.78 | **+12.91 [6.76, 19.07]** |
| Relay control `NoContention` | 64 | 7.397 | 7.579 | 7.370 | 7.482 | -0.15 [-0.24, -0.05] |
| Relay control `NoContention` | 1024 | 7.466 | 7.551 | 7.623 | 7.738 | -0.08 [-0.33, 0.16] |
| Relay control `NoContention` | 65536 | 8.052 | 8.315 | 8.116 | 8.140 | -0.14 [-0.31, 0.02] |

| Prim / Relay, `NoContention` 65536 | run 1 | run 2 |
|---|---|---|
| nozero (shipped) | 1.195 | 1.175 |
| zero | 1.013 | 0.988 |

By the parity tiers, `nozero` falls above 1.15 (FAIL tier) and `zero` within 1.05 (PASS tier). This is not the gated job (pinned, 3 launches), so neither is a gate verdict.

- 64 and 1024: no difference above the noise floor. The Relay control, identical code in both arms, shifts by up to 0.15 ns.
- 65536: zeroing is faster in both pairs, on both rows.
- `Batch32` 64 `nozero` launch means are bimodal (38 to 52 ns).
- S2.5 saw `net9.0` `Batch32` 65536 slow down by 9.1 % with the edit that dropped zeroing. This A/B reproduces a gap of that size from zeroing alone, under this config.

Limits:
- Single-thread round trip: no producer and consumer on separate cores.
- One host, one TFM, one pinned CPU. Not comparable with the unpinned ring run, which puts the shipped code at 0.995 on the 65536 `NoContention` row (S2.5: 1.12).
- The cause of the difference was not investigated.
- Host load was not equal across pairs; the queue waited for load before `nozero-2`.

## Gate breaches

`bench-history-cli.py gate` exits 2. Before the clock re-run it listed 4 breaches; after it, 3 remain (the ring rows). The CLI compares with the previous ingested run of the same (env, bench id): `1ae2fbf` for rings, `22c06c4` for the clock (a 3x30 run; the current one is 10x30).

| TFM | breached row | previous ns | current ns | drift | control | control previous to current | control drift |
|---|---|---|---|---|---|---|---|
| `net9.0` | `SpscRing` `Prim_RoundTrip` 64 | 1.285 | 1.842 | +43.3 % | `Relay_RoundTrip` 64 | 1.330 to 1.444 | +8.6 % |
| `net10.0` | `SpscRing` `Prim_RoundTrip` 64 | 1.341 | 1.625 | +21.2 % | `Relay_RoundTrip` 64 | 2.097 to 1.342 | -36.0 % |
| `net9.0` | `MpscRing` `Prim_TryPublish_Full` 65536 | 0.393 | 0.500 | +27.4 % | `Relay_TryPublish_Full` 65536 | 0.389 to 0.478 | +22.9 % |
| `net9.0` | `HfClockBench.NowTicks` (first run; unresolved, host) | 12.164 | 14.396 | +18.4 % | `StopwatchGetTimestamp` | 12.523 to 12.243 | -2.2 % |

- Ring rows: between `1ae2fbf` and `b9e277e`, `src/Prim/Buffers` and `src/Prim/Time` differ only in XML docs and one test-only accessor in `UtcAnchor`. These breaches compare the same hot code. The bench bodies of all breached rows are unchanged too (`HfClockBench` gained only a job attribute since `22c06c4`, overridden by the 10x30 command line).
- Only the `TryPublish_Full` control moved with its Prim row. The two `RoundTrip` controls did not; the evidence there is that Relay rows are unstable too (decision 3), not that they moved together.
- `NowTicks`: the contaminated run of [Clock CI](#clock-ci). After the re-run the CLI compares 14.779 with 14.396 ns and passes, which proves nothing for this row. By hand against the 0.1 baseline: 12.164 to 14.779 ns, +21.5 %, above the 15 % line; the identical-code control moved 12.523 to 15.001 ns, +19.8 %, so the host moved and not the code.
- **Next `net9.0` clock drift check is by hand against `22c06c4`** (`NowTicks` 12.164, `UtcNanos` 13.721 ns). The contaminated re-run (14.779, 15.132) is now the CLI's previous run, so a regression of about 20 % could pass `gate`.
- **Baseline flags.** The four `b9e277e` ring runs were ingested with `--baseline`, although the rings already had a baseline (plan Task 13 Step 3 allows the flag only where none exists). They hold the parity FAIL and the drift breaches, so the by-hand `pack` check must use `1ae2fbf` for the rings and `22c06c4` for the clock, not the latest flagged run.
- A further 10 gated `net9.0` rows are in the WARN tier (5 to 15 %), `UtcNanos` of the clock re-run among them; none on `net10.0`.
- `SeqLockBench.PrimRead` and `FixedStringBench.Length16` were not re-run, so their drift is not evaluated.

## Record-only rows

All read 0 B/op under `MemoryDiagnoser`. No verdict.

| Row | SHA | `net9.0` ns | `net10.0` ns |
|---|---|---|---|
| `SpinWaiter` `BusySpin_Wait` | `b9e277e` | 40.71 | 39.74 |
| `SpinWaiter` `SpinThenYield_Wait` | `b9e277e` | 288.23 | 294.78 |
| `MpscRingContendedBench`, 2 producers (per item) | `1ae2fbf` | 36.45 | 38.04 |
| `MpscRingContendedBench`, 4 producers (per item) | `1ae2fbf` | 35.30 | 37.42 |
| `Unid.NewId`, `SystemClock` | `363da0a` | 24.54 | 24.00 |
| `Unid.NewId`, `ManualClock` | `363da0a` | 6.84 | 7.18 |
| `FixedPoint` `Multiply` fast path | `363da0a` | 2.35 | 2.74 |
| `FixedPoint` `Multiply` `Int128` path | `363da0a` | 38.27 | 7.42 |
| `FixedPoint` `Divide` fast path | `363da0a` | 2.22 | 2.53 |
| `FixedPoint` `Divide` `Int128` path | `363da0a` | 55.33 | 8.18 |

`src/Prim/Identity` and `src/Prim/Numerics` differ only in comments between `363da0a` and `b9e277e`.

## Percentiles

**Iteration-mean percentiles (BDN); not per-op tails.** Cells are P50 / P95 / P100 in ns, from `Statistics.Percentiles` (after BDN outlier removal). Job settings differ between suites.

Measurement source for p99 / p99.9 budgets is still open: BDN reports percentiles over iteration means, and QPC resolution is 100 ns. Libs S1.9 picks the source (TSC-batched sampling or Metrics `HdrHistogram` in a consumer) before budgets are set.

TFM is taken from each file's runtime field. `s2-5/after/net9.0` holds copies of `net10.0` results for every suite except `MpscRingBench`; they are counted once, as `net10.0`.

### Rings

| row, capacity | S2.5 `net9.0` (`1ae2fbf`) | S2.5 `net10.0` (`1ae2fbf`) | S2.6 `net9.0` (`b9e277e`) | S2.6 `net10.0` (`b9e277e`) |
|---|---|---|---|---|
| `SpscRingBench.Relay_RoundTrip` 64 | 1.323 / 1.370 / 1.370 | 2.093 / 2.150 / 2.150 | 1.437 / 1.614 / 1.699 | 1.340 / 1.359 / 1.367 |
| `SpscRingBench.Prim_RoundTrip` 64 | 1.285 / 1.291 / 1.291 | 1.345 / 1.372 / 1.380 | 1.855 / 2.036 / 2.064 | 1.625 / 1.659 / 1.659 |
| `SpscRingBench.Relay_RoundTrip` 1024 | 1.382 / 1.399 / 1.407 | 1.465 / 1.506 / 1.513 | 1.552 / 1.589 / 1.638 | 1.480 / 1.518 / 1.540 |
| `SpscRingBench.Prim_RoundTrip` 1024 | 1.433 / 1.512 / 1.521 | 1.485 / 1.565 / 1.586 | 1.623 / 1.758 / 1.773 | 1.510 / 1.566 / 1.572 |
| `SpscRingBench.Relay_RoundTrip` 65536 | 4.187 / 5.445 / 5.678 | 3.487 / 4.406 / 4.773 | 1.783 / 1.804 / 1.812 | 3.222 / 4.625 / 4.748 |
| `SpscRingBench.Prim_RoundTrip` 65536 | 2.601 / 4.856 / 6.467 | 3.639 / 4.356 / 4.548 | 1.828 / 1.871 / 1.882 | 2.586 / 4.843 / 5.337 |
| `SpscRingBench.Relay_RoundTrip_Batch32` 64 | 41.11 / 41.30 / 41.32 | 35.14 / 36.15 / 36.75 | 70.69 / 71.95 / 71.99 | 36.19 / 36.93 / 37.27 |
| `SpscRingBench.Prim_RoundTrip_Batch32` 64 | 28.92 / 29.22 / 29.23 | 27.49 / 28.35 / 28.84 | 31.55 / 32.34 / 32.37 | 28.39 / 28.61 / 28.65 |
| `SpscRingBench.Relay_RoundTrip_Batch32` 1024 | 53.05 / 55.66 / 56.08 | 47.70 / 49.22 / 49.29 | 62.88 / 71.49 / 75.73 | 45.18 / 47.39 / 48.10 |
| `SpscRingBench.Prim_RoundTrip_Batch32` 1024 | 38.92 / 39.78 / 39.87 | 39.80 / 41.73 / 42.07 | 41.26 / 42.30 / 42.43 | 37.95 / 38.95 / 39.10 |
| `SpscRingBench.Relay_RoundTrip_Batch32` 65536 | 60.36 / 61.11 / 61.17 | 71.24 / 72.48 / 72.63 | 72.36 / 74.15 / 75.50 | 67.68 / 69.17 / 69.32 |
| `SpscRingBench.Prim_RoundTrip_Batch32` 65536 | 60.59 / 61.56 / 61.70 | 58.49 / 60.31 / 60.69 | 62.71 / 64.65 / 65.19 | 57.92 / 58.70 / 58.84 |
| `SpscRingBench.Relay_TryConsume_Empty` 64 | 0.332 / 0.347 / 0.348 | 0.330 / 0.335 / 0.336 | 0.358 / 0.378 / 0.393 | 0.334 / 0.343 / 0.344 |
| `SpscRingBench.Prim_TryConsume_Empty` 64 | 0.337 / 0.345 / 0.345 | 0.331 / 0.335 / 0.337 | 0.354 / 0.359 / 0.362 | 0.334 / 0.338 / 0.339 |
| `SpscRingBench.Relay_TryConsume_Empty` 1024 | 0.329 / 0.334 / 0.337 | 0.332 / 0.340 / 0.341 | 0.425 / 0.494 / 0.508 | 0.332 / 0.339 / 0.341 |
| `SpscRingBench.Prim_TryConsume_Empty` 1024 | 0.327 / 0.336 / 0.337 | 0.339 / 0.345 / 0.348 | 0.365 / 0.416 / 0.433 | 0.332 / 0.336 / 0.337 |
| `SpscRingBench.Relay_TryConsume_Empty` 65536 | 0.327 / 0.333 / 0.337 | 0.348 / 0.356 / 0.358 | 0.346 / 0.349 / 0.349 | 0.325 / 0.329 / 0.331 |
| `SpscRingBench.Prim_TryConsume_Empty` 65536 | 0.337 / 0.343 / 0.344 | 0.343 / 0.355 / 0.358 | 0.346 / 0.348 / 0.349 | 0.327 / 0.337 / 0.339 |
| `SpscRingBench.Relay_TryPublish_Full` 64 | 0.393 / 0.422 / 0.455 | 0.416 / 0.449 / 0.456 | 0.417 / 0.436 / 0.447 | 0.398 / 0.405 / 0.410 |
| `SpscRingBench.Prim_TryPublish_Full` 64 | 0.388 / 0.393 / 0.394 | 0.402 / 0.407 / 0.408 | 0.409 / 0.415 / 0.422 | 0.395 / 0.412 / 0.414 |
| `SpscRingBench.Relay_TryPublish_Full` 1024 | 0.386 / 0.398 / 0.401 | 0.405 / 0.413 / 0.416 | 0.418 / 0.427 / 0.431 | 0.396 / 0.409 / 0.414 |
| `SpscRingBench.Prim_TryPublish_Full` 1024 | 0.390 / 0.402 / 0.405 | 0.401 / 0.418 / 0.421 | 0.424 / 0.439 / 0.440 | 0.395 / 0.406 / 0.408 |
| `SpscRingBench.Relay_TryPublish_Full` 65536 | 0.382 / 0.384 / 0.384 | 0.401 / 0.411 / 0.412 | 0.442 / 0.512 / 0.528 | 0.388 / 0.392 / 0.393 |
| `SpscRingBench.Prim_TryPublish_Full` 65536 | 0.382 / 0.388 / 0.389 | 0.401 / 0.408 / 0.409 | 0.404 / 0.431 / 0.435 | 0.395 / 0.402 / 0.406 |
| `MpscRingBench.PrimOnly_RoundTrip_Batch32` 64 | 52.95 / 56.61 / 57.55 | 50.55 / 52.89 / 53.68 | 47.22 / 48.40 / 48.83 | 51.63 / 52.85 / 52.85 |
| `MpscRingBench.PrimOnly_RoundTrip_Batch32` 1024 | 88.72 / 92.01 / 92.29 | 87.13 / 89.18 / 89.56 | 87.51 / 92.23 / 93.49 | 89.93 / 94.48 / 96.92 |
| `MpscRingBench.PrimOnly_RoundTrip_Batch32` 65536 | 141.11 / 144.85 / 151.91 | 141.42 / 145.14 / 146.66 | 140.13 / 144.64 / 145.57 | 139.95 / 144.21 / 144.60 |
| `MpscRingBench.Relay_RoundTrip_NoContention` 64 | 7.412 / 7.450 / 7.459 | 8.799 / 8.913 / 8.938 | 7.986 / 8.146 / 8.147 | 7.773 / 8.111 / 8.169 |
| `MpscRingBench.Prim_RoundTrip_NoContention` 64 | 7.192 / 7.250 / 7.285 | 7.162 / 7.194 / 7.202 | 7.432 / 7.669 / 7.734 | 7.396 / 7.566 / 7.587 |
| `MpscRingBench.Relay_RoundTrip_NoContention` 1024 | 7.715 / 7.818 / 7.856 | 8.325 / 8.511 / 8.603 | 8.411 / 8.670 / 8.720 | 8.005 / 8.223 / 8.243 |
| `MpscRingBench.Prim_RoundTrip_NoContention` 1024 | 7.281 / 7.326 / 7.327 | 7.767 / 8.202 / 8.246 | 7.648 / 7.853 / 7.977 | 7.785 / 8.429 / 8.573 |
| `MpscRingBench.Relay_RoundTrip_NoContention` 65536 | 8.891 / 10.31 / 10.86 | 8.242 / 8.779 / 9.168 | 8.963 / 9.146 / 9.291 | 8.725 / 9.868 / 10.16 |
| `MpscRingBench.Prim_RoundTrip_NoContention` 65536 | 10.03 / 10.75 / 11.29 | 9.013 / 9.431 / 9.517 | 8.847 / 9.129 / 9.211 | 8.435 / 9.683 / 9.939 |
| `MpscRingBench.Relay_TryConsume_Empty` 64 | 0.428 / 0.429 / 0.430 | 0.435 / 0.454 / 0.457 | 0.445 / 0.454 / 0.456 | 0.450 / 0.456 / 0.458 |
| `MpscRingBench.Prim_TryConsume_Empty` 64 | 0.354 / 0.360 / 0.360 | 0.362 / 0.368 / 0.368 | 0.371 / 0.380 / 0.385 | 0.373 / 0.375 / 0.375 |
| `MpscRingBench.Relay_TryConsume_Empty` 1024 | 0.431 / 0.433 / 0.433 | 0.446 / 0.459 / 0.464 | 0.452 / 0.476 / 0.483 | 0.444 / 0.449 / 0.450 |
| `MpscRingBench.Prim_TryConsume_Empty` 1024 | 0.356 / 0.361 / 0.362 | 0.381 / 0.406 / 0.412 | 0.357 / 0.363 / 0.363 | 0.367 / 0.374 / 0.375 |
| `MpscRingBench.Relay_TryConsume_Empty` 65536 | 0.434 / 0.438 / 0.438 | 0.448 / 0.470 / 0.471 | 0.443 / 0.447 / 0.448 | 0.439 / 0.452 / 0.456 |
| `MpscRingBench.Prim_TryConsume_Empty` 65536 | 0.358 / 0.363 / 0.364 | 0.362 / 0.371 / 0.374 | 0.369 / 0.387 / 0.394 | 0.361 / 0.370 / 0.371 |
| `MpscRingBench.Relay_TryPublish_Full` 64 | 0.394 / 0.397 / 0.399 | 0.403 / 0.411 / 0.412 | 0.418 / 0.455 / 0.464 | 0.401 / 0.408 / 0.410 |
| `MpscRingBench.Prim_TryPublish_Full` 64 | 0.393 / 0.398 / 0.400 | 0.402 / 0.415 / 0.418 | 0.402 / 0.409 / 0.412 | 0.389 / 0.392 / 0.393 |
| `MpscRingBench.Relay_TryPublish_Full` 1024 | 0.396 / 0.401 / 0.402 | 0.407 / 0.420 / 0.427 | 0.409 / 0.451 / 0.476 | 0.391 / 0.400 / 0.400 |
| `MpscRingBench.Prim_TryPublish_Full` 1024 | 0.392 / 0.398 / 0.398 | 0.420 / 0.455 / 0.461 | 0.412 / 0.437 / 0.441 | 0.407 / 0.430 / 0.444 |
| `MpscRingBench.Relay_TryPublish_Full` 65536 | 0.388 / 0.393 / 0.395 | 0.407 / 0.407 / 0.408 | 0.450 / 0.625 / 0.678 | 0.407 / 0.461 / 0.474 |
| `MpscRingBench.Prim_TryPublish_Full` 65536 | 0.392 / 0.402 / 0.402 | 0.417 / 0.419 / 0.420 | 0.484 / 0.645 / 0.669 | 0.403 / 0.418 / 0.419 |

### `MpscRing` `Batch32` before and after the S2.5 edits (`--launchCount 3`)

| row, capacity | `net9.0` before (`918ebab`) | `net9.0` after (`1ae2fbf`) | `net10.0` before (`918ebab`) | `net10.0` after (`1ae2fbf`) |
|---|---|---|---|---|
| `MpscRingBench.PrimOnly_RoundTrip_Batch32` 64 | 87.01 / 92.84 / 93.60 | 51.25 / 52.53 / 52.70 | 82.58 / 125.27 / 125.84 | 45.01 / 53.41 / 53.78 |
| `MpscRingBench.PrimOnly_RoundTrip_Batch32` 1024 | 91.90 / 94.46 / 95.03 | 86.62 / 89.41 / 90.12 | 106.12 / 114.79 / 115.21 | 87.99 / 90.19 / 92.11 |
| `MpscRingBench.PrimOnly_RoundTrip_Batch32` 65536 | 126.02 / 144.60 / 155.62 | 138.50 / 144.29 / 145.99 | 146.35 / 177.17 / 187.47 | 137.12 / 141.91 / 145.91 |

### Other suites

The `net9.0` `HfClockBench` rows come from the inadmissible re-run ([Clock CI](#clock-ci)); do not use them as reference values.

| row, parameter | SHA | `net9.0` | `net10.0` |
|---|---|---|---|
| `SeqLockBench.PlainRead` | `227dfe1` | 0.415 / 0.434 / 0.449 | 0.423 / 0.441 / 0.452 |
| `SeqLockBench.PrimRead` | `227dfe1` | 0.439 / 0.451 / 0.463 | 0.452 / 0.479 / 0.487 |
| `SeqLockBench.WaveRead` | `227dfe1` | 9.356 / 9.651 / 9.816 | 9.633 / 10.22 / 10.46 |
| `SeqLockBench.WriteRound` | `227dfe1` | 12.70 / 13.14 / 13.47 | 13.30 / 13.78 / 14.09 |
| `FixedStringBench.Length16` 0 | `227dfe1` | 1.585 / 1.735 / 1.758 | 1.728 / 2.185 / 2.273 |
| `FixedStringBench.Length32` 0 | `227dfe1` | 1.584 / 1.655 / 1.710 | 1.747 / 1.954 / 2.026 |
| `FixedStringBench.Equals16` 0 | `227dfe1` | 0.967 / 0.996 / 1.021 | 0.948 / 1.250 / 1.354 |
| `FixedStringBench.Length16` 8 | `227dfe1` | 1.550 / 1.598 / 1.611 | 1.731 / 2.115 / 2.270 |
| `FixedStringBench.Length32` 8 | `227dfe1` | 1.485 / 1.501 / 1.522 | 1.693 / 1.792 / 1.802 |
| `FixedStringBench.Equals16` 8 | `227dfe1` | 0.927 / 0.989 / 1.015 | 0.892 / 1.046 / 1.156 |
| `FixedStringBench.Length16` 16 | `227dfe1` | 1.428 / 1.481 / 1.494 | 1.523 / 1.641 / 1.775 |
| `FixedStringBench.Length32` 16 | `227dfe1` | 1.935 / 1.997 / 2.040 | 1.936 / 2.390 / 2.793 |
| `FixedStringBench.Equals16` 16 | `227dfe1` | 0.912 / 0.958 / 0.996 | 0.982 / 1.123 / 1.254 |
| `SeqLockBench.WriteRound` | `63cbf6a` | 12.58 / 13.09 / 13.48 | 12.73 / 13.21 / 13.35 |
| `UnidBench.NewId_SystemClock` | `363da0a` | 24.54 / 25.15 / 25.46 | 24.17 / 24.76 / 25.19 |
| `UnidBench.NewId_ManualClock` | `363da0a` | 6.850 / 7.170 / 7.267 | 7.189 / 7.331 / 7.404 |
| `FixedPointBench.Multiply_FastPath` | `363da0a` | 2.314 / 2.585 / 2.663 | 2.727 / 2.868 / 2.909 |
| `FixedPointBench.Multiply_Int128Path` | `363da0a` | 37.62 / 40.88 / 42.89 | 7.655 / 8.760 / 8.987 |
| `FixedPointBench.Divide_FastPath` | `363da0a` | 2.218 / 2.291 / 2.331 | 2.546 / 2.758 / 2.899 |
| `FixedPointBench.Divide_Int128Path` | `363da0a` | 60.81 / 65.10 / 66.56 | 8.481 / 9.062 / 9.430 |
| `MpscRingContendedBench.Drain` 2 | `1ae2fbf` | 36.23 / 37.39 / 37.48 | 38.22 / 38.63 / 38.67 |
| `MpscRingContendedBench.Drain` 4 | `1ae2fbf` | 35.30 / 36.09 / 36.34 | 37.37 / 38.12 / 38.21 |
| `PrimMpscRoundTripDisasm.PublishConsume` | `1ae2fbf` | 6.635 / 6.726 / 6.736 | 6.586 / 6.645 / 6.652 |
| `PrimSpscBatchDisasm.PublishBatch32` | `1ae2fbf` | 38.75 / 39.27 / 39.29 | 37.82 / 41.83 / 44.11 |
| `RelaySpscBatchDisasm.PublishBatch32` | `1ae2fbf` | 50.75 / 52.70 / 54.14 | 57.71 / 59.76 / 59.81 |
| `HfClockBench.StopwatchGetTimestamp` | `b9e277e` | 15.24 / 15.75 / 16.09 | 12.07 / 12.43 / 12.91 |
| `HfClockBench.NowTicks` | `b9e277e` | 15.03 / 15.92 / 16.50 | 12.01 / 12.42 / 12.90 |
| `HfClockBench.UtcNanos` | `b9e277e` | 14.93 / 16.51 / 17.38 | 14.05 / 14.54 / 15.38 |
| `SpinWaiterBench.BusySpin_Wait` | `b9e277e` | 40.63 / 41.60 / 41.64 | 39.40 / 41.26 / 41.39 |
| `SpinWaiterBench.SpinThenYield_Wait` | `b9e277e` | 287.81 / 291.77 / 293.33 | 293.76 / 303.46 / 306.02 |

## `metron coverage`

`N/A — metron CLI not on PATH` (`command -v metron` exits 1). Carried to Libs S1.8.

## Deferrals

| Residual | Status after S2.6 | Owner |
|---|---|---|
| ARM64 disassembly of the rings and `SeqLock` | open; x64 evidence only | Libs S1.8 |
| p99 / p99.9 per-op budgets | open; iteration-mean percentiles recorded above | Libs S1.9 |
| Linux full-path proof of `ThreadAffinity` | open; hosted run `49816871345` recorded ([S2.4](2026-12-16-s2-4-linux-affinity-evidence.md)), the early-return branch is still not shown | Libs S1.8, if the owner wants more |
| `NativeBuffer` unlock-on-free and Linux `mlock` | open, unchanged | post-1.0.0, on a consumer request |
| `metron coverage` | `N/A` | Libs S1.8 |
| Endurance re-run on the 1.0.0 candidate | test landed, first run recorded (PASS) | Libs S1.9 |

Related Linux evidence, `CpuTopology` (`sysconf`): hosted run `49858199175` (commit `162fe0b`, `ubuntu-26.04`) passed 150, skipped 0 per TFM. It includes `CpuTopology_QueryNative_OnWindowsAndLinux_ReturnsPositive`, which asserts `QueryNative() > 0` and returns early only on other operating systems. `src/Prim/Threading` and its tests are unchanged from `162fe0b` to `b9e277e`.
