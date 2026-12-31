using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace SEO.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the SEO module.
/// </summary>
public sealed class SEODbContext(DbContextOptions<SEODbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("seo");
        base.OnModelCreating(modelBuilder);
    }
}
