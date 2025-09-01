using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class neww : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.AlterColumn<int>(
                name: "MasterCategoryMenusId",
                table: "MasterItemMenus",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_MasterItemMenus_MasterCategoryMenus_MasterCategoryMenusId",
                table: "MasterItemMenus",
                column: "MasterCategoryMenusId",
                principalTable: "MasterCategoryMenus",
                principalColumn: "MasterCategoryMenusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AlterColumn<int>(
                name: "MasterCategoryMenusId",
                table: "MasterItemMenus",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MasterItemMenus_MasterCategoryMenus_MasterCategoryMenusId",
                table: "MasterItemMenus",
                column: "MasterCategoryMenusId",
                principalTable: "MasterCategoryMenus",
                principalColumn: "MasterCategoryMenusId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
