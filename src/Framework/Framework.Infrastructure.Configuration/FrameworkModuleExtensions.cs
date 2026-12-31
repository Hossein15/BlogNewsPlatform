using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Framework.Infrastructure.Configuration;

/// <summary>
/// Shared registration helpers for independently persisted modules.
/// Module-specific bootstrappers remain responsible for choosing their own
/// DbContext and connection-string key.
/// </summary>
public static class FrameworkModuleExtensions
{
    public static IServiceCollection AddFrameworkModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton(TimeProvider.System);
        return services;
    }

    public static IServiceCollection AddModuleDbContext<TContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        string connectionStringName = "DefaultConnection",
        Action<SqlServerDbContextOptionsBuilder>? configureSqlServer = null)
        where TContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        if (string.IsNullOrWhiteSpace(connectionStringName))
        {
            throw new ArgumentException(
                "A connection-string name must be provided.",
                nameof(connectionStringName));
        }

        var connectionString = configuration.GetConnectionString(connectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{connectionStringName}' was not found.");
        }

        services.AddDbContext<TContext>(options =>
            options.UseSqlServer(connectionString, configureSqlServer));

        return services;
    }
}
