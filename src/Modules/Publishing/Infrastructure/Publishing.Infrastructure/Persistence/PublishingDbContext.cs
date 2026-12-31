using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Publishing.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Publishing module.
/// </summary>
public sealed class PublishingDbContext(DbContextOptions<PublishingDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("publishing");
        base.OnModelCreating(modelBuilder);
    }
}
