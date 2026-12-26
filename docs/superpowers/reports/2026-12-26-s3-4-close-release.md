# Implementation Report — s3-4-close-release

- **Branch:** `docs/261226-0-s3-4-close-release`
- **Range:** `f68133a..c34b617`
- **Período:** 2026-12-26 09:48 → 2026-12-26 10:37
- **Status:** `final`
- **Gerado em:** 2026-12-26 10:37

## Resumo

Leaf S3.4 is closed; `release-action.md` names the master commit that S4.1 tags and publishes. New leaf S3.6: ADR D6 and the close of phase S3.

## Mudanças

### Added (8)

- `changelog.d/archived/0.2.1/chore-261226-0-s3-4-release-0-2-1-prep.md` (+13/-0, doc)
- `changelog.d/chore-261226-0-s3-4-release-0-2-1.md` (+12/-0, doc)
- `changelog.d/docs-261226-0-s3-4-close-release.md` (+12/-0, doc)
- `docs/reports/2026-12-26-s3-4-hot-path-audit-delta.md` (+53/-0, doc)
- `docs/reports/2026-12-26-s3-4-resource-cost-map-delta.json` (+165/-0, doc)
- `docs/reports/2026-12-26-s3-4-resource-cost-map-delta.md` (+79/-0, doc)
- `docs/superpowers/reports/2026-12-26-s3-4-close-release.html` (+658/-0, doc)
- `docs/superpowers/reports/2026-12-26-s3-4-close-release.md` (+54/-0, doc)

### Changed (10)

- `CHANGELOG.md` (+29/-0, doc)
- `Directory.Build.props` (+1/-1, config)
- `README.md` (+11/-11, doc)
- `docs/TOPOLOGY.md` (+1/-1, doc)
- `docs/_index.md` (+2/-2, doc)
- `docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md` (+1/-1, doc)
- `docs/roadmap.config.json` (+4/-2, doc)
- `docs/roadmap.data.json` (+182/-50, doc)
- `docs/roadmap.md` (+10/-6, doc)
- `release-action.md` (+203/-35, doc)

### Renamed (6)

- `changelog.d/archived/0.2.1/chore-261218-0-s2-8-release-0-2-0.md` (+0/-0, doc)
- `changelog.d/archived/0.2.1/chore-261218-0-s3-2-metron-seed.md` (+0/-0, doc)
- `changelog.d/archived/0.2.1/docs-261218-0-s2-as-built.md` (+0/-0, doc)
- `changelog.d/archived/0.2.1/docs-261226-0-s3-1-adrs-doc-fixes.md` (+0/-0, doc)
- `changelog.d/archived/0.2.1/fix-261225-0-s3-3-ring-size-unid-stall.md` (+0/-0, doc)
- `changelog.d/archived/0.2.1/fix-261226-0-s3-5-unid-stack-test.md` (+0/-0, test)

### Changelog fragment

**docs/261226-0-s3-4-close-release — 2026-12-26:**
- Leaf S3.4 is closed; `release-action.md` names the master commit that S4.1 tags and publishes. New leaf S3.6: ADR D6 and the close of phase S3.

## Arquivos tocados

### test (1)

- [`changelog.d/archived/0.2.1/fix-261226-0-s3-5-unid-stack-test.md`](../../../changelog.d/archived/0.2.1/fix-261226-0-s3-5-unid-stack-test.md) — R (+0/-0)

### doc (22)

- [`CHANGELOG.md`](../../../CHANGELOG.md) — M (+29/-0)
- [`README.md`](../../../README.md) — M (+11/-11)
- [`changelog.d/archived/0.2.1/chore-261218-0-s2-8-release-0-2-0.md`](../../../changelog.d/archived/0.2.1/chore-261218-0-s2-8-release-0-2-0.md) — R (+0/-0)
- [`changelog.d/archived/0.2.1/chore-261218-0-s3-2-metron-seed.md`](../../../changelog.d/archived/0.2.1/chore-261218-0-s3-2-metron-seed.md) — R (+0/-0)
- [`changelog.d/archived/0.2.1/chore-261226-0-s3-4-release-0-2-1-prep.md`](../../../changelog.d/archived/0.2.1/chore-261226-0-s3-4-release-0-2-1-prep.md) — A (+13/-0)
- [`changelog.d/archived/0.2.1/docs-261218-0-s2-as-built.md`](../../../changelog.d/archived/0.2.1/docs-261218-0-s2-as-built.md) — R (+0/-0)
- [`changelog.d/archived/0.2.1/docs-261226-0-s3-1-adrs-doc-fixes.md`](../../../changelog.d/archived/0.2.1/docs-261226-0-s3-1-adrs-doc-fixes.md) — R (+0/-0)
- [`changelog.d/archived/0.2.1/fix-261225-0-s3-3-ring-size-unid-stall.md`](../../../changelog.d/archived/0.2.1/fix-261225-0-s3-3-ring-size-unid-stall.md) — R (+0/-0)
- [`changelog.d/chore-261226-0-s3-4-release-0-2-1.md`](../../../changelog.d/chore-261226-0-s3-4-release-0-2-1.md) — A (+12/-0)
- [`changelog.d/docs-261226-0-s3-4-close-release.md`](../../../changelog.d/docs-261226-0-s3-4-close-release.md) — A (+12/-0)
- [`docs/TOPOLOGY.md`](../../TOPOLOGY.md) — M (+1/-1)
- [`docs/_index.md`](../../_index.md) — M (+2/-2)
- [`docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md`](../../reports/2026-12-25-s3-3-hot-path-audit-delta.md) — M (+1/-1)
- [`docs/reports/2026-12-26-s3-4-hot-path-audit-delta.md`](../../reports/2026-12-26-s3-4-hot-path-audit-delta.md) — A (+53/-0)
- [`docs/reports/2026-12-26-s3-4-resource-cost-map-delta.json`](../../reports/2026-12-26-s3-4-resource-cost-map-delta.json) — A (+165/-0)
- [`docs/reports/2026-12-26-s3-4-resource-cost-map-delta.md`](../../reports/2026-12-26-s3-4-resource-cost-map-delta.md) — A (+79/-0)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+4/-2)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+182/-50)
- [`docs/roadmap.md`](../../roadmap.md) — M (+10/-6)
- [`docs/superpowers/reports/2026-12-26-s3-4-close-release.html`](2026-12-26-s3-4-close-release.html) — A (+658/-0)
- [`docs/superpowers/reports/2026-12-26-s3-4-close-release.md`](2026-12-26-s3-4-close-release.md) — A (+54/-0)
- [`release-action.md`](../../../release-action.md) — M (+203/-35)

