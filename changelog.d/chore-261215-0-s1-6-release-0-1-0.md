---
adr: none
---

### chore/261215-0-s1-6-release-0-1-0 — 2026-12-15

#### Added
- README for Prim 0.1.0 (via `create-readme`), `docs/bench-methodology.md` sections (Relay v1.2.0 in-run baseline, R7 disasm grep and control, gate summary) and the `TOPOLOGY.md` key types.
- Audit reports: [resource cost map](../docs/reports/2026-12-15-s1-6-resource-cost-map.md) (node set in `docs/reports/2026-12-15-resource-cost-map-prim.json`) and [hot-path audit](../docs/reports/2026-12-15-s1-6-hot-path-audit.md).

#### Changed
- Public API snapshot: every line of `PublicAPI.Unshipped.txt` moves to `PublicAPI.Shipped.txt` at 0.1.0 (decision `api-ship-0-1-0`, Option A). `Unshipped` keeps only `#nullable enable`, so a later removal fails RS0017 against a real baseline.
- `CLAUDE.md` invariants and bench lines are now accurate.
- Package metadata: accurate `Description`, `README.md` packed into the nupkg, `PackageLicenseExpression` MIT.
- `UtcAnchor.cs`: two trailing `// [cold-path]` markers (resync `Thread.Sleep` and `DateTime.UtcNow` in `Sample`); comment-only, no code change.

#### Audit verdicts
- Hot-path audit: PASS, block 0, warn 3, info 40. The three warns are the SPSC batch loops reloading `_basePtr` and `_mask` each iteration (`SpscRing.cs:178`), the net9 per-iteration bounds check in the same loops, and `MpscRing._stride` read at run time (`MpscRing.cs:84`).
- Resource cost map: findings ranked by model cycles saved per Batch32 round trip, led by the `MpscRing` slot-address recompute. These are static estimates, not measurements. The optimisation candidates are deferred to 0.2 and each needs a BenchmarkDotNet A/B before any gain is claimed.

#### Perf
Perf: none — docs, API snapshot and two comment markers; measurements are in the S1.3/S1.5 fragments
