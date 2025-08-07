using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Data.Relational.Data.Migrations
{
    /// <inheritdoc />
    public partial class LastActivityUtcAddedToConversation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToLastDeletedUtc",
                table: "conversations",
                newName: "to_last_deleted_utc");

            migrationBuilder.RenameColumn(
                name: "FromLastDeletedUtc",
                table: "conversations",
                newName: "from_last_deleted_utc");

            migrationBuilder.AddColumn<Guid>(
                name: "closed_by",
                table: "conversations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "closed_utc",
                table: "conversations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_activity_utc",
                table: "conversations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_conversation_messages_conversation_id",
                table: "conversation_messages",
                column: "conversation_id");

            migrationBuilder.AddForeignKey(
                name: "FK_conversation_messages_conversations_conversation_id",
                table: "conversation_messages",
                column: "conversation_id",
                principalTable: "conversations",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_conversation_messages_conversations_conversation_id",
                table: "conversation_messages");

            migrationBuilder.DropIndex(
                name: "IX_conversation_messages_conversation_id",
                table: "conversation_messages");

            migrationBuilder.DropColumn(
                name: "closed_by",
                table: "conversations");

            migrationBuilder.DropColumn(
                name: "closed_utc",
                table: "conversations");

            migrationBuilder.DropColumn(
                name: "last_activity_utc",
                table: "conversations");

            migrationBuilder.RenameColumn(
                name: "to_last_deleted_utc",
                table: "conversations",
                newName: "ToLastDeletedUtc");

            migrationBuilder.RenameColumn(
                name: "from_last_deleted_utc",
                table: "conversations",
                newName: "FromLastDeletedUtc");
        }
    }
}
