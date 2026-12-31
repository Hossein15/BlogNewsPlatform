using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Media.Infrastructure.Configuration;
public static class MediaModuleBootstrapper { public static IServiceCollection AddMediaModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
