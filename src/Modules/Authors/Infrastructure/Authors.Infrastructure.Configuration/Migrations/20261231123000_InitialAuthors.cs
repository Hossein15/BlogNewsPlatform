using Authors.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Authors.Infrastructure.Configuration.Migrations;

[DbContext(typeof(AuthorsDbContext))]
[Migration("20261231123000_InitialAuthors")]
public sealed class InitialAuthors : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "authors");
        migrationBuilder.CreateTable(
            name: "Authors",
            schema: "authors",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DisplayName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Slug = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                Biography = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                AvatarUrl = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Authors", author => author.Id));

        migrationBuilder.CreateIndex(name: "IX_Authors_Slug", schema: "authors", table: "Authors", column: "Slug", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "Authors", schema: "authors");
}
