using Microsoft.AspNetCore.Mvc;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.Shared.Components;

public sealed class AdminSidebarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
