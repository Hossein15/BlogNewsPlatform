using Authors.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Authors.Infrastructure.Configuration.Migrations;

[DbContext(typeof(AuthorsDbContext))]
public sealed class AuthorsDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.16").HasDefaultSchema("authors");

        modelBuilder.Entity("Authors.Domain.Authors.Author", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            entity.Property<string>("AvatarUrl").HasMaxLength(1024).HasColumnType("nvarchar(1024)");
            entity.Property<string>("Biography").HasMaxLength(4000).HasColumnType("nvarchar(4000)");
            entity.Property<DateTimeOffset>("CreatedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("DisplayName").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
            entity.Property<bool>("IsActive").HasColumnType("bit");
            entity.Property<DateTimeOffset?>("ModifiedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("Slug").IsRequired().HasMaxLength(180).HasColumnType("nvarchar(180)");
            entity.HasKey("Id");
            entity.HasIndex("Slug").IsUnique();
            entity.ToTable("Authors", "authors");
        });
    }
}
