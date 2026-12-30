# Release Action — v0.2.2

**Date:** 2026-12-30
**Version:** 0.2.2 (owner, 2026-12-30)
**Branch:** chore/261230-0-s4-5-release-0-2-2 (cut from develop @ 8aaaa8d) -> develop -> master
**Stack:** .NET `net9.0;net10.0` / Prim.sln (Prim, Prim.Tests, Prim.Benchmarks)
**Summary:** Prim 0.2.2: `SpscRing<T>` small batches no longer pay for an empty second copy. MIT license file.

---

## Pre-merge Checklist

| # | Gate | Status | Notes |
|---|------|--------|-------|
| 2a | Correct branch | PASS (deviation) | Release branch cut from develop @ 8aaaa8d; develop is never edited directly. |
| 2b | Working tree clean | PASS | Every edit is committed. |
| 2c | Synced with remote | PASS | The branch base equals origin/develop after fetch. |
| 2d | No pending branches | PASS | `origin/fix/261225-0-s3-3-ring-size-unid-stall` is merged; only its deletion is open (S4.1). |
| 2e | Commit log reviewed | PASS | List below. |
| 2f | CI green on develop | PASS | https://github.com/brunomaida/Prim/actions/runs/52821367016 = success on 8aaaa8d. |
| 3a | Build succeeds (zero warnings) | PASS | `dotnet build Prim.sln -c Release --no-incremental -warnaserror`: 0 warnings, 0 errors. |
| 3b | No banned patterns | PASS | `DateTime.UtcNow` only in `UtcAnchor.cs`, `NativeMemory` only in `NativeBuffer.cs`, no `System.Linq`. |
| 4 | Tests pass | PASS | 262/262 on net9.0 and on net10.0, commit gate filter. Manual: the `SpscRing` stress test passes on both. |
| 4a | Security test coverage | N/A | No `security-surface:`; the owner confirmed there is none on 2026-12-26, and no surface was added since. |
| 4b | Web surface | N/A | No `web-surface:` declaration. |
| 5.0 | changelog.d fragments consolidated | PASS | 6 fragments. |
| 5a | CHANGELOG versioned | PASS | `[0.2.2] - 2026-12-30`; empty `[Unreleased]` above it. |
| 5b | Project docs up-to-date | PASS | TOPOLOGY, README and the hot-path reports describe 0.2.2. |
| 5c | CLAUDE.md consistent | PASS | Changed in this range (publish workflow). |
| 5d | README.md current | PASS | Project table lists the 3 `.sln` projects. |
| 5e | TOPOLOGY.md updated | PASS | In the diff. |
| 5e-bis | ADR freshness | WARN | TOPOLOGY version line changed after the last ADR; no new decision. Advisory. |
| 5f | Benchmark report present | PASS | S4.4 fragment, cloud VM, indicative. No gated bench-history row covers the changed code. Quiet-host ring parity: see Open gate. |
| 5g | README API references valid | PASS | No public API change since the 0.2.1 check, and no new reference. |
| 5h | Hot-path reports fresh | PASS | `SpscRing.cs`, the only changed source file, is covered by the S4.5 audit and cost map. |
| 5i-5l | Bench CSV gates | N/A | No `docs/perf/bench-history.csv`. |
| 5m | Declared docs freshness | PASS | `docs/TOPOLOGY.md` committed with `Directory.Build.props`. |
| 5n | README quality audit | PASS | Sections and diagram unchanged. |
| 5o | Doc-taxonomy completeness | PASS | `docs-doctor`: all required files present. |
| 5p | Doc-index freshness | PASS | `retrofit_docs.py --check` after the regeneration. |
| 5q | External lib DLL freshness | N/A | No manifest. |
| 5r | Flow-graph sync check | N/A | No declaration. |
| 6 | Version tags set | PASS | `<Version>0.2.2</Version>`. |
| 7 | No sensitive files | PASS | No match in master..HEAD. |

## Additional checks

- Public API: `PublicAPI.*` unchanged since v0.2.1.
- R7 disassembly: `PrimSpscBatchDisasm` 0 full fences, Relay control 1, on both TFMs.
- Trial pack: 0 `<dependency>`; a consumer pinned to `[0.2.2]` builds and runs the batch calls on both TFMs. That package is discarded: `publish.yml` builds the release package from the tag.

