using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MezuniyetOtomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class DemoOgrencileri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Ogrenciler",
                columns: new[] { "OgrenciNo", "AdSoyad", "Bolum", "CalismaDurumu", "CalistigiYer", "DanismanId", "Eposta", "Gano", "GuncellenmeTarihi", "Telefon" },
                values: new object[,]
                {
                    { "22118011010", "Deniz Korkmaz", "Bilgisayar Mühendisliği", null, null, 1, null, 3.37m, null, null },
                    { "22118011011", "Ceren Aydemir", "Bilgisayar Mühendisliği", null, null, 1, null, 3.74m, null, null },
                    { "22118011012", "Oğuzhan Polat", "Bilgisayar Mühendisliği", null, null, 1, null, 2.78m, null, null },
                    { "22118011013", "İrem Bulut", "Bilgisayar Mühendisliği", null, null, 1, null, 3.19m, null, null },
                    { "22118011014", "Kerem Şimşek", "Bilgisayar Mühendisliği", null, null, 1, null, 2.96m, null, null },
                    { "22118011015", "Nazlı Erdem", "Bilgisayar Mühendisliği", null, null, 1, null, 3.52m, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011010");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011011");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011012");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011013");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011014");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011015");
        }
    }
}
