using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Publishing.Infrastructure.Persistence;

namespace Publishing.Infrastructure.Configuration;

public static class PublishingModuleBootstrapper
{
    public static IServiceCollection AddPublishingModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<PublishingDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(PublishingModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
