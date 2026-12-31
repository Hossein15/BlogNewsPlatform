using Framework.Domain;
using News.Domain.Articles;
using Xunit;

namespace News.Domain.Tests;

public sealed class NewsArticleTests
{
    [Fact]
    public void Create_ShouldStartAsDraftAndRemoveDuplicateTags()
    {
        var authorId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var tagId = Guid.NewGuid();

        var article = NewsArticle.Create(
            "عنوان خبر",
            "news-title",
            "خلاصه خبر",
            "متن کامل خبر",
            authorId,
            categoryId,
            [tagId, tagId]);

        Assert.Equal(NewsStatus.Draft, article.Status);
        Assert.Equal(authorId, article.AuthorId);
        Assert.Equal(categoryId, article.CategoryId);
        Assert.Single(article.Tags);
    }

    [Fact]
    public void Schedule_ShouldSetScheduledStatusAndUtcTime()
    {
        var article = CreateArticle();
        var scheduledTime = DateTimeOffset.UtcNow.AddHours(2);

        article.Schedule(scheduledTime);

        Assert.Equal(NewsStatus.Scheduled, article.Status);
        Assert.Equal(scheduledTime, article.ScheduledForUtc);
        Assert.Null(article.PublishedOnUtc);
    }

    [Fact]
    public void Publish_ShouldSetPublishedStatusAndClearSchedule()
    {
        var article = CreateArticle();
        article.Schedule(DateTimeOffset.UtcNow.AddHours(2));

        article.Publish();

        Assert.Equal(NewsStatus.Published, article.Status);
        Assert.NotNull(article.PublishedOnUtc);
        Assert.Null(article.ScheduledForUtc);
    }

    [Fact]
    public void SoftDelete_ShouldPreventFurtherEditing()
    {
        var article = CreateArticle();
        article.SoftDelete();

        Assert.True(article.IsDeleted);
        Assert.Equal(NewsStatus.Archived, article.Status);
        Assert.Throws<DomainException>(() => article.Update(
            "عنوان جدید",
            "new-title",
            "خلاصه جدید",
            "متن جدید",
            article.AuthorId,
            article.CategoryId,
            [],
            null,
            null,
            null));
    }

    [Fact]
    public void Schedule_ShouldRejectPastDate()
    {
        var article = CreateArticle();

        Assert.Throws<DomainException>(() => article.Schedule(DateTimeOffset.UtcNow.AddMinutes(-1)));
    }

    private static NewsArticle CreateArticle() =>
        NewsArticle.Create(
            "عنوان خبر",
            "news-title",
            "خلاصه خبر",
            "متن کامل خبر",
            Guid.NewGuid(),
            Guid.NewGuid());
}
