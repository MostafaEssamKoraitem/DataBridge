# DBE01-B1 • Control database foundation

## Scope and decision

Builds on DBE01-A in PR #14. ConnectionProfile validates its draft and immutable workspace/owner identity metadata at creation. Issuer and subject are stored together because subjects are only unique within an issuer. Name comparison uses Trim + invariant uppercase with a binary SQL collation on NormalizedName. Names are unique within a workspace.

ControlDbContext owns control.Connections, independent of DemoContext and the operator's source/target databases. Rowversion is a concurrency token. Explicit SQL constraints cover provider, authentication, port, positive workspace and required secret reference for SQL password mode. Only secret references are persisted. The model intentionally has no workspace FK until the workspace/membership schema is implemented.

ReadProfiles requires a positive workspace ID, filters before projection, uses AsNoTracking, orders by Id and returns a DTO excluding secret reference and owner identity. Callers must add a bounded Take and verify active membership first. A workspace parameter alone is not authorization.

Runtime registration and persistence endpoints remain disabled. ControlDbContextFactory is for design-time SQL generation and never opens a connection itself. Do not run database update against source/target databases. Apply the reviewed SQL only to the separate control database with a migration identity.

## Migration and recovery

Generated migration DBE01B_ConnectionProfiles and model snapshot are under backend/Infrastructure/Migrations. database/002_control_profiles.sql is an idempotent initial control-schema script with migration history. It does not migrate the optional demo fixture.

Review target database identity and backup before applying. On a disposable empty control database the Down operation drops Connections. It destroys profiles after writes exist. For populated environments use a validated backup restore or a forward corrective migration. Backup restore and upgrades from a populated predecessor have not been rehearsed in this slice.

## Verification

Run these from the repository root

```sh
dotnet run --project PolicyChecks.csproj -c Release
dotnet run --project tests/ControlChecks -c Release
dotnet build backend -c Release --warnaserror
```

The offline executable covers 20 creation, model, constraint-script and SQL-translation assertions without connecting to SQL. This is not a substitute for query execution.

Verify foundation now starts a disposable SQL Server 2022 container bound to localhost, generates and masks an ephemeral password, waits for readiness and runs 6 additional checks. These apply the EF migration, check model drift, insert the same name in two workspaces, verify workspace isolation and rowversion, and reject duplicate normalized names within one workspace. The container is removed on exit. TrustServerCertificate is scoped to this disposable loopback test container and is not a production connection policy.

The integration executable accepts only localhost,14333 and the named DataBridgeControlCi database. It is intended for a fresh disposable container. SQL Server and Docker are unavailable locally, so actual integration results must come from the feature commit's Actions. The offline checks, Release build, previous policy checks and API smoke are recorded with this change. The frontend is unchanged in this slice.

## Remaining DBE01-B work

Implement trusted OIDC identity, active membership, scoped creation, idempotency and safe DTO responses before exposing database writes. Then test cross-workspace denial, token expiration and retries against real SQL. Real provider connectivity, TLS errors, secret-store integration, browser E2E and performance evidence remain open. DBE01 and M1 must stay open.

## Observed CI result • 17 December 2026

[Run 49904967348](https://github.com/MostafaEssamKoraitem/DataBridge/actions/runs/49904967348) passed. The live log reports 20 control model checks and 6 SQL Server migration, isolation and uniqueness checks passed. PR #14 is merged as 550539f. This validates the isolated initial migration and query scenarios. Backup restore and production operation remain unverified.
