using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BlogNewsPlatform.Web.Authorization;

public static class PermissionCatalog
{
    public static IReadOnlyList<PermissionGroup> Groups { get; } =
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
            new("Roles.Manage", "مدیریت نقش‌ها", "ایجاد و حذف نقش‌های سفارشی و مدیریت مجوزها.")
        ])
    ];

    public static IReadOnlyList<string> All { get; } =
        Groups.SelectMany(group => group.Permissions).Select(permission => permission.Key).ToArray();
}

public sealed record PermissionGroup(
    string Name,
    string Key,
    IReadOnlyList<PermissionDefinition> Permissions);

public sealed record PermissionDefinition(
    string Key,
    string Name,
    string Description);

public sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;

public sealed class PermissionAuthorizationHandler
    : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.IsInRole("Administrator") ||
            context.User.HasClaim(ClaimTypes.Role, "Administrator") ||
            context.User.HasClaim("permission", requirement.Permission))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public static class PermissionPolicy
{
    public const string Prefix = "Permission:";

    public static string For(string permission) => Prefix + permission;
}
