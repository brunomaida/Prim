---
adr: none
---

### feature/261215-0-s1-4-threading-affinity — 2026-12-15

#### Added
- `ThreadAffinity.TryPin` with the `AffinityResult` outcome enum.
- `SpinWaiter` per-caller wait struct with `SpinPolicy`.

#### Perf
Perf: none — no benchmark in this leaf; SpinWaiter is a per-caller struct, no shared state
