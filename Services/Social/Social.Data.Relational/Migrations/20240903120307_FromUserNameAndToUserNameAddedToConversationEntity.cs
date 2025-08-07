using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Data.Relational.Data.Migrations
{
    /// <inheritdoc />
    public partial class FromUserNameAndToUserNameAddedToConversationEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "from_user_name",
                table: "conversations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "to_user_name",
                table: "conversations",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "from_user_name",
                table: "conversations");

            migrationBuilder.DropColumn(
                name: "to_user_name",
                table: "conversations");
        }
    }
}
