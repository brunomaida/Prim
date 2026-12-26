# Implementation Report — s3-5-unid-stack-test

- **Branch:** `fix/261226-0-s3-5-unid-stack-test`
- **Range:** `origin/devel..HEAD`
- **Período:** 2026-12-26 08:23 → 2026-12-26 08:45
- **Status:** `final`
- **Gerado em:** 2026-12-26 08:45

## Resumo

`NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth` now fails when `Unid.NewId` grows the stack by one frame per restart. Before, its bound of 20 frames over 19 restarts accepted that growth; the bound is now 10.

## Mudanças

### Added (4)

- `changelog.d/docs-261226-0-s3-1-adrs-doc-fixes.md` (+20/-0, doc)
- `changelog.d/fix-261226-0-s3-5-unid-stack-test.md` (+18/-0, test)
- `docs/superpowers/reports/2026-12-26-s3-1-adrs-doc-fixes.html` (+717/-0, doc)
- `docs/superpowers/reports/2026-12-26-s3-1-adrs-doc-fixes.md` (+160/-0, doc)

### Changed (17)

- `CLAUDE.md` (+2/-2, doc)
- `changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md` (+3/-3, doc)
- `docs/TOPOLOGY.md` (+4/-4, doc)
- `docs/_index.md` (+2/-2, doc)
- `docs/architecture-decisions.md` (+16/-1, doc)
- `docs/bench-methodology.md` (+1/-1, doc)
- `docs/reports/2026-12-16-s2-5-ring-residuals.md` (+2/-0, doc)
- `docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md` (+41/-10, doc)
- `docs/roadmap.config.json` (+5/-2, doc)
- `docs/roadmap.data.json` (+384/-298, doc)
- `docs/roadmap.md` (+4/-2, doc)
- `docs/superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md` (+3/-1, doc)
- `docs/superpowers/plans/2026-12-18-s2-7-release-prep.md` (+1/-1, doc)
- `docs/superpowers/specs/2026-12-18-s2-8-release-0-2-0-design.md` (+12/-12, test)
- `src/Prim/Identity/Unid.cs` (+1/-1, src)
- `src/Prim/Identity/UnidGenerator.cs` (+1/-1, src)
- `tests/Prim.Tests/Identity/UnidTests.cs` (+1/-1, test)

### Changelog fragment

**fix/261226-0-s3-5-unid-stack-test — 2026-12-26:**
- `NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth` now fails when `Unid.NewId` grows the stack by one frame per restart. Before, its bound of 20 frames over 19 restarts accepted that growth; the bound is now 10.
- Root-cause: NA · Regression-test: Prim.Tests.Identity.UnidTests.NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth
- XML docs: the `Unid` counter wraps every 4,194,304 increments and one epoch is 65,536 counter values. A restart discards a value, so neither is a count of ids.
- The S3.3 hot-path audit delta corrects three costs and the ARM64 status, audits inlining (E19) and holds the measurement data behind its `measured` rows.
- The S3.3 fragment states when `Unid.NewId` reads the clock again, and limits its claim on Relay pipe bytes to the measured rows.

## Arquivos tocados

### src (2)

- [`src/Prim/Identity/Unid.cs`](../../../src/Prim/Identity/Unid.cs) — M (+1/-1)
- [`src/Prim/Identity/UnidGenerator.cs`](../../../src/Prim/Identity/UnidGenerator.cs) — M (+1/-1)

### test (3)

- [`changelog.d/fix-261226-0-s3-5-unid-stack-test.md`](../../../changelog.d/fix-261226-0-s3-5-unid-stack-test.md) — A (+18/-0)
- [`docs/superpowers/specs/2026-12-18-s2-8-release-0-2-0-design.md`](../specs/2026-12-18-s2-8-release-0-2-0-design.md) — M (+12/-12)
- [`tests/Prim.Tests/Identity/UnidTests.cs`](../../../tests/Prim.Tests/Identity/UnidTests.cs) — M (+1/-1)

