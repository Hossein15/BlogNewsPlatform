using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taxonomy.Domain.Categories;

namespace Taxonomy.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(category => category.Id);
        builder.Property(category => category.Name).HasMaxLength(160).IsRequired();
        builder.Property(category => category.Slug).HasMaxLength(180).IsRequired();
        builder.HasIndex(category => category.Slug).IsUnique();
        builder.Property(category => category.Description).HasMaxLength(1000);
        builder.HasIndex(category => category.ParentCategoryId);
        builder.Property(category => category.IsActive).IsRequired();
        builder.Property(category => category.CreatedOnUtc).IsRequired();
    }
}
