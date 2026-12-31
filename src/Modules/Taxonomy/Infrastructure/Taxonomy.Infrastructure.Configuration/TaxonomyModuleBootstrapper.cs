using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Taxonomy.Infrastructure.Persistence;

namespace Taxonomy.Infrastructure.Configuration;

public static class TaxonomyModuleBootstrapper
{
    public static IServiceCollection AddTaxonomyModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<TaxonomyDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(TaxonomyModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
