using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taxonomy.Domain.Tags;

namespace Taxonomy.Infrastructure.Persistence.Configurations;

public sealed class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("Tags");
        builder.HasKey(tag => tag.Id);
        builder.Property(tag => tag.Name).HasMaxLength(100).IsRequired();
        builder.Property(tag => tag.Slug).HasMaxLength(120).IsRequired();
        builder.HasIndex(tag => tag.Slug).IsUnique();
        builder.Property(tag => tag.IsActive).IsRequired();
        builder.Property(tag => tag.CreatedOnUtc).IsRequired();
    }
}
