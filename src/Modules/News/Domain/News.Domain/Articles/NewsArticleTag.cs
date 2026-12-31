using Framework.Domain;

namespace News.Domain.Articles;

public sealed class NewsArticleTag : Entity
{
    private NewsArticleTag() { }

    private NewsArticleTag(Guid newsArticleId, Guid tagId)
    {
        NewsArticleId = newsArticleId;
        TagId = tagId;
    }

    public Guid NewsArticleId { get; private set; }
    public Guid TagId { get; private set; }

    internal static NewsArticleTag Create(Guid newsArticleId, Guid tagId) =>
        new(newsArticleId, tagId);
}
