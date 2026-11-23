using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tooded_EFCore
{
    /// <inheritdoc />
    public partial class RimiKataloog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Toodetabel",
                columns: new[] { "Id", "Hind", "KategooriaId", "Kogus", "Pilt", "Toodenimetus" },
                values: new object[,]
                {
                    { -1356194, 2.39m, 1, 20, "rimi-1356194.jpg", "Porgandi-peedimahl Kadarbiku 0,33l" },
                    { -978280, 1.79m, 2, 20, "rimi-978280.jpg", "Brokoli RIMI 350g" },
                    { -924304, 3.39m, 1, 20, "rimi-924304.jpg", "Apelsinimahl Selection by Rimi 0,5l" },
                    { -815307, 1.09m, 2, 20, "rimi-815307.jpg", "Kurk RIMI 300g" },
                    { -802411, 1.49m, 3, 20, "rimi-802411.jpg", "Valge šokolaad Poesia 100g" },
                    { -802409, 1.49m, 3, 20, "rimi-802409.jpg", "Tume šokolaad Poesia 100g" },
                    { -801004, 1.29m, 1, 20, "rimi-801004.jpg", "Mahl õuna Rimi 1l" },
                    { -296781, 2.29m, 2, 20, "rimi-296781.jpg", "Ploomtomat punane mini 1kl, 250g" },
                    { -171334, 2.45m, 3, 20, "rimi-171334.jpg", "Tume šokolaad 70% Kalev Bitter 100g" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -1356194);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -978280);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -924304);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -815307);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -802411);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -802409);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -801004);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -296781);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -171334);
        }
    }
}
