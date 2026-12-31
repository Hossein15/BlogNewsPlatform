using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Comments.Infrastructure.Configuration;
public static class CommentsModuleBootstrapper { public static IServiceCollection AddCommentsModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