### doc (16)

- [`CLAUDE.md`](../../../CLAUDE.md) — M (+2/-2)
- [`changelog.d/docs-261226-0-s3-1-adrs-doc-fixes.md`](../../../changelog.d/docs-261226-0-s3-1-adrs-doc-fixes.md) — A (+20/-0)
- [`changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md`](../../../changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md) — M (+3/-3)
- [`docs/TOPOLOGY.md`](../../TOPOLOGY.md) — M (+4/-4)
- [`docs/_index.md`](../../_index.md) — M (+2/-2)
- [`docs/architecture-decisions.md`](../../architecture-decisions.md) — M (+16/-1)
- [`docs/bench-methodology.md`](../../bench-methodology.md) — M (+1/-1)
- [`docs/reports/2026-12-16-s2-5-ring-residuals.md`](../../reports/2026-12-16-s2-5-ring-residuals.md) — M (+2/-0)
- [`docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md`](../../reports/2026-12-25-s3-3-hot-path-audit-delta.md) — M (+41/-10)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+5/-2)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+384/-298)
- [`docs/roadmap.md`](../../roadmap.md) — M (+4/-2)
- [`docs/superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md`](../plans/2026-12-16-s2-1-prim-0-2-plan.md) — M (+3/-1)
- [`docs/superpowers/plans/2026-12-18-s2-7-release-prep.md`](../plans/2026-12-18-s2-7-release-prep.md) — M (+1/-1)
- [`docs/superpowers/reports/2026-12-26-s3-1-adrs-doc-fixes.html`](2026-12-26-s3-1-adrs-doc-fixes.html) — A (+717/-0)
- [`docs/superpowers/reports/2026-12-26-s3-1-adrs-doc-fixes.md`](2026-12-26-s3-1-adrs-doc-fixes.md) — A (+160/-0)

## Arquitetura impactada

**`docs/TOPOLOGY.md` diff:**

```diff
diff --git a/docs/TOPOLOGY.md b/docs/TOPOLOGY.md
index 9ec0c80..44ff712 100644
--- a/docs/TOPOLOGY.md
+++ b/docs/TOPOLOGY.md
@@ -7,7 +7,7 @@ created: 2026-12-15
 
 # Prim — Topology
 
-Prim is the hot base of the Libs framework. It depends on the BCL only. Metrics references it; its planned consumers are Relay, KStream.Temporal, Journal, Reply, Wave and Log2. Spec: [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.1 and § 5.2. Peers: [architecture decisions](architecture-decisions.md), [bench methodology](bench-methodology.md).
+Prim is the hot base of the Libs framework. It depends on the BCL only. Metrics references it; its planned consumers are Relay, KStream.Temporal, Journal, Reply, ServiceControl.Kit, Wave and Log2. Spec: [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.1 and § 5.2. Peers: [architecture decisions](architecture-decisions.md), [bench methodology](bench-methodology.md).
 
 ## Assembly Roles
 
@@ -17,12 +17,12 @@ Prim is the hot base of the Libs framework. It depends on the BCL only. Metrics
 
 `tests/Prim.Tests` (xUnit, FluentAssertions) and `benchmarks/Prim.Benchmarks` (BenchmarkDotNet entry point) are cold and not listed as assemblies.
 
-Package metadata: `Prim` version 0.2.0, `PackageLicenseExpression` MIT, targets `net9.0;net10.0`. No dependency edge changed in 0.1.0 or 0.2.0.
+Package metadata: `Prim` version 0.2.0, `PackageLicenseExpression` MIT, targets `net9.0;net10.0`. No package dependency edge changed in 0.1.0 or 0.2.0. Since 0.2.0 `Prim` also references the in-box `System.Text.Json` (`Unid`, `UnidJsonConverter`) and `System.Security.Cryptography` (`Unid.FromGuidHash`), plus `System.Memory` and, on `net9.0`, `System.Runtime.Intrinsics` (`SeqLock`), all from the shared framework; none is a package dependency.
 
 ## Dependency Direction Graph
 
 ```
