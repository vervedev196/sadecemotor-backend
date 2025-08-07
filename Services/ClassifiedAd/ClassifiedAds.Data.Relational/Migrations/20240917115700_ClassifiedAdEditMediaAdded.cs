using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassifiedAds.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class ClassifiedAdEditMediaAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_edit_medias_classified_ad_edit_id",
                table: "classified_ad_edit_medias",
                column: "classified_ad_edit_id");

            migrationBuilder.AddForeignKey(
                name: "FK_classified_ad_edit_medias_classified_ad_edits_classified_ad~",
                table: "classified_ad_edit_medias",
                column: "classified_ad_edit_id",
                principalTable: "classified_ad_edits",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_classified_ad_edit_medias_classified_ad_edits_classified_ad~",
                table: "classified_ad_edit_medias");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_edit_medias_classified_ad_edit_id",
                table: "classified_ad_edit_medias");
        }
    }
}
