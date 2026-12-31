using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using News.Infrastructure.Persistence;

namespace News.Infrastructure.Configuration.Migrations;

[DbContext(typeof(NewsDbContext))]
public sealed class NewsDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.16").HasDefaultSchema("news");

        modelBuilder.Entity("News.Domain.Articles.NewsArticle", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            entity.Property<Guid>("AuthorId").HasColumnType("uniqueidentifier");
            entity.Property<Guid>("CategoryId").HasColumnType("uniqueidentifier");
            entity.Property<DateTimeOffset>("CreatedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("Body").IsRequired().HasColumnType("nvarchar(max)");
            entity.Property<string>("FeaturedImagePath").HasMaxLength(1024).HasColumnType("nvarchar(1024)");
            entity.Property<bool>("IsDeleted").HasColumnType("bit");
            entity.Property<string>("MetaDescription").HasMaxLength(320).HasColumnType("nvarchar(320)");
            entity.Property<string>("MetaTitle").HasMaxLength(160).HasColumnType("nvarchar(160)");
            entity.Property<DateTimeOffset?>("ModifiedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<DateTimeOffset?>("PublishedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("Slug").IsRequired().HasMaxLength(260).HasColumnType("nvarchar(260)");
            entity.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnType("nvarchar(32)");
            entity.Property<DateTimeOffset?>("ScheduledForUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("Summary").IsRequired().HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            entity.Property<string>("Title").IsRequired().HasMaxLength(240).HasColumnType("nvarchar(240)");
            entity.HasKey("Id");
            entity.HasIndex("AuthorId");
            entity.HasIndex("CategoryId");
            entity.HasIndex("Slug").IsUnique();
            entity.HasIndex("Status", "PublishedOnUtc");
            entity.ToTable("Articles", "news");
            entity.Navigation("Tags").UsePropertyAccessMode(PropertyAccessMode.Property);
        });

        modelBuilder.Entity("News.Domain.Articles.NewsArticleTag", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            entity.Property<Guid>("NewsArticleId").HasColumnType("uniqueidentifier");
            entity.Property<Guid>("TagId").HasColumnType("uniqueidentifier");
            entity.HasKey("Id");
            entity.HasIndex("NewsArticleId", "TagId").IsUnique();
            entity.HasIndex("TagId");
            entity.ToTable("ArticleTags", "news");
        });

        modelBuilder.Entity("News.Domain.Articles.NewsArticleTag", entity =>
        {
            entity.HasOne("News.Domain.Articles.NewsArticle", null)
                .WithMany("Tags")
                .HasForeignKey("NewsArticleId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });
    }
}
