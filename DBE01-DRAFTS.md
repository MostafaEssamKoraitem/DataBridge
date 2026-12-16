# DBE01-A • Validate connection drafts

## Contract

POST /api/v1/connection-drafts/validate. JSON uses provider (SqlServer or AzureSql), host (DNS or IPv4, maximum 253 characters), port (1–65535), database (1–128 characters), authentication (SqlPassword, Windows or Entra) and secretRef (relative identifier, maximum 128 characters). SqlPassword requires a reference. Unknown JSON properties, including password, are rejected.

Example request

```json
{"provider":"SqlServer","host":"demo-sql","port":1433,"database":"Demo","authentication":"SqlPassword","secretRef":"local/demo-reader"}
```

Success is 200 with {"valid":true}. Invalid fields return 422 ValidationProblem with camelCase field keys and fixed error strings. Unknown properties or malformed JSON return 400. Request bodies above 16 KiB return 413. The response never repeats input values.

## ADR 001 • Stateless first slice

The endpoint validates syntax only and does not access scoped resources. It performs no SQL connection, DNS resolution, secret resolution or persistence. It therefore requires no resource authorization. Before adding any of those effects, introduce trusted identity and active workspace membership. A successful syntax check is never permission to connect. Host syntax validation is not an SSRF control. Real connection testing needs configured destinations and certificate verification.

Keep validation in a pure C# policy and call it from the HTTP adapter. Use the same policy in the standalone test executable. Complexity is O(n) in bounded request fields with constant bounded memory. No performance throughput claim is made.

No migration applies to this slice because nothing is stored. EF ControlDbContext, Connections and reviewed upgrade/restore SQL remain under DBE01-B. Windows and Entra choices currently validate their names only. They are not implemented authentication providers.

The Angular reactive form shows progress, fixed validation errors, success and retry messages while preserving its draft. Save and SQL test are intentionally pending. There is no external provider charge.

## Evidence and rollback

On 16 December 2026, the policy executable passed 21 checks. Backend Release build passed with warnings as errors. Angular production build passed after adding the matching locked forms package. Existing demo smoke and 5 new HTTP checks passed against the real API. No SQL integration, TLS connection, authorization, browser E2E or throughput test was performed.

Commands

```sh
dotnet run --project PolicyChecks.csproj -c Release
dotnet build backend -c Release --warnaserror
cd frontend
npm ci
npm run build
# Run API on localhost:5201, then from repository root
python tests/smoke.py
```

Rollback reverts this feature's commits. There are no durable records or schema changes to reverse. Keep DBE01 open until connection profiles, trusted identity, persistence, idempotency, provider authentication and connection failures are verified.
