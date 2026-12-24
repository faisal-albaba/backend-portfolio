using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnMyWay.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOptionNameAndDeliveryFee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OptionName",
                table: "OrderProductOption",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryFee",
                table: "Order",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OptionName",
                table: "OrderProductOption");

            migrationBuilder.DropColumn(
                name: "DeliveryFee",
                table: "Order");
        }
    }
}