### config (1)

- [`Directory.Build.props`](../../../Directory.Build.props) — M (+1/-1)

## Arquitetura impactada

**`docs/TOPOLOGY.md` diff:**

```diff
diff --git a/docs/TOPOLOGY.md b/docs/TOPOLOGY.md
index 44ff712..e824ae1 100644
--- a/docs/TOPOLOGY.md
+++ b/docs/TOPOLOGY.md
@@ -17,7 +17,7 @@ Prim is the hot base of the Libs framework. It depends on the BCL only. Metrics
 
 `tests/Prim.Tests` (xUnit, FluentAssertions) and `benchmarks/Prim.Benchmarks` (BenchmarkDotNet entry point) are cold and not listed as assemblies.
 
-Package metadata: `Prim` version 0.2.0, `PackageLicenseExpression` MIT, targets `net9.0;net10.0`. No package dependency edge changed in 0.1.0 or 0.2.0. Since 0.2.0 `Prim` also references the in-box `System.Text.Json` (`Unid`, `UnidJsonConverter`) and `System.Security.Cryptography` (`Unid.FromGuidHash`), plus `System.Memory` and, on `net9.0`, `System.Runtime.Intrinsics` (`SeqLock`), all from the shared framework; none is a package dependency.
+Package metadata: `Prim` version 0.2.1, `PackageLicenseExpression` MIT, targets `net9.0;net10.0`. No package dependency edge changed in 0.1.0, 0.2.0 or 0.2.1. Since 0.2.0 `Prim` also references the in-box `System.Text.Json` (`Unid`, `UnidJsonConverter`) and `System.Security.Cryptography` (`Unid.FromGuidHash`), plus `System.Memory` and, on `net9.0`, `System.Runtime.Intrinsics` (`SeqLock`), all from the shared framework; none is a package dependency.
 
 ## Dependency Direction Graph
```

## Testes

_Sem testes adicionados ou modificados no range._

## Commits ↔ changelog

