using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Search.Infrastructure.Configuration;
public static class SearchModuleBootstrapper { public static IServiceCollection AddSearchModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
