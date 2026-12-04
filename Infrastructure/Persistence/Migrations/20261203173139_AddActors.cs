using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MoviesApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddActors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Actors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BirthYear = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Actors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MovieActors",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    ActorId = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieActors", x => new { x.MovieId, x.ActorId });
                    table.ForeignKey(
                        name: "FK_MovieActors_Actors_ActorId",
                        column: x => x.ActorId,
                        principalTable: "Actors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovieActors_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Actors",
                columns: new[] { "Id", "BirthYear", "FullName" },
                values: new object[,]
                {
                    { 1, 1974, "Leonardo DiCaprio" },
                    { 2, 1981, "Joseph Gordon-Levitt" },
                    { 3, 1933, "Michael Caine" },
                    { 4, 1974, "Christian Bale" },
                    { 5, 1979, "Heath Ledger" },
                    { 6, 1969, "Matthew McConaughey" },
                    { 7, 1982, "Anne Hathaway" },
                    { 8, 1967, "Song Kang-ho" },
                    { 9, 1958, "Tim Robbins" },
                    { 10, 1937, "Morgan Freeman" },
                    { 11, 1976, "Cillian Murphy" }
                });

            migrationBuilder.InsertData(
                table: "MovieActors",
                columns: new[] { "ActorId", "MovieId", "Role" },
                values: new object[,]
                {
                    { 1, 1, "Dom Cobb" },
                    { 2, 1, "Arthur" },
                    { 3, 1, "Miles" },
                    { 11, 1, "Robert Fischer" },
                    { 3, 2, "Alfred" },
                    { 4, 2, "Bruce Wayne" },
                    { 5, 2, "Joker" },
                    { 11, 2, "Jonathan Crane" },
                    { 3, 3, "Professor Brand" },
                    { 6, 3, "Cooper" },
                    { 7, 3, "Brand" },
                    { 8, 4, "Kim Ki-taek" },
                    { 9, 5, "Andy Dufresne" },
                    { 10, 5, "Ellis Redding" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Actors_FullName",
                table: "Actors",
                column: "FullName");

            migrationBuilder.CreateIndex(
                name: "IX_MovieActors_ActorId",
                table: "MovieActors",
                column: "ActorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovieActors");

            migrationBuilder.DropTable(
                name: "Actors");
        }
    }
}
