using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using News.Domain.Articles;

namespace News.Infrastructure.Persistence.Configurations;

public sealed class NewsArticleTagConfiguration : IEntityTypeConfiguration<NewsArticleTag>
{
    public void Configure(EntityTypeBuilder<NewsArticleTag> builder)
    {
        builder.ToTable("ArticleTags");
        builder.HasKey(tag => tag.Id);
        builder.Property(tag => tag.TagId).IsRequired();
        builder.Property(tag => tag.NewsArticleId).IsRequired();
        builder.HasIndex(tag => new { tag.NewsArticleId, tag.TagId }).IsUnique();
        builder.HasIndex(tag => tag.TagId);

        builder.HasOne<NewsArticle>()
            .WithMany(article => article.Tags)
            .HasForeignKey(tag => tag.NewsArticleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
