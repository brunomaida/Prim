# Implementation Report — s3-6-unid-stall-adr

- **Branch:** `docs/261226-0-s3-6-unid-stall-adr`
- **Range:** `9760258..b2190e1`
- **Período:** 2026-12-26 10:40 → 2026-12-26 10:45
- **Status:** `final`
- **Gerado em:** 2026-12-26 10:45

## Resumo

ADR D6: `Unid.NewId` detects a stalled call through a shared epoch. It records the rejected first version and the accepted `ManualClock` cost.

## Mudanças

### Added (3)

- `changelog.d/docs-261226-0-s3-6-unid-stall-adr.md` (+14/-0, doc)
- `docs/superpowers/reports/2026-12-26-s3-6-unid-stall-adr.html` (+659/-0, doc)
- `docs/superpowers/reports/2026-12-26-s3-6-unid-stall-adr.md` (+101/-0, doc)

### Changed (6)

- `docs/TOPOLOGY.md` (+2/-2, doc)
- `docs/_index.md` (+2/-2, doc)
- `docs/architecture-decisions.md` (+6/-1, doc)
- `docs/roadmap.config.json` (+1/-1, doc)
- `docs/roadmap.data.json` (+22/-10, doc)
- `docs/roadmap.md` (+3/-3, doc)

### Changelog fragment

**docs/261226-0-s3-6-unid-stall-adr — 2026-12-26:**
- ADR D6: `Unid.NewId` detects a stalled call through a shared epoch. It records the rejected first version and the accepted `ManualClock` cost.
- Phase S3 is closed, with an owner-accepted exception: one merged remote branch waits for S4.1.
- `docs/TOPOLOGY.md` names the planned consumer Relay.Pipes; roadmap phase S3 is named after its content.

## Arquivos tocados

### doc (9)

- [`changelog.d/docs-261226-0-s3-6-unid-stall-adr.md`](../../../changelog.d/docs-261226-0-s3-6-unid-stall-adr.md) — A (+14/-0)
- [`docs/TOPOLOGY.md`](../../TOPOLOGY.md) — M (+2/-2)
- [`docs/_index.md`](../../_index.md) — M (+2/-2)
- [`docs/architecture-decisions.md`](../../architecture-decisions.md) — M (+6/-1)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+1/-1)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+22/-10)
- [`docs/roadmap.md`](../../roadmap.md) — M (+3/-3)
- [`docs/superpowers/reports/2026-12-26-s3-6-unid-stall-adr.html`](2026-12-26-s3-6-unid-stall-adr.html) — A (+659/-0)
- [`docs/superpowers/reports/2026-12-26-s3-6-unid-stall-adr.md`](2026-12-26-s3-6-unid-stall-adr.md) — A (+101/-0)

## Arquitetura impactada

**`docs/TOPOLOGY.md` diff:**

```diff
diff --git a/docs/TOPOLOGY.md b/docs/TOPOLOGY.md
index e824ae1..9a2fbc2 100644
--- a/docs/TOPOLOGY.md
+++ b/docs/TOPOLOGY.md
@@ -7,7 +7,7 @@ created: 2026-12-15
 
 # Prim — Topology
 
-Prim is the hot base of the Libs framework. It depends on the BCL only. Metrics references it; its planned consumers are Relay, KStream.Temporal, Journal, Reply, ServiceControl.Kit, Wave and Log2. Spec: [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.1 and § 5.2. Peers: [architecture decisions](architecture-decisions.md), [bench methodology](bench-methodology.md).
+Prim is the hot base of the Libs framework. It depends on the BCL only. Metrics references it; its planned consumers are Relay, Relay.Pipes, KStream.Temporal, Journal, Reply, ServiceControl.Kit, Wave and Log2. Spec: [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.1 and § 5.2. Peers: [architecture decisions](architecture-decisions.md), [bench methodology](bench-methodology.md).
 
 ## Assembly Roles
 
@@ -22,7 +22,7 @@ Package metadata: `Prim` version 0.2.1, `PackageLicenseExpression` MIT, targets
 ## Dependency Direction Graph
 
 ```
