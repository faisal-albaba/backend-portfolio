using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnMyWay.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlignSchemaWithDay0Rules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Store_StoreID",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_StoreID",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Order_StoreID_OrderPlacedAt",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "EndRange",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "StartRange",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "StoreID",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OrderPlacedAt",
                table: "Order");

            migrationBuilder.RenameColumn(
                name: "gender",
                table: "User",
                newName: "Gender");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "User",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "OpensAt",
                table: "StoreWorkingHours",
                type: "time(0)",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time");

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "ClosesAt",
                table: "StoreWorkingHours",
                type: "time(0)",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time");

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "OpensAt",
                table: "StoreScheduleOverride",
                type: "time(0)",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time");

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "ClosesAt",
                table: "StoreScheduleOverride",
                type: "time(0)",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateUtc",
                table: "StoreScheduleOverride",
                type: "datetime2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "EndRangeUtc",
                table: "StoreScheduleOverride",
                type: "datetime2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartRangeUtc",
                table: "StoreScheduleOverride",
                type: "datetime2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<decimal>(
                name: "DeliveryFees",
                table: "StoreDeliveryZone",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderPlacedAtUtc",
                table: "Order",
                type: "datetime2(0)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Driver",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.CreateIndex(
                name: "IX_Order_StoreID_OrderPlacedAtUtc",
                table: "Order",
                columns: new[] { "StoreID", "OrderPlacedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Order_StoreID_OrderPlacedAtUtc",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "DateUtc",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "EndRangeUtc",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "StartRangeUtc",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "OrderPlacedAtUtc",
                table: "Order");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "User",
                newName: "gender");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "User",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "OpensAt",
                table: "StoreWorkingHours",
                type: "time",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time(0)");

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "ClosesAt",
                table: "StoreWorkingHours",
                type: "time",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time(0)");

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "OpensAt",
                table: "StoreScheduleOverride",
                type: "time",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time(0)");

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "ClosesAt",
                table: "StoreScheduleOverride",
                type: "time",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time(0)");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "StoreScheduleOverride",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "EndRange",
                table: "StoreScheduleOverride",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartRange",
                table: "StoreScheduleOverride",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "DeliveryFees",
                table: "StoreDeliveryZone",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AddColumn<int>(
                name: "StoreID",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderPlacedAt",
                table: "Order",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Driver",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20);

            migrationBuilder.CreateIndex(
                name: "IX_Product_StoreID",
                table: "Product",
                column: "StoreID");

            migrationBuilder.CreateIndex(
                name: "IX_Order_StoreID_OrderPlacedAt",
                table: "Order",
                columns: new[] { "StoreID", "OrderPlacedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Store_StoreID",
                table: "Product",
                column: "StoreID",
                principalTable: "Store",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
