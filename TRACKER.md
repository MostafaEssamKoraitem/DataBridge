| Task | Milestone | Sprint | Dependencies | Status | Evidence |
|---|---|---|---|---|---|
| [DBE01](BACKLOG.md#dbe01) | M1 | E01 | — | In progress | DBE01-A below |
| [DBE02](BACKLOG.md#dbe02) | M1 | E01 | DBE01 | Planned | — |
| [DBE03](BACKLOG.md#dbe03) | M1 | E02 | DBE02 | Planned | — |
| [DBE04](BACKLOG.md#dbe04) | M1 | E02 | DBE03 | Planned | — |
| [DBE05](BACKLOG.md#dbe05) | M2 | E03 | DBE04 | Planned | — |
| [DBE06](BACKLOG.md#dbe06) | M2 | E03 | DBE05 | Planned | — |
| [DBE07](BACKLOG.md#dbe07) | M2 | E04 | DBE06 | Planned | — |
| [DBE08](BACKLOG.md#dbe08) | M2 | E04 | DBE07 | Planned | — |
| [DBE09](BACKLOG.md#dbe09) | M2 | E05 | DBE08 | Planned | — |
| [DBE10](BACKLOG.md#dbe10) | M3 | E05 | DBE09 | Planned | — |
| [DBE11](BACKLOG.md#dbe11) | M3 | E06 | DBE10 | Planned | — |
| [DBE12](BACKLOG.md#dbe12) | M3 | E06 | DBE11 | Planned | — |
| [DBE13](BACKLOG.md#dbe13) | M3 | E07 | DBE12 | Planned | — |
| [DBE14](BACKLOG.md#dbe14) | M3 | E07 | DBE13 | Planned | — |
| [DBE15](BACKLOG.md#dbe15) | M3 | E08 | DBE14 | Planned | — |
| [DBE16](BACKLOG.md#dbe16) | M4 | E08 | DBE15 | Planned | — |
| [DBE17](BACKLOG.md#dbe17) | M4 | E09 | DBE16 | Planned | — |
| [DBE18](BACKLOG.md#dbe18) | M4 | E09 | DBE17 | Planned | — |
| [DBE19](BACKLOG.md#dbe19) | M4 | E10 | DBE18 | Planned | — |
| [DBE20](BACKLOG.md#dbe20) | M4 | E10 | DBE19 | Planned | — |
| [DBE21](BACKLOG.md#dbe21) | M5 | E11 | DBE20 | Planned | — |
| [DBE22](BACKLOG.md#dbe22) | M5 | E11 | DBE21 | Planned | — |
| [DBE23](BACKLOG.md#dbe23) | M5 | E12 | DBE22 | Planned | — |
| [DBE24](BACKLOG.md#dbe24) | M5 | E12 | DBE23 | Planned | — |


## DBE01-A • Stateless draft validation

Status — Merged in PR #14 and verified in CI. Parent DBE01 remains In progress.

Branch — [feat/dbe01-draft-validation](https://github.com/MostafaEssamKoraitem/DataBridge/tree/feat/dbe01-draft-validation)
History — [feature commits](https://github.com/MostafaEssamKoraitem/DataBridge/commits/feat/dbe01-draft-validation)
Evidence — [contract, decision and test commands](DBE01-DRAFTS.md)

21 pure policy checks, backend Release build with warnings as errors, Angular production build, existing smoke and 5 new HTTP acceptance checks passed locally on 16 December 2026. The workflow now runs the policy executable. Check the feature commit's Actions before merge.

Next — DBE01-B trusted identity/workspace scope and EF ControlDbContext migration. Persist profiles only with server-resolved ownership. Then implement connection test with destination allowlist, TLS and idempotency evidence. DBE02 is not yet eligible.


## DBE01-B1 • Control persistence model and migration

Implemented foundation; parent DBE01 remains In progress. See [model, migration and recovery evidence](DBE01-CONTROL.md).

Continued [PR #14](https://github.com/MostafaEssamKoraitem/DataBridge/pull/14) on feat/dbe01-draft-validation. Tests cover 20 offline domain/model/SQL assertions. Verify foundation adds 6 isolated SQL Server execution checks. Final Actions are the authority for those integration checks. No control database runtime registration or write API is enabled.

Next — DBE01-B2 trusted identity and active workspace membership, then scoped writes and idempotency. DBE02 remains blocked by incomplete DBE01.


### Verified integration • 17 December 2026

PR #14 merged as [550539f](https://github.com/MostafaEssamKoraitem/DataBridge/commit/550539f605c22ef17bb75aae28f69796eac559b3). DBE01-A and DBE01-B1 are integrated. Parent DBE01 stays In progress.

[Verify foundation](https://github.com/MostafaEssamKoraitem/DataBridge/actions/runs/49904967348) passed on final feature commit bd0209a. Its log confirms 20 offline control checks and 6 actual SQL Server migration/isolation/uniqueness checks. The 21 draft checks, API smoke, 5 HTTP checks and Angular build passed too. All 8 PR checks passed; the scheduled/manual audit job was skipped by design. CodeQL and dependency review passed.

No production database was changed. Next eligible work remains DBE01-B2 identity/membership and scoped idempotent writes. Restore rehearsal and provider connectivity are not complete.
