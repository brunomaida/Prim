---
type: spec
status: implemented
solution: Prim
---

# S2.8 design: Prim 0.2.0 release and local feed publish

## Intent

Release `develop` as Prim 0.2.0 and put it on the local feed, so that the Libs S1.8 gate has its package and macro S2 closes.

This design replaces Tasks 15-17 of the [Prim 0.2 plan](../plans/2026-12-16-s2-1-prim-0-2-plan.md). Those tasks were written before S2.2-S2.7 landed.

## Goals

- Tag `v0.2.0` on `master`, with a GitHub Release.
- `Prim.0.2.0.nupkg` and `.snupkg` on the local feed, built from that tag.
- A committed publish report, and row S2.8 `done`.

## Non-goals

- Any remote package push (Libs spec C2, until O1).
- Any change under `src/` or `benchmarks/`. A gate that needs one stops the release.
- New benchmark runs (D3).
- Libs roadmap rows, Libs spec amendments, Metrics re-pin.

## Anti-goals

- A setup commit on `master` written by a release skill.
- A feed package that does not match the tagged commit.
- Overwriting or deleting a feed version.

## Constraints

- Feed versions are immutable. The push is the Libs D2 chain, never `--skip-duplicate`.
- Merge, push, tag push, `gh` writes and the feed push each need the owner's explicit answer.
- Gate 5m compares commit dates: the TOPOLOGY version line moves in a commit after the `Directory.Build.props` commit.
- The tag packs the README, so the README moves in the version-bump commit.

## What Tasks 15-17 miss

| # | Gap | Effect if run as written |
|---|---|---|
| 1 | The S2.8 branch opens after the publish | This spec and plan have no leaf branch to live on |
| 2 | `release-3` Phase 2 finds `IncludeSymbols`, `SymbolPackageFormat`, `EmbedUntrackedSources` and `PublishRepositoryUrl` in `Prim.csproj`, not in `Directory.Build.props`, and no SourceLink reference | It may commit and push setup changes on `master` |
| 3 | `release-1` step 5.0 archives the fragments, and roadmap rows link to them | Broken links on rows S1.7 and S2.1-S2.7 |
| 4 | `release-3` writes `release-notes.md` at the repo root, and nothing ignores it | Dirty tree after the release |
| 5 | Methodology asks for hand checks at `pack` (clock drift, allocation on ungated rows). Task 15 runs only `gate` | A required check is skipped |
| 6 | Task 16 checks the `<Version>` in the tag, not the commit inside the package | A package from another commit passes |
| 7 | `release-3` accepts `WARN` only on 5f, and 5e-bis warns on manifest changes since the last ADR commit | The run stalls |
| 8 | `release-3` tests with `Category!=Endurance` | Stress and Perf suites run inside the release |

> As-built: see AB1.

## Approaches

| Option | Trade-off |
|---|---|
| A. New short design and plan that supersede Tasks 15-17 | One extra doc pair; closes the gaps above. **Chosen**, as for S2.7 |
| B. Edit Tasks 15-17 in place | No new file; mixes a 714-line executed plan with new scope |
| C. Run Tasks 15-17 as written | No planning cost; hits gaps 1-8 |

## Decisions

| Id | Decision | Source |
|---|---|---|
| D1 | The leaf branch `chore/261218-0-s2-8-release-0-2-0` lives in worktree `Libs/Prim-s2-8` and stays unmerged during the release. The release runs on `release/v0.2.0` in the main checkout. After the publish, `develop` merges into the leaf branch, which adds the report and closes the leaf | my call, plan callout |
| D2 | `release-3` answers: publish target 1 (none), CI monitor 2 (no); the `release.yml` run is checked by hand. Phase 2 writes nothing | design |
| D3 | No benchmark re-run. `git diff f7115fa..v0.2.0` over `src/Prim` and `benchmarks` must show only `Prim.csproj` and `PublicAPI.*` (checked before the merge and again on the tag). Then the S2.6 evidence holds for the tagged code | my call, plan callout |
| D4 | Gate 4a is N/A, as for 0.1.0, after the owner confirms it | owner at run time |
| D5 | Before `master` moves, `develop` is packed to scratch and checked. After the merge, `master` must carry the same tree | design |
| D6 | The S1.7 publish fragment folds into `[0.2.0]`. The S2.8 fragment folds into 0.3.0 | design |

> As-built: see AB2 (D4).

## Flow

```
 main checkout                                   worktree Prim-s2-8 (leaf branch)
 ─────────────                                   ───────────────────────────────
 develop ── T1 pre-release checks                spec + plan, row in-progress
    │                                                     │ (waits)
    ▼                                                     │
 release/v0.2.0 ── T2 version ─► T3 release-1 ──► develop │
                                                    │     │
                         T4 release-2 ─► master ◄───┘     │
                                           │              │
                         T5 release-3 ─► tag v0.2.0       │
                                           │              ▼
                         T6 pack from tag ─► feed ──► T7 merge develop, report,
                                                         close S2.8 and S2
```

