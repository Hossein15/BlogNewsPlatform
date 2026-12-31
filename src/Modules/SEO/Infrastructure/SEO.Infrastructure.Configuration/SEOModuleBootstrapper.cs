using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace SEO.Infrastructure.Configuration;
public static class SEOModuleBootstrapper { public static IServiceCollection AddSEOModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
