using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Advertisement.Infrastructure.Persistence;

namespace Advertisement.Infrastructure.Configuration;

public static class AdvertisementModuleBootstrapper
{
    public static IServiceCollection AddAdvertisementModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<AdvertisementDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(AdvertisementModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
