using Framework.Application.Contracts;
using Microsoft.AspNetCore.Mvc.RazorPages;
using News.Application.Contracts;
using News.Application.Contracts.Articles;

namespace BlogNewsPlatform.Web.Pages.News;

public sealed class IndexModel(INewsApplicationService newsApplicationService) : PageModel
{
    public PagedResult<NewsDto> Articles { get; private set; } = new([], 1, 20, 0);

    public async Task OnGetAsync(int pageNumber = 1, CancellationToken cancellationToken = default)
    {
        Articles = await newsApplicationService.GetPagedAsync(
            new NewsListQuery(pageNumber, 20),
            includeUnpublished: false,
            cancellationToken);
    }
}
