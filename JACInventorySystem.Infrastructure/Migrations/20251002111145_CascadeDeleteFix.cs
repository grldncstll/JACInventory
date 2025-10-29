using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JACInventorySystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CascadeDeleteFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransactionItems_Products_ProductInventoryId",
                table: "TransactionItems");

            migrationBuilder.AddForeignKey(
                name: "FK_TransactionItems_Products_ProductInventoryId",
                table: "TransactionItems",
                column: "ProductInventoryId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransactionItems_Products_ProductInventoryId",
                table: "TransactionItems");

            migrationBuilder.AddForeignKey(
                name: "FK_TransactionItems_Products_ProductInventoryId",
                table: "TransactionItems",
                column: "ProductInventoryId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