## Version note

`version-bump` proposes MINOR, because two fragments hold `#### Added`. Those bullets are a workflow, the license file and a benchmark; nothing was added to the package. The owner chose 0.2.2.

## Open gate

Quiet-host ring parity (S4.2) has not run on this code. The owner approved the release on 2026-12-30 with S4.2 still open. On the same day the owner postponed S4.2, so Relay S29 merged without it; it runs on 0.2.2 together with Relay S31. A ratio above 1.15 then needs a new version, because a published one cannot be replaced.

## Commits in this Release

- 2f314e9 chore: prepare release v0.2.2 (S4.5)
- cf99107 chore: rebuild roadmap data (S4.5)
- e4109dd docs(S4.5): open leaf S4.5
- 5da4074 chore: regenerate docs index and roadmap data
- 5caa847 docs(S4.4): close leaf S4.4
- 8ec81ea fix: hoist the ring mask and cover limited large batches in SpscRing
- 2ea946d fix(S4.4): skip the empty second copy in SpscRing batch calls
- 8a30545 docs(S4.4): open leaf S4.4
- 9820f3e chore: regenerate docs index and roadmap data
- bd0c5c1 chore: add the MIT license
- 9194559 ci(S4.3): apply the review findings
- 4be3cdb ci(S4.3): add the GitHub Packages publish workflow
- 5239f6c docs(S4.3): open leaf S4.3
- eddbb12 docs(S3.6): pin the implementation report range
- b2190e1 chore: regenerate docs index and roadmap data
- de74a6a docs(S3.6): close leaf S3.6
- 91f1b16 docs(S3.6): close phase S3 with the owner's exception to gate B4
- 1fb2f07 chore: regenerate docs index and roadmap data
- 4fbb44d docs(S3.6): fix the D6 review findings
- e36996e chore: regenerate docs index and roadmap data
- abbd931 docs(S3.6): add ADR D6 for the Unid.NewId stall design
- 317924d chore: regenerate docs index and roadmap data
- c55b9d1 docs(S3.4): regenerate the implementation report for the whole leaf
- c34b617 docs(S3.4): open leaf S3.6 for ADR D6 and the S3 close
- 81182fd chore: regenerate docs index and roadmap data
- bbe2a78 docs(S3.4): defer the close of phase S3 to S4.1
- 4b57c7a chore: regenerate docs index and roadmap data
- 8bbfb46 docs(S3.4): close leaf S3.4
- 3d6c0ea docs(S3.4): name the 0.2.1 commit to publish

## Next Step

5e-bis is WARN, accepted (advisory). Every other gate is PASS or N/A. Nothing blocks.

1. Done on 2026-12-30: merge into develop and master (`835eeb7`), back-merge, tag and GitHub Release (owner, in the browser).
2. Done on 2026-12-30: `publish.yml`, started by the owner in the browser with `tag` = `v0.2.2` and `commit` = the full 40-character SHA that the tag points to. If the push landed but a later step failed, do not run it again: download the served file and compare it with the artifact of that run. If they differ, the local feed takes the served file.
3. S4.1 (local feed) and S4.2 (ring parity) on the owner's machine.

## Local feed (S4.1)

For each version, take the package of its `publish.yml` run, never a second pack. The run keeps it for 90 days. Set `VER` and `RUN` first; the publish run of 0.2.1 is `52524466121`, of 0.2.2 `52834164980`. Save the block as a file and run it with `bash`, so a failed line stops the rest. The log is `publish-<version>.log` in the scratch folder:

```bash
set -eo pipefail
VER=0.2.2; REPO=C:/Development/Libs/Prim; FEED=C:/Development/Libs/.nuget-local; SCR=C:/Development/Libs/.scratch/prim-$VER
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

- [x] Verify the `release.yml` run on tag `v0.2.2` (run 52834014747)
- [x] `publish.yml` for 0.2.2 (run 52834164980, commit `835eeb7c1252b46577a14703cee0ec9e74583380`)
- [ ] Record the publish evidence of 0.2.1 and 0.2.2 and close leaf S4.1
