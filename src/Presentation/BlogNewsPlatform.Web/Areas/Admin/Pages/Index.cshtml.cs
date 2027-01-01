using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages;

[Authorize(Policy = "Permission:Dashboard.View")]
public sealed class IndexModel : PageModel
{
}
