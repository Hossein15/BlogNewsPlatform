using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Publishing.Infrastructure.Configuration;
public static class PublishingModuleBootstrapper { public static IServiceCollection AddPublishingModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
