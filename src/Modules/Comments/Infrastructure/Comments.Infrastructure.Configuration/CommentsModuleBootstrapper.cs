using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Comments.Infrastructure.Persistence;

namespace Comments.Infrastructure.Configuration;

public static class CommentsModuleBootstrapper
{
    public static IServiceCollection AddCommentsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<CommentsDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(CommentsModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
