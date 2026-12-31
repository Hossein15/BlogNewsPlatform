using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Comments.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Comments module.
/// </summary>
public sealed class CommentsDbContext(DbContextOptions<CommentsDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("comments");
        base.OnModelCreating(modelBuilder);
    }
}
