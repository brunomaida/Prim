# Release Action — v0.2.1

**Date:** 2026-12-26
**Version:** 0.2.1 (confirmed by the owner on 2026-12-26; see Version note)
**Branch:** chore/261226-0-s3-4-release-0-2-1 (cut from develop @ f68133a) -> develop -> master
**Stack:** .NET `net9.0;net10.0` / Prim.sln (Prim, Prim.Tests, Prim.Benchmarks)
**Summary:** Prim 0.2.1: `SpscRing<T>` object size back to Relay's 552 B, and no repeated `Unid` when a call stalls for a counter wrap.

---

## Pre-merge Checklist

| # | Gate | Status | Notes |
|---|------|--------|-------|
| 2a | Correct branch | PASS (deviation) | Work on `chore/261226-0-s3-4-release-0-2-1` cut from develop @ f68133a; develop is never edited directly. |
| 2b | Working tree clean | PASS | Clean at start; every release-prep edit is committed. |
| 2c | Synced with remote | PASS | The branch base equals origin/develop (f68133a) after fetch. The branch itself is local only. |
| 2d | No pending branches | PASS | `origin/fix/261225-0-s3-3-ring-size-unid-stall` is fully merged (0 commits ahead of develop); only its deletion is open (leaf S4.1). |
| 2e | Commit log reviewed | PASS | 76 commits master..HEAD before the commit of this file. |
| 2f | CI green on develop | PASS | https://github.com/brunomaida/Prim/actions/runs/51924450297 = success on f68133a. The release commits have no CI run yet. |
| 3a | Build succeeds (zero warnings) | PASS | `dotnet build Prim.sln -c Release --no-incremental -warnaserror`: 0 warnings, 0 errors (SDK 10.0.116). |
| 3b | No banned patterns | PASS | `DateTime.UtcNow` only in `UtcAnchor.cs`, `NativeMemory` only in `NativeBuffer.cs`, no `System.Linq`. |
| 4 | Tests pass | PASS | 255/255 passed, 0 skipped on net9.0 (9.0.23) and net10.0 (10.0.16), commit gate filter. Manual `Category=Stress`: the 3 ring and `Unid` tests pass on both; the 2 `SeqLock` tests refuse to run on this 4-CPU container (they need 5), as they do at v0.2.0. `SeqLock.cs` has not changed since v0.2.0. |
| 4a | Security test coverage | N/A | Owner confirmed when asked on 2026-12-26: Prim has no auth/PII/financial/public-internet surface (BCL-only in-process library). |
| 4b | Web surface | N/A | No `web-surface:` declaration. |
| 5.0 | changelog.d fragments consolidated | PASS | 7 fragments folded into `[0.2.1] - 2026-12-26`, archived to `changelog.d/archived/0.2.1/`. One fragment written after the fold (this gate record) stays for the next release. |
| 5a | CHANGELOG versioned | PASS | `[0.2.1] - 2026-12-26` present; empty `[Unreleased]` above it. |
| 5b | Project docs up-to-date | PASS | TOPOLOGY, README and the hot-path reports describe 0.2.1. |
| 5c | CLAUDE.md consistent | PASS | Modified 2026-12-26. |
| 5d | README.md current | PASS | Project table lists the 3 `.sln` projects. |
| 5e | TOPOLOGY.md updated | PASS | In the master..HEAD diff. |
| 5e-bis | ADR freshness | WARN | `docs/TOPOLOGY.md` changed after the last ADR commit (b1c52aa): consumer list and in-box references (39f5f33), version line (a7b4430); no new decision. Advisory, accepted per the Gate index. |
| 5f | Benchmark report present | PASS | `docs/reports/bench-history/`; `bench-history-cli gate`: 12 gated benches, none beyond 15 %. It covers no ring or `Unid` row. Allocation check by hand: `UnidBench` 0 B/op on the new code (S3.3, `441235d`); the other ungated rows are carried from S2.6, and `SpscRingBench` was not run again on 0.2.1. `UnidBench` is record only; the owner accepted its +23 % `ManualClock` row on `net10.0` on 2026-12-25. Ring parity: see Owner decisions. |
| 5g | README API references valid | PASS | No missing `Prim.*` call reference. |
| 5h | Hot-path reports fresh | PASS | The 3 source files changed since v0.2.0 are covered by the S3.4 audit and cost map of 2026-12-26. The older reports are stale by date for those files only and still cover the unchanged ones. |
| 5i | Bench history fresh | N/A | No `docs/perf/bench-history.csv`. |
| 5j | README baseline drift | N/A | No CSV, no markers. |
| 5k | Bench refs inventory | N/A | No CSV data row. |
| 5l | README auto-update | N/A | 5j not triggered. |
| 5m | Declared docs freshness | PASS | `docs/TOPOLOGY.md` committed after `Directory.Build.props` (a7b4430 after 331fb6d). |
| 5n | README quality audit | PASS | Overview, Architecture, Getting Started and Performance present; one ASCII diagram. |
| 5o | Doc-taxonomy completeness | PASS | `docs-doctor`: all required files present. |
| 5p | Doc-index freshness | PASS | `retrofit_docs.py --check`: current. |
| 5q | External lib DLL freshness | N/A | No `.claude/config/libs-manifest.json`. |
| 5r | Flow-graph sync check | N/A | No `flow-graph:` declaration. |
| 6 | Version tags set | PASS | `Directory.Build.props` `<Version>0.2.1</Version>`. |
| 7 | No sensitive files | PASS | No match in master..HEAD. |

