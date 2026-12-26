# Implementation Report — s3-1-adrs-doc-fixes

- **Branch:** `docs/261226-0-s3-1-adrs-doc-fixes`
- **Range:** `8e54d3c..cd7b20b`
- **Período:** 2026-12-26 08:23 → 2026-12-26 08:50
- **Status:** `final`
- **Gerado em:** 2026-12-26 08:50

## Resumo

ADR D3 (`SeqLock` reader takes no full fence on x64), D4 (`MpscRing` zeroes consumed payloads) and D5 (`Unid.NewId` is unique within one process only).

## Mudanças

### Added (3)

- `changelog.d/docs-261226-0-s3-1-adrs-doc-fixes.md` (+20/-0, doc)
- `docs/superpowers/reports/2026-12-26-s3-1-adrs-doc-fixes.html` (+717/-0, doc)
- `docs/superpowers/reports/2026-12-26-s3-1-adrs-doc-fixes.md` (+160/-0, doc)

### Changed (12)

- `CLAUDE.md` (+2/-2, doc)
- `docs/TOPOLOGY.md` (+4/-4, doc)
- `docs/_index.md` (+2/-2, doc)
- `docs/architecture-decisions.md` (+16/-1, doc)
- `docs/bench-methodology.md` (+1/-1, doc)
- `docs/reports/2026-12-16-s2-5-ring-residuals.md` (+2/-0, doc)
- `docs/roadmap.config.json` (+5/-2, doc)
- `docs/roadmap.data.json` (+351/-296, doc)
- `docs/roadmap.md` (+3/-2, doc)
- `docs/superpowers/plans/2026-12-16-s2-1-prim-0-2-plan.md` (+3/-1, doc)
- `docs/superpowers/plans/2026-12-18-s2-7-release-prep.md` (+1/-1, doc)
- `docs/superpowers/specs/2026-12-18-s2-8-release-0-2-0-design.md` (+12/-12, test)

### Changelog fragment

**docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26:**
- ADR D3 (`SeqLock` reader takes no full fence on x64), D4 (`MpscRing` zeroes consumed payloads) and D5 (`Unid.NewId` is unique within one process only).
- Roadmap leaf S3.4: Prim 0.2.1 release and local feed publish.
- Correction to the `[0.2.0]` entry: `MpscRing` payload zeroing did not change from 0.1.0. Both releases zero the consumed payload in `TryConsume` and `TryConsumeBatch`; only unreleased code between them did not.
- The S2.5 ring residuals report and the Prim 0.2 plan now point to the evidence that restored payload zeroing.
- `docs/TOPOLOGY.md` names the in-box assemblies referenced since 0.2.0 and the planned consumer ServiceControl.Kit; `CLAUDE.md` names `CpuTopology` and what `bench-history` holds.
- Bench methodology: the ring exception is in spec § 5.5, no longer pending. The Prim 0.2 and S2.7 plans are marked approved.
- Roadmap tracker shows S0.1 and S1.1 to S1.7 under 0.1.0.

## Arquivos tocados

### test (1)

- [`docs/superpowers/specs/2026-12-18-s2-8-release-0-2-0-design.md`](../specs/2026-12-18-s2-8-release-0-2-0-design.md) — M (+12/-12)

### doc (14)

- [`CLAUDE.md`](../../../CLAUDE.md) — M (+2/-2)
- [`changelog.d/docs-261226-0-s3-1-adrs-doc-fixes.md`](../../../changelog.d/docs-261226-0-s3-1-adrs-doc-fixes.md) — A (+20/-0)
- [`docs/TOPOLOGY.md`](../../TOPOLOGY.md) — M (+4/-4)
- [`docs/_index.md`](../../_index.md) — M (+2/-2)
- [`docs/architecture-decisions.md`](../../architecture-decisions.md) — M (+16/-1)
- [`docs/bench-methodology.md`](../../bench-methodology.md) — M (+1/-1)
- [`docs/reports/2026-12-16-s2-5-ring-residuals.md`](../../reports/2026-12-16-s2-5-ring-residuals.md) — M (+2/-0)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+5/-2)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+351/-296)
- [`docs/roadmap.md`](../../roadmap.md) — M (+3/-2)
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

_Sem testes adicionados ou modificados no range._

## Commits ↔ changelog

