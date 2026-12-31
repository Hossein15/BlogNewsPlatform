using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Homepage.Infrastructure.Configuration;
public static class HomepageModuleBootstrapper { public static IServiceCollection AddHomepageModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
