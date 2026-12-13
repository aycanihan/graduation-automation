using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MezuniyetOtomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class EkOgrenciler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Ogrenciler",
                columns: new[] { "OgrenciNo", "AdSoyad", "Bolum", "CalismaDurumu", "CalistigiYer", "DanismanId", "Eposta", "Gano", "GuncellenmeTarihi", "Telefon" },
                values: new object[,]
                {
                    { "22118011005", "Emre Doğan", "Bilgisayar Mühendisliği", null, null, 1, null, 3.28m, null, null },
                    { "22118011006", "Selin Aktaş", "Bilgisayar Mühendisliği", null, null, 1, null, 2.94m, null, null },
                    { "22118011007", "Burak Özkan", "Bilgisayar Mühendisliği", null, null, 1, null, 3.61m, null, null },
                    { "22118011008", "Büşra Kılıç", "Bilgisayar Mühendisliği", null, null, 1, null, 2.41m, null, null },
                    { "22118011009", "Yusuf Çetin", "Bilgisayar Mühendisliği", null, null, 1, null, 3.05m, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011005");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011006");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011007");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011008");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011009");
        }
    }
}
