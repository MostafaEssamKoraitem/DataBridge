using DataBridge.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataBridge.Infrastructure;

public sealed class ControlDbContext(DbContextOptions<ControlDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new ConnectionProfileConfiguration());

    // The future handler must verify active membership before calling this query.
    public IQueryable<ConnectionSummary> ReadProfiles(long workspaceId)
    {
        if (workspaceId <= 0) throw new ArgumentOutOfRangeException(nameof(workspaceId));
        return Set<ConnectionProfile>().AsNoTracking()
            .Where(profile => profile.WorkspaceId == workspaceId)
            .OrderBy(profile => profile.Id)
            .Select(profile => new ConnectionSummary(profile.Id, profile.Name,
                profile.Provider, profile.Host, profile.Port, profile.Database));
    }
}

public sealed record ConnectionSummary(long Id, string Name, string Provider,
    string Host, int Port, string Database);

internal sealed class ConnectionProfileConfiguration : IEntityTypeConfiguration<ConnectionProfile>
{
    public void Configure(EntityTypeBuilder<ConnectionProfile> entity)
    {
        entity.ToTable("Connections", "control", table =>
        {
            table.HasCheckConstraint("CK_Connections_Workspace", "[WorkspaceId] > 0");
            table.HasCheckConstraint("CK_Connections_Port", "[Port] BETWEEN 1 AND 65535");
            table.HasCheckConstraint("CK_Connections_Provider", "[Provider] IN ('SqlServer','AzureSql')");
            table.HasCheckConstraint("CK_Connections_Authentication", "[Authentication] IN ('SqlPassword','Windows','Entra')");
            table.HasCheckConstraint("CK_Connections_SecretRef", "[Authentication] <> 'SqlPassword' OR ([SecretRef] IS NOT NULL AND LEN([SecretRef]) > 0)");
        });
        entity.HasKey(profile => profile.Id);
        entity.Property(profile => profile.Name).HasMaxLength(80).IsRequired();
        entity.Property(profile => profile.NormalizedName).HasMaxLength(80)
            .UseCollation("Latin1_General_100_BIN2").IsRequired();
        entity.Property(profile => profile.OwnerIssuer).HasMaxLength(256).IsRequired();
        entity.Property(profile => profile.OwnerSubject).HasMaxLength(256).IsRequired();
        entity.Property(profile => profile.Provider).HasMaxLength(16).IsRequired();
        entity.Property(profile => profile.Host).HasMaxLength(253).IsRequired();
        entity.Property(profile => profile.Database).HasMaxLength(128).IsRequired();
        entity.Property(profile => profile.Authentication).HasMaxLength(16).IsRequired();
        entity.Property(profile => profile.SecretRef).HasMaxLength(128);
        entity.Property(profile => profile.Version).IsRowVersion();
        entity.HasIndex(profile => new { profile.WorkspaceId, profile.NormalizedName }).IsUnique();
    }
}
