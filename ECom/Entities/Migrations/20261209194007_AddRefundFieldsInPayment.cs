using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entities.Migrations
{
    /// <inheritdoc />
    public partial class AddRefundFieldsInPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payment_orderID",
                table: "Payment");

            migrationBuilder.AddColumn<Guid>(
                name: "authorizedBy",
                table: "Payment",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "isRefundAuthorized",
                table: "Payment",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isRefundRequested",
                table: "Payment",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Shipment_trackingNo",
                table: "Shipment",
                column: "trackingNo",
                unique: true,
                filter: "[trackingNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_authorizedBy",
                table: "Payment",
                column: "authorizedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_orderID",
                table: "Payment",
                column: "orderID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_AspNetUsers_authorizedBy",
                table: "Payment",
                column: "authorizedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payment_AspNetUsers_authorizedBy",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Shipment_trackingNo",
                table: "Shipment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_authorizedBy",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_orderID",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "authorizedBy",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "isRefundAuthorized",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "isRefundRequested",
                table: "Payment");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_orderID",
                table: "Payment",
                column: "orderID");
        }
    }
}