- **docs/261226-0-s3-4-close-release — 2026-12-26:** Leaf S3.4 is closed; `release-action.md` names the master commit that S4.1 tags and publishes. New leaf S3.6: ADR D6 and the close of phase S3.
  - [`e411c33`](https://github.com/brunomaida/prim/commit/e411c330c2ee1123db370345fb2d08395210ac77) docs(S3.4): open leaf S3.4
  - [`331fb6d`](https://github.com/brunomaida/prim/commit/331fb6d9e429a6d2100059509c67610393e1888c) chore: prepare release v0.2.1 (S3.4)
  - [`ae95152`](https://github.com/brunomaida/prim/commit/ae9515264285ee389b2a9b2ea42cb1ff8d3245bf) chore(release): consolidate 0.2.1 fragments and refresh the hot-path reports (S3.4)
  - [`f7d593a`](https://github.com/brunomaida/prim/commit/f7d593a5bf4d4910cfad8b19e0069e160e612dd6) docs(release): record the 0.2.1 gates (S3.4)
  - [`85323fb`](https://github.com/brunomaida/prim/commit/85323fbecd852c895e2d964e3aad6fdc5a9a6d4c) docs(release): fix the 0.2.1 review findings (S3.4)
  - [`45381cc`](https://github.com/brunomaida/prim/commit/45381cc032f308fbcee6135264a92373a55095b3) docs(S3.4): move the owner-machine steps to roadmap phase S4
  - [`5c9adc1`](https://github.com/brunomaida/prim/commit/5c9adc1dd6c708ebb7fdef4767f6474955703edb) docs(release): record the owner's 0.2.1 answers (S3.4)
  - [`9bc4927`](https://github.com/brunomaida/prim/commit/9bc4927dd563d7c5b0d6759c56b13505f968b20d) Merge branch 'chore/261226-0-s3-4-release-0-2-1' into develop
  - [`4a0240d`](https://github.com/brunomaida/prim/commit/4a0240d79ef4877084954a7ba1d3ba0920d9fe5a) chore: release v0.2.1
  - [`e48cb18`](https://github.com/brunomaida/prim/commit/e48cb18619e49d568d6cf1706788bb9f617907f7) Merge branch 'master' into develop
  - [`3d6c0ea`](https://github.com/brunomaida/prim/commit/3d6c0ea5a77e366536140482cb118ca9aca1d589) docs(S3.4): name the 0.2.1 commit to publish
  - [`8bbfb46`](https://github.com/brunomaida/prim/commit/8bbfb46be150553f83095b9c12a43b20639ef015) docs(S3.4): close leaf S3.4
  - [`bbe2a78`](https://github.com/brunomaida/prim/commit/bbe2a781ba378c7c1eaa6dcda125126034e350ec) docs(S3.4): defer the close of phase S3 to S4.1
  - [`c34b617`](https://github.com/brunomaida/prim/commit/c34b617e402f2683dde795a4c20e767cd87416f4) docs(S3.4): open leaf S3.6 for ADR D6 and the S3 close

### Todos os commits

- [`e411c33`](https://github.com/brunomaida/prim/commit/e411c330c2ee1123db370345fb2d08395210ac77) docs(S3.4): open leaf S3.4
- [`331fb6d`](https://github.com/brunomaida/prim/commit/331fb6d9e429a6d2100059509c67610393e1888c) chore: prepare release v0.2.1 (S3.4)
- [`a7b4430`](https://github.com/brunomaida/prim/commit/a7b4430e630863b0f3ae6571c284a2848c6de831) docs(topology): record 0.2.1 package metadata (S3.4)
- [`ae95152`](https://github.com/brunomaida/prim/commit/ae9515264285ee389b2a9b2ea42cb1ff8d3245bf) chore(release): consolidate 0.2.1 fragments and refresh the hot-path reports (S3.4)
- [`f7d593a`](https://github.com/brunomaida/prim/commit/f7d593a5bf4d4910cfad8b19e0069e160e612dd6) docs(release): record the 0.2.1 gates (S3.4)
- [`85323fb`](https://github.com/brunomaida/prim/commit/85323fbecd852c895e2d964e3aad6fdc5a9a6d4c) docs(release): fix the 0.2.1 review findings (S3.4)
- [`45381cc`](https://github.com/brunomaida/prim/commit/45381cc032f308fbcee6135264a92373a55095b3) docs(S3.4): move the owner-machine steps to roadmap phase S4
- [`bbd31d5`](https://github.com/brunomaida/prim/commit/bbd31d5650a34f88914b420014288a7ef37fd15c) docs(S3.4): harden the S4.1 publish commands
- [`5c9adc1`](https://github.com/brunomaida/prim/commit/5c9adc1dd6c708ebb7fdef4767f6474955703edb) docs(release): record the owner's 0.2.1 answers (S3.4)
- [`9bc4927`](https://github.com/brunomaida/prim/commit/9bc4927dd563d7c5b0d6759c56b13505f968b20d) Merge branch 'chore/261226-0-s3-4-release-0-2-1' into develop
- [`4a0240d`](https://github.com/brunomaida/prim/commit/4a0240d79ef4877084954a7ba1d3ba0920d9fe5a) chore: release v0.2.1
- [`e48cb18`](https://github.com/brunomaida/prim/commit/e48cb18619e49d568d6cf1706788bb9f617907f7) Merge branch 'master' into develop
- [`3d6c0ea`](https://github.com/brunomaida/prim/commit/3d6c0ea5a77e366536140482cb118ca9aca1d589) docs(S3.4): name the 0.2.1 commit to publish
- [`8bbfb46`](https://github.com/brunomaida/prim/commit/8bbfb46be150553f83095b9c12a43b20639ef015) docs(S3.4): close leaf S3.4
- [`4b57c7a`](https://github.com/brunomaida/prim/commit/4b57c7a57db55910f72c601d9db43a4be232534e) chore: regenerate docs index and roadmap data
- [`bbe2a78`](https://github.com/brunomaida/prim/commit/bbe2a781ba378c7c1eaa6dcda125126034e350ec) docs(S3.4): defer the close of phase S3 to S4.1
- [`81182fd`](https://github.com/brunomaida/prim/commit/81182fd4bfc7f783857cf7c2a12b3a331440d898) chore: regenerate docs index and roadmap data
- [`c34b617`](https://github.com/brunomaida/prim/commit/c34b617e402f2683dde795a4c20e767cd87416f4) docs(S3.4): open leaf S3.6 for ADR D6 and the S3 close

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
