using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SEO.Infrastructure.Persistence;

namespace SEO.Infrastructure.Configuration;

public static class SEOModuleBootstrapper
{
    public static IServiceCollection AddSEOModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<SEODbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(SEOModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
