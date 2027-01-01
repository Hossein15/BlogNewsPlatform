using Identity.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.Roles;

[Authorize(Policy = "AdministratorOnly")]
public sealed class IndexModel(IIdentityApplicationService identityApplicationService) : PageModel
{
    [BindProperty]
    public RoleInput Input { get; set; } = new();

    public IReadOnlyList<string> Roles { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        await LoadRolesAsync(cancellationToken);

    public async Task<IActionResult> OnPostCreateAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadRolesAsync(cancellationToken);
            return Page();
        }

        var result = await identityApplicationService.CreateRoleAsync(
            Input.Name,
            Input.Description,
            cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);

            await LoadRolesAsync(cancellationToken);
            return Page();
        }

        TempData["StatusMessage"] = "نقش جدید ایجاد شد.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(
        string roleName,
        CancellationToken cancellationToken)
    {
        var result = await identityApplicationService.DeleteRoleAsync(roleName, cancellationToken);
        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded ? "نقش حذف شد." : string.Join(" ", result.Errors);
        return RedirectToPage();
    }

    private async Task LoadRolesAsync(CancellationToken cancellationToken) =>
        Roles = await identityApplicationService.GetAvailableRolesAsync(cancellationToken);

    public sealed class RoleInput
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.StringLength(500)]
        public string? Description { get; set; }
    }
}
