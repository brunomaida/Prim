---
type: report
status: approved
solution: Prim
---

# Prim Linux affinity evidence (S2.4)

Hosted evidence for the Linux branch of `ThreadAffinity`, from [the 0.2 plan](../superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md) Task 7. The hosted workflow is non-gating (C2).

## Run

`gh run view 49816871345 -R brunomaida/Prim --log`: `Build & Test`, push to `develop`, head `a14f72a9df26c5fc54f821c816f771a3a3518c54`, conclusion `success`.

```
2026-12-16T14:13:53.4563083Z Image: ubuntu-26.04
2026-12-16T14:14:45.3547410Z Passed!  - Failed:     0, Passed:   148, Skipped:     0, Total:   148, Duration: 7 s - Prim.Tests.dll (net10.0)
2026-12-16T14:14:51.1705481Z Passed!  - Failed:     0, Passed:   148, Skipped:     0, Total:   148, Duration: 6 s - Prim.Tests.dll (net9.0)
```

S2.4 branch push log: N/A, the branch was not pushed.

## Tests in the run

All names are `ThreadAffinity_*` in `tests/Prim.Tests/Threading/ThreadAffinityTests.cs`.

| Test | Reaches the Linux `sched_setaffinity` call | What the pass shows |
|---|---|---|
| `Cpu64_ReturnsUnsupported` | No: returns before the OS dispatch | The range guard only |
| `NegativeCpu_ReturnsInvalidCpu` | No: returns before the OS dispatch | The range guard only |
| `FirstAllowedCpu_ReturnsOk` | Yes, unless the process mask has no CPU in 0-63 (early return) | `Ok` when the call ran |
| `TryPin_NeverThrows(0)`, `(63)` | Yes | No throw and a defined result, not a specific one |
| `CpuOutsideProcessAffinity_ReturnsInvalidCpu` | Only if a CPU index in 0-63 lies past the possible CPUs | `InvalidCpu` when the call ran |

The plan names `Cpu0_ReturnsOkOnWindowsAndLinux`. No test has that name; `FirstAllowedCpu_ReturnsOk` covers that case.

## What a pass cannot rule out

`CpuOutsideProcessAffinity_ReturnsInvalidCpu` returns early on Linux when the highest index in `/sys/devices/system/cpu/possible` is 63 or more, or when that file cannot be read or parsed. The log does not show which path ran.

## Not covered by this run

The `sysconf` branch of `CpuTopology.LogicalCount` is newer than the run. It has no Linux evidence until a hosted run includes it.

## Deferral

| Residual | Why not in 0.2 | Owner |
|---|---|---|
| Linux full-path proof of `ThreadAffinity` | hosted ubuntu run is green (run `49816871345`), but it cannot show which branch an early-return test took; WSL is disabled here | Task 7 records the hosted evidence; a dedicated Linux run goes to Libs S1.8 if the owner wants more |
