using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Authors.Infrastructure.Configuration;
public static class AuthorsModuleBootstrapper { public static IServiceCollection AddAuthorsModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
