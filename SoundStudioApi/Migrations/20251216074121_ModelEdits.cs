using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoundStudioApi.Migrations
{
    /// <inheritdoc />
    public partial class ModelEdits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "duration",
                table: "services");

            migrationBuilder.AddColumn<bool>(
                name: "ishourly",
                table: "services",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "duration",
                table: "bookings",
                type: "interval",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ishourly",
                table: "services");

            migrationBuilder.DropColumn(
                name: "duration",
                table: "bookings");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "duration",
                table: "services",
                type: "interval",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }
    }
}
