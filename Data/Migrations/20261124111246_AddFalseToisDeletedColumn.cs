using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Community_Workshop_Booking.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFalseToisDeletedColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isDeleted",
                table: "Venue",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isDeleted",
                table: "Registration",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isDeleted",
                table: "Category",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isDeleted",
                table: "Venue");

            migrationBuilder.DropColumn(
                name: "isDeleted",
                table: "Registration");

            migrationBuilder.DropColumn(
                name: "isDeleted",
                table: "Category");
        }
    }
}