## Additional checks

- Public API: `PublicAPI.*` unchanged since v0.2.0; ApiCompat against a v0.2.0 build finds no breaking change on either TFM.
- R7 disassembly on the 0.2.1 code (x64 Linux): `PrimSpscBatchDisasm` 0 full fences, Relay control 1, on both TFMs.
- Trial pack from a clean clone: 0 `<dependency>`, README of 0.2.1. A fresh-cache consumer pinned to `[0.2.1]` builds and runs `SpscRing<long>` and `Unid.NewId` on both TFMs. This package is discarded: the release package is built from the tag.
- `docs-linkcheck`: 0 broken links.

## Version note

The `version-bump` rule proposes 0.3.0 (MINOR), because two folded fragments hold `#### Added`. Those bullets are ADRs, a roadmap row and a config file; nothing was added to the package. 0.2.1 is the version of leaf S3.4; the owner confirmed it on 2026-12-26.

## Owner decisions, 2026-12-26

- Version 0.2.1 and gate 4a: confirmed (rows above).
- Ring parity against Relay, the only timing gate of the ring suites, last ran on the 0.2.0 code (S2.6). The publish and consume code has the same instructions (S3.4 audit, row 2). The release goes to master with the carried result; leaf S4.2 measures it on a quiet host before the feed push (changed on 2026-12-29, below).
- The steps that need the owner's machine wait in roadmap phase S4.

## Owner decision, 2026-12-29

- Publish 0.2.1 to GitHub Packages now, before S4.2: the owner is away from the local machine. This is an exception to the ring parity gate for 0.2.1 only. S4.2 still runs before the merge of Relay S29; a ratio above 1.15 then needs a new Prim version, because 0.2.1 cannot be replaced.

## Commits in this Release

76 commits master..HEAD, merges not listed:

