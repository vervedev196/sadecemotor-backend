using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Content.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class IYSPermissionAddition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmailTransactionId",
                table: "newsletter",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IYSPermission",
                table: "newsletter",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSent",
                table: "newsletter",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastCheckedUtc",
                table: "newsletter",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailTransactionId",
                table: "newsletter");

            migrationBuilder.DropColumn(
                name: "IYSPermission",
                table: "newsletter");

            migrationBuilder.DropColumn(
                name: "IsSent",
                table: "newsletter");

            migrationBuilder.DropColumn(
                name: "LastCheckedUtc",
                table: "newsletter");
        }
    }
}
