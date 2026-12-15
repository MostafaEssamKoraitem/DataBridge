# Competitor baseline and evidence

Reviewed 16 December 2026. Public feature descriptions are a discovery baseline, not an exhaustive licensed-edition audit. Track each capability as Planned / Implemented / Tested / Unsupported with release evidence.

| Capability | DataBridge target | Evidence |
|---|---|---|
| SQL data comparison and synchronization | M2–M3 | Redgate SQL Data Compare |
| UI/CLI automation and scheduled comparison | M4 | Redgate command-line documentation |
| Manual and automatic object/column mappings | M1 | dbForge compare-data documentation |
| Database and backup comparison | M4 adapter with isolated restore | dbForge compare-data documentation |
| Schema object comparison and ordered deployment | M4 | Redgate SQL Compare |
| Selective SQL export and direct execution | M3 | dbForge schema/data comparison |
| Resumable partitions and quantified resource budgets | M2/M5 planned differentiation | Own acceptance evidence required |
| Approval-bound artifacts and conflict-aware recovery | M3/M4 planned differentiation | Own acceptance evidence required |

https://www.red-gate.com/products/sql-data-compare/
https://documentation.red-gate.com/sdc/using-the-command-line/getting-started-with-the-sql-data-compare-command-line
https://docs.devart.com/studio-for-sql-server/database-compare-and-sync/data-compare/compare-data/index.html
https://www.red-gate.com/products/sql-compare/
https://docs.devart.com/edge/features/schema-data-comparison.html

Before claiming parity, validate supported SQL versions, encrypted objects, temporal/history behavior, UDT/spatial types, backups, collation and edition restrictions against current official documentation and an executable acceptance suite. Record gaps rather than silently coercing unsupported values.
