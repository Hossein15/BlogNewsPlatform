using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Homepage.Infrastructure.Persistence;

namespace Homepage.Infrastructure.Configuration;

public static class HomepageModuleBootstrapper
{
    public static IServiceCollection AddHomepageModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<HomepageDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(HomepageModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
