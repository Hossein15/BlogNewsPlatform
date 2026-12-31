using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Search.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Search module.
/// </summary>
public sealed class SearchDbContext(DbContextOptions<SearchDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("search");
        base.OnModelCreating(modelBuilder);
    }
}
