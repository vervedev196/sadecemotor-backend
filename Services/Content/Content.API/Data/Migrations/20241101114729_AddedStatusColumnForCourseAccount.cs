using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Content.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedStatusColumnForCourseAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "course_accounts",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                table: "course_accounts");
        }
    }
}
