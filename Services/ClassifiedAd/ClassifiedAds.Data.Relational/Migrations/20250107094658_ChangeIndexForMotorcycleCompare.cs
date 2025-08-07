using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassifiedAds.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class ChangeIndexForMotorcycleCompare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_motorcycle_comparisons_motorcycle_one_id",
                table: "motorcycle_comparisons");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_comparisons_motorcycle_one_id_motorcycle_two_id",
                table: "motorcycle_comparisons",
                columns: new[] { "motorcycle_one_id", "motorcycle_two_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_motorcycle_comparisons_motorcycle_one_id_motorcycle_two_id",
                table: "motorcycle_comparisons");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_comparisons_motorcycle_one_id",
                table: "motorcycle_comparisons",
                column: "motorcycle_one_id");
        }
    }
}
