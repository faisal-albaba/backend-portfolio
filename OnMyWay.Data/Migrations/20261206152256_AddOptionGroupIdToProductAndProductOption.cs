using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnMyWay.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOptionGroupIdToProductAndProductOption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OptionGroupID",
                table: "ProductAndProductOption",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
                UPDATE ProductAndProductOption SET OptionGroupID = 1 WHERE ProductOptionID IN (1, 2);   -- Size: Regular, Large
                UPDATE ProductAndProductOption SET OptionGroupID = 2 WHERE ProductOptionID IN (3, 4, 5); -- Extras: Cheese, Pickles, Jalapeños
                UPDATE ProductAndProductOption SET OptionGroupID = 3 WHERE ProductOptionID IN (6, 7, 8); -- Sauce: Garlic, Ketchup, Spicy mayo
            ");

            migrationBuilder.CreateIndex(
                name: "IX_ProductAndProductOption_OptionGroupID",
                table: "ProductAndProductOption",
                column: "OptionGroupID");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductAndProductOption_OptionGroup_OptionGroupID",
                table: "ProductAndProductOption",
                column: "OptionGroupID",
                principalTable: "OptionGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductAndProductOption_OptionGroup_OptionGroupID",
                table: "ProductAndProductOption");

            migrationBuilder.DropIndex(
                name: "IX_ProductAndProductOption_OptionGroupID",
                table: "ProductAndProductOption");

            migrationBuilder.DropColumn(
                name: "OptionGroupID",
                table: "ProductAndProductOption");
        }
    }
}
