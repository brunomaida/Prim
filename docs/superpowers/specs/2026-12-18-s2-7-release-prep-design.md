---
type: spec
status: approved
solution: Prim
---

# S2.7 design: Prim 0.2.0 release preparation

## Intent

Leave `develop` ready for the 0.2.0 release (S2.8), so that the release gates find docs, API snapshot, package metadata and hot-path reports already current.

This design replaces Task 14 of the [Prim 0.2 plan](../plans/2026-12-16-s2-1-prim-0-2-plan.md). That task was written before S2.2-S2.6 landed.

## Goals

- Public API snapshot: every 0.2 line in `PublicAPI.Shipped.txt`.
- Package metadata, README, TOPOLOGY, `CLAUDE.md` and bench methodology describe the 0.2 surface.
- New hot-path and cost-map delta reports over `v0.1.0..HEAD`, with a parseable date and `Scope:` line.
- Release gate blockers found now, not at tag time.

## Non-goals

- Version bump, tag, pack for the feed, publish (S2.8).
- Any change to a `.cs` file under `src/Prim/`. A `block` audit finding stops the leaf and reports.
- Libs spec amendments (Libs branch), ARM64 evidence, Libs S1.8 and S1.9 residuals.

## Constraints

- `<Version>` stays `0.1.0`.
- Gate 5m compares commit dates: `Directory.Build.props` and `*.csproj` are in the TOPOLOGY scope.
- Gate 5h reads every `docs/reports/*hot-path-audit*.md` and `*resource-cost-map*.md`, not only the latest.
- Gate 5d reruns `create-readme` only when the README is missing or its project table is stale. A version pin alone does not trigger it.

## Approaches

| Option | Trade-off |
|---|---|
| A. New short design and plan that supersede Task 14 | One small extra doc pair; the steps match the as-built code. **Chosen** |
| B. Edit Task 14 in place | No new file; the plan would mix executed history with new scope |
| C. Run Task 14 as written | No planning cost; it expects 18 `Architecture` tests (19 exist) and misses the package description, the version literals and gate 5h |

## Decisions

| Id | Decision | Source |
|---|---|---|
| D1 | The three S1.6 audit files move to `docs/reports/archive/`. Links in live docs are fixed; point-in-time records (archived fragments, implementation reports) keep the old paths. Nothing is deleted. Gate 5h then sees only the 0.2 reports | owner, 2026-12-18 |
| D2 | README and TOPOLOGY keep the `0.1.0` literals in S2.7. At S2.8 the README moves in the version-bump commit (the tag packs it) and TOPOLOGY in a separate later commit: gate 5m counts a commit that touches both as stale | design |
| D3 | `Prim.csproj` `<Description>` lists the 0.2 surface | design |
| D4 | The changelog fold is rehearsed on a scratch copy; the real fold stays in `release-1-checklist` | design |

## Flow

```
 develop (S2.2-S2.6 merged)
   │
   ▼
 T1 archive S1.6 reports ─► T2 API move + description ─► T3 TOPOLOGY, CLAUDE.md, methodology
                                                            │
                                                            ▼
                               T5 delta reports ◄─── T4 README
                                      │
                                      ▼
                        T6 gate rehearsal + changelog fragment
                                      │
                                      ▼
                  review ─► phase-close-gate ─► merge [HUMAN] ─► S2.8
```

## Left to the implementer

README prose, and the wording of each report finding.

## Expected S2.8 prompt

Gate 4a asks the owner to confirm that Prim has no `security-surface:`. S2.7 does not change that declaration.
