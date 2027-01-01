using Identity.Application.Contracts;
using BlogNewsPlatform.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.Permissions;

[Authorize(Policy = "Permission:Roles.Manage")]
public sealed class IndexModel(IIdentityApplicationService identityApplicationService) : PageModel
{
    [BindProperty]
    public string SelectedRole { get; set; } = string.Empty;

    public IReadOnlyList<string> Roles { get; private set; } = [];
    public IReadOnlyList<string> GrantedPermissions { get; private set; } = [];
    public IReadOnlyList<PermissionGroup> PermissionGroups => PermissionCatalog.Groups;
    public int PermissionCount => PermissionCatalog.All.Count;
    public bool IsAdministratorRole => string.Equals(SelectedRole, "Administrator", StringComparison.OrdinalIgnoreCase);

    public async Task OnGetAsync(string? roleName, CancellationToken cancellationToken)
    {
        await LoadAsync(roleName, cancellationToken);
    }

    public async Task<IActionResult> OnPostSetPermissionAsync(
        string selectedRole,
        string permissionKey,
        bool isGranted,
        CancellationToken cancellationToken)
    {
        if (!PermissionCatalog.Groups.SelectMany(group => group.Permissions)
                .Any(permission => string.Equals(permission.Key, permissionKey, StringComparison.Ordinal)))
        {
            TempData["ErrorMessage"] = "مجوز انتخاب‌شده معتبر نیست.";
            return RedirectToPage(new { roleName = selectedRole });
        }

        var result = await identityApplicationService.SetRolePermissionAsync(
            selectedRole,
            permissionKey,
            isGranted,
            cancellationToken);

        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded
                ? (isGranted ? "مجوز به نقش اختصاص داده شد." : "مجوز از نقش برداشته شد.")
                : string.Join(" ", result.Errors);

        return RedirectToPage(new { roleName = selectedRole });
    }

    private async Task LoadAsync(string? roleName, CancellationToken cancellationToken)
    {
        Roles = await identityApplicationService.GetAvailableRolesAsync(cancellationToken);
        SelectedRole = Roles.FirstOrDefault(role =>
            string.Equals(role, roleName, StringComparison.OrdinalIgnoreCase))
            ?? Roles.FirstOrDefault()
            ?? string.Empty;

        GrantedPermissions = string.IsNullOrWhiteSpace(SelectedRole)
            ? []
            : IsAdministratorRole
                ? PermissionCatalog.All
                : await identityApplicationService.GetRolePermissionsAsync(SelectedRole, cancellationToken);
    }

}
