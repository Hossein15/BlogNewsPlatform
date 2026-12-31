using Authors.Domain.Authors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Authors.Infrastructure.Persistence.Configurations;

public sealed class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("Authors");
        builder.HasKey(author => author.Id);
        builder.Property(author => author.DisplayName).HasMaxLength(160).IsRequired();
        builder.Property(author => author.Slug).HasMaxLength(180).IsRequired();
        builder.HasIndex(author => author.Slug).IsUnique();
        builder.Property(author => author.Biography).HasMaxLength(4000);
        builder.Property(author => author.AvatarUrl).HasMaxLength(1024);
        builder.Property(author => author.IsActive).IsRequired();
        builder.Property(author => author.CreatedOnUtc).IsRequired();
    }
}
