using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassifiedAds.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class AddedLastDateOfClassifeidAds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastClassifiedAdDate",
                table: "vehicle_types",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastClassifiedAdDate",
                table: "towns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastClassifiedAdDate",
                table: "cities",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastClassifiedAdDate",
                table: "categories",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastClassifiedAdDate",
                table: "brands",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastClassifiedAdDate",
                table: "brand_models",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_motorcycles_soft_delete",
                table: "motorcycles",
                columns: new[] { "deleted_by", "deleted_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_motorcycles_soft_delete",
                table: "motorcycles");

            migrationBuilder.DropColumn(
                name: "LastClassifiedAdDate",
                table: "vehicle_types");

            migrationBuilder.DropColumn(
                name: "LastClassifiedAdDate",
                table: "towns");

            migrationBuilder.DropColumn(
                name: "LastClassifiedAdDate",
                table: "cities");

            migrationBuilder.DropColumn(
                name: "LastClassifiedAdDate",
                table: "categories");

            migrationBuilder.DropColumn(
                name: "LastClassifiedAdDate",
                table: "brands");

            migrationBuilder.DropColumn(
                name: "LastClassifiedAdDate",
                table: "brand_models");

            }
    }
}
