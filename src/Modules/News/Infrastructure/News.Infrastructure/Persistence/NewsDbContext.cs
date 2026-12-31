using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace News.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the News module.
/// </summary>
public sealed class NewsDbContext(DbContextOptions<NewsDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("news");
        base.OnModelCreating(modelBuilder);
    }
}
