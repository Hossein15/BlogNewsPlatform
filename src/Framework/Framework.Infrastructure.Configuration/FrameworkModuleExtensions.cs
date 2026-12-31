using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Framework.Infrastructure.Configuration;
public static class FrameworkModuleExtensions { public static IServiceCollection AddFrameworkModule(this IServiceCollection services, IConfiguration configuration) => services; }
