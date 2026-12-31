using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Advertisement module.
/// </summary>
public sealed class AdvertisementDbContext(DbContextOptions<AdvertisementDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("advertisement");
        base.OnModelCreating(modelBuilder);
    }
}
