using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnMyWay.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBaseEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "StoreSection");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "ProductAndProductOption");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "ProductAndOptionGroup");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Product");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "UserLocation",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "UserLocation",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "UserLocation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "UserLocation",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "User",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "User",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "User",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "User",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "StoreWorkingHours",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "StoreWorkingHours",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "StoreWorkingHours",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "StoreWorkingHours",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "StoreType",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "StoreType",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "StoreType",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "StoreType",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "StoreSection",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "StoreSection",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "StoreSection",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "StoreScheduleOverride",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "StoreScheduleOverride",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "StoreScheduleOverride",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "StoreScheduleOverride",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "StoreDeliveryZone",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "StoreDeliveryZone",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "StoreDeliveryZone",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "StoreDeliveryZone",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "Store",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Store",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Store",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Store",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "Section",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Section",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Section",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Section",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "ProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "ProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ProductOption",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "ProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "ProductAndProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "ProductAndProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "ProductAndProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "ProductAndOptionGroup",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "ProductAndOptionGroup",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "ProductAndOptionGroup",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "Product",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Product",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Product",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "OrderStatusHistory",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "OrderStatusHistory",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OrderStatusHistory",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "OrderStatusHistory",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "OrderProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "OrderProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OrderProductOption",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "OrderProductOption",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "OrderLine",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "OrderLine",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OrderLine",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "OrderLine",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "Order",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Order",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Order",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Order",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "OptionGroup",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "OptionGroup",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OptionGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "OptionGroup",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "Driver",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Driver",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Driver",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Driver",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "Coordinates",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Coordinates",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Coordinates",
                type: "datetime2(0)",
                precision: 0,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "UserLocation");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "UserLocation");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "UserLocation");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "UserLocation");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "User");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "User");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "User");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "User");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "StoreWorkingHours");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "StoreWorkingHours");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "StoreWorkingHours");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "StoreWorkingHours");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "StoreType");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "StoreType");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "StoreType");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "StoreType");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "StoreSection");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "StoreSection");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "StoreSection");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "StoreScheduleOverride");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "StoreDeliveryZone");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "StoreDeliveryZone");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "StoreDeliveryZone");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "StoreDeliveryZone");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Store");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Store");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Store");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Store");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Section");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Section");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Section");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Section");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "ProductOption");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "ProductOption");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ProductOption");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "ProductOption");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "ProductAndProductOption");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "ProductAndProductOption");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "ProductAndProductOption");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "ProductAndOptionGroup");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "ProductAndOptionGroup");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "ProductAndOptionGroup");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "OrderStatusHistory");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "OrderProductOption");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "OrderProductOption");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OrderProductOption");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "OrderProductOption");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "OrderLine");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "OrderLine");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OrderLine");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "OrderLine");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "OptionGroup");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "OptionGroup");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OptionGroup");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "OptionGroup");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Driver");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Driver");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Driver");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Driver");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Coordinates");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Coordinates");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Coordinates");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "StoreSection",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "ProductAndProductOption",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "ProductAndOptionGroup",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Product",
                type: "datetime2",
                nullable: true);
        }
    }
}
