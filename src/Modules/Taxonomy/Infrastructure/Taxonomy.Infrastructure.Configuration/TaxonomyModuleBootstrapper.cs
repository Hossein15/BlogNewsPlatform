using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Taxonomy.Infrastructure.Configuration;
public static class TaxonomyModuleBootstrapper { public static IServiceCollection AddTaxonomyModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
