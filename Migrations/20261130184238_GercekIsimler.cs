using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MezuniyetOtomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class GercekIsimler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "20260000001");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "20260000002");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "20260000003");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "20260000004");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 1,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Dr. Öğr. Üyesi Züleyha Yılmaz Acar", "zyilmaz@selcuk.edu.tr" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 2,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Prof. Dr. Mehmet Öztürk", "mozturk@selcuk.edu.tr" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 3,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Doç. Dr. Fatma Çelik", "fcelik@selcuk.edu.tr" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 4,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Dr. Öğr. Üyesi Hasan Koç", "hkoc@selcuk.edu.tr" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 5,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Dr. Öğr. Üyesi Emine Aydın", "eaydin@selcuk.edu.tr" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 6,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Doç. Dr. Mustafa Kurt", "mkurt@selcuk.edu.tr" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 7,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Prof. Dr. Ahmet Demir", "ademir@selcuk.edu.tr" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 8,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Ayşe Kaya", "akaya@selcuk.edu.tr" });

            migrationBuilder.InsertData(
                table: "Ogrenciler",
                columns: new[] { "OgrenciNo", "AdSoyad", "Bolum", "CalismaDurumu", "CalistigiYer", "DanismanId", "Eposta", "Gano", "GuncellenmeTarihi", "Telefon" },
                values: new object[,]
                {
                    { "22118011002", "Elif Şahin", "Bilgisayar Mühendisliği", null, null, 1, null, 2.87m, null, null },
                    { "22118011003", "Mert Yıldız", "Bilgisayar Mühendisliği", null, null, 1, null, 3.45m, null, null },
                    { "22118011004", "Zeynep Arslan", "Bilgisayar Mühendisliği", null, null, 1, null, 2.65m, null, null },
                    { "22118011045", "Göktürk Demirhan", "Bilgisayar Mühendisliği", null, null, 1, null, 3.12m, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011002");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011003");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011004");

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011045");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 1,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Dr. Öğr. Üyesi Deniz Aksoy", "daksoy@example.edu" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 2,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Prof. Dr. Kemal Ercan", "kercan@example.edu" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 3,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Doç. Dr. Selin Toprak", "stoprak@example.edu" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 4,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Dr. Öğr. Üyesi Burak Esen", "besen@example.edu" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 5,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Dr. Öğr. Üyesi Derya Kılınç", "dkilinc@example.edu" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 6,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Doç. Dr. Cem Uysal", "cuysal@example.edu" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 7,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Prof. Dr. Levent Akın", "lakin@example.edu" });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 8,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Gül Tekin", "gtekin@example.edu" });

            migrationBuilder.InsertData(
                table: "Ogrenciler",
                columns: new[] { "OgrenciNo", "AdSoyad", "Bolum", "CalismaDurumu", "CalistigiYer", "DanismanId", "Eposta", "Gano", "GuncellenmeTarihi", "Telefon" },
                values: new object[,]
                {
                    { "20260000001", "Can Yalçın", "Bilgisayar Mühendisliği", null, null, 1, null, 3.12m, null, null },
                    { "20260000002", "Ece Duman", "Bilgisayar Mühendisliği", null, null, 1, null, 2.87m, null, null },
                    { "20260000003", "Onur Bilgin", "Bilgisayar Mühendisliği", null, null, 1, null, 3.45m, null, null },
                    { "20260000004", "Melis Karaca", "Bilgisayar Mühendisliği", null, null, 1, null, 2.65m, null, null }
                });
        }
    }
}
