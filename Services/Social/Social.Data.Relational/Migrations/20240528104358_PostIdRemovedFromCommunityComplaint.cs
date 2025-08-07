using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class PostIdRemovedFromCommunityComplaint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_community_complaints_posts_post_id",
                table: "community_complaints");

            migrationBuilder.DropIndex(
                name: "IX_community_complaints_post_id",
                table: "community_complaints");

            migrationBuilder.DropColumn(
                name: "post_id",
                table: "community_complaints");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "post_id",
                table: "community_complaints",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_community_complaints_post_id",
                table: "community_complaints",
                column: "post_id");

            migrationBuilder.AddForeignKey(
                name: "FK_community_complaints_posts_post_id",
                table: "community_complaints",
                column: "post_id",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
