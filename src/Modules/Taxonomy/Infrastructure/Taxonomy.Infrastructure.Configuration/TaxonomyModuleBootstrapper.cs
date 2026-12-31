using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Taxonomy.Application;
using Taxonomy.Application.Contracts;
using Taxonomy.Application.Contracts.Repositories;
using Taxonomy.Infrastructure.Persistence;
using Taxonomy.Infrastructure.Persistence.Repositories;

namespace Taxonomy.Infrastructure.Configuration;

public static class TaxonomyModuleBootstrapper
{
    public static IServiceCollection AddTaxonomyModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<TaxonomyDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(typeof(TaxonomyModuleBootstrapper).Assembly.GetName().Name!));

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ITaxonomyApplicationService, TaxonomyApplicationService>();
        return services;
    }
}
