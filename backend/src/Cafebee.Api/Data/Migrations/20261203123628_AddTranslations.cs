using Cafebee.Api.Data.Seed;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cafebee.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTranslations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Translations",
                table: "MenuItems",
                type: "TEXT",
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.AddColumn<string>(
                name: "Translations",
                table: "Categories",
                type: "TEXT",
                nullable: false,
                defaultValue: "{}");

            // Spanish, Portuguese and French for the existing menu (issue #25).
            MenuTranslations.Apply(migrationBuilder);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Translations",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "Translations",
                table: "Categories");
        }
    }
}
