using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Analytics.Infrastructure.Configuration;
public static class AnalyticsModuleBootstrapper { public static IServiceCollection AddAnalyticsModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
