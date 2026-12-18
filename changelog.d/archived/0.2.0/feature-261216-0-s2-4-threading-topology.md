---
adr: none
---

### feature/261216-0-s2-4-threading-topology — 2026-12-16

#### Added
- `Prim.Threading.CpuTopology.LogicalCount`: online logical processors across all groups, falling back to `Environment.ProcessorCount`.
- Linux affinity evidence for `ThreadAffinity` from the hosted ubuntu run.

#### Perf
- Perf: none — one native query per process, cached in a static readonly field; no existing path changed.
