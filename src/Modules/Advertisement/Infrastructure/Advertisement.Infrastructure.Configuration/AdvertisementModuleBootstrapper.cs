using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Advertisement.Infrastructure.Configuration;
public static class AdvertisementModuleBootstrapper { public static IServiceCollection AddAdvertisementModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
