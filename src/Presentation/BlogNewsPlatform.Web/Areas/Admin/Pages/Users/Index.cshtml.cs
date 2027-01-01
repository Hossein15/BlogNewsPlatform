using System.Security.Claims;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.Users;

[Authorize(Policy = "Permission:Users.View")]
public sealed class IndexModel(IIdentityApplicationService identityApplicationService, IAuthorizationService authorizationService) : PageModel
{
    public IReadOnlyList<ManagedUser> Users { get; private set; } = [];
    public IReadOnlyList<string> AvailableRoles { get; private set; } = [];
    public IReadOnlyList<string> AssignableRoles => AvailableRoles
        .Where(role => !string.Equals(role, "Administrator", StringComparison.OrdinalIgnoreCase))
        .ToArray();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        AvailableRoles = await identityApplicationService.GetAvailableRolesAsync(cancellationToken);
        var users = await identityApplicationService.GetUsersAsync(cancellationToken);
        var managedUsers = new List<ManagedUser>(users.Count);

        foreach (var user in users)
        {
            var roles = await identityApplicationService.GetRolesAsync(user.Id, cancellationToken);
            managedUsers.Add(new ManagedUser(user, roles));
        }

        Users = managedUsers;
    }

    public async Task<IActionResult> OnPostToggleActiveAsync(
        Guid userId,
        bool isActive,
        CancellationToken cancellationToken)
    {
        if (!(await authorizationService.AuthorizeAsync(User, null, "Permission:Users.Manage")).Succeeded) return Forbid();

        if (!isActive &&
            string.Equals(User.FindFirstValue(ClaimTypes.NameIdentifier), userId.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "نمی‌توانید حساب کاربری خودتان را غیرفعال کنید.";
            return RedirectToPage();
        }

        var result = await identityApplicationService.SetUserActiveAsync(userId, isActive, cancellationToken);
        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded
                ? (isActive ? "حساب کاربر فعال شد." : "حساب کاربر غیرفعال شد.")
                : string.Join(" ", result.Errors);

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAssignRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken)
    {
        if (!(await authorizationService.AuthorizeAsync(User, null, "Permission:Users.Manage")).Succeeded) return Forbid();

        var result = await identityApplicationService.AssignRoleAsync(userId, roleName, cancellationToken);
        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded ? "نقش به کاربر اختصاص داده شد." : string.Join(" ", result.Errors);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken)
    {
        if (!(await authorizationService.AuthorizeAsync(User, null, "Permission:Users.Manage")).Succeeded) return Forbid();

        var result = await identityApplicationService.RemoveRoleAsync(userId, roleName, cancellationToken);
        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded ? "نقش از کاربر حذف شد." : string.Join(" ", result.Errors);
        return RedirectToPage();
    }

    public sealed record ManagedUser(UserDto User, IReadOnlyList<string> Roles);
}
