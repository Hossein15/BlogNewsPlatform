using Framework.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using News.Application.Contracts;
using News.Application.Contracts.Articles;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.News;

[Authorize(Policy = "Permission:News.View")]
public sealed class IndexModel(
    INewsApplicationService newsApplicationService,
    IAuthorizationService authorizationService) : PageModel
{
    public PagedResult<NewsDto> Articles { get; private set; } = new([], 1, 20, 0);

    public async Task OnGetAsync(int pageNumber = 1, CancellationToken cancellationToken = default)
    {
        Articles = await newsApplicationService.GetPagedAsync(
            new NewsListQuery(pageNumber, 20),
            includeUnpublished: true,
            cancellationToken);
    }

    public async Task<IActionResult> OnPostPublishAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync("News.Publish")) return Forbid();

        var result = await newsApplicationService.PublishAsync(id, cancellationToken);
        if (!result.Succeeded)
            TempData["Error"] = string.Join(" ", result.Errors);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostScheduleAsync(
        Guid id,
        DateTimeOffset scheduledForUtc,
        CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync("News.Publish")) return Forbid();

        var result = await newsApplicationService.ScheduleAsync(id, scheduledForUtc, cancellationToken);
        if (!result.Succeeded)
            TempData["Error"] = string.Join(" ", result.Errors);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostArchiveAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync("News.Edit")) return Forbid();

        var result = await newsApplicationService.ArchiveAsync(id, cancellationToken);
        if (!result.Succeeded)
            TempData["Error"] = string.Join(" ", result.Errors);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync("News.Delete")) return Forbid();

        var result = await newsApplicationService.DeleteAsync(id, cancellationToken);
        if (!result.Succeeded)
            TempData["Error"] = string.Join(" ", result.Errors);
        return RedirectToPage();
    }

    private async Task<bool> IsAuthorizedAsync(string permission) =>
        (await authorizationService.AuthorizeAsync(User, null, $"Permission:{permission}")).Succeeded;
}
