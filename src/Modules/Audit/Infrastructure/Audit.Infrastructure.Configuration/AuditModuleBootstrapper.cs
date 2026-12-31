using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Audit.Infrastructure.Configuration;
public static class AuditModuleBootstrapper { public static IServiceCollection AddAuditModule(this IServiceCollection services, IConfiguration configuration) { ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration); return services; } }
