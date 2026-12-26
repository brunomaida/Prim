---
type: plan
status: approved
solution: Prim
---

# Prim 0.2.0 Release Preparation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

Updates docs, package metadata, the public API snapshot and the hot-path reports under `docs/`, `README.md` and `src/Prim/` (no `.cs` file), so S2.8 can release Prim 0.2.0.

**Goal:** `develop` is ready for the 0.2.0 release, and every release gate blocker that can be seen before the tag is closed or reported.

**Architecture:** Six serial tasks on one branch. Old audit reports are archived first, the API and package metadata move next, docs follow, then the delta reports, and a gate rehearsal closes the leaf.

**Tech Stack:** .NET SDK 9.0.317 and 10.0.402, `net9.0;net10.0`, PublicApiAnalyzers 4.14.0, skills `create-readme`, `resource-cost-mapping`, `hot-path-audit`.

**Spec:** [S2.7 design](../specs/2026-12-18-s2-7-release-prep-design.md). It supersedes Task 14 of the [Prim 0.2 plan](2026-12-16-s2-1-prim-0-2-plan.md).

## Context

S2.2-S2.6 are merged into `develop` (`6d671f5`). Measured on 2026-12-18: commit gate 252 per TFM, `Category=Architecture` 19 per TFM, `-warnaserror` build with 0 warnings, 0 broken doc links. `<Version>` is `0.1.0`; tag `v0.1.0` is `ae0a97b`. `PublicAPI.Shipped.txt` has 90 lines; `PublicAPI.Unshipped.txt` has 68 (the first is `#nullable enable`).

Reuses: `docs/reports/2026-12-17-s2-6-gate-evidence.md` (all 0.2 numbers), `docs/reports/archive/2026-12-15-resource-cost-map-prim.json` (delta base, model `x64-zen4 v1`), `~/.claude/scripts/changelog_fold.py`, `docs-linkcheck.py`, `retrofit_docs.py`.
ADRs: none.
Out of scope: version bump, tag, pack for the feed, publish (S2.8); Libs spec amendments; `security-surface:` declaration (gate 4a prompt at S2.8).

## Design: Architecture & Flows

Serial flow on branch `chore/261218-0-s2-7-release-0-2-0`, already open with the row `in-progress`.

```
 T1 archive S1.6 reports ─► T2 API move + description ─► T3 TOPOLOGY, CLAUDE.md, methodology
                                                             │
                              T5 delta reports ◄── T4 README ◄┘
                                     │
                                     ▼
                       T6 changelog fragment + gate rehearsal
                                     │
                     review ─► phase-close-gate ─► pr-precheck ─► merge [HUMAN] ─► S2.8
```

## Global Constraints

- `<Version>` stays `0.1.0`. No `.cs` file under `src/Prim/` changes.
- README keeps its three `0.1.0` literals and TOPOLOGY keeps `version 0.1.0`; at S2.8 the README moves in the version-bump commit and TOPOLOGY in a separate later commit (gate 5m).
- Nothing is deleted: reports are moved with `git mv`.
- Every fenced block starts in `C:/Development/Libs/Prim` and runs as one Bash call: its variables do not survive a split.
- Every step that uses it starts with `export SCR=C:/Development/Libs/.scratch/prim-0-2; mkdir -p "$SCR"`.
- Commit gate: `dotnet test Prim.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"`.
- Commits: Conventional Commits, subject cites `(S2.7 Task <n>)`. No `Co-Authored-By`, no `Claude-Session:` trailer, no Libs `#1` reference.
- Stage explicit paths only. The hook regenerates `docs/_index.md`: commit it with the task that changed it.

## Review Focus

1. A new report whose date or `**Scope:**` line gate 5h cannot parse counts as stale (Task 5 Step 3).
2. The `v0.2.0` tag packs a README that still says `0.1.0` (amendment to Task 15 of the Prim 0.2 plan).
3. The API move glues or drops a line (Task 2: exact counts and a `-warnaserror` build).
4. A moved report leaves a dead link in `CHANGELOG.md` or the S2.5 residuals report (Task 1: linkcheck).
5. Hosted CI on `develop` is red, which gate 2f blocks even though the local gate is green (Leaf close, after the push).

