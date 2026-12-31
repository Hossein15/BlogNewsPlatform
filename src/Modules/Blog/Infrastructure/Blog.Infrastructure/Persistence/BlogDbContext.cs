using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Blog module.
/// </summary>
public sealed class BlogDbContext(DbContextOptions<BlogDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("blog");
        base.OnModelCreating(modelBuilder);
    }
}
