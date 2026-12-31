using News.Domain.Articles;

namespace News.Application.Contracts.Articles;

public sealed record NewsDto(
    Guid Id,
    string Title,
    string Slug,
    string Summary,
    string Body,
    Guid AuthorId,
    Guid CategoryId,
    IReadOnlyCollection<Guid> TagIds,
    string? FeaturedImagePath,
    string? MetaTitle,
    string? MetaDescription,
    NewsStatus Status,
    DateTimeOffset? ScheduledForUtc,
    DateTimeOffset? PublishedOnUtc,
    DateTimeOffset CreatedOnUtc);