---

### Task 1: Archive the S1.6 audit reports

**Files:**
- Move: `docs/reports/2026-12-15-s1-6-hot-path-audit.md`, `docs/reports/2026-12-15-s1-6-resource-cost-map.md`, `docs/reports/2026-12-15-resource-cost-map-prim.json` → `docs/reports/archive/`
- Modify: `CHANGELOG.md`, `docs/reports/2026-12-16-s2-5-ring-residuals.md`, `docs/_index.md`, `docs/roadmap.data.json` (only if the rebuild changes it)

**Interfaces:**
- Produces: `docs/reports/archive/2026-12-15-resource-cost-map-prim.json`, the delta base of Task 5.

- [ ] **Step 1: Move and relink.**

```bash
mkdir -p docs/reports/archive
git mv docs/reports/2026-12-15-s1-6-hot-path-audit.md docs/reports/2026-12-15-s1-6-resource-cost-map.md docs/reports/2026-12-15-resource-cost-map-prim.json docs/reports/archive/
sed -i 's#reports/2026-12-15-s1-6-#reports/archive/2026-12-15-s1-6-#g; s#reports/2026-12-15-resource-cost-map-prim#reports/archive/2026-12-15-resource-cost-map-prim#g' CHANGELOG.md
sed -i 's#](2026-12-15-s1-6-resource-cost-map.md)#](archive/2026-12-15-s1-6-resource-cost-map.md)#g' docs/reports/2026-12-16-s2-5-ring-residuals.md
python ~/.claude/scripts/retrofit_docs.py .
git checkout -- docs/reports/bench-history/bench-history.md   # retrofit adds frontmatter to a CLI-owned file
```

- [ ] **Step 2: Verify.**
  - `python -X utf8 ~/.claude/scripts/docs-linkcheck.py .` → `0 broken link(s)`.
  - `ls docs/reports/*hot-path-audit*.md docs/reports/*resource-cost-map*.md` → no match (exit 2).
  - Archived fragments and `docs/superpowers/reports/` are point-in-time records: they keep the old paths.
- [ ] **Step 3: Commit,** in this order. The final `git status --short` prints nothing.

```bash
git add CHANGELOG.md docs/reports/2026-12-16-s2-5-ring-residuals.md docs/reports/archive docs/_index.md
python ~/.claude/design/_build_proto.py .
git add docs/roadmap.data.json
git commit -m "docs(S2.7): archive the 0.1 audit reports (S2.7 Task 1)"
git status --short
```

### Task 2: Public API move and package description

**Files:**
- Modify: `src/Prim/PublicAPI.Shipped.txt`, `src/Prim/PublicAPI.Unshipped.txt`, `src/Prim/Prim.csproj`

- [ ] **Step 1: Move the API lines.**

```bash
S=src/Prim/PublicAPI.Shipped.txt U=src/Prim/PublicAPI.Unshipped.txt
[ -n "$(tail -c1 $S)" ] && echo >> $S
tail -n +2 $U >> $S
sed -i '1!d' $U
grep -c "" $S $U
```

  Expected: `157` for Shipped, `1` for Unshipped.
- [ ] **Step 2: Set `<Description>`** in `Prim.csproj` to exactly: `Hot-path primitives: clock, CPU affinity and topology, SPSC/MPSC rings, padding, native buffers, SeqLock, fixed strings, Unid and fixed-point math. BCL only, zero dependencies.`
- [ ] **Step 3: Verify.**
  - `dotnet build Prim.sln -c Release -warnaserror --no-incremental` → `0 Warning(s)`, `0 Error(s)`.
  - Commit gate → 252 passed per TFM.
- [ ] **Step 4: Commit** the Files paths: `chore(S2.7): ship the 0.2 public API and description (S2.7 Task 2)`.

