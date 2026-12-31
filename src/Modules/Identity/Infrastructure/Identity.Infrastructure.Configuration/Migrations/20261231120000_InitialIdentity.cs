using Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Identity.Infrastructure.Configuration.Migrations;

[DbContext(typeof(IdentityDbContext))]
[Migration("20261231120000_InitialIdentity")]
public sealed class InitialIdentity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "identity");

        migrationBuilder.CreateTable(
            name: "Users",
            schema: "identity",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DisplayName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                NormalizedEmail = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                SecurityStamp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                IsAdministrator = table.Column<bool>(type: "bit", nullable: false),
                CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", user => user.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Users_NormalizedEmail",
            schema: "identity",
            table: "Users",
            column: "NormalizedEmail",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Users", schema: "identity");
    }
}
