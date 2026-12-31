using Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Identity.Infrastructure.Configuration.Migrations;

[DbContext(typeof(IdentityDbContext))]
public sealed class IdentityDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.16")
            .HasDefaultSchema("identity");

        modelBuilder.Entity("Identity.Domain.Users.User", entity =>
        {
            entity.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uniqueidentifier");

            entity.Property<DateTimeOffset>("CreatedOnUtc")
                .HasColumnType("datetimeoffset");

            entity.Property<string>("DisplayName")
                .IsRequired()
                .HasMaxLength(160)
                .HasColumnType("nvarchar(160)");

            entity.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(320)
                .HasColumnType("nvarchar(320)");

            entity.Property<bool>("EmailConfirmed")
                .HasColumnType("bit");

            entity.Property<bool>("IsActive")
                .HasColumnType("bit");

            entity.Property<bool>("IsAdministrator")
                .HasColumnType("bit");

            entity.Property<DateTimeOffset?>("ModifiedOnUtc")
                .HasColumnType("datetimeoffset");

            entity.Property<string>("NormalizedEmail")
                .IsRequired()
                .HasMaxLength(320)
                .HasColumnType("nvarchar(320)");

            entity.Property<string>("PasswordHash")
                .IsRequired()
                .HasMaxLength(512)
                .HasColumnType("nvarchar(512)");

            entity.Property<string>("PhoneNumber")
                .HasMaxLength(32)
                .HasColumnType("nvarchar(32)");

            entity.Property<bool>("PhoneNumberConfirmed")
                .HasColumnType("bit");

            entity.Property<string>("SecurityStamp")
                .IsRequired()
                .HasMaxLength(64)
                .HasColumnType("nvarchar(64)");

            entity.HasKey("Id");

            entity.HasIndex("NormalizedEmail")
                .IsUnique();

            entity.ToTable("Users", "identity");
        });
    }
}
