# Implementation Report — s2-4-threading-topology

- **Branch:** `feature/261216-0-s2-4-threading-topology`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-16 13:55 → 2026-12-16 14:08
- **Status:** `final`
- **Gerado em:** 2026-12-16 14:08

## Resumo

`Prim.Threading.CpuTopology.LogicalCount`: online logical processors across all groups, falling back to `Environment.ProcessorCount`.

## Mudanças

### Added (4)

- `changelog.d/feature-261216-0-s2-4-threading-topology.md` (+12/-0, doc)
- `docs/reports/2026-12-16-s2-4-linux-affinity-evidence.md` (+49/-0, doc)
- `src/Prim/Threading/CpuTopology.cs` (+56/-0, src)
- `tests/Prim.Tests/Threading/CpuTopologyTests.cs` (+27/-0, test)

### Changed (4)

- `docs/_index.md` (+2/-2, doc)
- `docs/roadmap.data.json` (+5/-5, doc)
- `docs/roadmap.md` (+1/-1, doc)
- `src/Prim/PublicAPI.Unshipped.txt` (+2/-0, other)

### Changelog fragment

**feature/261216-0-s2-4-threading-topology — 2026-12-16:**
- `Prim.Threading.CpuTopology.LogicalCount`: online logical processors across all groups, falling back to `Environment.ProcessorCount`.
- Linux affinity evidence for `ThreadAffinity` from the hosted ubuntu run.
- Perf: none — one native query per process, cached in a static readonly field; no existing path changed.

## Arquivos tocados

### src (1)

- [`src/Prim/Threading/CpuTopology.cs`](../../../src/Prim/Threading/CpuTopology.cs) — A (+56/-0)

### test (1)

- [`tests/Prim.Tests/Threading/CpuTopologyTests.cs`](../../../tests/Prim.Tests/Threading/CpuTopologyTests.cs) — A (+27/-0)

### doc (5)

- [`changelog.d/feature-261216-0-s2-4-threading-topology.md`](../../../changelog.d/feature-261216-0-s2-4-threading-topology.md) — A (+12/-0)
- [`docs/_index.md`](../../_index.md) — M (+2/-2)
- [`docs/reports/2026-12-16-s2-4-linux-affinity-evidence.md`](../../reports/2026-12-16-s2-4-linux-affinity-evidence.md) — A (+49/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+5/-5)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-1)

### other (1)

- [`src/Prim/PublicAPI.Unshipped.txt`](../../../src/Prim/PublicAPI.Unshipped.txt) — M (+2/-0)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 2

**Arquivos:**
- [`tests/Prim.Tests/Threading/CpuTopologyTests.cs`](../../../tests/Prim.Tests/Threading/CpuTopologyTests.cs)

## Commits ↔ changelog

- **feature/261216-0-s2-4-threading-topology — 2026-12-16:** `Prim.Threading.CpuTopology.LogicalCount`: online logical processors across all groups, falling back to `Environment.ProcessorCount`.
  - [`034fad1`](https://github.com/brunomaida/Prim/commit/034fad173e783785cccd3fdf80d403973d443602) feat(S2.4): add CpuTopology and record Linux affinity evidence (S2.4 Task 7)
  - [`69a6c6c`](https://github.com/brunomaida/Prim/commit/69a6c6c427aae7a8c86ba4f3bca81daf2be58fce) docs: changelog fragment for feature-261216-0-s2-4-threading-topology
- **feature/261216-0-s2-4-threading-topology — 2026-12-16:** Linux affinity evidence for `ThreadAffinity` from the hosted ubuntu run.
  - [`034fad1`](https://github.com/brunomaida/Prim/commit/034fad173e783785cccd3fdf80d403973d443602) feat(S2.4): add CpuTopology and record Linux affinity evidence (S2.4 Task 7)
- **feature/261216-0-s2-4-threading-topology — 2026-12-16:** Perf: none — one native query per process, cached in a static readonly field; no existing path changed.
  - [`5aa515c`](https://github.com/brunomaida/Prim/commit/5aa515c65d541915c10c297c67380f6f936417ad) fix(S2.4): expose the native CPU query to tests (S2.4 Task 7)

### Todos os commits

- [`85fc0db`](https://github.com/brunomaida/Prim/commit/85fc0db60136bc63c22b11df20a89390cc1c78e6) docs(S2.4): open row (S2.4 Task 7)
- [`034fad1`](https://github.com/brunomaida/Prim/commit/034fad173e783785cccd3fdf80d403973d443602) feat(S2.4): add CpuTopology and record Linux affinity evidence (S2.4 Task 7)
- [`5aa515c`](https://github.com/brunomaida/Prim/commit/5aa515c65d541915c10c297c67380f6f936417ad) fix(S2.4): expose the native CPU query to tests (S2.4 Task 7)
- [`69a6c6c`](https://github.com/brunomaida/Prim/commit/69a6c6c427aae7a8c86ba4f3bca81daf2be58fce) docs: changelog fragment for feature-261216-0-s2-4-threading-topology

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
