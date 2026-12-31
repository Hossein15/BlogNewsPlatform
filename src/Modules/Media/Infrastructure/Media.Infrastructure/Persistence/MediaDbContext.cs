using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Media.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Media module.
/// </summary>
public sealed class MediaDbContext(DbContextOptions<MediaDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("media");
        base.OnModelCreating(modelBuilder);
    }
}
