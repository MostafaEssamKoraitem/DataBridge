using DataBridge.Connections;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var sql = builder.Configuration.GetConnectionString("Demo");
if (!string.IsNullOrWhiteSpace(sql))
    builder.Services.AddDbContext<DemoContext>(options => options.UseSqlServer(sql));

var app = builder.Build();
app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));
app.MapGet("/api/v1/demo", () => new { results = Sample.Run() });
if (app.Environment.IsDevelopment() && !string.IsNullOrWhiteSpace(sql))
    app.MapGet("/api/v1/demo/count", async (DemoContext db, CancellationToken token) =>
        await db.Records.AsNoTracking().CountAsync(token));
app.MapPost("/api/v1/connection-drafts/validate", (ConnectionDraft draft) =>
{
    var errors = ConnectionDraftRules.Validate(draft);
    return errors.Count == 0
        ? Results.Ok(new { valid = true })
        : Results.ValidationProblem(errors, statusCode: 422, title: "Invalid connection draft");
}).WithMetadata(new Microsoft.AspNetCore.Mvc.RequestSizeLimitAttribute(16384));
app.Run();
