---
adr: none
---

### chore/261229-0-s4-3-github-packages-publish — 2026-12-29

#### Added
- `publish.yml`: a manual workflow that checks a tag against a commit, tests, packs and pushes that version to GitHub Packages, then compares the served file with the packed one.

#### Changed
- The local feed takes the package that `publish.yml` built, not a second pack (`release-action.md`).

#### Perf

Perf: none — workflow and docs only.
