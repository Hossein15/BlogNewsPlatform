using Framework.Infrastructure.Configuration;
using Identity.Infrastructure.Configuration;
using News.Infrastructure.Configuration;
using Blog.Infrastructure.Configuration;
using Taxonomy.Infrastructure.Configuration;
using Authors.Infrastructure.Configuration;
using Media.Infrastructure.Configuration;
using Publishing.Infrastructure.Configuration;
using Comments.Infrastructure.Configuration;
using Homepage.Infrastructure.Configuration;
using Content.Infrastructure.Configuration;
using Search.Infrastructure.Configuration;
using SEO.Infrastructure.Configuration;
using Newsletter.Infrastructure.Configuration;
using Notifications.Infrastructure.Configuration;
using Advertisement.Infrastructure.Configuration;
using Analytics.Infrastructure.Configuration;
using Audit.Infrastructure.Configuration;
using BlogNewsPlatform.Web.Authorization;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder("Admin", "/", "AdminAccess");
});
builder.Services.AddFrameworkModule(builder.Configuration);

builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddNewsModule(builder.Configuration);
builder.Services.AddBlogModule(builder.Configuration);
builder.Services.AddTaxonomyModule(builder.Configuration);
builder.Services.AddAuthorsModule(builder.Configuration);
builder.Services.AddMediaModule(builder.Configuration);
builder.Services.AddPublishingModule(builder.Configuration);
builder.Services.AddCommentsModule(builder.Configuration);
builder.Services.AddHomepageModule(builder.Configuration);
builder.Services.AddContentModule(builder.Configuration);
builder.Services.AddSearchModule(builder.Configuration);
builder.Services.AddSEOModule(builder.Configuration);
builder.Services.AddNewsletterModule(builder.Configuration);
builder.Services.AddNotificationsModule(builder.Configuration);
builder.Services.AddAdvertisementModule(builder.Configuration);
builder.Services.AddAnalyticsModule(builder.Configuration);
builder.Services.AddAuditModule(builder.Configuration);

builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminAccess", policy =>
        policy.RequireAuthenticatedUser());

    options.AddPolicy("AdministratorOnly", policy =>
        policy.RequireAuthenticatedUser().RequireRole("Administrator"));

    foreach (var permission in PermissionCatalog.All)
    {
        options.AddPolicy(PermissionPolicy.For(permission), policy =>
            policy.RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(permission)));
    }
});

var app = builder.Build();

await IdentityModuleBootstrapper.SeedAdministratorAsync(app.Services, builder.Configuration);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
