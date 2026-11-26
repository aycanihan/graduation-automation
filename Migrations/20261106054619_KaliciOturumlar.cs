using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MezuniyetOtomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class KaliciOturumlar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Oturumlar",
                columns: new[] { "OturumId", "Durum", "PlanlananTarih", "SonlandiranId", "SonlandirmaTarihi", "Tip" },
                values: new object[,]
                {
                    { 3, "Planli", new DateOnly(2026, 11, 15), null, null, "AyinOrtasi" },
                    { 4, "Planli", new DateOnly(2026, 11, 30), null, null, "AySonu" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Oturumlar",
                keyColumn: "OturumId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Oturumlar",
                keyColumn: "OturumId",
                keyValue: 4);
        }
    }
}
