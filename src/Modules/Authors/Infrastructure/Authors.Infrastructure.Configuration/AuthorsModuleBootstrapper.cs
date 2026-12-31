using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Authors.Infrastructure.Persistence;

namespace Authors.Infrastructure.Configuration;

public static class AuthorsModuleBootstrapper
{
    public static IServiceCollection AddAuthorsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<AuthorsDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(AuthorsModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
