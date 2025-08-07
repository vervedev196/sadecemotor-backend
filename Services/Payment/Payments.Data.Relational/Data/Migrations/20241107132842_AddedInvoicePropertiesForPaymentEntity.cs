using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payments.Data.Relational.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedInvoicePropertiesForPaymentEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ResultDescription",
                table: "payments",
                newName: "result_description");

            migrationBuilder.RenameColumn(
                name: "ResultCode",
                table: "payments",
                newName: "result_code");

            migrationBuilder.RenameColumn(
                name: "ReceiptId",
                table: "payments",
                newName: "receipt_id");

            migrationBuilder.AddColumn<string>(
                name: "invoice_id",
                table: "payments",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "invoice_number",
                table: "payments",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "invoice_xml",
                table: "payments",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invoice_id",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "invoice_number",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "invoice_xml",
                table: "payments");

            migrationBuilder.RenameColumn(
                name: "result_description",
                table: "payments",
                newName: "ResultDescription");

            migrationBuilder.RenameColumn(
                name: "result_code",
                table: "payments",
                newName: "ResultCode");

            migrationBuilder.RenameColumn(
                name: "receipt_id",
                table: "payments",
                newName: "ReceiptId");
        }
    }
}
