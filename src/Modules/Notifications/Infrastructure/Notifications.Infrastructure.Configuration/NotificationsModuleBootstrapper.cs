using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Notifications.Infrastructure.Configuration;
public static class NotificationsModuleBootstrapper { public static IServiceCollection AddNotificationsModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