- **docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26:** ADR D3 (`SeqLock` reader takes no full fence on x64), D4 (`MpscRing` zeroes consumed payloads) and D5 (`Unid.NewId` is unique within one process only).
  - [`b1c52aa`](https://github.com/brunomaida/Prim/commit/b1c52aa420a56848db215a7a6b49594be77bac4b) docs(S3.1): point ADR D5 to the NewId contract instead of repeating it
- **docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26:** Roadmap leaf S3.4: Prim 0.2.1 release and local feed publish.
  - [`292523a`](https://github.com/brunomaida/Prim/commit/292523a9409295c799fa0d2fa8a23188d678969a) docs(S3.1): open leaf S3.1
  - [`d954c4b`](https://github.com/brunomaida/Prim/commit/d954c4baab5ad13371f56ea39aefe12ad14ecf73) docs(S3.1): close leaf S3.1
  - [`123417c`](https://github.com/brunomaida/Prim/commit/123417c7806310b481096553ada906b6e7002849) chore: regenerate docs index and roadmap data
- **docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26:** Correction to the `[0.2.0]` entry: `MpscRing` payload zeroing did not change from 0.1.0. Both releases zero the consumed payload in `TryConsume` and `TryConsumeBatch`; only unreleased code between them did not.
  - [`4b75191`](https://github.com/brunomaida/Prim/commit/4b751917cf43dfa69eddf3061d16d2d9baa9bd75) docs(S3.1): point the zeroing decision to the S2.6 reversal (S3.1 Task 1)
- **docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26:** The S2.5 ring residuals report and the Prim 0.2 plan now point to the evidence that restored payload zeroing.
  - [`4b75191`](https://github.com/brunomaida/Prim/commit/4b751917cf43dfa69eddf3061d16d2d9baa9bd75) docs(S3.1): point the zeroing decision to the S2.6 reversal (S3.1 Task 1)
  - [`c3c4c6a`](https://github.com/brunomaida/Prim/commit/c3c4c6ab1cbfb8229c304806bab9abac96a9f5ac) docs(S3.1): point row S3.1 to its fragment (S3.1 Task 1)
  - [`b1c52aa`](https://github.com/brunomaida/Prim/commit/b1c52aa420a56848db215a7a6b49594be77bac4b) docs(S3.1): point ADR D5 to the NewId contract instead of repeating it
  - [`39f5f33`](https://github.com/brunomaida/Prim/commit/39f5f3315d770d078eaea61e7273b68f2dbfc527) docs(S3.1): correct stale topology, bench and plan status facts
  - [`4f1748b`](https://github.com/brunomaida/Prim/commit/4f1748ba9f08305bd45603b193d630d86be14b72) docs(S3.1): name the README reference claim in S3.4
- **docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26:** `docs/TOPOLOGY.md` names the in-box assemblies referenced since 0.2.0 and the planned consumer ServiceControl.Kit; `CLAUDE.md` names `CpuTopology` and what `bench-history` holds.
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
  - [`cd7b20b`](https://github.com/brunomaida/Prim/commit/cd7b20b8605f0602ba3986985f5b88408e27edb8) docs(S3.1): name the README consumer lists in S3.4
- **docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26:** Bench methodology: the ring exception is in spec § 5.5, no longer pending. The Prim 0.2 and S2.7 plans are marked approved.
  - [`39f5f33`](https://github.com/brunomaida/Prim/commit/39f5f3315d770d078eaea61e7273b68f2dbfc527) docs(S3.1): correct stale topology, bench and plan status facts
- **docs/261226-0-s3-1-adrs-doc-fixes — 2026-12-26:** Roadmap tracker shows S0.1 and S1.1 to S1.7 under 0.1.0.
  - [`365212a`](https://github.com/brunomaida/Prim/commit/365212a79a56e2441f5ca61b4234b04ce251550b) docs(S3.1): band S0.1 and S1.x under 0.1.0 and register S3.4 (S3.1 Task 1)
  - [`4f1748b`](https://github.com/brunomaida/Prim/commit/4f1748ba9f08305bd45603b193d630d86be14b72) docs(S3.1): name the README reference claim in S3.4
  - [`123417c`](https://github.com/brunomaida/Prim/commit/123417c7806310b481096553ada906b6e7002849) chore: regenerate docs index and roadmap data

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
- [`cd7b20b`](https://github.com/brunomaida/Prim/commit/cd7b20b8605f0602ba3986985f5b88408e27edb8) docs(S3.1): name the README consumer lists in S3.4

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
