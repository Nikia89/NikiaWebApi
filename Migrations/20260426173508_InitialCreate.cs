using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NikiaWebApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Fireworks = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteBands = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteNascarDrivers = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteFootballTeam = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteRollerCoasters = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentInfos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", nullable: false),
                    CollegeProgram = table.Column<string>(type: "TEXT", nullable: false),
                    YearInProgram = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteMajorCourse = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteElectiveCourse = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentInfos", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "StudentInfos");
        }
    }
}
