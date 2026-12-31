using Framework.Domain;

namespace News.Domain.Articles;

public sealed class NewsArticle : AggregateRoot, IAuditableEntity
{
    private NewsArticle() { }

    private NewsArticle(
        string title,
        string slug,
        string summary,
        string body,
        Guid authorId,
        Guid categoryId,
        string? featuredImagePath,
        string? metaTitle,
        string? metaDescription)
    {
        Title = title;
        Slug = slug;
        Summary = summary;
        Body = body;
        AuthorId = authorId;
        CategoryId = categoryId;
        FeaturedImagePath = Normalize(featuredImagePath);
        MetaTitle = Normalize(metaTitle);
        MetaDescription = Normalize(metaDescription);
        Status = NewsStatus.Draft;
        CreatedOnUtc = DateTimeOffset.UtcNow;
    }

    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public Guid AuthorId { get; private set; }
    public Guid CategoryId { get; private set; }
    public string? FeaturedImagePath { get; private set; }
    public string? MetaTitle { get; private set; }
    public string? MetaDescription { get; private set; }
    public NewsStatus Status { get; private set; }
    public DateTimeOffset? ScheduledForUtc { get; private set; }
    public DateTimeOffset? PublishedOnUtc { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; set; }
    public DateTimeOffset? ModifiedOnUtc { get; set; }
    public ICollection<NewsArticleTag> Tags { get; private set; } = new List<NewsArticleTag>();

    public static NewsArticle Create(
        string title,
        string slug,
        string summary,
        string body,
        Guid authorId,
        Guid categoryId,
        IEnumerable<Guid>? tagIds = null,
        string? featuredImagePath = null,
        string? metaTitle = null,
        string? metaDescription = null)
    {
        ValidateContent(title, slug, summary, body, authorId, categoryId);
        var article = new NewsArticle(
            title.Trim(), slug.Trim(), summary.Trim(), body.Trim(),
            authorId, categoryId, featuredImagePath, metaTitle, metaDescription);
        article.SetTags(tagIds ?? []);
        return article;
    }

    public void Update(
        string title,
        string slug,
        string summary,
        string body,
        Guid authorId,
        Guid categoryId,
        IEnumerable<Guid>? tagIds,
        string? featuredImagePath,
        string? metaTitle,
        string? metaDescription)
    {
        ValidateContent(title, slug, summary, body, authorId, categoryId);
        if (IsDeleted) throw new DomainException("A deleted article cannot be edited.");

        Title = title.Trim();
        Slug = slug.Trim();
        Summary = summary.Trim();
        Body = body.Trim();
        AuthorId = authorId;
        CategoryId = categoryId;
        FeaturedImagePath = Normalize(featuredImagePath);
        MetaTitle = Normalize(metaTitle);
        MetaDescription = Normalize(metaDescription);
        SetTags(tagIds ?? []);
    }

    public void Schedule(DateTimeOffset scheduledForUtc)
    {
        EnsureAvailable();
        if (scheduledForUtc <= DateTimeOffset.UtcNow)
            throw new DomainException("The scheduled publication time must be in the future.");
        ScheduledForUtc = scheduledForUtc.ToUniversalTime();
        PublishedOnUtc = null;
        Status = NewsStatus.Scheduled;
    }

    public void Publish(DateTimeOffset? publishedOnUtc = null)
    {
        EnsureAvailable();
        PublishedOnUtc = (publishedOnUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        ScheduledForUtc = null;
        Status = NewsStatus.Published;
    }

    public void Archive()
    {
        EnsureAvailable();
        Status = NewsStatus.Archived;
        ScheduledForUtc = null;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        Status = NewsStatus.Archived;
        ScheduledForUtc = null;
    }

    private void SetTags(IEnumerable<Guid> tagIds)
    {
        Tags.Clear();
        foreach (var tagId in tagIds.Where(id => id != Guid.Empty).Distinct())
            Tags.Add(NewsArticleTag.Create(Id, tagId));
    }

    private void EnsureAvailable()
    {
        if (IsDeleted) throw new DomainException("The article has been deleted.");
    }

    private static void ValidateContent(
        string title, string slug, string summary, string body, Guid authorId, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Article title is required.");
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("Article slug is required.");
        if (string.IsNullOrWhiteSpace(summary)) throw new DomainException("Article summary is required.");
        if (string.IsNullOrWhiteSpace(body)) throw new DomainException("Article body is required.");
        if (authorId == Guid.Empty) throw new DomainException("An author must be selected.");
        if (categoryId == Guid.Empty) throw new DomainException("A category must be selected.");
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
