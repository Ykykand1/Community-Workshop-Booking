using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Community_Workshop_Booking.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixUserDatatype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Workshop",
                type: "nvarchar(70)",
                maxLength: 70,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(70)",
                oldMaxLength: 70);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Workshop",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Registration",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_CategoryId",
                table: "Workshop",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_OrganizerId",
                table: "Workshop",
                column: "OrganizerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_VenueId",
                table: "Workshop",
                column: "VenueId");

            migrationBuilder.CreateIndex(
                name: "IX_Registration_UserId",
                table: "Registration",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registration_AspNetUsers_UserId",
                table: "Registration",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Category_CategoryId",
                table: "Workshop",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Registration_OrganizerId",
                table: "Workshop",
                column: "OrganizerId",
                principalTable: "Registration",
                principalColumn: "RegistrationId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Venue_VenueId",
                table: "Workshop",
                column: "VenueId",
                principalTable: "Venue",
                principalColumn: "VenueId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registration_AspNetUsers_UserId",
                table: "Registration");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Category_CategoryId",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Registration_OrganizerId",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Venue_VenueId",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Workshop_CategoryId",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Workshop_OrganizerId",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Workshop_VenueId",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Registration_UserId",
                table: "Registration");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Workshop",
                type: "nvarchar(70)",
                maxLength: 70,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(70)",
                oldMaxLength: 70,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Workshop",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Registration",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
