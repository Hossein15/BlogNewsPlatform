using Framework.Application.Contracts;
using News.Application.Contracts.Articles;
using News.Domain.Articles;

namespace News.Application.Contracts.Repositories;

public interface INewsRepository : IRepositoryBase<NewsArticle>
{
    Task<NewsArticle?> GetByIdWithTagsAsync(Guid articleId, CancellationToken cancellationToken = default);
    Task<NewsArticle?> GetBySlugAsync(string slug, bool includeUnpublished = false, CancellationToken cancellationToken = default);
    Task<bool> SlugExistsAsync(string slug, Guid? excludingId = null, CancellationToken cancellationToken = default);
    Task<PagedResult<NewsArticle>> GetPagedAsync(NewsListQuery query, bool includeUnpublished = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<NewsArticle>> GetDueForPublishingAsync(DateTimeOffset utcNow, CancellationToken cancellationToken = default);
    Task AddAndSaveAsync(NewsArticle article, CancellationToken cancellationToken = default);
    Task UpdateAndSaveAsync(NewsArticle article, CancellationToken cancellationToken = default);
}
