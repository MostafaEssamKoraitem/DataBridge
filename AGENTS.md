# DataBridge agent entry point

Read TEAM.md, PRODUCT.md, COMPETITORS.md, MILESTONES.md, BACKLOG.md and TRACKER.md before implementing a task. Work on the next eligible DBE task. The old DB01–DB07 plan is archived in BASELINE-V01.md. It must not be used as the current product scope.

## Engineering rules

Preserve existing work. Keep the offline preview working while implementing real providers. Use SOLID at verified boundaries, typed domain rules and EF Core with LINQ for control data. Streaming and bulk operations may use tested SQL adapters. Record algorithmic complexity and database query plans. Never claim competing feature parity from a roadmap alone.

Each task needs deterministic business tests, cross-scope denial tests, failure recovery and evidence. Use conventional commits and fill TRACKER after merge. Keep SQL database migrations owned by Infrastructure. Never apply migrations to user source/target databases. Database connection testing is not authority to alter those databases.

Compare Only, Generate SQL, Generate Bundle, Direct Apply and Apply Bundle are separate user-selected modes. Default to Compare Only. Enforce deletion, conflict, approval and environment policies server-side. Before-image rollback has explicit limits under concurrent writers and trigger side effects.

Record observed command results, unexecuted tests and blocked dependencies in the PR. Do not set tasks Done when only scaffold exists.
