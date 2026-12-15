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
app.Run();
