using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entities.Migrations
{
    /// <inheritdoc />
    public partial class ConcurrencyControl_Payments_Orders_Variants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Category_name",
                table: "Category");

            migrationBuilder.AddColumn<byte[]>(
                name: "rowVersion",
                table: "ProductVariant",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "rowVersion",
                table: "Payment",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "rowVersion",
                table: "Order",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Category_name",
                table: "Category",
                column: "name",
                unique: true,
                filter: "[isDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Category_name",
                table: "Category");

            migrationBuilder.DropColumn(
                name: "rowVersion",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "rowVersion",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "rowVersion",
                table: "Order");

            migrationBuilder.CreateIndex(
                name: "IX_Category_name",
                table: "Category",
                column: "name");
        }
    }
}
