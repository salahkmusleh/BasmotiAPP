using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterPartnersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          

          

            migrationBuilder.DropColumn(
                name: "MasterPartnersId",
                table: "MasterServices");

            migrationBuilder.DropColumn(
                name: "MasterPartnersLogoImageUrl",
                table: "MasterServices");

            migrationBuilder.DropColumn(
                name: "MasterPartnersName",
                table: "MasterServices");

            migrationBuilder.DropColumn(
                name: "MasterPartnersWebsiteUrl",
                table: "MasterServices");

            

            migrationBuilder.AlterColumn<string>(
                name: "MasterOffersImageUrl",
                table: "MasterOffers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "MasterPartners",
                columns: table => new
                {
                    MasterPartnersId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterPartnersName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MasterPartnersLogoImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MasterPartnersWebsiteUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreateUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EditUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterPartners", x => x.MasterPartnersId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MasterItemMenus_MasterCategoryMenuId",
                table: "MasterItemMenus",
                column: "MasterCategoryMenuId");

            migrationBuilder.AddForeignKey(
                name: "FK_MasterItemMenus_MasterCategoryMenus_MasterCategoryMenuId",
                table: "MasterItemMenus",
                column: "MasterCategoryMenuId",
                principalTable: "MasterCategoryMenus",
                principalColumn: "MasterCategoryMenusId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
          

            migrationBuilder.DropTable(
                name: "MasterPartners");


            migrationBuilder.AddColumn<int>(
                name: "MasterPartnersId",
                table: "MasterServices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MasterPartnersLogoImageUrl",
                table: "MasterServices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MasterPartnersName",
                table: "MasterServices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MasterPartnersWebsiteUrl",
                table: "MasterServices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "MasterOffersImageUrl",
                table: "MasterOffers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MasterCategoryMenusId",
                table: "MasterItemMenus",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterItemMenus_MasterCategoryMenusId",
                table: "MasterItemMenus",
                column: "MasterCategoryMenusId");

            migrationBuilder.AddForeignKey(
                name: "FK_MasterItemMenus_MasterCategoryMenus_MasterCategoryMenusId",
                table: "MasterItemMenus",
                column: "MasterCategoryMenusId",
                principalTable: "MasterCategoryMenus",
                principalColumn: "MasterCategoryMenusId");
        }
    }
}