### Task 3: TOPOLOGY, CLAUDE.md and bench methodology

**Files:**
- Modify: `docs/TOPOLOGY.md`, `CLAUDE.md`, `docs/bench-methodology.md`

- [ ] **Step 1: TOPOLOGY.** In the `Prim` row:
  - Role: `Hot base package: clock, affinity, topology, rings, padding, native buffers, sequence lock, fixed strings, ids and fixed-point math. BCL only`.
  - Key types: add `CpuTopology`, `SeqLock`, `FixedString16`, `FixedString32`, `Unid`, `UnidJsonConverter`, `FixedPoint`.
  - Metadata line: keep `version 0.1.0`; the last sentence becomes `No dependency edge changed in 0.1.0 or 0.2.0.`
- [ ] **Step 2: CLAUDE.md.** Replace ``(A8, `PaddedLong` only until `SeqLock` and the string types land)`` with `(A8)`.
- [ ] **Step 3: bench-methodology.**
  - Intro, first sentence: the suites are `HfClockBench` (S1.3), the ring suites and R7 probes (S1.5), `SeqLockBench` and `FixedStringBench` (S2.2), and the clock Endurance test (S2.6). Also name as record-only: `UnidBench` and `FixedPointBench` (S2.3), `MpscRingContendedBench` (S2.5), `SpinWaiterBench` (S2.6).
  - New section `## SeqLock and FixedString method`: ops loop x1024 with `OperationsPerInvoke`; job `--launchCount 3 --iterationCount 30`; launch-level CI and the clock verdicts; budgets `SeqLock` read ≤ 2 ns x64 and `FixedString16.Length` ≤ 3 ns; fence probe `PrimSeqLockReadDisasm` must print `0` with the R7 grep, and the positive control `WaveSeqLockReadDisasm` must print `2` or more.
  - New section `## Clock Endurance`: `Category=Endurance`, one TFM at a time, `PRIM_ENDURANCE_MINUTES` default 60; fails on any decrease of `UtcNanos`, a version delta below duration / interval, or a flat run above interval + 100 ms; manual, re-run on the 1.0.0 candidate.
- [ ] **Step 4: Verify.** ``grep -c 'PaddedLong` only until' CLAUDE.md`` → `0`; `grep -c "land in later releases" docs/TOPOLOGY.md` → `0`; linkcheck → `0 broken link(s)`.
- [ ] **Step 5: Commit** the Files paths and `docs/_index.md` if changed: `docs(S2.7): describe the 0.2 surface (S2.7 Task 3)`.

### Task 4: README

**Files:**
- Modify: `README.md`

- [ ] **Step 1: Run `create-readme`** over the existing `auto:` sections with these requirements:
  - The `auto:header` tagline names the 0.2 surface, not only the 0.1 one.
  - Overview, project structure, public types, key concepts and `resumo-ptbr` cover `Prim.Sync.SeqLock`, `Prim.Text.FixedString16`/`32`, `Prim.Identity.Unid` and `UnidJsonConverter`, `Prim.Numerics.FixedPoint` and `Prim.Threading.CpuTopology`.
  - `Unid` is unique within one process only.
  - Remove the "Planned for later releases" sentence.
  - Performance text takes its numbers from the S2.6 evidence: `net9.0` ring parity 20 PASS and 1 WARN-only row; `SeqLock` read 0.440 / 0.453 ns; `FixedString16.Length` at most 1.601 / 1.789 ns; `UtcNanos` − `NowTicks` PASS on `net9.0` (+1.656 ns) and PASS-with-noise on `net10.0`.
  - The three `0.1.0` literals stay (badge, both `[0.1.0]` pins).
- [ ] **Step 2: Verify.**
  - `grep -c "0\.1\.0" README.md` → `3`.
  - `grep -c -i "later releases" README.md` → `0`.
  - `for t in SeqLock FixedString16 FixedString32 Unid UnidJsonConverter FixedPoint CpuTopology; do grep -qw $t README.md || echo MISSING $t; done` → no output.
  - Gate 5g script (`~/.claude/skills/release-1-checklist/references/gates-readme.md`) → no `MISSING` line.
