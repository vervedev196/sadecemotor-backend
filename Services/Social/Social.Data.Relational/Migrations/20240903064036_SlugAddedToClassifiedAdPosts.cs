using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Data.Relational.Data.Migrations
{
    /// <inheritdoc />
    public partial class SlugAddedToClassifiedAdPosts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "classified_ad_posts",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slug",
                table: "classified_ad_posts");
        }
    }
}
