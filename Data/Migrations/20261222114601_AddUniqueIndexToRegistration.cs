using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Community_Workshop_Booking.Data.Migrations;

/// <inheritdoc />
public partial class _20261222114601_AddUniqueIndexToRegistration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Registration_UserId",
            table: "Registration");

        migrationBuilder.CreateIndex(
            name: "IX_Registration_UserId_WorkshopId",
            table: "Registration",
            columns: new[] { "UserId", "WorkshopId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Registration_UserId_WorkshopId",
            table: "Registration");

        migrationBuilder.CreateIndex(
            name: "IX_Registration_UserId",
            table: "Registration",
            column: "UserId");
    }
}
