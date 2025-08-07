using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payments.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class AytemizPaymentTableChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "callback_request",
                table: "aytemiz_payments",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "expire_date",
                table: "aytemiz_payments",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "callback_request",
                table: "aytemiz_payments");

            migrationBuilder.DropColumn(
                name: "expire_date",
                table: "aytemiz_payments");
        }
    }
}
