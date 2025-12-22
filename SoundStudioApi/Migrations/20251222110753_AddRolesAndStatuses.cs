using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SoundStudioApi.Migrations
{
    /// <inheritdoc />
    public partial class AddRolesAndStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                table: "bookings");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "users",
                newName: "roleid");

            migrationBuilder.AddColumn<int>(
                name: "bookingstatusid",
                table: "bookings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "bookingstatuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bookingstatuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_users_roleid",
                table: "users",
                column: "roleid");

            migrationBuilder.CreateIndex(
                name: "ix_bookings_bookingstatusid",
                table: "bookings",
                column: "bookingstatusid");

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_bookingstatuses_bookingstatusid",
                table: "bookings",
                column: "bookingstatusid",
                principalTable: "bookingstatuses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_users_roles_roleid",
                table: "users",
                column: "roleid",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bookings_bookingstatuses_bookingstatusid",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_users_roles_roleid",
                table: "users");

            migrationBuilder.DropTable(
                name: "bookingstatuses");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropIndex(
                name: "ix_users_roleid",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_bookings_bookingstatusid",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "bookingstatusid",
                table: "bookings");

            migrationBuilder.RenameColumn(
                name: "roleid",
                table: "users",
                newName: "role");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "bookings",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
