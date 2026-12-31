using Framework.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Blog.Infrastructure.Persistence;

namespace Blog.Infrastructure.Configuration;

public static class BlogModuleBootstrapper
{
    public static IServiceCollection AddBlogModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<BlogDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(BlogModuleBootstrapper).Assembly.GetName().Name!));

        return services;
    }
}
