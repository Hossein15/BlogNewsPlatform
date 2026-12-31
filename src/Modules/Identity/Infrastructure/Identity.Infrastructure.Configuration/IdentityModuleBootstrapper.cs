using Framework.Infrastructure.Configuration;
using Identity.Application;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Security;
using Identity.Application.Contracts.Users;
using Identity.Infrastructure.Persistence;
using Identity.Infrastructure.Persistence.Repositories;
using Identity.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Identity.Infrastructure.Configuration;
public static class IdentityModuleBootstrapper
{
 public static IServiceCollection AddIdentityModule(this IServiceCollection services,IConfiguration configuration)
 {
  ArgumentNullException.ThrowIfNull(services); ArgumentNullException.ThrowIfNull(configuration);
  services.AddModuleDbContext<IdentityDbContext>(configuration,configureSqlServer:sqlServerOptions=>sqlServerOptions.MigrationsAssembly(typeof(IdentityModuleBootstrapper).Assembly.GetName().Name!));
  services.AddScoped<IUserRepository,UserRepository>();
  services.AddSingleton<IPasswordHashingService,PasswordHashingService>();
  services.AddScoped<IIdentityApplicationService,IdentityApplicationService>();
  return services;
 }
}