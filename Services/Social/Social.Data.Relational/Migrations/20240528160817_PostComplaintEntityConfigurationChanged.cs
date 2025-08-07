using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class PostComplaintEntityConfigurationChanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PostComplaints_posts_PostId",
                table: "PostComplaints");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PostComplaints",
                table: "PostComplaints");

            migrationBuilder.RenameTable(
                name: "PostComplaints",
                newName: "post_complaints");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "post_complaints",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Reason",
                table: "post_complaints",
                newName: "reason");

            migrationBuilder.RenameColumn(
                name: "PostId",
                table: "post_complaints",
                newName: "post_id");

            migrationBuilder.RenameColumn(
                name: "ModifiedUtc",
                table: "post_complaints",
                newName: "modified_at");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "post_complaints",
                newName: "modified_by");

            migrationBuilder.RenameColumn(
                name: "DeletedUtc",
                table: "post_complaints",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "post_complaints",
                newName: "deleted_by");

            migrationBuilder.RenameColumn(
                name: "CreatedUtc",
                table: "post_complaints",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "post_complaints",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "AccountId",
                table: "post_complaints",
                newName: "account_id");

            migrationBuilder.RenameColumn(
                name: "PostComplaintId",
                table: "post_complaints",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_PostComplaints_PostId",
                table: "post_complaints",
                newName: "IX_post_complaints_post_id");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "post_complaints",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddPrimaryKey(
                name: "PK_post_complaints",
                table: "post_complaints",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_post_complaints_posts_post_id",
                table: "post_complaints",
                column: "post_id",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_post_complaints_posts_post_id",
                table: "post_complaints");

            migrationBuilder.DropPrimaryKey(
                name: "PK_post_complaints",
                table: "post_complaints");

            migrationBuilder.RenameTable(
                name: "post_complaints",
                newName: "PostComplaints");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "PostComplaints",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "reason",
                table: "PostComplaints",
                newName: "Reason");

            migrationBuilder.RenameColumn(
                name: "post_id",
                table: "PostComplaints",
                newName: "PostId");

            migrationBuilder.RenameColumn(
                name: "modified_by",
                table: "PostComplaints",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "modified_at",
                table: "PostComplaints",
                newName: "ModifiedUtc");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "PostComplaints",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "PostComplaints",
                newName: "DeletedUtc");

            migrationBuilder.RenameColumn(
                name: "created_by",
                table: "PostComplaints",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "PostComplaints",
                newName: "CreatedUtc");

            migrationBuilder.RenameColumn(
                name: "account_id",
                table: "PostComplaints",
                newName: "AccountId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "PostComplaints",
                newName: "PostComplaintId");

            migrationBuilder.RenameIndex(
                name: "IX_post_complaints_post_id",
                table: "PostComplaints",
                newName: "IX_PostComplaints_PostId");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "PostComplaints",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PostComplaints",
                table: "PostComplaints",
                column: "PostComplaintId");

            migrationBuilder.AddForeignKey(
                name: "FK_PostComplaints_posts_PostId",
                table: "PostComplaints",
                column: "PostId",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
