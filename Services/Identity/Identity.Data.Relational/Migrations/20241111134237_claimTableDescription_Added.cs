using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class claimTableDescription_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "claims",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "description",
                table: "claims");
        }
    }
}
