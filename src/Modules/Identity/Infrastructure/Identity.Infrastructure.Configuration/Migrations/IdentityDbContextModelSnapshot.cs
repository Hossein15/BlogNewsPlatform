using Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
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

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            entity.Property<int>("AccessFailedCount").HasColumnType("int");
            entity.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("datetimeoffset");
            entity.Property<bool>("LockoutEnabled").HasColumnType("bit");
            entity.Property<string>("ConcurrencyStamp").HasColumnType("nvarchar(max)");
            entity.Property<DateTimeOffset>("CreatedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("DisplayName").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
            entity.Property<string>("Email").HasMaxLength(256).HasColumnType("nvarchar(256)");
            entity.Property<bool>("EmailConfirmed").HasColumnType("bit");
            entity.Property<bool>("IsActive").HasColumnType("bit");
            entity.Property<DateTimeOffset?>("ModifiedOnUtc").HasColumnType("datetimeoffset");
            entity.Property<string>("NormalizedEmail").HasMaxLength(256).HasColumnType("nvarchar(256)");
            entity.Property<string>("NormalizedUserName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            entity.Property<string>("PasswordHash").HasColumnType("nvarchar(max)");
            entity.Property<string>("PhoneNumber").HasColumnType("nvarchar(max)");
            entity.Property<bool>("PhoneNumberConfirmed").HasColumnType("bit");
            entity.Property<string>("SecurityStamp").HasColumnType("nvarchar(max)");
            entity.Property<bool>("TwoFactorEnabled").HasColumnType("bit");
            entity.Property<string>("UserName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            entity.HasKey("Id");
            entity.HasIndex("NormalizedEmail").HasDatabaseName("EmailIndex");
            entity.HasIndex("NormalizedUserName").IsUnique().HasDatabaseName("UserNameIndex").HasFilter("[NormalizedUserName] IS NOT NULL");
            entity.ToTable("AspNetUsers", "identity");
        });

        modelBuilder.Entity<ApplicationRole>(entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            entity.Property<string>("ConcurrencyStamp").HasColumnType("nvarchar(max)");
            entity.Property<string>("Description").HasMaxLength(500).HasColumnType("nvarchar(500)");
            entity.Property<bool>("IsSystemRole").HasColumnType("bit");
            entity.Property<string>("Name").HasMaxLength(256).HasColumnType("nvarchar(256)");
            entity.Property<string>("NormalizedName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            entity.HasKey("Id");
            entity.HasIndex("NormalizedName").IsUnique().HasDatabaseName("RoleNameIndex").HasFilter("[NormalizedName] IS NOT NULL");
            entity.ToTable("AspNetRoles", "identity");
        });

        modelBuilder.Entity<IdentityRoleClaim<Guid>>(entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property<string>("ClaimType").HasColumnType("nvarchar(max)");
            entity.Property<string>("ClaimValue").HasColumnType("nvarchar(max)");
            entity.Property<Guid>("RoleId").HasColumnType("uniqueidentifier");
            entity.HasKey("Id");
            entity.HasIndex("RoleId");
            entity.ToTable("AspNetRoleClaims", "identity");
        });

        modelBuilder.Entity<IdentityUserClaim<Guid>>(entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property<string>("ClaimType").HasColumnType("nvarchar(max)");
            entity.Property<string>("ClaimValue").HasColumnType("nvarchar(max)");
            entity.Property<Guid>("UserId").HasColumnType("uniqueidentifier");
            entity.HasKey("Id");
            entity.HasIndex("UserId");
            entity.ToTable("AspNetUserClaims", "identity");
        });

        modelBuilder.Entity<IdentityUserLogin<Guid>>(entity =>
        {
            entity.Property<string>("LoginProvider").HasMaxLength(128).HasColumnType("nvarchar(128)");
            entity.Property<string>("ProviderKey").HasMaxLength(128).HasColumnType("nvarchar(128)");
            entity.Property<string>("ProviderDisplayName").HasColumnType("nvarchar(max)");
            entity.Property<Guid>("UserId").HasColumnType("uniqueidentifier");
            entity.HasKey("LoginProvider", "ProviderKey");
            entity.HasIndex("UserId");
            entity.ToTable("AspNetUserLogins", "identity");
        });

        modelBuilder.Entity<IdentityUserRole<Guid>>(entity =>
        {
            entity.Property<Guid>("UserId").HasColumnType("uniqueidentifier");
            entity.Property<Guid>("RoleId").HasColumnType("uniqueidentifier");
            entity.HasKey("UserId", "RoleId");
            entity.HasIndex("RoleId");
            entity.ToTable("AspNetUserRoles", "identity");
        });

        modelBuilder.Entity<IdentityUserToken<Guid>>(entity =>
        {
            entity.Property<Guid>("UserId").HasColumnType("uniqueidentifier");
            entity.Property<string>("LoginProvider").HasMaxLength(128).HasColumnType("nvarchar(128)");
            entity.Property<string>("Name").HasMaxLength(128).HasColumnType("nvarchar(128)");
            entity.Property<string>("Value").HasColumnType("nvarchar(max)");
            entity.HasKey("UserId", "LoginProvider", "Name");
            entity.ToTable("AspNetUserTokens", "identity");
        });

        modelBuilder.Entity<IdentityRoleClaim<Guid>>()
            .HasOne<ApplicationRole>().WithMany().HasForeignKey("RoleId").OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IdentityUserClaim<Guid>>()
            .HasOne<ApplicationUser>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IdentityUserLogin<Guid>>()
            .HasOne<ApplicationUser>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IdentityUserRole<Guid>>()
            .HasOne<ApplicationRole>().WithMany().HasForeignKey("RoleId").OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IdentityUserRole<Guid>>()
            .HasOne<ApplicationUser>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IdentityUserToken<Guid>>()
            .HasOne<ApplicationUser>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
    }
}
