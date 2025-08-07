using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Content.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class ContactFormTypeAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "form_type",
                table: "contact_form",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "form_type",
                table: "contact_form");
        }
    }
}
