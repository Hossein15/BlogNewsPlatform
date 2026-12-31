using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Newsletter.Infrastructure.Configuration;
public static class NewsletterModuleBootstrapper { public static IServiceCollection AddNewsletterModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
