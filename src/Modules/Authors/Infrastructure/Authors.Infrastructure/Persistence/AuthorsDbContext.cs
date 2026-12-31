using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Authors.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Authors module.
/// </summary>
public sealed class AuthorsDbContext(DbContextOptions<AuthorsDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("authors");
        base.OnModelCreating(modelBuilder);
    }
}
