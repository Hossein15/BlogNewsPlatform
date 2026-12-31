using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Audit.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Audit module.
/// </summary>
public sealed class AuditDbContext(DbContextOptions<AuditDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("audit");
        base.OnModelCreating(modelBuilder);
    }
}
