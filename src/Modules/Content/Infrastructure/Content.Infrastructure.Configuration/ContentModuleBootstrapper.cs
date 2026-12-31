using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Content.Infrastructure.Configuration;
public static class ContentModuleBootstrapper { public static IServiceCollection AddContentModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
