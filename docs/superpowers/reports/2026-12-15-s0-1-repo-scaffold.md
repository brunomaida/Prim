# Implementation Report — s0-1-repo-scaffold

- **Branch:** `chore/261215-0-s0-1-repo-scaffold`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-15 15:21 → 2026-12-15 15:49
- **Status:** `final`
- **Gerado em:** 2026-12-15 15:51

## Resumo

Prim repo scaffold: solution, `net9.0;net10.0` build props, central package pins with lock files, and the doc tree.

## Mudanças

### Added (36)

- `.claude/config/path-tiers.json` (+8/-0, config)
- `.github/workflows/build.yml` (+22/-0, config)
- `.github/workflows/release.yml` (+21/-0, config)
- `.gitignore` (+482/-0, other)
- `.obsidian/app.json` (+1/-0, config)
- `CHANGELOG.md` (+5/-0, doc)
- `CLAUDE.md` (+78/-0, doc)
- `Directory.Build.props` (+15/-0, config)
- `Directory.Packages.props` (+15/-0, config)
- `NuGet.config` (+7/-0, config)
- `Prim.sln` (+73/-0, build)
- `README.md` (+12/-0, doc)
- `benchmarks/Prim.Benchmarks/Prim.Benchmarks.csproj` (+12/-0, build)
- `benchmarks/Prim.Benchmarks/Program.cs` (+3/-0, src)
- `benchmarks/Prim.Benchmarks/packages.lock.json` (+337/-0, config)
- `changelog.d/.gitkeep` (+0/-0, doc)
- `changelog.d/chore-261215-0-s0-1-repo-scaffold.md` (+12/-0, doc)
- `docs/TOPOLOGY.md` (+34/-0, doc)
- `docs/_index.md` (+25/-0, doc)
- `docs/architecture-decisions.md` (+12/-0, doc)
- `docs/bench-methodology.md` (+18/-0, doc)
- `docs/reports/bench-history/bench-history.json` (+6/-0, doc)
- `docs/reports/bench-history/bench-history.md` (+10/-0, doc)
- `docs/roadmap.config.json` (+7/-0, doc)
- `docs/roadmap.data.json` (+72/-0, doc)
- `docs/roadmap.md` (+16/-0, doc)
- `docs/superpowers/plans/.gitkeep` (+0/-0, doc)
- `docs/superpowers/specs/.gitkeep` (+0/-0, test)
- `docs/text-specs/.gitkeep` (+0/-0, doc)
- `src/Prim/Prim.csproj` (+18/-0, build)
- `src/Prim/PublicAPI.Shipped.txt` (+1/-0, other)
- `src/Prim/PublicAPI.Unshipped.txt` (+1/-0, other)
- `src/Prim/packages.lock.json` (+21/-0, config)
- `tests/Prim.Tests/Prim.Tests.csproj` (+15/-0, test)
- `tests/Prim.Tests/ScaffoldTests.cs` (+17/-0, test)
- `tests/Prim.Tests/packages.lock.json` (+241/-0, test)

### Changelog fragment

**chore/261215-0-s0-1-repo-scaffold — 2026-12-15:**
- Prim repo scaffold: solution, `net9.0;net10.0` build props, central package pins with lock files, and the doc tree.
- Wiring W1-W4 by hand: roadmap row S0.1, TOPOLOGY, bench-history stub, `changelog.d/`.

## Arquivos tocados

### src (1)

- [`benchmarks/Prim.Benchmarks/Program.cs`](../../../benchmarks/Prim.Benchmarks/Program.cs) — A (+3/-0)

### test (4)

- [`docs/superpowers/specs/.gitkeep`](../specs/.gitkeep) — A (+0/-0)
- [`tests/Prim.Tests/Prim.Tests.csproj`](../../../tests/Prim.Tests/Prim.Tests.csproj) — A (+15/-0)
- [`tests/Prim.Tests/ScaffoldTests.cs`](../../../tests/Prim.Tests/ScaffoldTests.cs) — A (+17/-0)
- [`tests/Prim.Tests/packages.lock.json`](../../../tests/Prim.Tests/packages.lock.json) — A (+241/-0)

### doc (16)

