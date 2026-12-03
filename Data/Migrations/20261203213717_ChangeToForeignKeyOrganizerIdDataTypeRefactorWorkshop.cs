using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Community_Workshop_Booking.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeToForeignKeyOrganizerIdDataTypeRefactorWorkshop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Registration_OrganizerId",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Workshop_OrganizerId",
                table: "Workshop");

            migrationBuilder.AlterColumn<string>(
                name: "OrganizerId",
                table: "Workshop",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_OrganizerId",
                table: "Workshop",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_Registration_WorkshopId",
                table: "Registration",
                column: "WorkshopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registration_Workshop_WorkshopId",
                table: "Registration",
                column: "WorkshopId",
                principalTable: "Workshop",
                principalColumn: "WorkshopId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_AspNetUsers_OrganizerId",
                table: "Workshop",
                column: "OrganizerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registration_Workshop_WorkshopId",
                table: "Registration");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_AspNetUsers_OrganizerId",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Workshop_OrganizerId",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Registration_WorkshopId",
                table: "Registration");

            migrationBuilder.AlterColumn<int>(
                name: "OrganizerId",
                table: "Workshop",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_OrganizerId",
                table: "Workshop",
                column: "OrganizerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Registration_OrganizerId",
                table: "Workshop",
                column: "OrganizerId",
                principalTable: "Registration",
                principalColumn: "RegistrationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
