using Cafebee.Api.Data.Seed;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cafebee.Api.Data.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class AddMoreMenuItemsPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Adds the new menu items to databases that already have a menu (issue #18).
            MenuAdditions.Insert(migrationBuilder);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            MenuAdditions.Remove(migrationBuilder);
        }
    }
}
