using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Taxonomy.Infrastructure.Persistence;

namespace Taxonomy.Infrastructure.Configuration.Migrations;

[DbContext(typeof(TaxonomyDbContext))]
[Migration("20261231123000_InitialTaxonomy")]
public sealed class InitialTaxonomy : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "taxonomy");

        migrationBuilder.CreateTable(
            name: "Categories",
            schema: "taxonomy",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Slug = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                ParentCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Categories", category => category.Id));

        migrationBuilder.CreateTable(
            name: "Tags",
            schema: "taxonomy",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Slug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Tags", tag => tag.Id));

        migrationBuilder.CreateIndex(name: "IX_Categories_Slug", schema: "taxonomy", table: "Categories", column: "Slug", unique: true);
        migrationBuilder.CreateIndex(name: "IX_Categories_ParentCategoryId", schema: "taxonomy", table: "Categories", column: "ParentCategoryId");
        migrationBuilder.CreateIndex(name: "IX_Tags_Slug", schema: "taxonomy", table: "Tags", column: "Slug", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Categories", schema: "taxonomy");
        migrationBuilder.DropTable(name: "Tags", schema: "taxonomy");
    }
}
