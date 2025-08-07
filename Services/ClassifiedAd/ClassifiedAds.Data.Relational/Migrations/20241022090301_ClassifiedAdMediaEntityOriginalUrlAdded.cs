using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassifiedAds.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class ClassifiedAdMediaEntityOriginalUrlAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "original_url",
                table: "classified_ad_medias",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "original_url",
                table: "classified_ad_edit_medias",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "original_url",
                table: "classified_ad_medias");

            migrationBuilder.DropColumn(
                name: "original_url",
                table: "classified_ad_edit_medias");
        }
    }
}
