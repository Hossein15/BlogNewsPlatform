using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Audit.Infrastructure.Persistence;

namespace Audit.Infrastructure.Configuration;

public static class AuditModuleBootstrapper
{
    public static IServiceCollection AddAuditModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<AuditDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(AuditModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
