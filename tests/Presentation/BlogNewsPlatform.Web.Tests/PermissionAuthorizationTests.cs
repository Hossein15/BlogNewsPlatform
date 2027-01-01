using System.Security.Claims;
using BlogNewsPlatform.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BlogNewsPlatform.Web.Tests;

public sealed class PermissionAuthorizationTests
{
    [Fact]
    public async Task Administrator_ShouldSatisfyEveryPermission()
    {
        var user = CreateUser(new Claim(ClaimTypes.Role, "Administrator"));
        var result = await AuthorizeAsync(user, "News.Delete");

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task UserWithMatchingPermission_ShouldBeAuthorized()
    {
        var user = CreateUser(new Claim("permission", "News.Publish"));
        var result = await AuthorizeAsync(user, "News.Publish");

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task UserWithoutRequestedPermission_ShouldBeDenied()
    {
        var user = CreateUser(new Claim("permission", "News.View"));
        var result = await AuthorizeAsync(user, "News.Delete");

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task UnauthenticatedUser_ShouldBeDeniedEvenWhenPermissionClaimExists()
    {
        var user = CreateUser(new Claim("permission", "News.View"), authenticated: false);
        var result = await AuthorizeAsync(user, "News.View");

        Assert.False(result.Succeeded);
    }

    private static ClaimsPrincipal CreateUser(Claim claim, bool authenticated = true)
    {
        var identity = new ClaimsIdentity(
            [claim],
            authenticated ? "TestAuthentication" : null);
        return new ClaimsPrincipal(identity);
    }

    private static async Task<AuthorizationResult> AuthorizeAsync(
        ClaimsPrincipal user,
        string permission)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization(options =>
        {
            options.AddPolicy(PermissionPolicy.For(permission), policy =>
                policy.RequireAuthenticatedUser()
                    .AddRequirements(new PermissionRequirement(permission)));
        });
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        using var serviceProvider = services.BuildServiceProvider();
        var authorizationService = serviceProvider.GetRequiredService<IAuthorizationService>();

        return await authorizationService.AuthorizeAsync(
            user,
            resource: null,
            PermissionPolicy.For(permission));
    }
}
