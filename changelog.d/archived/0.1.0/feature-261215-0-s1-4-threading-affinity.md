---
adr: none
---

### feature/261215-0-s1-4-threading-affinity — 2026-12-15

#### Added
- `ThreadAffinity.TryPin` with the `AffinityResult` outcome enum.
- `SpinWaiter` per-caller wait struct with `SpinPolicy`.

#### Perf
Perf: estimated — SpinWaiter is an allocation-free per-caller struct (asserted 0 B by test); no benchmark in this leaf
