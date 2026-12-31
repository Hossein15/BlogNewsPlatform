using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using News.Domain.Articles;

namespace News.Infrastructure.Persistence.Configurations;

public sealed class NewsArticleConfiguration : IEntityTypeConfiguration<NewsArticle>
{
    public void Configure(EntityTypeBuilder<NewsArticle> builder)
    {
        builder.ToTable("Articles");
        builder.HasKey(article => article.Id);
        builder.Property(article => article.Title).HasMaxLength(240).IsRequired();
        builder.Property(article => article.Slug).HasMaxLength(260).IsRequired();
        builder.HasIndex(article => article.Slug).IsUnique();
        builder.Property(article => article.Summary).HasMaxLength(1000).IsRequired();
        builder.Property(article => article.Body).IsRequired();
        builder.Property(article => article.AuthorId).IsRequired();
        builder.Property(article => article.CategoryId).IsRequired();
        builder.Property(article => article.FeaturedImagePath).HasMaxLength(1024);
        builder.Property(article => article.MetaTitle).HasMaxLength(160);
        builder.Property(article => article.MetaDescription).HasMaxLength(320);
        builder.Property(article => article.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(article => article.IsDeleted).IsRequired();
        builder.Property(article => article.CreatedOnUtc).IsRequired();
        builder.HasIndex(article => new { article.Status, article.PublishedOnUtc });
        builder.HasIndex(article => article.AuthorId);
        builder.HasIndex(article => article.CategoryId);

        builder.HasMany(article => article.Tags)
            .WithOne()
            .HasForeignKey(tag => tag.NewsArticleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
