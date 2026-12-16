using System.Text.Json;
using DataBridge.Connections;
var valid = new ConnectionDraft("SqlServer", "demo-sql", 1433, "Demo", "SqlPassword", "local/demo-reader");
var count = 0;
void Check(bool result) { count++; if (!result) throw new InvalidOperationException($"Policy check {count} failed"); }
void Invalid(ConnectionDraft draft, string field) => Check(ConnectionDraftRules.Validate(draft).ContainsKey(field));
Check(ConnectionDraftRules.Validate(valid).Count == 0);
Check(ConnectionDraftRules.Validate(valid with { Provider = "AzureSql", Host = "demo.database.windows.net" }).Count == 0);
Check(ConnectionDraftRules.Validate(valid with { Authentication = "Windows", SecretRef = null }).Count == 0);
Check(ConnectionDraftRules.Validate(valid with { Authentication = "Entra", SecretRef = null }).Count == 0);
Invalid(valid with { Provider = "Other" }, "provider");
Invalid(valid with { Host = "sql;Password=secret" }, "host");
Invalid(valid with { Host = "https://sql" }, "host");
Invalid(valid with { Host = new string('a', 254) }, "host");
Invalid(valid with { Host = "" }, "host");
Invalid(valid with { Port = 0 }, "port");
Invalid(valid with { Port = 65536 }, "port");
Invalid(valid with { Database = "" }, "database");
Invalid(valid with { Database = "db\nsecret" }, "database");
Invalid(valid with { Authentication = "Unknown" }, "authentication");
Invalid(valid with { SecretRef = null }, "secretRef");
Invalid(valid with { SecretRef = "local/../secret" }, "secretRef");
Invalid(valid with { SecretRef = "local//secret" }, "secretRef");
Invalid(valid with { SecretRef = "Password=secret" }, "secretRef");
Invalid(valid with { SecretRef = new string('x', 129) }, "secretRef");
var rejectedUnknown = false;
try { JsonSerializer.Deserialize<ConnectionDraft>("""{"password":"never-accept"}"""); }
catch (JsonException) { rejectedUnknown = true; }
Check(rejectedUnknown);
Check(!JsonSerializer.Serialize(ConnectionDraftRules.Validate(valid with { Host = "secret-marker;" })).Contains("secret-marker"));
Console.WriteLine($"{count} connection draft policy checks passed");
