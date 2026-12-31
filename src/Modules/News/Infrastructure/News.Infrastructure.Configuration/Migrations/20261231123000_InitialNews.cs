using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using News.Infrastructure.Persistence;

namespace News.Infrastructure.Configuration.Migrations;

[DbContext(typeof(NewsDbContext))]
[Migration("20261231123000_InitialNews")]
public sealed class InitialNews : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "news");

        migrationBuilder.CreateTable(
            name: "Articles",
            schema: "news",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(240)", maxLength: 240, nullable: false),
                Slug = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                Summary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FeaturedImagePath = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                MetaTitle = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                MetaDescription = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                ScheduledForUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                PublishedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Articles", article => article.Id));

        migrationBuilder.CreateTable(
            name: "ArticleTags",
            schema: "news",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NewsArticleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TagId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ArticleTags", tag => tag.Id);
                table.ForeignKey(
                    name: "FK_ArticleTags_Articles_NewsArticleId",
                    column: tag => tag.NewsArticleId,
                    principalSchema: "news",
                    principalTable: "Articles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(name: "IX_Articles_Slug", schema: "news", table: "Articles", column: "Slug", unique: true);
        migrationBuilder.CreateIndex(name: "IX_Articles_Status_PublishedOnUtc", schema: "news", table: "Articles", columns: new[] { "Status", "PublishedOnUtc" });
        migrationBuilder.CreateIndex(name: "IX_Articles_AuthorId", schema: "news", table: "Articles", column: "AuthorId");
        migrationBuilder.CreateIndex(name: "IX_Articles_CategoryId", schema: "news", table: "Articles", column: "CategoryId");
        migrationBuilder.CreateIndex(name: "IX_ArticleTags_NewsArticleId_TagId", schema: "news", table: "ArticleTags", columns: new[] { "NewsArticleId", "TagId" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_ArticleTags_TagId", schema: "news", table: "ArticleTags", column: "TagId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ArticleTags", schema: "news");
        migrationBuilder.DropTable(name: "Articles", schema: "news");
    }
}
