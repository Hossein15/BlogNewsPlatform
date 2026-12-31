using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Homepage.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Homepage module.
/// </summary>
public sealed class HomepageDbContext(DbContextOptions<HomepageDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("homepage");
        base.OnModelCreating(modelBuilder);
    }
}
