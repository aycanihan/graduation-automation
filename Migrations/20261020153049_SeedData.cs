using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MezuniyetOtomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "KullaniciId", "AdSoyad", "Aktif", "Eposta", "OlusturmaTarihi", "Rol", "SifreHash", "Unvan" },
                values: new object[,]
                {
                    { 1, "Dr. Öğr. Üyesi Deniz Aksoy", true, "daksoy@example.edu", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danisman", null, "Dr. Öğr. Üyesi" },
                    { 2, "Prof. Dr. Kemal Ercan", true, "kercan@example.edu", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "KomisyonUyesi", null, "Prof. Dr." },
                    { 3, "Doç. Dr. Selin Toprak", true, "stoprak@example.edu", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "KomisyonUyesi", null, "Doç. Dr." },
                    { 4, "Dr. Öğr. Üyesi Burak Esen", true, "besen@example.edu", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "KomisyonUyesi", null, "Dr. Öğr. Üyesi" },
                    { 5, "Dr. Öğr. Üyesi Derya Kılınç", true, "dkilinc@example.edu", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "KomisyonUyesi", null, "Dr. Öğr. Üyesi" },
                    { 6, "Doç. Dr. Cem Uysal", true, "cuysal@example.edu", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "KomisyonUyesi", null, "Doç. Dr." },
                    { 7, "Prof. Dr. Levent Akın", true, "lakin@example.edu", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "BolumBaskani", null, "Prof. Dr." },
                    { 8, "Gül Tekin", true, "gtekin@example.edu", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "BolumSekreteri", null, null }
                });

            migrationBuilder.InsertData(
                table: "Oturumlar",
                columns: new[] { "OturumId", "Durum", "PlanlananTarih", "SonlandiranId", "SonlandirmaTarihi", "Tip" },
                values: new object[,]
                {
                    { 1, "Planli", new DateOnly(2026, 10, 15), null, null, "AyinOrtasi" },
                    { 2, "Planli", new DateOnly(2026, 10, 31), null, null, "AySonu" }
                });

            migrationBuilder.InsertData(
                table: "Ogrenciler",
                columns: new[] { "OgrenciNo", "AdSoyad", "Bolum", "CalismaDurumu", "CalistigiYer", "DanismanId", "Eposta", "Gano", "GuncellenmeTarihi", "Telefon" },
                values: new object[,]
                {
                    { "20260000002", "Ece Duman", "Bilgisayar Mühendisliği", null, null, 1, null, 2.87m, null, null },
                    { "20260000003", "Onur Bilgin", "Bilgisayar Mühendisliği", null, null, 1, null, 3.45m, null, null },
                    { "20260000004", "Melis Karaca", "Bilgisayar Mühendisliği", null, null, 1, null, 2.65m, null, null },
                    { "20260000001", "Can Yalçın", "Bilgisayar Mühendisliği", null, null, 1, null, 3.12m, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 8);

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

            migrationBuilder.DeleteData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "20260000001");

            migrationBuilder.DeleteData(
                table: "Oturumlar",
                keyColumn: "OturumId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Oturumlar",
                keyColumn: "OturumId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 1);
        }
    }
}
