using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace News.Infrastructure.Configuration.Migrations
{
    /// <inheritdoc />
    public partial class SyncNewsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModifiedOnUtc",
                schema: "news",
                table: "Articles",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ScheduledForUtc",
                schema: "news",
                table: "Articles",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModifiedOnUtc",
                schema: "news",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "ScheduledForUtc",
                schema: "news",
                table: "Articles");
        }
    }
}
