using DataBridge.Connections;

namespace DataBridge.Domain;

public sealed class ConnectionProfile
{
    private ConnectionProfile() { }
    public long Id { get; private set; }
    public long WorkspaceId { get; private set; }
    public string Name { get; private set; } = "";
    public string NormalizedName { get; private set; } = "";
    public string OwnerIssuer { get; private set; } = "";
    public string OwnerSubject { get; private set; } = "";
    public string Provider { get; private set; } = "";
    public string Host { get; private set; } = "";
    public int Port { get; private set; }
    public string Database { get; private set; } = "";
    public string Authentication { get; private set; } = "";
    public string? SecretRef { get; private set; }
    public byte[] Version { get; private set; } = [];

    // Identity and membership must be resolved by the trusted application boundary.
    public static ConnectionProfile Create(long workspaceId, string issuer,
        string subject, string name, ConnectionDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);
        if (workspaceId <= 0) throw new ArgumentOutOfRangeException(nameof(workspaceId));
        ValidateText(issuer, 256);
        ValidateText(subject, 256);
        ValidateText(name, 80);
        if (ConnectionDraftRules.Validate(draft).Count != 0)
            throw new ArgumentException("Invalid connection draft.", nameof(draft));
        var normalized = name.Trim().ToUpperInvariant();
        if (normalized.Length > 80) throw new ArgumentException("Name is too long.", nameof(name));
        return new ConnectionProfile
        {
            WorkspaceId = workspaceId, OwnerIssuer = issuer, OwnerSubject = subject,
            Name = name.Trim(), NormalizedName = normalized,
            Provider = draft.Provider!, Host = draft.Host!, Port = draft.Port,
            Database = draft.Database!, Authentication = draft.Authentication!,
            SecretRef = draft.SecretRef
        };
    }

    private static void ValidateText(string value, int max)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > max || value.Any(char.IsControl))
            throw new ArgumentException("Invalid profile metadata.");
    }
}