- [ ] **Step 3: Commit** `README.md`: `docs(S2.7): update the README for 0.2 (S2.7 Task 4)`.

### Task 5: Cost-map and hot-path delta reports

**Files:**
- Create: `docs/reports/<yyyy-mm-dd>-s2-7-resource-cost-map-delta.md`, `docs/reports/<yyyy-mm-dd>-resource-cost-map-prim.json`, `docs/reports/<yyyy-mm-dd>-s2-7-hot-path-audit-delta.md`

**Interfaces:**
- Consumes: `docs/reports/archive/2026-12-15-resource-cost-map-prim.json` (Task 1).

Both reports carry frontmatter (`type: report`, `status: approved`, `solution: Prim`), a `**Date:** <yyyy-mm-dd>` line equal to the filename date, the range `ae0a97b..<HEAD sha>`, this exact line:

``**Scope:** `src/Prim/Time`, `src/Prim/Threading`, `src/Prim/Buffers`, `src/Prim/Sync`, `src/Prim/Text`, `src/Prim/Identity`, `src/Prim/Numerics` ``

The cost map's `- scope:` header lists the same seven directories, never `src/Prim`: gate 5h reads both forms.

- [ ] **Step 1: `/resource-cost-mapping` in delta mode** against the base above. If the skill's model id is no longer `x64-zen4 v1`, run a full map of the same scope and say so in the header.
- [ ] **Step 2: `/hot-path-audit delta`** on `git diff ae0a97b..HEAD -- src/Prim`. Record the state of the three 0.1 warn rules: `field-reload-in-loop` and `bounds-check-net9` (`SpscRing.TryPublishBatch`, `TryConsumeBatch`) and `slot-address-recompute` (`MpscRing.TryPublish`, `TryConsume`, `TryPublishBatch`, `TryConsumeBatch`). The new JSON holds the full node set, unchanged nodes included: it is the 0.3 delta base. A `block` finding in either report stops the leaf: report it, change no code.
- [ ] **Step 3: Verify.**
  - The block below prints `2`, then every `- scope:` and `**Scope:**` line: each lists the seven directories.

```bash
grep -l '^\*\*Scope:\*\* `src/Prim/Time`' docs/reports/*s2-7-*delta.md | wc -l
grep -n -i 'scope:' docs/reports/*s2-7-*delta.md
```

  - `python -c "import json,sys;d=json.load(open(sys.argv[1],encoding='utf-8'));print(sum(o.get('severity')=='block' for n in d['nodes'] for o in n.get('offenders',[])))" docs/reports/<yyyy-mm-dd>-resource-cost-map-prim.json` → `0`.
  - `python -c "import json,sys;print(len(json.load(open(sys.argv[1],encoding='utf-8'))['nodes'])>=58)" docs/reports/<yyyy-mm-dd>-resource-cost-map-prim.json` → `True`.
  - linkcheck → `0 broken link(s)`.
- [ ] **Step 4: Commit** the Files paths and `docs/_index.md`: `docs(S2.7): record the 0.2 cost-map and hot-path deltas (S2.7 Task 5)`.

### Task 6: Changelog fragment and release gate rehearsal

**Files:**
- Create: `changelog.d/chore-261218-0-s2-7-release-0-2-0.md`

- [ ] **Step 1 (6.1): Write the fragment** (frontmatter `adr: none`; `#### Changed`: API snapshot shipped, package description, README, TOPOLOGY and methodology, 0.1 audit reports archived; `#### Perf`: `Perf: none — docs and package metadata only`). Commit: `docs(S2.7): add the changelog fragment (S2.7 Task 6)`.
- [ ] **Step 2 (6.2): Package and fold rehearsal.**

