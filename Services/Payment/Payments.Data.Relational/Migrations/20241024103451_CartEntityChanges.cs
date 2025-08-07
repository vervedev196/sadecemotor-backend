using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payments.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class CartEntityChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "cart_module_type",
                table: "carts",
                newName: "transaction_type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "transaction_type",
                table: "carts",
                newName: "cart_module_type");
        }
    }
}
