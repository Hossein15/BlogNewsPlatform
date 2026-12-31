using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Content.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Content module.
/// </summary>
public sealed class ContentDbContext(DbContextOptions<ContentDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("content");
        base.OnModelCreating(modelBuilder);
    }
}
