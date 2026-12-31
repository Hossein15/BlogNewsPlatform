using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Taxonomy.Infrastructure.Persistence;

namespace Taxonomy.Infrastructure.Configuration.Migrations;

[DbContext(typeof(TaxonomyDbContext))]
public sealed class TaxonomyDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.16").HasDefaultSchema("taxonomy");

        modelBuilder.Entity("Taxonomy.Domain.Categories.Category", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            entity.Property<DateTimeOffset>("CreatedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("Description").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            entity.Property<bool>("IsActive").HasColumnType("bit");
            entity.Property<DateTimeOffset?>("ModifiedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("Name").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
            entity.Property<Guid?>("ParentCategoryId").HasColumnType("uniqueidentifier");
            entity.Property<string>("Slug").IsRequired().HasMaxLength(180).HasColumnType("nvarchar(180)");
            entity.HasKey("Id");
            entity.HasIndex("ParentCategoryId");
            entity.HasIndex("Slug").IsUnique();
            entity.ToTable("Categories", "taxonomy");
        });

        modelBuilder.Entity("Taxonomy.Domain.Tags.Tag", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            entity.Property<DateTimeOffset>("CreatedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<bool>("IsActive").HasColumnType("bit");
            entity.Property<DateTimeOffset?>("ModifiedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            entity.Property<string>("Slug").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            entity.HasKey("Id");
            entity.HasIndex("Slug").IsUnique();
            entity.ToTable("Tags", "taxonomy");
        });
    }
}
