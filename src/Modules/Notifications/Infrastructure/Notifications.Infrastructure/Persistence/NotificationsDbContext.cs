using Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Notifications.Infrastructure.Persistence;

/// <summary>
/// Owns the persistence model and migration boundary for the Notifications module.
/// </summary>
public sealed class NotificationsDbContext(DbContextOptions<NotificationsDbContext> options)
    : ModuleDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("notifications");
        base.OnModelCreating(modelBuilder);
    }
}
