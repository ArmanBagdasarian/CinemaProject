using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaProject.DAL.Migrations
{
    /// <inheritdoc />
    public partial class MovieCountryEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Countries_Movies_MovieId",
                table: "Countries");

            migrationBuilder.DropForeignKey(
                name: "FK_People_Countries_CountryOfBirthId",
                table: "People");

            migrationBuilder.DropIndex(
                name: "IX_Countries_MovieId",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "MovieId",
                table: "Countries");

            migrationBuilder.AlterColumn<int>(
                name: "CountryOfBirthId",
                table: "People",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "MovieCountries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieCountries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovieCountries_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieCountries_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieCountries_CountryId",
                table: "MovieCountries",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_MovieCountries_MovieId",
                table: "MovieCountries",
                column: "MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_People_Countries_CountryOfBirthId",
                table: "People",
                column: "CountryOfBirthId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_People_Countries_CountryOfBirthId",
                table: "People");

            migrationBuilder.DropTable(
                name: "MovieCountries");

            migrationBuilder.AlterColumn<int>(
                name: "CountryOfBirthId",
                table: "People",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MovieId",
                table: "Countries",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Countries_MovieId",
                table: "Countries",
                column: "MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Countries_Movies_MovieId",
                table: "Countries",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_People_Countries_CountryOfBirthId",
                table: "People",
                column: "CountryOfBirthId",
                principalTable: "Countries",
                principalColumn: "Id");
        }
    }
}