- ae95152 chore(release): consolidate 0.2.1 fragments and refresh the hot-path reports (S3.4)
- a7b4430 docs(topology): record 0.2.1 package metadata (S3.4)
- 331fb6d chore: prepare release v0.2.1 (S3.4)
- e411c33 docs(S3.4): open leaf S3.4
- 9035955 docs(S3.5): regenerate the implementation report for this leaf only
- 5277098 chore: regenerate docs index and roadmap data
- f140967 docs(S3.5): close leaf S3.5
- 519af55 docs(S3.5): name the runtimes and the side A commit of the S3.3 measurements
- 3fad980 docs(S3.5): correct a rounded p95 and the fragment layout
- 7ed1d96 docs(S3.5): point row S3.5 to its fragment
- 51cc341 docs(S3.1): regenerate the implementation report with a resolvable range
- fa342a3 docs(S3.5): add the changelog fragment
- 8a0540d docs(S3.5): correct the S3.3 audit costs, audit E19 and add the measurement data
- 019ca89 docs(S3.5): correct the second-read condition and the pipe claim in the S3.3 fragment
- aa84d31 docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
- f32c2f3 test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
- de804db docs(S3.5): open leaf S3.5
- cd7b20b docs(S3.1): name the README consumer lists in S3.4
- 123417c chore: regenerate docs index and roadmap data
- d954c4b docs(S3.1): close leaf S3.1
- 4f1748b docs(S3.1): name the README reference claim in S3.4
- 39f5f33 docs(S3.1): correct stale topology, bench and plan status facts
- b1c52aa docs(S3.1): point ADR D5 to the NewId contract instead of repeating it
- c3c4c6a docs(S3.1): point row S3.1 to its fragment (S3.1 Task 1)
- 2e5e9a9 docs(S3.1): mark the S2.8 open items resolved (S3.1 Task 1)
- 18bb353 docs(S3.1): add the changelog fragment (S3.1 Task 1)
- 365212a docs(S3.1): band S0.1 and S1.x under 0.1.0 and register S3.4 (S3.1 Task 1)
- 19cf610 docs(S3.1): name the in-box references and CpuTopology (S3.1 Task 1)
- 4b75191 docs(S3.1): point the zeroing decision to the S2.6 reversal (S3.1 Task 1)
- bf0909f docs(S3.1): add ADRs D3, D4 and D5 (S3.1 Task 1)
- 292523a docs(S3.1): open leaf S3.1
- 0eb9926 chore: regenerate docs index and roadmap data
- ed85341 docs(S3.3): close leaf S3.3
- 6f27972 test(S3.3): check stack growth, not an exact depth
- d22862a docs(S3.3): record the restart loop
- 9a4b224 fix(S3.3): restart Unid.NewId in a loop instead of recursion
- d269fe7 chore: regenerate docs index and roadmap data
- 5810e0d docs(S3.3): complete the changelog fragment and add the delta hot-path audit
- f1fd246 docs(S3.3): record the accepted ManualClock cost
- e033532 docs(S3.3): record the measured cost of both fixes
- 441235d perf(S3.3): detect a stalled NewId call through a read-mostly epoch
- dc950c5 perf(S3.3): keep the stall retry of NewId out of line
- 26c843a docs(S3.3): wrap the NewId remarks
- 40f102c fix(S3.3): read the clock again when a stalled NewId call spans a counter wrap
- 95a1bf4 fix(S3.3): derive the SpscRing byte length instead of storing it
- 6e361f2 docs(S3.3): open the leaf for the 0.2.1 fixes
- ea0738d chore: regenerate docs index and roadmap data
- 181913b docs(S3.2): close leaf S3.2
- 92e6bb6 docs(S3.2): link the S1.8 design
- f222ddd chore: rebuild roadmap data (S3.2)
- ff9b849 chore(S3.2): seed metron.exclusions.json (S3.2 Task 1)
- 0a0b2a9 docs(S3.2): open row (S3.2 Task 1)
- 4033a9a docs(S3.1): credit the branch fragment to S3.1
- 2bffa64 docs(S3.1): apply the branch review fixes
- 10b9cc8 chore: rebuild roadmap data
- 1ea3f8f docs(S3.1): record S2.8 as-built deviations and S2 review items
- 84151e2 docs(S3.1): register phase S3 and leaf S3.1
- e36fdcb docs(S2.8): close phase S2 (S2.8 Task 7)
- 64af211 chore: regenerate docs index and roadmap data
- 2ec0fcf docs(S2.8): close leaf S2.8
- 53a56b5 docs(S2.8): correct the 5e-bis reason (S2.8 Task 7)
- 0a356a7 docs(S2.8): record Prim 0.2.0 local feed publish (S2.8 Task 7)
- 3a1c8ca docs(S2.8): mark the design and plan approved
- 863eaf9 docs(S2.8): move owner decisions, split Task 6 routing, close the S2 row
- ee8b4cf docs(S2.8): apply the design and plan review fixes
- 105cdee docs(S2.8): add release and publish plan
- 8e80f1c docs(S2.8): add release and publish design
- 1d05360 docs(S2.8): open row

## Next Step

5e-bis is WARN, accepted (advisory). Every other gate is PASS or N/A. Nothing blocks.

