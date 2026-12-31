using News.Domain.Articles;

namespace News.Application.Contracts.Articles;

public sealed record CreateNewsRequest(
    string Title,
    string Summary,
    string Body,
    Guid AuthorId,
    Guid CategoryId,
    string? Slug = null,
    IReadOnlyCollection<Guid>? TagIds = null,
    string? FeaturedImagePath = null,
    string? MetaTitle = null,
    string? MetaDescription = null);

public sealed record UpdateNewsRequest(
    string Title,
    string Summary,
    string Body,
    Guid AuthorId,
    Guid CategoryId,
    string? Slug = null,
    IReadOnlyCollection<Guid>? TagIds = null,
    string? FeaturedImagePath = null,
    string? MetaTitle = null,
    string? MetaDescription = null);

public sealed record NewsListQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? SearchTerm = null,
    Guid? CategoryId = null,
    Guid? AuthorId = null,
    NewsStatus? Status = null);
