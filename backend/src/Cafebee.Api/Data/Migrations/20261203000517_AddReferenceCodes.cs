using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cafebee.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReferenceCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Reservations",
                type: "TEXT",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TrackingCode",
                table: "Orders",
                type: "TEXT",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            // Give rows created before this migration a random code, so the unique indexes can be built.
            migrationBuilder.Sql("UPDATE Reservations SET Code = upper(hex(randomblob(4))) WHERE Code = '';");
            migrationBuilder.Sql("UPDATE Orders SET TrackingCode = upper(hex(randomblob(4))) WHERE TrackingCode = '';");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Code",
                table: "Reservations",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TrackingCode",
                table: "Orders",
                column: "TrackingCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reservations_Code",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Orders_TrackingCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "TrackingCode",
                table: "Orders");
        }
    }
}
