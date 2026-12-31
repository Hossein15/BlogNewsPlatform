using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Taxonomy.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Taxonomy module.
/// </summary>
public sealed class TaxonomyDbContext(DbContextOptions<TaxonomyDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("taxonomy");
        base.OnModelCreating(modelBuilder);
    }
}
