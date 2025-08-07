using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Content.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class CourseTypeUrlAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "url",
                table: "courses",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "url",
                table: "courses");
        }
    }
}
