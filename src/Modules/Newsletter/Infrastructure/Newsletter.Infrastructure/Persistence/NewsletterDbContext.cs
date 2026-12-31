using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Newsletter.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Newsletter module.
/// </summary>
public sealed class NewsletterDbContext(DbContextOptions<NewsletterDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("newsletter");
        base.OnModelCreating(modelBuilder);
    }
}
