using System.Security.Claims;
using Framework.Infrastructure.Configuration;
using Identity.Application.Contracts;
using Identity.Infrastructure.Configuration;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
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

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".BlogNewsPlatform.Authentication";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        options.Events.OnValidatePrincipal = async context =>
        {
            var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var securityStamp = context.Principal?.FindFirstValue("security_stamp");

            if (!Guid.TryParse(userIdValue, out var userId) ||
                string.IsNullOrWhiteSpace(securityStamp))
            {
                context.RejectPrincipal();
                return;
            }

            var identityService = context.HttpContext.RequestServices
                .GetRequiredService<IIdentityApplicationService>();

            var isValid = await identityService.ValidateSessionAsync(
                userId,
                securityStamp,
                context.HttpContext.RequestAborted);

            if (!isValid)
                context.RejectPrincipal();
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdministratorOnly", policy =>
        policy.RequireAuthenticatedUser().RequireRole("Administrator"));
});

var app = builder.Build();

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
