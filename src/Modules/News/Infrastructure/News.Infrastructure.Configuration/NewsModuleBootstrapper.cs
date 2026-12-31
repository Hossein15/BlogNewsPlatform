using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using News.Infrastructure.Persistence;

namespace News.Infrastructure.Configuration;

public static class NewsModuleBootstrapper
{
    public static IServiceCollection AddNewsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<NewsDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(NewsModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
