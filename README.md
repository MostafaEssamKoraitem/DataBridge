# DataBridge


Enterprise SQL Server data and schema comparison, reviewed patch generation and controlled synchronization.


**Foundation preview** • ASP.NET Core 10 · Angular 21 · SQL Server


The sample uses synthetic data in memory. The [sprint plan](AGENTS.md), [task specifications](BACKLOG.md) and [tracker](TRACKER.md) describe the planned v0.1 release. No production data or external services are required.


## Run locally


Use .NET 10 SDK, Node 24 and npm. In terminal one from the repository root run


```sh
dotnet run --project backend --urls http://localhost:5201
```


In another terminal run


```sh
cd frontend
npm ci
npm start
```


Open http://localhost:4201 and choose **Run sample**. Expect **Missing target key 1**. Run `python tests/smoke.py` from the root while the API is running. The frontend proxies /api to the local backend.


## Optional SQL fixture


Create a disposable database named `DataBridgeDemo` and apply [001_demo.sql](database/001_demo.sql) there. Set ConnectionStrings__Demo through your local secret store and use ASPNETCORE_ENVIRONMENT=Development. Restart the API. GET /api/v1/demo/count should return 1 after the first seed. Keep demo settings local. This isolated schema is separate from future EF migrations.


## Contributing


Start at [DBE01](BACKLOG.md#dbe01). Follow [engineering rules](TEAM.md) and [review checklist](PR.md). Scope changes to one use case and include the task ID and evidence in the pull request.


## Enterprise roadmap


See [product scope](PRODUCT.md), [competitor baseline](COMPETITORS.md), [milestones](MILESTONES.md) and the replacement [backlog](BACKLOG.md). The implemented sample is still an in-memory foundation. Enterprise features are planned. The previous four-week target is superseded.



## Connection draft validation

The feature branch adds a stateless connection-draft form and HTTP validation. See [contract and limitations](DBE01-DRAFTS.md). Run `dotnet run --project PolicyChecks.csproj -c Release` for 21 policy checks. SQL connection testing and persistence remain planned.


## Control database foundation

See [DBE01-B1](DBE01-CONTROL.md) for the isolated EF model, migration, query rules and recovery limitations. Run `dotnet run --project tests/ControlChecks -c Release` for offline model checks. CI additionally executes checks on disposable SQL Server. Runtime persistence awaits trusted identity and membership.
