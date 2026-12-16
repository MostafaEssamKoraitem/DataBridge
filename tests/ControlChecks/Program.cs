using DataBridge.Connections;
using DataBridge.Domain;
using DataBridge.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

var count = 0;
void Check(bool result) { count++; if (!result) throw new InvalidOperationException($"Control check {count} failed"); }
void Reject(Action action) { var rejected = false; try { action(); } catch (ArgumentException) { rejected = true; } Check(rejected); }
var draft = new ConnectionDraft("SqlServer", "demo-sql", 1433, "Demo", "SqlPassword", "local/demo");
ConnectionProfile Make(long workspace = 1, string name = " Demo ") =>
    ConnectionProfile.Create(workspace, "https://identity.example", "synthetic-sub", name, draft);
var profile = Make();
Check(profile.WorkspaceId == 1 && profile.Name == "Demo" && profile.NormalizedName == "DEMO");
Check(profile.OwnerIssuer == "https://identity.example" && profile.OwnerSubject == "synthetic-sub");
Check(profile.SecretRef == "local/demo" && profile.Id == 0);
Reject(() => Make(0));
Reject(() => Make(-1));
Reject(() => Make(name: " "));
Reject(() => Make(name: new string('x',81)));
Reject(() => ConnectionProfile.Create(1, "", "sub", "name", draft));
Reject(() => ConnectionProfile.Create(1, "issuer", "", "name", draft));
Reject(() => ConnectionProfile.Create(1, "issuer", "sub", "name", draft with { Port = 0 }));
var options = new DbContextOptionsBuilder<ControlDbContext>()
    .UseSqlServer("Server=localhost;Database=DataBridgeControl_DesignOnly;Integrated Security=true;Encrypt=true").Options;
using var db = new ControlDbContext(options);
var entity = db.Model.FindEntityType(typeof(ConnectionProfile))!;
Check(entity.GetSchema() == "control" && entity.GetTableName() == "Connections");
Check(entity.FindProperty("Version")!.IsConcurrencyToken);
Check(entity.GetIndexes().Single().IsUnique);
Check(entity.FindProperty("NormalizedName")!.GetMaxLength() == 80);
Reject(() => db.ReadProfiles(0));
var sql = db.ReadProfiles(42).Take(25).ToQueryString();
Check(sql.Contains("WHERE") && sql.Contains("[WorkspaceId] =") && sql.Contains("42"));
Check(sql.Contains("TOP") && sql.Contains("ORDER BY"));
Check(!sql.Contains("SecretRef") && !sql.Contains("OwnerSubject"));
var create = db.Database.GenerateCreateScript();
Check(create.Contains("CREATE UNIQUE INDEX") && create.Contains("rowversion"));
Check(create.Contains("CK_Connections_Port") && create.Contains("CK_Connections_SecretRef"));
Console.WriteLine($"{count} control domain and SQL model checks passed (no database connection)");

if (Environment.GetEnvironmentVariable("DATABRIDGE_CONTROL_CI") is string connection)
{
    var settings = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connection);
    if (settings.DataSource != "localhost,14333" || settings.InitialCatalog != "DataBridgeControlCi")
        throw new InvalidOperationException("Integration checks require the isolated CI database.");
    var sqlOptions = new DbContextOptionsBuilder<ControlDbContext>().UseSqlServer(connection).Options;
    using var live = new ControlDbContext(sqlOptions);
    await live.Database.MigrateAsync();
    Check(!live.Database.HasPendingModelChanges());
    live.Add(Make(1));
    live.Add(Make(2));
    await live.SaveChangesAsync();
    Check((await live.ReadProfiles(1).ToListAsync()).Count == 1);
    Check((await live.ReadProfiles(2).ToListAsync()).Count == 1);
    Check((await live.ReadProfiles(3).ToListAsync()).Count == 0);
    Check((await live.Set<ConnectionProfile>().FirstAsync()).Version.Length == 8);
    live.Add(Make(1, "demo"));
    var duplicateRejected = false;
    try { await live.SaveChangesAsync(); }
    catch (DbUpdateException exception) when (exception.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
    { duplicateRejected = true; }
    Check(duplicateRejected);
    Console.WriteLine("6 SQL Server migration, isolation and uniqueness checks passed");
}