## Failure rules

- Before the tag push: fix on a branch and restart from the failed task.
- After the tag push, a fault in the packed code means 0.2.1. The tag does not move.
- A partial `prim/0.2.0` folder on the feed is never deleted without the owner.

## Follow-ups outside this leaf

| Item | Owner |
|---|---|
| Libs row S1.5: verdict `S1.5 exit: PASS\|FAIL`, then meta-row tracking | Libs branch |
| Libs spec amendments listed in the Prim 0.2 plan, plus § 5.5 ring drift | Libs branch |
| `Metrics` 0.1.0 pins `Prim [0.1.0]`. The Libs S1.8 gate names "Prim 0.2 + Metrics 0.1", which that exact pin does not allow in one consumer | Libs S1.8 |

## Left to the implementer

Release summary text and report prose.

> As-built: see AB4.

## As-built deviations

Every goal was met: tag `v0.2.0` at `96adea1`, the GitHub Release, the feed package and the [publish report](../../reports/2026-12-18-s2-8-publish-0-2-0.md). `AB` ids avoid a clash with the Decisions table. The plan's executor and per-task review routing also changed: Task 1 was redone at the Workhorse, and the reviews of Tasks 2, 4, 5 and 6 folded into later reviews.

| ID | Spec ref | Spec said | As built | Cause | Found by | Commit |
|---|---|---|---|---|---|---|
| AB1 | What Tasks 15-17 miss, #7 | 5e-bis warns while the ADR log is empty | The log holds D1 and D2; the WARN comes from manifest changes since the last ADR commit. Text corrected in place | spec-error | impl | `53a56b5` |
| AB2 | Decisions D4 | Gate 4a is N/A after the owner confirms it | First recorded from the plan approval; the owner confirmed at run time, before `master` moved | review-finding | review | `8c3e128` |
| AB3 | Plan Task 6 | Scripts run as written | Run inline with literal paths: a delete guard blocks `rm` on a variable path | env-constraint | real-run | none |
| AB4 | Left to the implementer | Release summary text | A wrong `MpscRing` performance line was published (`v0.1.0` already zeroed payloads) and then removed from the GitHub Release body | review-finding | review | none |

### Open items, owned by S3.1

From the S2 phase review. None changes `v0.2.0` or the feed package. All were resolved on 2026-12-26 by leaf S3.1.

| Severity | Where | Problem | Fix | Resolved |
|---|---|---|---|---|
| major | [ADR log](../../architecture-decisions.md) | S2 shipped lasting hot-path and API decisions with `adr: none`; `release-action.md` 5e-bis says "no new decision" | ADR D3 (SeqLock reader takes no full fence: `ReadBarrier` on `net10.0`, full fence on `net9.0` off x86/x64, no barrier on `net9.0` x86/x64, which relies on RyuJIT load order), ADR D4 (MPSC payload zeroing), ADR D5 (`Unid` unique within one process) | Resolved: ADRs [D3, D4 and D5](../../architecture-decisions.md). D3 is scoped to x64, because `net9.0` off x86/x64 keeps a full fence |
| minor | `CHANGELOG.md` `[0.2.0]` | The `MpscRing` zeroing line reads as a change from 0.1.0 | Say "no change from 0.1.0" in the 0.3.0 entry | Resolved: `changelog.d/docs-261226-0-s3-1-adrs-doc-fixes.md`. It folds into the next release entry, 0.2.1 (S3.4), not 0.3.0 |
| minor | [S2.5 residuals report](../../reports/2026-12-16-s2-5-ring-residuals.md) | Says payloads are no longer zeroed | Add "Superseded by S2.6 (`ecec32e`)" | Resolved: note in the report, § Payload zeroing |
| minor | [Prim 0.2 plan](../plans/2026-12-16-s2-1-prim-0-2-plan.md), `mpsc-payload-zeroing` callout | Still recommends the reverted option | Point to S2.6 | Resolved: Outcome line in the callout |
| minor | [Roadmap](../../roadmap.md), row S2.6 | Reason omits the `src/` change | Add "restores MpscRing payload zeroing" | Resolved: row S2.6 |
| minor | [TOPOLOGY](../../TOPOLOGY.md) | "No dependency edge changed" is true for packages only | Name the in-box `System.Text.Json` and `System.Security.Cryptography` references | Resolved: Package metadata paragraph |
| minor | `CLAUDE.md`, Purpose | Omits CpuTopology | Add it | Resolved: Purpose line |
| minor | `docs/roadmap.data.json` | S0.1 and S1.x show under `REL:0.2.0` | Add a `releases` override to `docs/roadmap.config.json` | Resolved: `releases` in `docs/roadmap.config.json`; S0.1 and S1.1 to S1.7 are under 0.1.0 |
