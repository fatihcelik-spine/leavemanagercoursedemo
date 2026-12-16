# Backlog — deferred findings

Findings triaged as **defer**: real, but fixed later by decision (`workflows/feature-development.md`,
step 7) — a human's, or `auto` by the Approvals rule (a Low/Info finding still reported after
fix-2 lands here with `Deferred by: auto`). Nothing lands here without that decision; noise is rejected in the triage record, not parked here.

- A criterion moved out at the ship gate (R-08, `→ moved to B-<n>`) lands here too, by the
  human's ship decision; the entry names the spec and criterion.
- One entry per finding, newest last. Delete the entry in the commit of the work that closes it.
- An entry that grows into new behavior becomes a spec (`specs/active/`), not a fix.

<!-- Format (labels stay English):
- **B-<n>** — <finding, one line> — Source: spec <NNNN>, review round <n> (<file:line>) — Severity: <…>
  — Recommendation: <the reviewer's action> — Deferred by: <name, or auto>, <YYYY-MM-DD>, <why>
  A decision deferred at bootstrap (its REPORT) uses Source: bootstrap <YYYY-MM-DD>.
-->

- **B-2** — `docs/conventions.md` "Known traps" bölümünde bash 3.2 tuzağı yok — Source: fix 20261216, review round 1 (`docs/conventions.md:58-63`) — Severity: Info
  — Recommendation: satır ekle: "`$( … )` içindeki `case` kalıpları macOS `/bin/sh` (bash 3.2) altında ayrıştırılamaz — kalıplara baş parantez ver: `(pat) … ;;` — from fix 20261216" — Deferred by: auto, 2026-12-16, fix diff'i dar kalsın
- **B-5** — darwin'de zincirin bir üst seviyesinde verilen "not from check" kararı (yeni servisin çocuğu, `c = p` yolu) test edilmiyor — Source: fix 20261216-2, review round 1 (`scripts/selftest:240-252`, `scripts/residue:144`) — Severity: Low
  — Recommendation: fake ps fixture'a `4249 4248 4248` satırı ve bir `has` ekle — Deferred by: auto, 2026-12-16, kod elle izlendi ve doğru; kapsama boşluğu
- **B-6** — macOS'ta residue'dan kaçış sınıfı dokümanın ima ettiğinden geniş olabilir: bir aracın kendi detached spawn'ı (ör. Playwright tarayıcıları, doğrulanmadı) ve launchd üzerinden başlatılanlar (`open -a`) da "not from check" sayılır — Source: fix 20261216-2, review round 2 (`docs/testing.md:134-135`, `scripts/residue:140`) — Severity: Low
  — Recommendation: e2e/tarayıcı adımı check.conf'a girdiğinde macOS'ta pgid'sini doğrula; kaçış cümlesini buna göre genişlet — Deferred by: auto, 2026-12-16, bu yığında e2e ve Playwright yok
