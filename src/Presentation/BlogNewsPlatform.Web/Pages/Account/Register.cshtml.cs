using System.ComponentModel.DataAnnotations;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Pages.Account;

public sealed class RegisterModel(IIdentityApplicationService identityApplicationService) : PageModel
{
    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await identityApplicationService.RegisterAsync(
            new RegisterUserRequest(Input.DisplayName, Input.Email, Input.Password, Input.PhoneNumber),
            cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);

            return Page();
        }

        return RedirectToPage("/Account/Login", new { registered = true });
    }

    public sealed class RegisterInput
    {
        [Required(ErrorMessage = "نام نمایشی الزامی است.")]
        [StringLength(160, MinimumLength = 2, ErrorMessage = "نام باید بین ۲ تا ۱۶۰ نویسه باشد.")]
        public string DisplayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ایمیل الزامی است.")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
        [StringLength(320)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور الزامی است.")]
        [MinLength(10, ErrorMessage = "رمز عبور باید حداقل ۱۰ نویسه باشد.")]
        public string Password { get; set; } = string.Empty;

        [Phone(ErrorMessage = "شماره تلفن معتبر نیست.")]
        [StringLength(32)]
        public string? PhoneNumber { get; set; }
    }
}
