using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using News.Application.Contracts;
using News.Application.Contracts.Articles;

namespace BlogNewsPlatform.Web.Pages.News;

public sealed class DetailsModel(INewsApplicationService newsApplicationService) : PageModel
{
    public NewsDto? Article { get; private set; }

    public async Task<IActionResult> OnGetAsync(string slug, CancellationToken cancellationToken)
    {
        Article = await newsApplicationService.GetPublishedBySlugAsync(slug, cancellationToken);
        return Article is null ? NotFound() : Page();
    }
}
