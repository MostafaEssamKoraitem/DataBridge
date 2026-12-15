# DataBridge enterprise product scope

Target SQL Server and Azure SQL first. Build a local-first Angular console, ASP.NET Core control API, worker, CLI and isolated control database. Source and target connections belong to the operator and are not application migration targets.

Modes include compare-only, selective SQL generation, portable bundles, direct synchronization and applying a previously reviewed bundle. Support insert/update/delete selection with conflicts and before-image options. Compare data and schema as separate engines with shared connections, projects, approvals, audit and job scheduling.

Capabilities include composite keys, no-PK manual matching with ambiguity reporting, table/view/column mappings, typed filters, excluded columns, normalization policies, cell diffs, large-object streaming, cancellation/resume, reports, schedules, dependency-aware synchronization, DDL drift, extensible adapters and controlled parallelism.

Differentiation goals include resumable partitions, explainable deployment plans, reproducible large-data benchmarks, approval-linked artifact hashes, explicit consistency contracts and operational telemetry. These are planned capabilities, not verified competitive superiority.

The current API demonstrates an in-memory sample only. Full database and synchronization capabilities remain in BACKLOG.
