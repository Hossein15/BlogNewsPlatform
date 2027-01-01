using Identity.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.Permissions;

[Authorize(Policy = "AdministratorOnly")]
public sealed class IndexModel(IIdentityApplicationService identityApplicationService) : PageModel
{
    private static readonly IReadOnlyList<PermissionGroup> Catalog =
    [
        new("داشبورد", "Dashboard", [
            new("Dashboard.View", "مشاهده داشبورد", "دسترسی به صفحه اصلی پنل مدیریت.")
        ]),
        new("مدیریت اخبار", "News", [
            new("News.View", "مشاهده اخبار", "مشاهده فهرست و جزئیات اخبار."),
            new("News.Create", "ایجاد خبر", "ثبت خبر جدید در سامانه."),
            new("News.Edit", "ویرایش خبر", "ویرایش محتوای اخبار."),
            new("News.Publish", "انتشار خبر", "انتشار یا زمان‌بندی انتشار خبر."),
            new("News.Delete", "حذف خبر", "حذف اخبار از سامانه.")
        ]),
        new("نویسندگان", "Authors", [
            new("Authors.View", "مشاهده نویسندگان", "مشاهده فهرست نویسندگان."),
            new("Authors.Manage", "مدیریت نویسندگان", "ایجاد و ویرایش اطلاعات نویسندگان.")
        ]),
        new("دسته‌بندی و برچسب‌ها", "Taxonomy", [
            new("Taxonomy.View", "مشاهده دسته‌بندی‌ها", "مشاهده دسته‌بندی‌ها و برچسب‌ها."),
            new("Taxonomy.Manage", "مدیریت دسته‌بندی‌ها", "ایجاد و ویرایش دسته‌بندی‌ها و برچسب‌ها.")
        ]),
        new("کاربران", "Users", [
            new("Users.View", "مشاهده کاربران", "مشاهده حساب‌های کاربری."),
            new("Users.Manage", "مدیریت کاربران", "تغییر وضعیت حساب و تخصیص نقش به کاربران.")
        ]),
        new("نقش‌ها", "Roles", [
            new("Roles.View", "مشاهده نقش‌ها", "مشاهده فهرست نقش‌های سامانه."),
            new("Roles.Manage", "مدیریت نقش‌ها", "ایجاد و حذف نقش‌های سفارشی.")
        ])
    ];

    [BindProperty]
    public string SelectedRole { get; set; } = string.Empty;

    public IReadOnlyList<string> Roles { get; private set; } = [];
    public IReadOnlyList<string> GrantedPermissions { get; private set; } = [];
    public IReadOnlyList<PermissionGroup> PermissionGroups => Catalog;
    public int PermissionCount => Catalog.Sum(group => group.Permissions.Count);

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
        if (!Catalog.SelectMany(group => group.Permissions)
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
            : await identityApplicationService.GetRolePermissionsAsync(SelectedRole, cancellationToken);
    }

    public sealed record PermissionGroup(
        string Name,
        string Key,
        IReadOnlyList<PermissionDefinition> Permissions);

    public sealed record PermissionDefinition(
        string Key,
        string Name,
        string Description);
}
