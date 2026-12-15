using Microsoft.EntityFrameworkCore;

public sealed class DemoContext(DbContextOptions<DemoContext> options) : DbContext(options)
{
    public DbSet<DemoRecord> Records => Set<DemoRecord>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var entity = model.Entity<DemoRecord>();
        entity.ToTable("Runs", "demo");
        entity.Property(row => row.Status).HasMaxLength(120).IsRequired();
    }
}

public sealed class DemoRecord
{
    public long Id { get; set; }
    public required string Status { get; set; }
}
