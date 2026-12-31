using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Identity.Infrastructure.Persistence;

namespace Identity.Infrastructure.Configuration.Migrations;

[DbContext(typeof(IdentityDbContext))]
[Migration("20261231120000_InitialIdentity")]
public sealed class InitialIdentity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "identity");

        migrationBuilder.Sql("""
            CREATE TABLE [identity].[AspNetRoles] (
                [Id] uniqueidentifier NOT NULL,
                [Name] nvarchar(256) NULL,
                [NormalizedName] nvarchar(256) NULL,
                [ConcurrencyStamp] nvarchar(max) NULL,
                [Description] nvarchar(500) NULL,
                [IsSystemRole] bit NOT NULL,
                CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
            );

            CREATE TABLE [identity].[AspNetUsers] (
                [Id] uniqueidentifier NOT NULL,
                [UserName] nvarchar(256) NULL,
                [NormalizedUserName] nvarchar(256) NULL,
                [Email] nvarchar(256) NULL,
                [NormalizedEmail] nvarchar(256) NULL,
                [EmailConfirmed] bit NOT NULL,
                [PasswordHash] nvarchar(max) NULL,
                [SecurityStamp] nvarchar(max) NULL,
                [ConcurrencyStamp] nvarchar(max) NULL,
                [PhoneNumber] nvarchar(max) NULL,
                [PhoneNumberConfirmed] bit NOT NULL,
                [TwoFactorEnabled] bit NOT NULL,
                [LockoutEnd] datetimeoffset NULL,
                [LockoutEnabled] bit NOT NULL,
                [AccessFailedCount] int NOT NULL,
                [DisplayName] nvarchar(160) NOT NULL,
                [IsActive] bit NOT NULL,
                [CreatedOnUtc] datetimeoffset NOT NULL,
                [ModifiedOnUtc] datetimeoffset NULL,
                CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
            );

            CREATE TABLE [identity].[AspNetRoleClaims] (
                [Id] int NOT NULL IDENTITY,
                [RoleId] uniqueidentifier NOT NULL,
                [ClaimType] nvarchar(max) NULL,
                [ClaimValue] nvarchar(max) NULL,
                CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
                CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId]
                    FOREIGN KEY ([RoleId]) REFERENCES [identity].[AspNetRoles] ([Id]) ON DELETE CASCADE
            );

            CREATE TABLE [identity].[AspNetUserClaims] (
                [Id] int NOT NULL IDENTITY,
                [UserId] uniqueidentifier NOT NULL,
                [ClaimType] nvarchar(max) NULL,
                [ClaimValue] nvarchar(max) NULL,
                CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
                CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId]
                    FOREIGN KEY ([UserId]) REFERENCES [identity].[AspNetUsers] ([Id]) ON DELETE CASCADE
            );

            CREATE TABLE [identity].[AspNetUserLogins] (
                [LoginProvider] nvarchar(128) NOT NULL,
                [ProviderKey] nvarchar(128) NOT NULL,
                [ProviderDisplayName] nvarchar(max) NULL,
                [UserId] uniqueidentifier NOT NULL,
                CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
                CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId]
                    FOREIGN KEY ([UserId]) REFERENCES [identity].[AspNetUsers] ([Id]) ON DELETE CASCADE
            );

            CREATE TABLE [identity].[AspNetUserRoles] (
                [UserId] uniqueidentifier NOT NULL,
                [RoleId] uniqueidentifier NOT NULL,
                CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
                CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId]
                    FOREIGN KEY ([RoleId]) REFERENCES [identity].[AspNetRoles] ([Id]) ON DELETE CASCADE,
                CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId]
                    FOREIGN KEY ([UserId]) REFERENCES [identity].[AspNetUsers] ([Id]) ON DELETE CASCADE
            );

            CREATE TABLE [identity].[AspNetUserTokens] (
                [UserId] uniqueidentifier NOT NULL,
                [LoginProvider] nvarchar(128) NOT NULL,
                [Name] nvarchar(128) NOT NULL,
                [Value] nvarchar(max) NULL,
                CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
                CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId]
                    FOREIGN KEY ([UserId]) REFERENCES [identity].[AspNetUsers] ([Id]) ON DELETE CASCADE
            );

            CREATE INDEX [IX_AspNetRoleClaims_RoleId]
                ON [identity].[AspNetRoleClaims] ([RoleId]);

            CREATE UNIQUE INDEX [RoleNameIndex]
                ON [identity].[AspNetRoles] ([NormalizedName])
                WHERE [NormalizedName] IS NOT NULL;

            CREATE INDEX [IX_AspNetUserClaims_UserId]
                ON [identity].[AspNetUserClaims] ([UserId]);

            CREATE INDEX [IX_AspNetUserLogins_UserId]
                ON [identity].[AspNetUserLogins] ([UserId]);

            CREATE INDEX [IX_AspNetUserRoles_RoleId]
                ON [identity].[AspNetUserRoles] ([RoleId]);

            CREATE INDEX [EmailIndex]
                ON [identity].[AspNetUsers] ([NormalizedEmail]);

            CREATE UNIQUE INDEX [UserNameIndex]
                ON [identity].[AspNetUsers] ([NormalizedUserName])
                WHERE [NormalizedUserName] IS NOT NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE IF EXISTS [identity].[AspNetUserTokens];
            DROP TABLE IF EXISTS [identity].[AspNetUserRoles];
            DROP TABLE IF EXISTS [identity].[AspNetUserLogins];
            DROP TABLE IF EXISTS [identity].[AspNetUserClaims];
            DROP TABLE IF EXISTS [identity].[AspNetRoleClaims];
            DROP TABLE IF EXISTS [identity].[AspNetUsers];
            DROP TABLE IF EXISTS [identity].[AspNetRoles];
            """);
    }
}
