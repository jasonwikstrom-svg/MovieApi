using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MoviesApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Directors",
                columns: new[] { "Id", "BirthYear", "Name", "Nationality" },
                values: new object[,]
                {
                    { 1, 1970, "Christopher Nolan", "British-American" },
                    { 2, 1963, "Quentin Tarantino", "American" },
                    { 3, 1983, "Greta Gerwig", "American" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "DirectorId", "DurationMinutes", "Genre", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, 1, 148, "Sci-Fi", 2010, "Inception" },
                    { 2, 1, 169, "Sci-Fi", 2014, "Interstellar" },
                    { 3, 2, 154, "Crime", 1994, "Pulp Fiction" },
                    { 4, 3, 114, "Comedy", 2023, "Barbie" }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "MovieId", "Rating", "ReviewerName" },
                values: new object[,]
                {
                    { 1, "Amazing movie!", 1, 5, "Alice" },
                    { 2, "Great visuals and story.", 2, 4, "Bob" },
                    { 3, "Classic movie!", 3, 5, "Charlie" },
                    { 4, "Fantastic movie!", 4, 4, "Diana" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Directors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Directors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Directors",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
