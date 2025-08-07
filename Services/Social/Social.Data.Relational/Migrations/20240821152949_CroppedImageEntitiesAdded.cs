using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Data.Relational.Data.Migrations
{
    /// <inheritdoc />
    public partial class CroppedImageEntitiesAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CroppedImageUrl",
                table: "events",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CroppedCoverImageUrl",
                table: "communities",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CroppedLogoUrl",
                table: "communities",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CroppedImageUrl",
                table: "events");

            migrationBuilder.DropColumn(
                name: "CroppedCoverImageUrl",
                table: "communities");

            migrationBuilder.DropColumn(
                name: "CroppedLogoUrl",
                table: "communities");
        }
    }
}
