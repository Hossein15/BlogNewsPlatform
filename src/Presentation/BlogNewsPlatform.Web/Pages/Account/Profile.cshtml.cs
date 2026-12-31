using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Pages.Account;

[Authorize]
public sealed class ProfileModel(IIdentityApplicationService identityApplicationService) : PageModel
{
    [BindProperty]
    public ProfileInput Input { get; set; } = new();

    public UserDto? CurrentUser { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Challenge();

        CurrentUser = await identityApplicationService.GetUserByIdAsync(userId.Value, cancellationToken);
        if (CurrentUser is null)
            return NotFound();

        Input.DisplayName = CurrentUser.DisplayName;
        Input.PhoneNumber = CurrentUser.PhoneNumber;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Challenge();

        if (!ModelState.IsValid)
        {
            CurrentUser = await identityApplicationService.GetUserByIdAsync(userId.Value, cancellationToken);
            return Page();
        }

        var result = await identityApplicationService.UpdateProfileAsync(
            userId.Value,
            new ProfileUpdateRequest(Input.DisplayName, Input.PhoneNumber),
            cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);

            CurrentUser = await identityApplicationService.GetUserByIdAsync(userId.Value, cancellationToken);
            return Page();
        }

        return RedirectToPage();
    }

    private Guid? GetCurrentUserId() =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : null;

    public sealed class ProfileInput
    {
        [Required(ErrorMessage = "نام نمایشی الزامی است.")]
        [StringLength(160, MinimumLength = 2)]
        public string DisplayName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "شماره تلفن معتبر نیست.")]
        [StringLength(32)]
        public string? PhoneNumber { get; set; }
    }
}
