using Framework.Infrastructure.Configuration;
using Identity.Application;
using Identity.Application.Contracts;
using Identity.Infrastructure.Persistence;
using Identity.Infrastructure.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Identity.Infrastructure.Configuration;

public static class IdentityModuleBootstrapper
{
    private const string AdministratorRole = "Administrator";

    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddModuleDbContext<IdentityDbContext>(
            configuration,
            configureSqlServer: sqlServerOptions =>
                sqlServerOptions.MigrationsAssembly(
                    typeof(IdentityModuleBootstrapper).Assembly.GetName().Name!));

        services
            .AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;

                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<IdentityDbContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = ".BlogNewsPlatform.Identity";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;
        });

        services.Configure<SecurityStampValidatorOptions>(options =>
            options.ValidationInterval = TimeSpan.FromMinutes(1));

        services.AddScoped<IIdentityGateway, IdentityGateway>();
        services.AddScoped<IIdentityApplicationService, IdentityApplicationService>();

        return services;
    }

    public static async Task SeedAdministratorAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(configuration);

        var administratorSettings = configuration.GetSection("Identity:BootstrapAdministrator");
        var email = administratorSettings["Email"]?.Trim();
        var displayName = administratorSettings["DisplayName"]?.Trim();
        var password = administratorSettings["Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(displayName) ||
            string.IsNullOrWhiteSpace(password))
        {
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>()
                .CreateLogger(nameof(IdentityModuleBootstrapper));
            logger.LogWarning(
                "Administrator bootstrap skipped. Configure Identity:BootstrapAdministrator:Email, DisplayName and Password in local configuration.");
            return;
        }

        cancellationToken.ThrowIfCancellationRequested();

        await using var scope = serviceProvider.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var administratorRole = await roleManager.FindByNameAsync(AdministratorRole);
        if (administratorRole is null)
        {
            var roleResult = await roleManager.CreateAsync(new ApplicationRole
            {
                Name = AdministratorRole,
                Description = "Full platform administration",
                IsSystemRole = true
            });

            if (!roleResult.Succeeded)
                throw new InvalidOperationException(
                    $"Could not create the Administrator role: {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
        }

        var administrator = await userManager.FindByEmailAsync(email);
        if (administrator is null)
        {
            administrator = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                DisplayName = displayName,
                EmailConfirmed = true,
                IsActive = true,
                CreatedOnUtc = DateTimeOffset.UtcNow
            };

            var createResult = await userManager.CreateAsync(administrator, password);
            if (!createResult.Succeeded)
                throw new InvalidOperationException(
                    $"Could not create the bootstrap administrator: {string.Join("; ", createResult.Errors.Select(error => error.Description))}");
        }

        if (!await userManager.IsInRoleAsync(administrator, AdministratorRole))
        {
            var assignRoleResult = await userManager.AddToRoleAsync(administrator, AdministratorRole);
            if (!assignRoleResult.Succeeded)
                throw new InvalidOperationException(
                    $"Could not assign the Administrator role: {string.Join("; ", assignRoleResult.Errors.Select(error => error.Description))}");
        }

        var loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
        loggerFactory.CreateLogger(nameof(IdentityModuleBootstrapper))
            .LogInformation("Bootstrap administrator is ready for {AdministratorEmail}.", email);
    }
}
