using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Infrastructure.Persistence;

namespace Newsletter.Infrastructure.Configuration;

public static class NewsletterModuleBootstrapper
{
    public static IServiceCollection AddNewsletterModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<NewsletterDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(NewsletterModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
