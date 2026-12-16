using System.Text.Json.Serialization;

namespace DataBridge.Connections;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ConnectionDraft(
    string? Provider, string? Host, int Port, string? Database,
    string? Authentication, string? SecretRef);

public static class ConnectionDraftRules
{
    // Bounded linear validation. No network calls, secret resolution or persistence.
    public static Dictionary<string, string[]> Validate(ConnectionDraft draft)
    {
        var errors = new Dictionary<string, string[]>();
        if (draft.Provider is not ("SqlServer" or "AzureSql"))
            errors["provider"] = ["Choose SqlServer or AzureSql."];
        if (string.IsNullOrWhiteSpace(draft.Host) || draft.Host.Length > 253 ||
            draft.Host.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('.' or '-')) ||
            Uri.CheckHostName(draft.Host) == UriHostNameType.Unknown)
            errors["host"] = ["Use a DNS name or IPv4 address without a scheme, instance or connection string."];
        if (draft.Port is < 1 or > 65535)
            errors["port"] = ["Use a port between 1 and 65535."];
        if (string.IsNullOrWhiteSpace(draft.Database) || draft.Database.Length > 128 ||
            draft.Database.Any(char.IsControl))
            errors["database"] = ["Use a database name of 1 to 128 characters without control characters."];
        if (draft.Authentication is not ("SqlPassword" or "Windows" or "Entra"))
            errors["authentication"] = ["Choose SqlPassword, Windows or Entra."];
        if (draft.Authentication == "SqlPassword" && string.IsNullOrWhiteSpace(draft.SecretRef))
            errors["secretRef"] = ["A secret reference is required for SQL password authentication."];
        if (draft.SecretRef is not null && (draft.SecretRef.Length is < 1 or > 128 ||
            draft.SecretRef.StartsWith('/') || draft.SecretRef.EndsWith('/') ||
            draft.SecretRef.Contains("..", StringComparison.Ordinal) ||
            draft.SecretRef.Contains("//", StringComparison.Ordinal) ||
            draft.SecretRef.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('/' or '-' or '_' or '.'))))
            errors["secretRef"] = ["Use a relative secret identifier of 1 to 128 safe characters."];
        return errors;
    }
}
