using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace BlogNewsPlatform.Web.Pages.Account;

public sealed class LoginModel(
    IIdentityApplicationService identityApplicationService,
    IOptions<IdentityOptions> identityOptions) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool Registered { get; set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await identityApplicationService.AuthenticateAsync(
            new LoginRequest(Input.Email, Input.Password),
            cancellationToken);

        if (!result.Succeeded || result.Value is null)
        {
            ModelState.AddModelError(string.Empty, "ایمیل یا رمز عبور صحیح نیست.");
            return Page();
        }

        var authenticatedUser = result.Value;
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, authenticatedUser.User.Id.ToString()),
            new(ClaimTypes.Name, authenticatedUser.User.DisplayName),
            new(ClaimTypes.Email, authenticatedUser.User.Email),
            new(identityOptions.Value.ClaimsIdentity.SecurityStampClaimType, authenticatedUser.SecurityStamp)
        };

        var roles = await identityApplicationService.GetRolesAsync(
            authenticatedUser.User.Id,
            cancellationToken);

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var identity = new ClaimsIdentity(
            claims,
            IdentityConstants.ApplicationScheme);

        await HttpContext.SignInAsync(
            IdentityConstants.ApplicationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = Input.RememberMe,
                AllowRefresh = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(Input.RememberMe ? 30 * 24 : 8)
            });

        if (!string.IsNullOrWhiteSpace(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            return LocalRedirect(ReturnUrl);

        return RedirectToPage("/Account/Profile");
    }

    public sealed class LoginInput
    {
        [Required(ErrorMessage = "ایمیل یا شماره موبایل الزامی است.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور الزامی است.")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
