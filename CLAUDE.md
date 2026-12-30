# Libs/Prim

> See `~/.claude/CLAUDE.md` for base tenets, response format and git workflow. Overrides below carry their reason.

tier: ultra-low-latency

Doc archetype: inferred `lib-hotpath` (root under `Libs/`), no override line.

doc-scopes:
  docs/TOPOLOGY.md: *.sln, **/*.csproj, Directory.Build.props, Directory.Packages.props

## Purpose
Hot base of the Libs framework: clock, CPU affinity, CpuTopology, SPSC/MPSC rings, padding, native buffers, SeqLock, FixedString16/32, Unid, FixedPoint, wait strategy. BCL only. Spec: [framework design](../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.2. Roadmap: [docs/roadmap.md](docs/roadmap.md). Layers: [docs/TOPOLOGY.md](docs/TOPOLOGY.md).

## Stack
- `net9.0;net10.0` (D-TFM), C# `LangVersion 13`, `Nullable`, `Deterministic`, `AllowUnsafeBlocks`.
- Production deps: none (A2). Dev only: `Microsoft.CodeAnalysis.PublicApiAnalyzers` with `PrivateAssets=all` (A10).
- No `async`, no LINQ, no finalizers. `Dispose` is mandatory.
- No `net10.0`-only API without `#if` and a `net9.0` path (R8).

## Path Tiers
`src/Prim/` is hot. Tests and benchmarks are cold. Source: `.claude/config/path-tiers.json`. Opt-out markers: `// [cold-path]`, `// [warm-ok]`.

## Architecture invariants
Declared `Architecture | Commit gate | included`. Enforced in `tests/Prim.Tests/Architecture/ArchitectureTests.cs` (A2-A7, A10, A11; source-scan helper `SourceScan.cs`), `tests/Prim.Tests/Buffers/LayoutTests.cs` (A8) and `tests/Prim.Tests/Buffers/RingConstraintTests.cs` (A9).

| Id | Invariant |
|---|---|
| A2 | Packed `.nuspec` has zero `<dependency>` entries; `GetReferencedAssemblies()` is BCL-only |
| A3 | `DateTime.Now`/`Today` never; `DateTime.UtcNow` only in `Prim/Time/UtcAnchor.cs`; `HfClock.TryConfigure` never in library src (source scan, positive control) |
| A4 | No `NativeMemory.*` outside `NativeBuffer.cs` (source scan, positive control) |
| A5 | No finalizers on Prim types |
| A6 | No `System.Linq` reference |
| A7 | No public type named `Meter`, `Counter`, `Histogram`, `Instrument`, `Gauge` and kin; no assembly or namespace starting `Libs.`, `Core` or `XTR.`; no `.Contracts`/`.Host`/`.Service`/`.Bench` suffix |
| A8 | Layout: `PaddedLong` 128 B, `Value` at 64; `SeqLock` 128 B; `FixedString16` 32 B; `FixedString32` 64 B; `Unid` 8 B |
| A9 | Ring `T` carries `unmanaged` |
| A10 | Public API snapshot (`PublicAPI.*.txt`); feeds `version-bump` |
| A11 | Package id = assembly name = root namespace = dir name = `Prim` |

## Perf budgets (spec § 5.5)
Every hot path is 0 B/op (`[MemoryDiagnoser]`). Baselines are keyed by (env, TFM); never compare across TFMs.

| Path | Budget |
|---|---|
| `HfClock.NowTicks` | ratio ≤ 1.05 vs raw `Stopwatch.GetTimestamp()` |
| `HfClock.UtcNanos` | ≤ `NowTicks` + 2 ns |
| `SpscRing.TryPublish` / `TryConsume` | parity with Relay `SpscRingBuffer` (`net9.0`) |
| `MpscRing.TryPublish` (uncontended) | parity with Relay `MpscRingBuffer` |
| `SeqLock` read (uncontended) | ≤ 2 ns x64 |
| `FixedString16.Length` | ≤ 3 ns |

bench-drift-tiers: pass=5, warn=15
bench-hot-path-globs: src/Prim

Gate: drift ≤ 5 % PASS, ≤ 15 % WARN, above FAIL; ring suites (`SpscRing`, `MpscRing`) are judged by the in-run Prim/Relay ratio instead of drift. A FAIL blocks `pack`. Batch-publish fence removal needs `DisassemblyDiagnoser` proof (R7).

## Testing
Frameworks: xUnit, FluentAssertions `6.12.1` (v8 changed license), BenchmarkDotNet. Method naming `Method_Scenario_Expected`.

| Category | Gate | Default filter |
|---|---|---|
| `Unit` (no trait) | Commit gate | included |
| `Architecture` | Commit gate | included |
| `Stress`, `Perf`, `Endurance` | manual | excluded |

Commit gate, both TFMs: `dotnet test Prim.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"`.

## Git Workflow (override)
- Setup branch is `chore/<yyMMdd>-0-s0-1-repo-scaffold` (spec § 5.7), not `setup/<yyMMdd>-project-setup`.
- Hosted workflows are non-gating (C2). The local commit gate is the merge gate. `release.yml` packs only; `publish.yml` (manual) pushes one tag to GitHub Packages (Libs O1), and the local feed takes that same `.nupkg`, never a second pack.
- Branch protection is off (403 on private repos without Pro). Hooks and convention gate.
- Consumers pin Prim by exact `[x.y.z]` from the local feed; versions are immutable.

## Changelog and Artifacts
- `changelog.d/<slug>.md` per branch, with a `### Perf` block or `Perf: none — <reason>`.
- `docs/TOPOLOGY.md` on any assembly or dependency-edge change. ADRs in `docs/architecture-decisions.md`, definition only.
- `docs/bench-methodology.md` holds the gate method; `bench-history.*` hold the baselines of every suite and are written by `bench-history-cli` only.
- README at release only, via `create-readme`.