-  consumers: Metrics; planned: Relay, KStream.Temporal, Journal, Reply, ServiceControl.Kit, Wave, Log2
+  consumers: Metrics; planned: Relay, Relay.Pipes, KStream.Temporal, Journal, Reply, ServiceControl.Kit, Wave, Log2
         │  PackageReference [x.y.z] from the local feed
         ▼
   ┌────────────────────────────┐
```

## Testes

_Sem testes adicionados ou modificados no range._

## Commits ↔ changelog

- **docs/261226-0-s3-6-unid-stall-adr — 2026-12-26:** ADR D6: `Unid.NewId` detects a stalled call through a shared epoch. It records the rejected first version and the accepted `ManualClock` cost.
  - [`abbd931`](https://github.com/brunomaida/prim/commit/abbd931b128ab0de7d217ee43be2f545f77fdfef) docs(S3.6): add ADR D6 for the Unid.NewId stall design
- **docs/261226-0-s3-6-unid-stall-adr — 2026-12-26:** Phase S3 is closed, with an owner-accepted exception: one merged remote branch waits for S4.1.
  - [`91f1b16`](https://github.com/brunomaida/prim/commit/91f1b162ed2e0488d9e71edaf1c59c5c240a92a2) docs(S3.6): close phase S3 with the owner's exception to gate B4
- **docs/261226-0-s3-6-unid-stall-adr — 2026-12-26:** `docs/TOPOLOGY.md` names the planned consumer Relay.Pipes; roadmap phase S3 is named after its content.
  - [`abbd931`](https://github.com/brunomaida/prim/commit/abbd931b128ab0de7d217ee43be2f545f77fdfef) docs(S3.6): add ADR D6 for the Unid.NewId stall design
  - [`e36996e`](https://github.com/brunomaida/prim/commit/e36996e661bd71c81b48d510a2a9b2caa470e12f) chore: regenerate docs index and roadmap data
  - [`4fbb44d`](https://github.com/brunomaida/prim/commit/4fbb44d7ece3dbdab7522694882863f78752a3d8) docs(S3.6): fix the D6 review findings
  - [`1fb2f07`](https://github.com/brunomaida/prim/commit/1fb2f0703fe8bd49861953142326b53d6e1c6cca) chore: regenerate docs index and roadmap data
  - [`91f1b16`](https://github.com/brunomaida/prim/commit/91f1b162ed2e0488d9e71edaf1c59c5c240a92a2) docs(S3.6): close phase S3 with the owner's exception to gate B4
  - [`de74a6a`](https://github.com/brunomaida/prim/commit/de74a6ab6d22b2674b9ca4650951364e063f0a81) docs(S3.6): close leaf S3.6
  - [`b2190e1`](https://github.com/brunomaida/prim/commit/b2190e11d334283e95c0fb8c5760b57a582744e7) chore: regenerate docs index and roadmap data

### Todos os commits

- [`abbd931`](https://github.com/brunomaida/prim/commit/abbd931b128ab0de7d217ee43be2f545f77fdfef) docs(S3.6): add ADR D6 for the Unid.NewId stall design
- [`e36996e`](https://github.com/brunomaida/prim/commit/e36996e661bd71c81b48d510a2a9b2caa470e12f) chore: regenerate docs index and roadmap data
- [`4fbb44d`](https://github.com/brunomaida/prim/commit/4fbb44d7ece3dbdab7522694882863f78752a3d8) docs(S3.6): fix the D6 review findings
- [`1fb2f07`](https://github.com/brunomaida/prim/commit/1fb2f0703fe8bd49861953142326b53d6e1c6cca) chore: regenerate docs index and roadmap data
- [`91f1b16`](https://github.com/brunomaida/prim/commit/91f1b162ed2e0488d9e71edaf1c59c5c240a92a2) docs(S3.6): close phase S3 with the owner's exception to gate B4
- [`de74a6a`](https://github.com/brunomaida/prim/commit/de74a6ab6d22b2674b9ca4650951364e063f0a81) docs(S3.6): close leaf S3.6
- [`b2190e1`](https://github.com/brunomaida/prim/commit/b2190e11d334283e95c0fb8c5760b57a582744e7) chore: regenerate docs index and roadmap data

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
