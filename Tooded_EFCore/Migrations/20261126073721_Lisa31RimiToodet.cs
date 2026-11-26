using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tooded_EFCore
{
    /// <inheritdoc />
    public partial class Lisa31RimiToodet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Toodetabel",
                columns: new[] { "Id", "Hind", "KategooriaId", "Kogus", "Pilt", "Toodenimetus" },
                values: new object[,]
                {
                    { -1373691, 2.69m, 1, 20, "rimi-1373691.jpg", "Granaatõunamahl Rimi 1l" },
                    { -1022158, 5.29m, 3, 20, "rimi-1022158.jpg", "Piimašokolaad Karl Fazer 180g" },
                    { -988086, 6.99m, 2, 20, "rimi-988086.jpg", "Vaarikad 225g" },
                    { -983556, 7.99m, 2, 20, "rimi-983556.jpg", "Marja duo mix 250g" },
                    { -974977, 8.99m, 2, 20, "rimi-974977.jpg", "Mustikad Rimi 400g" },
                    { -970831, 2.19m, 2, 20, "rimi-970831.jpg", "Sidrun Eureka pakitud 1kl 500g" },
                    { -904820, 3.59m, 2, 20, "rimi-904820.jpg", "Kultuurmustikad Rimi 125g" },
                    { -904709, 5.99m, 2, 20, "rimi-904709.jpg", "Põldmarjad Rimi 125g" },
                    { -812630, 0.36m, 1, 20, "rimi-812630.jpg", "Õunamahlajook Rimi 200ml" },
                    { -812378, 0.36m, 1, 20, "rimi-812378.jpg", "Mahlajook Rimi multipuuvilja 200ml" },
                    { -807931, 3.09m, 1, 20, "rimi-807931.jpg", "Apelsinimahl 100% Selection by Rimi 1l" },
                    { -803334, 1.29m, 1, 20, "rimi-803334.jpg", "Mahlajook segumarja Rimi 1l" },
                    { -802407, 0.87m, 3, 20, "rimi-802407.jpg", "Piimašokolaad Poesia 100g" },
                    { -801015, 1.49m, 1, 20, "rimi-801015.jpg", "Mahl tomati Rimi 1l" },
                    { -801009, 1.29m, 1, 20, "rimi-801009.jpg", "Nektar multi Rimi 1l" },
                    { -298041, 3.99m, 2, 20, "rimi-298041.jpg", "Mandariin Sinfonia 1kl Rimi 1,5kg" },
                    { -283380, 2.79m, 2, 20, "rimi-283380.jpg", "Kiivi Gold pakitud 2kl, 500g" },
                    { -276662, 2.39m, 2, 20, "rimi-276662.jpg", "Füüsal 100g" },
                    { -214631, 5.99m, 2, 20, "rimi-214631.jpg", "Maasikad, 1kl 250g" },
                    { -190766, 2.69m, 3, 20, "rimi-190766.jpg", "Tume šokolaad 87% Kalev Bitter 100g" },
                    { -180214, 0.99m, 3, 20, "rimi-180214.jpg", "Kakaobatoon piimakreemi Kinder Delice 39g" },
                    { -168319, 5.99m, 1, 20, "rimi-168319.jpg", "Apelsinimahl viljalihaga Don Simon 2l" },
                    { -154924, 2.29m, 1, 20, "rimi-154924.jpg", "Mahlajook multipuuvilja Aura Fresh 2l" },
                    { -152442, 0.99m, 3, 20, "rimi-152442.jpg", "Šokolaadibatoon Fazer Geisha 37g" },
                    { -136680, 2.69m, 3, 20, "rimi-136680.jpg", "Tume šokolaad 56% Kalev Bitter 100g" },
                    { -132289, 1.29m, 3, 20, "rimi-132289.jpg", "Valge šokolaad Kinder Bueno 39g" },
                    { -129026, 2.69m, 3, 20, "rimi-129026.jpg", "Piimašokolaad Kalev Anneke 100g" },
                    { -103702, 2.49m, 3, 20, "rimi-103702.jpg", "Piimašokolaad piimatäidisega Kinder 100g" },
                    { -103603, 1.65m, 1, 20, "rimi-103603.jpg", "Ploominektar Aura 1l" },
                    { -101376, 2.55m, 3, 20, "rimi-101376.jpg", "Piimašokolaad Fazer Geisha 100g" },
                    { -101019, 0.69m, 3, 20, "rimi-101019.jpg", "Piimašokolaad Kinder Country 23,5g" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -1373691);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -1022158);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -988086);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -983556);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -974977);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -970831);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -904820);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -904709);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -812630);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -812378);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -807931);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -803334);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -802407);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -801015);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -801009);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -298041);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -283380);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -276662);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -214631);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -190766);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -180214);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -168319);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -154924);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -152442);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -136680);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -132289);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -129026);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -103702);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -103603);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -101376);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: -101019);
        }
    }
}
