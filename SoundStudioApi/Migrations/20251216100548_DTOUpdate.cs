using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoundStudioApi.Migrations
{
    /// <inheritdoc />
    public partial class DTOUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bookings_services_serviceid",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_bookings_studios_studioid",
                table: "bookings");

            migrationBuilder.DropIndex(
                name: "ix_bookings_studioid",
                table: "bookings");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_producerid",
                table: "bookings",
                newName: "idx_booking_producer");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_customerid",
                table: "bookings",
                newName: "idx_booking_customer");

            migrationBuilder.CreateIndex(
                name: "idx_booking_studio_scheduled",
                table: "bookings",
                columns: new[] { "studioid", "scheduledat" });

            migrationBuilder.CreateIndex(
                name: "idx_booking_studio_time",
                table: "bookings",
                columns: new[] { "studioid", "scheduledat", "duration" });

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_services_serviceid",
                table: "bookings",
                column: "serviceid",
                principalTable: "services",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_studios_studioid",
                table: "bookings",
                column: "studioid",
                principalTable: "studios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bookings_services_serviceid",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_bookings_studios_studioid",
                table: "bookings");

            migrationBuilder.DropIndex(
                name: "idx_booking_studio_scheduled",
                table: "bookings");

            migrationBuilder.DropIndex(
                name: "idx_booking_studio_time",
                table: "bookings");

            migrationBuilder.RenameIndex(
                name: "idx_booking_producer",
                table: "bookings",
                newName: "ix_bookings_producerid");

            migrationBuilder.RenameIndex(
                name: "idx_booking_customer",
                table: "bookings",
                newName: "ix_bookings_customerid");

            migrationBuilder.CreateIndex(
                name: "ix_bookings_studioid",
                table: "bookings",
                column: "studioid");

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_services_serviceid",
                table: "bookings",
                column: "serviceid",
                principalTable: "services",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_studios_studioid",
                table: "bookings",
                column: "studioid",
                principalTable: "studios",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