- [`CHANGELOG.md`](../../../CHANGELOG.md) — A (+5/-0)
- [`CLAUDE.md`](../../../CLAUDE.md) — A (+78/-0)
- [`README.md`](../../../README.md) — A (+12/-0)
- [`changelog.d/.gitkeep`](../../../changelog.d/.gitkeep) — A (+0/-0)
- [`changelog.d/chore-261215-0-s0-1-repo-scaffold.md`](../../../changelog.d/chore-261215-0-s0-1-repo-scaffold.md) — A (+12/-0)
- [`docs/TOPOLOGY.md`](../../TOPOLOGY.md) — A (+34/-0)
- [`docs/_index.md`](../../_index.md) — A (+25/-0)
- [`docs/architecture-decisions.md`](../../architecture-decisions.md) — A (+12/-0)
- [`docs/bench-methodology.md`](../../bench-methodology.md) — A (+18/-0)
- [`docs/reports/bench-history/bench-history.json`](../../reports/bench-history/bench-history.json) — A (+6/-0)
- [`docs/reports/bench-history/bench-history.md`](../../reports/bench-history/bench-history.md) — A (+10/-0)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — A (+7/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — A (+72/-0)
- [`docs/roadmap.md`](../../roadmap.md) — A (+16/-0)
- [`docs/superpowers/plans/.gitkeep`](../plans/.gitkeep) — A (+0/-0)
- [`docs/text-specs/.gitkeep`](../../text-specs/.gitkeep) — A (+0/-0)

### config (9)

- [`.claude/config/path-tiers.json`](../../../.claude/config/path-tiers.json) — A (+8/-0)
- [`.github/workflows/build.yml`](../../../.github/workflows/build.yml) — A (+22/-0)
- [`.github/workflows/release.yml`](../../../.github/workflows/release.yml) — A (+21/-0)
- [`.obsidian/app.json`](../../../.obsidian/app.json) — A (+1/-0)
- [`Directory.Build.props`](../../../Directory.Build.props) — A (+15/-0)
- [`Directory.Packages.props`](../../../Directory.Packages.props) — A (+15/-0)
- [`NuGet.config`](../../../NuGet.config) — A (+7/-0)
- [`benchmarks/Prim.Benchmarks/packages.lock.json`](../../../benchmarks/Prim.Benchmarks/packages.lock.json) — A (+337/-0)
- [`src/Prim/packages.lock.json`](../../../src/Prim/packages.lock.json) — A (+21/-0)

### build (3)

- [`Prim.sln`](../../../Prim.sln) — A (+73/-0)
- [`benchmarks/Prim.Benchmarks/Prim.Benchmarks.csproj`](../../../benchmarks/Prim.Benchmarks/Prim.Benchmarks.csproj) — A (+12/-0)
- [`src/Prim/Prim.csproj`](../../../src/Prim/Prim.csproj) — A (+18/-0)

### other (3)

- [`.gitignore`](../../../.gitignore) — A (+482/-0)
- [`src/Prim/PublicAPI.Shipped.txt`](../../../src/Prim/PublicAPI.Shipped.txt) — A (+1/-0)
- [`src/Prim/PublicAPI.Unshipped.txt`](../../../src/Prim/PublicAPI.Unshipped.txt) — A (+1/-0)

## Arquitetura impactada

**Novos projetos (`.csproj`):**
- `benchmarks/Prim.Benchmarks/Prim.Benchmarks.csproj`
- `src/Prim/Prim.csproj`
- `tests/Prim.Tests/Prim.Tests.csproj`

**`docs/TOPOLOGY.md` diff:**

```diff
diff --git a/docs/TOPOLOGY.md b/docs/TOPOLOGY.md
new file mode 100644
index 0000000..5f987b4
--- /dev/null
+++ b/docs/TOPOLOGY.md
@@ -0,0 +1,34 @@
+---
+title: "Prim — Topology"
+type: topology
+solution: Prim
+created: 2026-12-15
+---
+
+# Prim — Topology
+
+Prim is the hot base of the Libs framework. It depends on the BCL only and is referenced by Metrics, Relay, KStream.Temporal, Journal, Reply, Wave and Log2. Spec: [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.1 and § 5.2. Peers: [architecture decisions](architecture-decisions.md), [bench methodology](bench-methodology.md).
+
+## Assembly Roles
+
+| Assembly | Role | Latency tier | Key types |
+|---|---|---|---|
+| `Prim` | Hot base package: clock, affinity, rings, padding, native buffers, SeqLock, value types. BCL only. No types yet (scaffold) | hot (ultra-low-latency), zero-alloc on hot paths | none yet |
+
+`tests/Prim.Tests` (xUnit, FluentAssertions) and `benchmarks/Prim.Benchmarks` (BenchmarkDotNet entry point) are cold and not listed as assemblies.
+
+## Dependency Direction Graph
+
+```
+  consumers (Metrics, Relay, KStream.Temporal, Journal, Reply, Wave, Log2)
+        │  PackageReference [x.y.z] from the local feed
+        ▼
+  ┌────────────────────────────┐
+  │  src/Prim   (net9.0;net10.0)│   hot base, BCL only
+  └────────────────────────────┘
+        ▲                  ▲
+        │ ProjectReference │ ProjectReference
+  tests/Prim.Tests   benchmarks/Prim.Benchmarks
+```
+
+Consumer arrows point toward Prim; Prim references no framework assembly.
```

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 1

**Arquivos:**
- [`tests/Prim.Tests/ScaffoldTests.cs`](../../../tests/Prim.Tests/ScaffoldTests.cs)

## Commits ↔ changelog

- **chore/261215-0-s0-1-repo-scaffold — 2026-12-15:** Prim repo scaffold: solution, `net9.0;net10.0` build props, central package pins with lock files, and the doc tree.
  - [`1ff1124`](https://github.com/brunomaida/Prim/commit/1ff1124daa0dbddeabc890ea1db621324ec0e342) chore(S0.1): seed Prim roadmap row S0.1 in-progress (S0.1 Task 9)
  - [`f075347`](https://github.com/brunomaida/Prim/commit/f075347056b8483bb4d9d514cf3f8233b9a00586) chore(S0.1): scaffold Prim repo, build props, docs tree and wiring W1-W4 (S0.1 Task 9)
  - [`649c89f`](https://github.com/brunomaida/Prim/commit/649c89fad57ab64124db1eefd4a7b1693505d326) chore(S0.1): address scaffold review minors (S0.1 Task 9)
- **chore/261215-0-s0-1-repo-scaffold — 2026-12-15:** Wiring W1-W4 by hand: roadmap row S0.1, TOPOLOGY, bench-history stub, `changelog.d/`.
  - [`1ff1124`](https://github.com/brunomaida/Prim/commit/1ff1124daa0dbddeabc890ea1db621324ec0e342) chore(S0.1): seed Prim roadmap row S0.1 in-progress (S0.1 Task 9)
  - [`f075347`](https://github.com/brunomaida/Prim/commit/f075347056b8483bb4d9d514cf3f8233b9a00586) chore(S0.1): scaffold Prim repo, build props, docs tree and wiring W1-W4 (S0.1 Task 9)
  - [`f129d05`](https://github.com/brunomaida/Prim/commit/f129d053a54ca59e287f42afb63b617a805e58a2) chore(S0.1): fix TOPOLOGY assembly roles and fragment adr (S0.1 Task 9)

### Todos os commits

- [`1ff1124`](https://github.com/brunomaida/Prim/commit/1ff1124daa0dbddeabc890ea1db621324ec0e342) chore(S0.1): seed Prim roadmap row S0.1 in-progress (S0.1 Task 9)
- [`f075347`](https://github.com/brunomaida/Prim/commit/f075347056b8483bb4d9d514cf3f8233b9a00586) chore(S0.1): scaffold Prim repo, build props, docs tree and wiring W1-W4 (S0.1 Task 9)
- [`f129d05`](https://github.com/brunomaida/Prim/commit/f129d053a54ca59e287f42afb63b617a805e58a2) chore(S0.1): fix TOPOLOGY assembly roles and fragment adr (S0.1 Task 9)
- [`649c89f`](https://github.com/brunomaida/Prim/commit/649c89fad57ab64124db1eefd4a7b1693505d326) chore(S0.1): address scaffold review minors (S0.1 Task 9)

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
