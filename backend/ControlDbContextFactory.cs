using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataBridge.Infrastructure;

// Script generation only. Runtime registration remains disabled until trusted scope exists.
public sealed class ControlDbContextFactory : IDesignTimeDbContextFactory<ControlDbContext>
{
    public ControlDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<ControlDbContext>()
            .UseSqlServer("Server=localhost;Database=DataBridgeControl_DesignOnly;Integrated Security=true;Encrypt=true")
            .Options);
}
