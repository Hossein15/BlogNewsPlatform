using Authors.Application;
using Authors.Application.Contracts;
using Authors.Infrastructure.Persistence;
using Authors.Infrastructure.Persistence.Repositories;
using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Authors.Infrastructure.Configuration;

public static class AuthorsModuleBootstrapper
{
    public static IServiceCollection AddAuthorsModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<AuthorsDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(typeof(AuthorsModuleBootstrapper).Assembly.GetName().Name!));

        services.AddScoped<IAuthorsRepository, AuthorsRepository>();
        services.AddScoped<IAuthorsApplicationService, AuthorsApplicationService>();
        return services;
    }
}
