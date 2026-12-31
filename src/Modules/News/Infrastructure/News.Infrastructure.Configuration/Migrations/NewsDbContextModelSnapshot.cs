using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using News.Domain.Articles;
using News.Infrastructure.Persistence;

namespace News.Infrastructure.Configuration.Migrations;

[DbContext(typeof(NewsDbContext))]
public sealed class NewsDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.16")
            .HasDefaultSchema("news");

        modelBuilder.Entity<NewsArticle>(entity =>
        {
            entity.ToTable("Articles", "news");
            entity.HasKey(article => article.Id);

            entity.Property(article => article.Title)
                .IsRequired()
                .HasMaxLength(240);

            entity.Property(article => article.Slug)
                .IsRequired()
                .HasMaxLength(260);

            entity.HasIndex(article => article.Slug).IsUnique();

            entity.Property(article => article.Summary)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(article => article.Body).IsRequired();
            entity.Property(article => article.AuthorId).IsRequired();
            entity.Property(article => article.CategoryId).IsRequired();
            entity.Property(article => article.FeaturedImagePath).HasMaxLength(1024);
            entity.Property(article => article.MetaTitle).HasMaxLength(160);
            entity.Property(article => article.MetaDescription).HasMaxLength(320);
            entity.Property(article => article.Status)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(article => article.IsDeleted).IsRequired();
            entity.Property(article => article.CreatedOnUtc).IsRequired();
            entity.HasIndex(article => new { article.Status, article.PublishedOnUtc });
            entity.HasIndex(article => article.AuthorId);
            entity.HasIndex(article => article.CategoryId);
        });

        modelBuilder.Entity<NewsArticleTag>(entity =>
        {
            entity.ToTable("ArticleTags", "news");
            entity.HasKey(tag => tag.Id);
            entity.Property(tag => tag.NewsArticleId).IsRequired();
            entity.Property(tag => tag.TagId).IsRequired();
            entity.HasIndex(tag => new { tag.NewsArticleId, tag.TagId }).IsUnique();
            entity.HasIndex(tag => tag.TagId);

            entity.HasOne<NewsArticle>()
                .WithMany(article => article.Tags)
                .HasForeignKey(tag => tag.NewsArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
