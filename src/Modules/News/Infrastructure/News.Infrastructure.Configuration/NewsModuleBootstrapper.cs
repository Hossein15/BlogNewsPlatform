using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using News.Application;
using News.Application.Contracts;
using News.Application.Contracts.Repositories;
using News.Infrastructure.Persistence;
using News.Infrastructure.Persistence.Repositories;

namespace News.Infrastructure.Configuration;

public static class NewsModuleBootstrapper
{
    public static IServiceCollection AddNewsModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<NewsDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(typeof(NewsModuleBootstrapper).Assembly.GetName().Name!));

        services.AddScoped<INewsRepository, NewsRepository>();
        services.AddScoped<INewsApplicationService, NewsApplicationService>();
        services.AddHostedService<ScheduledNewsPublishingService>();
        return services;
    }
}
