using System.Security.Claims;
using BlogNewsPlatform.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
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
    public async Task UserWithoutPermission_ShouldBeDenied()
    {
        var user = CreateUser(new Claim("permission", "News.View"));
        var result = await AuthorizeAsync(user, "News.Delete");

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task PermissionHandler_ShouldEvaluatePermissionClaimsIndependentlyOfAuthentication()
    {
        var user = CreateUser(new Claim("permission", "News.View"), authenticated: false);
        var requirement = new PermissionRequirement("News.View");
        var context = new AuthorizationHandlerContext([requirement], user, null);
        await new PermissionAuthorizationHandler().HandleAsync(context);

        Assert.True(context.HasSucceeded);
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
        var requirement = new PermissionRequirement(permission);
        var context = new AuthorizationHandlerContext([requirement], user, null);
        await new PermissionAuthorizationHandler().HandleAsync(context);
        return context.HasSucceeded
            ? AuthorizationResult.Success()
            : AuthorizationResult.Failed();
    }
}