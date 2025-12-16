using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoundStudioApi.Migrations
{
    /// <inheritdoc />
    public partial class LowercaseTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Services_ServiceId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Studios_StudioId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_CustomerId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_ManagerId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_ProducerId",
                table: "Bookings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Studios",
                table: "Studios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Services",
                table: "Services");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Bookings",
                table: "Bookings");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "Studios",
                newName: "studios");

            migrationBuilder.RenameTable(
                name: "Services",
                newName: "services");

            migrationBuilder.RenameTable(
                name: "Bookings",
                newName: "bookings");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "users",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "users",
                newName: "passwordhash");

            migrationBuilder.RenameColumn(
                name: "Fullname",
                table: "users",
                newName: "fullname");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "users",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "studios",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "studios",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "studios",
                newName: "address");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "studios",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "services",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "services",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Duration",
                table: "services",
                newName: "duration");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "services",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "services",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "bookings",
                newName: "updatedat");

            migrationBuilder.RenameColumn(
                name: "StudioId",
                table: "bookings",
                newName: "studioid");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "bookings",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "ServiceId",
                table: "bookings",
                newName: "serviceid");

            migrationBuilder.RenameColumn(
                name: "ScheduledAt",
                table: "bookings",
                newName: "scheduledat");

            migrationBuilder.RenameColumn(
                name: "ProducerId",
                table: "bookings",
                newName: "producerid");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "bookings",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "ManagerId",
                table: "bookings",
                newName: "managerid");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "bookings",
                newName: "customerid");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "bookings",
                newName: "createdat");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "bookings",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_StudioId",
                table: "bookings",
                newName: "ix_bookings_studioid");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_ServiceId",
                table: "bookings",
                newName: "ix_bookings_serviceid");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_ProducerId",
                table: "bookings",
                newName: "ix_bookings_producerid");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_ManagerId",
                table: "bookings",
                newName: "ix_bookings_managerid");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_CustomerId",
                table: "bookings",
                newName: "ix_bookings_customerid");

            migrationBuilder.AddPrimaryKey(
                name: "pk_users",
                table: "users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_studios",
                table: "studios",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_services",
                table: "services",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_bookings",
                table: "bookings",
                column: "id");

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

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_users_customerid",
                table: "bookings",
                column: "customerid",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_users_managerid",
                table: "bookings",
                column: "managerid",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_users_producerid",
                table: "bookings",
                column: "producerid",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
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

            migrationBuilder.DropForeignKey(
                name: "fk_bookings_users_customerid",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_bookings_users_managerid",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_bookings_users_producerid",
                table: "bookings");

            migrationBuilder.DropPrimaryKey(
                name: "pk_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "pk_studios",
                table: "studios");

            migrationBuilder.DropPrimaryKey(
                name: "pk_services",
                table: "services");

            migrationBuilder.DropPrimaryKey(
                name: "pk_bookings",
                table: "bookings");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "studios",
                newName: "Studios");

            migrationBuilder.RenameTable(
                name: "services",
                newName: "Services");

            migrationBuilder.RenameTable(
                name: "bookings",
                newName: "Bookings");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "Users",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "passwordhash",
                table: "Users",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "fullname",
                table: "Users",
                newName: "Fullname");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Users",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "Studios",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Studios",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "address",
                table: "Studios",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Studios",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "Services",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Services",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "duration",
                table: "Services",
                newName: "Duration");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Services",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Services",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updatedat",
                table: "Bookings",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "studioid",
                table: "Bookings",
                newName: "StudioId");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Bookings",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "serviceid",
                table: "Bookings",
                newName: "ServiceId");

            migrationBuilder.RenameColumn(
                name: "scheduledat",
                table: "Bookings",
                newName: "ScheduledAt");

            migrationBuilder.RenameColumn(
                name: "producerid",
                table: "Bookings",
                newName: "ProducerId");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "Bookings",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "managerid",
                table: "Bookings",
                newName: "ManagerId");

            migrationBuilder.RenameColumn(
                name: "customerid",
                table: "Bookings",
                newName: "CustomerId");

            migrationBuilder.RenameColumn(
                name: "createdat",
                table: "Bookings",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Bookings",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_studioid",
                table: "Bookings",
                newName: "IX_Bookings_StudioId");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_serviceid",
                table: "Bookings",
                newName: "IX_Bookings_ServiceId");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_producerid",
                table: "Bookings",
                newName: "IX_Bookings_ProducerId");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_managerid",
                table: "Bookings",
                newName: "IX_Bookings_ManagerId");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_customerid",
                table: "Bookings",
                newName: "IX_Bookings_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Studios",
                table: "Studios",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Services",
                table: "Services",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Bookings",
                table: "Bookings",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Services_ServiceId",
                table: "Bookings",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Studios_StudioId",
                table: "Bookings",
                column: "StudioId",
                principalTable: "Studios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_CustomerId",
                table: "Bookings",
                column: "CustomerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_ManagerId",
                table: "Bookings",
                column: "ManagerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_ProducerId",
                table: "Bookings",
                column: "ProducerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
