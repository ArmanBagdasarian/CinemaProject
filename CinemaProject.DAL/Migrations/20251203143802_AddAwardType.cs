using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaProject.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddAwardType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Awards");

            migrationBuilder.DropColumn(
                name: "ImageFile",
                table: "Awards");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Awards");

            migrationBuilder.AddColumn<int>(
                name: "AwardTypeId",
                table: "Awards",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AwardsType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageFile = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AwardsType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Awards_AwardTypeId",
                table: "Awards",
                column: "AwardTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Awards_AwardsType_AwardTypeId",
                table: "Awards",
                column: "AwardTypeId",
                principalTable: "AwardsType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Awards_AwardsType_AwardTypeId",
                table: "Awards");

            migrationBuilder.DropTable(
                name: "AwardsType");

            migrationBuilder.DropIndex(
                name: "IX_Awards_AwardTypeId",
                table: "Awards");

            migrationBuilder.DropColumn(
                name: "AwardTypeId",
                table: "Awards");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Awards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageFile",
                table: "Awards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Awards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
