using Framework.Application.Contracts;
using Microsoft.EntityFrameworkCore;
using News.Application.Contracts.Articles;
using News.Application.Contracts.Repositories;
using News.Domain.Articles;

namespace News.Infrastructure.Persistence.Repositories;

public sealed class NewsRepository(NewsDbContext dbContext)
    : Framework.Infrastructure.RepositoryBase<NewsArticle>(dbContext), INewsRepository
{
    public Task<NewsArticle?> GetByIdWithTagsAsync(Guid articleId, CancellationToken cancellationToken = default) =>
        dbContext.Set<NewsArticle>().Include(article => article.Tags)
            .FirstOrDefaultAsync(article => article.Id == articleId, cancellationToken);

    public Task<NewsArticle?> GetBySlugAsync(string slug, bool includeUnpublished = false, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Set<NewsArticle>().AsNoTracking()
            .Include(article => article.Tags)
            .Where(article => article.Slug == slug && !article.IsDeleted);

        if (!includeUnpublished)
            query = query.Where(article => article.Status == NewsStatus.Published &&
                                           article.PublishedOnUtc <= DateTimeOffset.UtcNow);

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> SlugExistsAsync(string slug, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        dbContext.Set<NewsArticle>().AnyAsync(article =>
            article.Slug == slug && (!excludingId.HasValue || article.Id != excludingId.Value), cancellationToken);

    public async Task<PagedResult<NewsArticle>> GetPagedAsync(
        NewsListQuery query,
        bool includeUnpublished = false,
        CancellationToken cancellationToken = default)
    {
        var skip = new PagedQuery(query.PageNumber, query.PageSize).GetSkip();
        var articles = dbContext.Set<NewsArticle>().AsNoTracking()
            .Include(article => article.Tags)
            .Where(article => !article.IsDeleted);

        if (!includeUnpublished)
            articles = articles.Where(article => article.Status == NewsStatus.Published &&
                                                 article.PublishedOnUtc <= DateTimeOffset.UtcNow);

        if (query.Status.HasValue)
            articles = articles.Where(article => article.Status == query.Status.Value);

        if (query.CategoryId.HasValue)
            articles = articles.Where(article => article.CategoryId == query.CategoryId.Value);

        if (query.AuthorId.HasValue)
            articles = articles.Where(article => article.AuthorId == query.AuthorId.Value);

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var searchTerm = query.SearchTerm.Trim();
            articles = articles.Where(article =>
                article.Title.Contains(searchTerm) || article.Summary.Contains(searchTerm));
        }

        var totalCount = await articles.LongCountAsync(cancellationToken);
        var items = await articles
            .OrderByDescending(article => article.PublishedOnUtc ?? article.CreatedOnUtc)
            .ThenByDescending(article => article.CreatedOnUtc)
            .Skip(skip)
            .Take(query.PageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResult<NewsArticle>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public async Task<IReadOnlyCollection<NewsArticle>> GetDueForPublishingAsync(
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default) =>
        await dbContext.Set<NewsArticle>()
            .Where(article => !article.IsDeleted &&
                              article.Status == NewsStatus.Scheduled &&
                              article.ScheduledForUtc <= utcNow)
            .ToArrayAsync(cancellationToken);

    public async Task AddAndSaveAsync(NewsArticle article, CancellationToken cancellationToken = default)
    {
        await dbContext.Set<NewsArticle>().AddAsync(article, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAndSaveAsync(NewsArticle article, CancellationToken cancellationToken = default)
    {
        dbContext.Set<NewsArticle>().Update(article);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