1. Done: merge into develop (`9bc4927`), approved by the owner on 2026-12-26. Do not run step 5.0 of `/release-1-checklist` again for 0.2.1: it would write a second `[0.2.1]` section.
2. Done: `build.yml` green on `9bc4927` (https://github.com/brunomaida/Prim/actions/runs/51934653094), merge into master (`4a0240d`) and back-merge into develop, approved by the owner on 2026-12-26. This closes leaf S3.4.
3. Done: tag `v0.2.1` and its GitHub Release (owner, 2026-12-29); `release.yml` green on the tag (run 52521891422).
4. GitHub Packages publish (leaf S4.3), then on the owner's machine the local feed block (S4.1) and ring parity (S4.2), in any order. S4.2 comes before the merge of Relay S29.

## Commands for S4.1

The commit to publish is `4a0240d79ef4877084954a7ba1d3ba0920d9fe5a` (`chore: release v0.2.1` on master). Run in Git Bash, block by block; a feed version cannot be replaced.

Tag (done on 2026-12-29, do not run again). The second command must print one line, ending in `chore: release v0.2.1`:

```bash
git -C C:/Development/Libs/Prim fetch origin
git -C C:/Development/Libs/Prim log -1 --format="%H %s" 4a0240d79ef4877084954a7ba1d3ba0920d9fe5a
```

```bash
git -C C:/Development/Libs/Prim tag v0.2.1 4a0240d79ef4877084954a7ba1d3ba0920d9fe5a
git -C C:/Development/Libs/Prim push origin v0.2.1
```

GitHub Release (done on 2026-12-29, do not run again). `--verify-tag` stops the command when the tag is not on origin:

```bash
cat > C:/Development/Libs/.scratch/prim-0-2-1-notes.md <<'EOF'
## Fixed

- `SpscRing<T>`: the object is 552 B on x64, the size of Relay's ring; it was 560 B.
- `Unid.NewId`: a call that stalls between the clock read and the counter no longer repeats an id. The documented limit is 1 ms per 4,000,000 calls (was 4,194,304).

## Performance

- `Unid.NewId` p50 against 0.2.0, shared cloud VM: `SystemClock` +4 % on `net9.0` and -6 % on `net10.0`; `ManualClock` -2 % on `net9.0` and +23 % on `net10.0` (6.4 to 7.9 ns).
- No public API change.
EOF
gh release create v0.2.1 --verify-tag --title v0.2.1 --notes-file C:/Development/Libs/.scratch/prim-0-2-1-notes.md --repo brunomaida/Prim
```

GitHub Packages (leaf S4.3, owner decision 2026-12-29). Needs the tag on origin and `publish.yml` on `develop`. It runs before S4.2:

```bash
gh workflow run publish.yml --repo brunomaida/Prim -f tag=v0.2.1 -f commit=4a0240d79ef4877084954a7ba1d3ba0920d9fe5a
```

If the push landed but a later step failed, do not run it again: download the served file and compare it with the artifact of that run. If they differ, the local feed takes the served file.

Local feed. It takes the package of that run, because a second pack can have another hash and break the consumers' lock files; the run keeps it for 90 days. Set `RUN` first; the script stops unless that run succeeded, because only then is the artifact proven equal to the served file. Save as a file and run it with `bash`, so a failed line stops the rest. The log is `publish-0.2.1.log` in the scratch folder:

```bash
set -eo pipefail
VER=0.2.1; REPO=C:/Development/Libs/Prim; FEED=C:/Development/Libs/.nuget-local; SCR=C:/Development/Libs/.scratch/prim-0-2-1
mkdir -p "$SCR"; exec > >(tee -a "$SCR/publish-$VER.log") 2>&1
test -d "$FEED/prim/0.2.0"
if [ -e "$FEED/prim/$VER" ]; then echo "REFUSE: prim $VER already on the feed"; exit 1; fi
git -C "$REPO" fetch origin --tags
RUN=REPLACE_WITH_THE_ID_OF_THE_PUBLISH_RUN
test "$(gh run view "$RUN" --repo brunomaida/Prim --json conclusion --jq .conclusion)" = success
gh run download "$RUN" --repo brunomaida/Prim --name packages --dir "$SCR/out"
(cd "$SCR/out" && sha512sum -c SHA512SUMS)
unzip -p "$SCR/out/Prim.$VER.nupkg" Prim.nuspec > "$SCR/Prim.nuspec"
grep "commit=\"$(git -C "$REPO" rev-parse "v$VER^{commit}")\"" "$SCR/Prim.nuspec"
if grep -q '<dependency ' "$SCR/Prim.nuspec"; then echo "REFUSE: package has dependencies"; exit 1; fi
test -f "$SCR/out/Prim.$VER.snupkg"
dotnet nuget push "$SCR/out/Prim.$VER.nupkg" -s "$FEED"
test -f "$FEED/prim/$VER/prim.$VER.nupkg"
cp "$SCR/out/Prim.$VER.snupkg" "$FEED/prim/$VER/prim.$VER.snupkg"
cat "$FEED/prim/$VER/prim.$VER.nupkg.sha512"; echo
mkdir -p "$SCR/pc"
cat > "$SCR/pc/pc.csproj" <<EOF
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFrameworks>net9.0;net10.0</TargetFrameworks></PropertyGroup>
  <ItemGroup><PackageReference Include="Prim" Version="[$VER]" /></ItemGroup>
</Project>
EOF
cat > "$SCR/pc/Use.cs" <<'EOF'
public static class Use
{
    public static Prim.Identity.Unid Id() => Prim.Identity.Unid.NewId(Prim.Time.SystemClock.Instance);
}
EOF
cat > "$SCR/pc/NuGet.config" <<EOF
<configuration>
  <packageSources><clear /><add key="nuget.org" value="https://api.nuget.org/v3/index.json" /><add key="local" value="$FEED" /></packageSources>
  <packageSourceMapping>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
    <packageSource key="local"><package pattern="Prim" /></packageSource>
  </packageSourceMapping>
</configuration>
EOF
dotnet restore "$SCR/pc/pc.csproj" --packages "$SCR/pkgs"
dotnet build "$SCR/pc/pc.csproj" -c Release --no-restore
grep '"source"' "$SCR/pkgs/prim/$VER/.nupkg.metadata"
```

Merged branch left on origin:

```bash
git -C C:/Development/Libs/Prim push origin --delete fix/261225-0-s3-3-ring-size-unid-stall
```

## Post-release

- [x] Verify the `release.yml` run on tag `v0.2.1` (run 52521891422)
- [ ] Record the publish evidence and close leaf S4.1
