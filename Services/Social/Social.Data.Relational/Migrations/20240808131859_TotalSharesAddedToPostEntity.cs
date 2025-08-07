using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Data.Relational.Data.Migrations
{
    /// <inheritdoc />
    public partial class TotalSharesAddedToPostEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "total_shares",
                table: "posts",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "total_shares",
                table: "posts");
        }
    }
}