-  consumers: Metrics; planned: Relay, KStream.Temporal, Journal, Reply, Wave, Log2
+  consumers: Metrics; planned: Relay, KStream.Temporal, Journal, Reply, ServiceControl.Kit, Wave, Log2
         │  PackageReference [x.y.z] from the local feed
         ▼
   ┌────────────────────────────┐
@@ -33,7 +33,7 @@ Package metadata: `Prim` version 0.2.0, `PackageLicenseExpression` MIT, targets
   tests/Prim.Tests   benchmarks/Prim.Benchmarks
 ```
 
-Consumer arrows point toward Prim; Prim references no framework assembly.
+Consumer arrows point toward Prim; Prim references no other Libs framework assembly.
 
 <!-- doc-links:auto -->
 ## Related
```

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 8

**Arquivos:**
- [`tests/Prim.Tests/Identity/UnidTests.cs`](../../../tests/Prim.Tests/Identity/UnidTests.cs)

## Commits ↔ changelog

- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** `NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth` now fails when `Unid.NewId` grows the stack by one frame per restart. Before, its bound of 20 frames over 19 restarts accepted that growth; the bound is now 10.
  - [`c3c4c6a`](https://github.com/brunomaida/Prim/commit/c3c4c6ab1cbfb8229c304806bab9abac96a9f5ac) docs(S3.1): point row S3.1 to its fragment (S3.1 Task 1)
  - [`b1c52aa`](https://github.com/brunomaida/Prim/commit/b1c52aa420a56848db215a7a6b49594be77bac4b) docs(S3.1): point ADR D5 to the NewId contract instead of repeating it
  - [`4f1748b`](https://github.com/brunomaida/Prim/commit/4f1748ba9f08305bd45603b193d630d86be14b72) docs(S3.1): name the README reference claim in S3.4
  - [`8557259`](https://github.com/brunomaida/Prim/commit/855725956fc727d86ceb8debd55c7bd283179104) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
  - [`13d52b0`](https://github.com/brunomaida/Prim/commit/13d52b0e675c30bc153c43b7364d4cfe0cfe252f) docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
  - [`9e01f5f`](https://github.com/brunomaida/Prim/commit/9e01f5f1aab7b46d53af9320dbc8fb34c27dc405) docs(S3.5): point row S3.5 to its fragment
- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** Root-cause: NA · Regression-test: Prim.Tests.Identity.UnidTests.NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth
  - [`8557259`](https://github.com/brunomaida/Prim/commit/855725956fc727d86ceb8debd55c7bd283179104) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** XML docs: the `Unid` counter wraps every 4,194,304 increments and one epoch is 65,536 counter values. A restart discards a value, so neither is a count of ids.
  - [`292523a`](https://github.com/brunomaida/Prim/commit/292523a9409295c799fa0d2fa8a23188d678969a) docs(S3.1): open leaf S3.1
  - [`bf0909f`](https://github.com/brunomaida/Prim/commit/bf0909fe84036ff84ce4ba8f450eaaf4dea693e6) docs(S3.1): add ADRs D3, D4 and D5 (S3.1 Task 1)
  - [`4b75191`](https://github.com/brunomaida/Prim/commit/4b751917cf43dfa69eddf3061d16d2d9baa9bd75) docs(S3.1): point the zeroing decision to the S2.6 reversal (S3.1 Task 1)
  - [`19cf610`](https://github.com/brunomaida/Prim/commit/19cf61046a2c07af20fbb377af569b9410e88ab5) docs(S3.1): name the in-box references and CpuTopology (S3.1 Task 1)
  - [`365212a`](https://github.com/brunomaida/Prim/commit/365212a79a56e2441f5ca61b4234b04ce251550b) docs(S3.1): band S0.1 and S1.x under 0.1.0 and register S3.4 (S3.1 Task 1)
  - [`18bb353`](https://github.com/brunomaida/Prim/commit/18bb3531610b027d68fc587c1ab81bd91aba0555) docs(S3.1): add the changelog fragment (S3.1 Task 1)
  - [`2e5e9a9`](https://github.com/brunomaida/Prim/commit/2e5e9a913cbb1043a8cdf1b0fd6d6a610519cacd) docs(S3.1): mark the S2.8 open items resolved (S3.1 Task 1)
  - [`c3c4c6a`](https://github.com/brunomaida/Prim/commit/c3c4c6ab1cbfb8229c304806bab9abac96a9f5ac) docs(S3.1): point row S3.1 to its fragment (S3.1 Task 1)
  - [`b1c52aa`](https://github.com/brunomaida/Prim/commit/b1c52aa420a56848db215a7a6b49594be77bac4b) docs(S3.1): point ADR D5 to the NewId contract instead of repeating it
  - [`39f5f33`](https://github.com/brunomaida/Prim/commit/39f5f3315d770d078eaea61e7273b68f2dbfc527) docs(S3.1): correct stale topology, bench and plan status facts
  - [`4f1748b`](https://github.com/brunomaida/Prim/commit/4f1748ba9f08305bd45603b193d630d86be14b72) docs(S3.1): name the README reference claim in S3.4
  - [`d954c4b`](https://github.com/brunomaida/Prim/commit/d954c4baab5ad13371f56ea39aefe12ad14ecf73) docs(S3.1): close leaf S3.1
  - [`123417c`](https://github.com/brunomaida/Prim/commit/123417c7806310b481096553ada906b6e7002849) chore: regenerate docs index and roadmap data
  - [`9235797`](https://github.com/brunomaida/Prim/commit/923579738fe226d7ac6eb802c01720b16eb6a0ac) docs(S3.5): open leaf S3.5
  - [`8557259`](https://github.com/brunomaida/Prim/commit/855725956fc727d86ceb8debd55c7bd283179104) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
  - [`13d52b0`](https://github.com/brunomaida/Prim/commit/13d52b0e675c30bc153c43b7364d4cfe0cfe252f) docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
  - [`45d1e6a`](https://github.com/brunomaida/Prim/commit/45d1e6aaabc89bcef98d401b69f00f09260f84db) docs(S3.5): correct the second-read condition and the pipe claim in the S3.3 fragment
  - [`34e058e`](https://github.com/brunomaida/Prim/commit/34e058edf9c1b283edf0761b6a6dfe5986f0fea7) docs(S3.5): correct the S3.3 audit costs, audit E19 and add the measurement data
  - [`f2244ca`](https://github.com/brunomaida/Prim/commit/f2244cac608b7329d2713da21cd26d195aac453a) docs(S3.5): add the changelog fragment
  - [`9e01f5f`](https://github.com/brunomaida/Prim/commit/9e01f5f1aab7b46d53af9320dbc8fb34c27dc405) docs(S3.5): point row S3.5 to its fragment
  - [`de833e0`](https://github.com/brunomaida/Prim/commit/de833e0cc5517fa2615d63e1c538d8f9968ad8ce) docs(S3.5): correct a rounded p95 and the fragment layout
  - [`c12e570`](https://github.com/brunomaida/Prim/commit/c12e570e6219f5cd4b2de6b7d4e609b50b0b6e53) docs(S3.5): name the runtimes and the side A commit of the S3.3 measurements
- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** The S3.3 hot-path audit delta corrects three costs and the ARM64 status, audits inlining (E19) and holds the measurement data behind its `measured` rows.
  - [`c3c4c6a`](https://github.com/brunomaida/Prim/commit/c3c4c6ab1cbfb8229c304806bab9abac96a9f5ac) docs(S3.1): point row S3.1 to its fragment (S3.1 Task 1)
  - [`39f5f33`](https://github.com/brunomaida/Prim/commit/39f5f3315d770d078eaea61e7273b68f2dbfc527) docs(S3.1): correct stale topology, bench and plan status facts
  - [`123417c`](https://github.com/brunomaida/Prim/commit/123417c7806310b481096553ada906b6e7002849) chore: regenerate docs index and roadmap data
  - [`34e058e`](https://github.com/brunomaida/Prim/commit/34e058edf9c1b283edf0761b6a6dfe5986f0fea7) docs(S3.5): correct the S3.3 audit costs, audit E19 and add the measurement data
  - [`9e01f5f`](https://github.com/brunomaida/Prim/commit/9e01f5f1aab7b46d53af9320dbc8fb34c27dc405) docs(S3.5): point row S3.5 to its fragment
- **fix/261226-0-s3-5-unid-stack-test — 2026-12-26:** The S3.3 fragment states when `Unid.NewId` reads the clock again, and limits its claim on Relay pipe bytes to the measured rows.
  - [`18bb353`](https://github.com/brunomaida/Prim/commit/18bb3531610b027d68fc587c1ab81bd91aba0555) docs(S3.1): add the changelog fragment (S3.1 Task 1)
  - [`c3c4c6a`](https://github.com/brunomaida/Prim/commit/c3c4c6ab1cbfb8229c304806bab9abac96a9f5ac) docs(S3.1): point row S3.1 to its fragment (S3.1 Task 1)
  - [`b1c52aa`](https://github.com/brunomaida/Prim/commit/b1c52aa420a56848db215a7a6b49594be77bac4b) docs(S3.1): point ADR D5 to the NewId contract instead of repeating it
  - [`4f1748b`](https://github.com/brunomaida/Prim/commit/4f1748ba9f08305bd45603b193d630d86be14b72) docs(S3.1): name the README reference claim in S3.4
  - [`8557259`](https://github.com/brunomaida/Prim/commit/855725956fc727d86ceb8debd55c7bd283179104) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
  - [`13d52b0`](https://github.com/brunomaida/Prim/commit/13d52b0e675c30bc153c43b7364d4cfe0cfe252f) docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
  - [`45d1e6a`](https://github.com/brunomaida/Prim/commit/45d1e6aaabc89bcef98d401b69f00f09260f84db) docs(S3.5): correct the second-read condition and the pipe claim in the S3.3 fragment
  - [`f2244ca`](https://github.com/brunomaida/Prim/commit/f2244cac608b7329d2713da21cd26d195aac453a) docs(S3.5): add the changelog fragment
  - [`9e01f5f`](https://github.com/brunomaida/Prim/commit/9e01f5f1aab7b46d53af9320dbc8fb34c27dc405) docs(S3.5): point row S3.5 to its fragment
  - [`de833e0`](https://github.com/brunomaida/Prim/commit/de833e0cc5517fa2615d63e1c538d8f9968ad8ce) docs(S3.5): correct a rounded p95 and the fragment layout

### Todos os commits

- [`292523a`](https://github.com/brunomaida/Prim/commit/292523a9409295c799fa0d2fa8a23188d678969a) docs(S3.1): open leaf S3.1
- [`bf0909f`](https://github.com/brunomaida/Prim/commit/bf0909fe84036ff84ce4ba8f450eaaf4dea693e6) docs(S3.1): add ADRs D3, D4 and D5 (S3.1 Task 1)
- [`4b75191`](https://github.com/brunomaida/Prim/commit/4b751917cf43dfa69eddf3061d16d2d9baa9bd75) docs(S3.1): point the zeroing decision to the S2.6 reversal (S3.1 Task 1)
- [`19cf610`](https://github.com/brunomaida/Prim/commit/19cf61046a2c07af20fbb377af569b9410e88ab5) docs(S3.1): name the in-box references and CpuTopology (S3.1 Task 1)
- [`365212a`](https://github.com/brunomaida/Prim/commit/365212a79a56e2441f5ca61b4234b04ce251550b) docs(S3.1): band S0.1 and S1.x under 0.1.0 and register S3.4 (S3.1 Task 1)
- [`18bb353`](https://github.com/brunomaida/Prim/commit/18bb3531610b027d68fc587c1ab81bd91aba0555) docs(S3.1): add the changelog fragment (S3.1 Task 1)
- [`2e5e9a9`](https://github.com/brunomaida/Prim/commit/2e5e9a913cbb1043a8cdf1b0fd6d6a610519cacd) docs(S3.1): mark the S2.8 open items resolved (S3.1 Task 1)
- [`c3c4c6a`](https://github.com/brunomaida/Prim/commit/c3c4c6ab1cbfb8229c304806bab9abac96a9f5ac) docs(S3.1): point row S3.1 to its fragment (S3.1 Task 1)
- [`b1c52aa`](https://github.com/brunomaida/Prim/commit/b1c52aa420a56848db215a7a6b49594be77bac4b) docs(S3.1): point ADR D5 to the NewId contract instead of repeating it
- [`39f5f33`](https://github.com/brunomaida/Prim/commit/39f5f3315d770d078eaea61e7273b68f2dbfc527) docs(S3.1): correct stale topology, bench and plan status facts
- [`4f1748b`](https://github.com/brunomaida/Prim/commit/4f1748ba9f08305bd45603b193d630d86be14b72) docs(S3.1): name the README reference claim in S3.4
- [`d954c4b`](https://github.com/brunomaida/Prim/commit/d954c4baab5ad13371f56ea39aefe12ad14ecf73) docs(S3.1): close leaf S3.1
- [`123417c`](https://github.com/brunomaida/Prim/commit/123417c7806310b481096553ada906b6e7002849) chore: regenerate docs index and roadmap data
- [`9235797`](https://github.com/brunomaida/Prim/commit/923579738fe226d7ac6eb802c01720b16eb6a0ac) docs(S3.5): open leaf S3.5
- [`8557259`](https://github.com/brunomaida/Prim/commit/855725956fc727d86ceb8debd55c7bd283179104) test(S3.5): fail the Unid restart test on one stack frame per restart (S3.5 Task 1)
- [`13d52b0`](https://github.com/brunomaida/Prim/commit/13d52b0e675c30bc153c43b7364d4cfe0cfe252f) docs(S3.5): state the Unid counter wrap and epoch in increments, not ids
- [`45d1e6a`](https://github.com/brunomaida/Prim/commit/45d1e6aaabc89bcef98d401b69f00f09260f84db) docs(S3.5): correct the second-read condition and the pipe claim in the S3.3 fragment
- [`34e058e`](https://github.com/brunomaida/Prim/commit/34e058edf9c1b283edf0761b6a6dfe5986f0fea7) docs(S3.5): correct the S3.3 audit costs, audit E19 and add the measurement data
- [`f2244ca`](https://github.com/brunomaida/Prim/commit/f2244cac608b7329d2713da21cd26d195aac453a) docs(S3.5): add the changelog fragment
- [`9e01f5f`](https://github.com/brunomaida/Prim/commit/9e01f5f1aab7b46d53af9320dbc8fb34c27dc405) docs(S3.5): point row S3.5 to its fragment
- [`de833e0`](https://github.com/brunomaida/Prim/commit/de833e0cc5517fa2615d63e1c538d8f9968ad8ce) docs(S3.5): correct a rounded p95 and the fragment layout
- [`c12e570`](https://github.com/brunomaida/Prim/commit/c12e570e6219f5cd4b2de6b7d4e609b50b0b6e53) docs(S3.5): name the runtimes and the side A commit of the S3.3 measurements

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
