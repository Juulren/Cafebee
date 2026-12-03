using Cafebee.Api.Data.Seed;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cafebee.Api.Data.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class AddStockPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Stock",
                table: "MenuItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Starting stock for items that already exist (issue #19).
            InitialStock.Apply(migrationBuilder);

            migrationBuilder.AddCheckConstraint(
                name: "CK_MenuItem_Stock",
                table: "MenuItems",
                sql: "\"Stock\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_MenuItem_Stock",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "Stock",
                table: "MenuItems");
        }
    }
}
