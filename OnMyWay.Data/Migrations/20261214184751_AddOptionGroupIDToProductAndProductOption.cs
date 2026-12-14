using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnMyWay.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOptionGroupIDToProductAndProductOption : Migration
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
                onDelete: ReferentialAction.Restrict);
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
