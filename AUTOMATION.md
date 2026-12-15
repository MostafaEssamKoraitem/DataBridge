# Repository automation

- Verify foundation runs on push, PR and manual dispatch. It builds .NET with warnings as errors, reports formatting differences (advisory), builds Angular, tests the live sample API and uploads build artifacts. It is not a full domain or SQL integration suite.
- Security analysis runs CodeQL for C# and JavaScript/TypeScript on push, PR, manually and weekly. Analysis permissions are scoped to the job. A successful scan is not proof of no vulnerabilities.
- Dependency checks reviews changed dependencies on PR and rejects high severity findings. Manual/weekly audits retain npm and NuGet reports. Inventory reports are advisory and require review.
- Dependabot checks Actions, NuGet and npm weekly and opens update PRs. PRs are not automatically merged.
- No deployment, paid hosting, production database or model-provider workflow is configured.
