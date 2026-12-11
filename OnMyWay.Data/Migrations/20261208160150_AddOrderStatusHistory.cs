using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnMyWay.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderStatusHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderStatusHistory_Order_OrderID",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "Time",
                table: "OrderStatusHistory");

            migrationBuilder.RenameColumn(
                name: "OrderID",
                table: "OrderStatusHistory",
                newName: "CustomerOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderStatusHistory_OrderID",
                table: "OrderStatusHistory",
                newName: "IX_OrderStatusHistory_CustomerOrderId");

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedAtUtc",
                table: "OrderStatusHistory",
                type: "datetime2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "OrderStatusHistory",
                type: "nvarchar(200)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderStatusHistory_Order_CustomerOrderId",
                table: "OrderStatusHistory",
                column: "CustomerOrderId",
                principalTable: "Order",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderStatusHistory_Order_CustomerOrderId",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "ChangedAtUtc",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "OrderStatusHistory");

            migrationBuilder.RenameColumn(
                name: "CustomerOrderId",
                table: "OrderStatusHistory",
                newName: "OrderID");

            migrationBuilder.RenameIndex(
                name: "IX_OrderStatusHistory_CustomerOrderId",
                table: "OrderStatusHistory",
                newName: "IX_OrderStatusHistory_OrderID");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "OrderStatusHistory",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "OrderStatusHistory",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "Time",
                table: "OrderStatusHistory",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_OrderStatusHistory_Order_OrderID",
                table: "OrderStatusHistory",
                column: "OrderID",
                principalTable: "Order",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