```bash
export SCR=C:/Development/Libs/.scratch/prim-0-2; mkdir -p "$SCR"
rm -rf "${SCR:?}/dry" "${SCR:?}/fold"; mkdir -p "$SCR/dry" "$SCR/fold"
dotnet pack src/Prim/Prim.csproj -c Release -p:Version=0.2.0-dev.0 -o "$SCR/dry"
unzip -p "$SCR/dry/Prim.0.2.0-dev.0.nupkg" Prim.nuspec | grep -c '<dependency '
unzip -p "$SCR/dry/Prim.0.2.0-dev.0.nupkg" Prim.nuspec | grep -c 'fixed-point math'
unzip -l "$SCR/dry/Prim.0.2.0-dev.0.nupkg" | grep -c 'README.md'
cp -r CHANGELOG.md changelog.d "$SCR/fold/"
python -X utf8 ~/.claude/scripts/changelog_fold.py "$SCR/fold" --version 0.2.0 --date "$(date +%F)"
```

  Expected, in order: pack exit 0; `0` (that `grep -c` exits 1, which is correct); `1`; `1`; `folded 8 fragment(s)` with exit 0 and no `dropped` line. The dry package is never pushed.
- [ ] **Step 3 (6.2): Repo gates.** Record each result:
  - Commit gate → 252 passed per TFM. `--filter "Category=Architecture"` → 19 passed per TFM.
  - `python ~/.claude/scripts/retrofit_docs.py . --check` → exit 0.
  - `python -X utf8 ~/.claude/scripts/docs-linkcheck.py .` → `0 broken link(s)`; `docs-doctor.py . --strict` → exit 0.
  - `git branch --list "feature/*" "fix/*" "refactor/*"` → empty, or report the names (gate 2d).

**Leaf close (FF):** `adversarial-reviewer` on the whole branch → fix wave → `phase-close-gate` (flips S2.7 to `done`) → `pr-precheck` → grouped menu `[HUMAN]` → `post-merge-close`.

After `develop` is pushed `[HUMAN]`: `gh run list --branch develop --limit 1 --json status,conclusion,headSha`, repeated until `status` is `completed` (or `gh run watch <id>`) → `headSha` equals the merge SHA and `conclusion` is `success`. Any other value is reported to the owner as a gate 2f blocker for S2.8.

## Model Routing

Workhorse = `claude-sonnet-5-5` (high), Architect = `claude-opus-5-5` (high), Executor = `claude-haiku-5-5` (high). The Executor is dispatched as `subagent_type: executor` (no `model`) with an exact output format, the raw `exit_code` and the output tail; any deviation redoes the step at Workhorse.

| Step | Role | Tier | Model | Rationale |
|---|---|---|---|---|
| 1 | gen | Mechanical | Executor | exact `git mv` and `sed`, checked by linkcheck |
| 2 | gen | Mechanical | Executor | exact commands, counts and build output |
| 3 | gen | Standard | Workhorse | doc prose |
| 4 | gen | Standard | Workhorse | README prose and numbers |
| 5 | gen | Architectural | Architect | perf analysis of ULTRA-HOT code |
| 6.1 | gen | Standard | Workhorse | changelog prose |
| 6.2 | gen | Mechanical | Executor | run and summarize with expected values |
| Leaf close (post-push CI check) | gen | Mechanical | Executor | run and compare with expected values |
| 1-6 (per task) | review | Architectural | Architect | `adversarial-reviewer`; verifier ≥ generator |
| Pre-merge review | review | Architectural | Architect | verifier ≥ generator |

> [!DECISION] gh-issue-gate
> Issue-worthy: **No**. S2.7 is one leaf of Prim 0.2, already tracked by Libs issue #1 and the S2 rows, as decided for all of S2 in the Prim 0.2 plan.
> Draft to be created (via `gh-issue-gate`): none.

> [!DECISION] phase-intake
> Classification: existing leaf **S2.7** under macro **S2**, target band **Unreleased → 0.2.0**. No new row.
> Fork of an existing row? **No.**

> [!DECISION] execution
> Method: **Subagent-driven**, serial (Tasks 1-6). Mechanical rows go to the `executor` subagent.
