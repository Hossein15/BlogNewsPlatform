using Identity.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.Roles;

[Authorize(Policy = "Permission:Roles.View")]
public sealed class IndexModel(IIdentityApplicationService identityApplicationService, IAuthorizationService authorizationService) : PageModel
{
    [BindProperty]
    public RoleInput Input { get; set; } = new();

    public IReadOnlyList<string> Roles { get; private set; } = [];
    public IReadOnlyList<RoleSummary> RoleSummaries { get; private set; } = [];
    public IReadOnlyList<RoleUser> RoleUsers { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        await LoadRolesAsync(cancellationToken);

    public async Task<IActionResult> OnPostCreateAsync(CancellationToken cancellationToken)
    {
        if (!(await authorizationService.AuthorizeAsync(User, null, "Permission:Roles.Manage")).Succeeded) return Forbid();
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
        if (!(await authorizationService.AuthorizeAsync(User, null, "Permission:Roles.Manage")).Succeeded) return Forbid();

        var result = await identityApplicationService.DeleteRoleAsync(roleName, cancellationToken);
        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded ? "نقش حذف شد." : string.Join(" ", result.Errors);
        return RedirectToPage();
    }

    private async Task LoadRolesAsync(CancellationToken cancellationToken)
    {
        Roles = await identityApplicationService.GetAvailableRolesAsync(cancellationToken);
        var users = await identityApplicationService.GetUsersAsync(cancellationToken);
        var roleUsers = new List<RoleUser>();

        foreach (var user in users)
        {
            var userRoles = await identityApplicationService.GetRolesAsync(user.Id, cancellationToken);
            foreach (var roleName in userRoles)
            {
                roleUsers.Add(new RoleUser(
                    user.Id,
                    user.DisplayName,
                    user.Email,
                    roleName,
                    user.CreatedOnUtc,
                    user.IsActive));
            }
        }

        RoleUsers = roleUsers
            .OrderBy(user => user.RoleName)
            .ThenBy(user => user.DisplayName)
            .ToArray();

        RoleSummaries = Roles
            .Select(roleName => new RoleSummary(
                roleName,
                RoleUsers.Where(user => string.Equals(user.RoleName, roleName, StringComparison.OrdinalIgnoreCase)).ToArray()))
            .ToArray();
    }

    public sealed record RoleSummary(string Name, IReadOnlyList<RoleUser> Users);

    public sealed record RoleUser(
        Guid Id,
        string DisplayName,
        string? Email,
        string RoleName,
        DateTimeOffset CreatedOnUtc,
        bool IsActive);

    public sealed class RoleInput
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.StringLength(500)]
        public string? Description { get; set; }
    }
}