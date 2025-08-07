using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassifiedAds.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class AddedIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_metadata_forms_category_id",
                table: "metadata_forms");

            migrationBuilder.DropIndex(
                name: "IX_conversations_classified_ad_id",
                table: "conversations");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_medias_classified_ad_id",
                table: "classified_ad_medias");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_edits_classified_ad_id",
                table: "classified_ad_edits");

            migrationBuilder.RenameColumn(
                name: "DeletedUtc",
                table: "classified_ad_medias",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "classified_ad_medias",
                newName: "deleted_by");

            migrationBuilder.RenameColumn(
                name: "DeletedUtc",
                table: "classified_ad_edit_medias",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "classified_ad_edit_medias",
                newName: "deleted_by");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_forms_category_id_deleted_at",
                table: "metadata_forms",
                columns: new[] { "category_id", "deleted_at" },
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_menus_menu_position",
                table: "menus",
                column: "menu_position");

            migrationBuilder.CreateIndex(
                name: "IX_favorite_classified_ad_lists_account_id",
                table: "favorite_classified_ad_lists",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_classified_ad_id_classified_ad_account_id_fro~",
                table: "conversations",
                columns: new[] { "classified_ad_id", "classified_ad_account_id", "from_id" });

            migrationBuilder.CreateIndex(
                name: "IX_classified_ads_classified_ad_number",
                table: "classified_ads",
                column: "classified_ad_number");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ads_customer_id",
                table: "classified_ads",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_medias_classified_ad_id_deleted_at",
                table: "classified_ad_medias",
                columns: new[] { "classified_ad_id", "deleted_at" },
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_edits_classified_ad_id_status_type",
                table: "classified_ad_edits",
                columns: new[] { "classified_ad_id", "status_type" });

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_edits_deleted_at",
                table: "classified_ad_edits",
                column: "deleted_at",
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_edits_status_type",
                table: "classified_ad_edits",
                column: "status_type");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_edit_medias_classified_ad_media_id",
                table: "classified_ad_edit_medias",
                column: "classified_ad_media_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_edit_medias_deleted_at",
                table: "classified_ad_edit_medias",
                column: "deleted_at",
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_categories_category_type",
                table: "categories",
                column: "category_type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_metadata_forms_category_id_deleted_at",
                table: "metadata_forms");

            migrationBuilder.DropIndex(
                name: "IX_menus_menu_position",
                table: "menus");

            migrationBuilder.DropIndex(
                name: "IX_favorite_classified_ad_lists_account_id",
                table: "favorite_classified_ad_lists");

            migrationBuilder.DropIndex(
                name: "IX_conversations_classified_ad_id_classified_ad_account_id_fro~",
                table: "conversations");

            migrationBuilder.DropIndex(
                name: "IX_classified_ads_classified_ad_number",
                table: "classified_ads");

            migrationBuilder.DropIndex(
                name: "IX_classified_ads_customer_id",
                table: "classified_ads");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_medias_classified_ad_id_deleted_at",
                table: "classified_ad_medias");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_edits_classified_ad_id_status_type",
                table: "classified_ad_edits");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_edits_deleted_at",
                table: "classified_ad_edits");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_edits_status_type",
                table: "classified_ad_edits");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_edit_medias_classified_ad_media_id",
                table: "classified_ad_edit_medias");

            migrationBuilder.DropIndex(
                name: "IX_classified_ad_edit_medias_deleted_at",
                table: "classified_ad_edit_medias");

            migrationBuilder.DropIndex(
                name: "IX_categories_category_type",
                table: "categories");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "classified_ad_medias",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "classified_ad_medias",
                newName: "DeletedUtc");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "classified_ad_edit_medias",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "classified_ad_edit_medias",
                newName: "DeletedUtc");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_forms_category_id",
                table: "metadata_forms",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_classified_ad_id",
                table: "conversations",
                column: "classified_ad_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_medias_classified_ad_id",
                table: "classified_ad_medias",
                column: "classified_ad_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_edits_classified_ad_id",
                table: "classified_ad_edits",
                column: "classified_ad_id");
        }
    }
}
