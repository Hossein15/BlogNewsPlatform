using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace News.Infrastructure.Configuration;
public static class NewsModuleBootstrapper { public static IServiceCollection AddNewsModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
