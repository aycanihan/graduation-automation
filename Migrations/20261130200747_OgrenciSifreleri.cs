using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MezuniyetOtomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class OgrenciSifreleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SifreHash",
                table: "Ogrenciler",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011002",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEMjxXKeDXxMxZFbD5h/+46jtg0IruJfcN95ySqYmzLMucmnRM+KsM5w526/vFFPVyw==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011003",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEEbquehVqU3+b3vsgYausCEknyGqPPJhOtxTh/om1iAHFNCnZekE2z9XzsrZSH40qg==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011004",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEJ4dS9ESLjTiyI2dKAHuqDO89TrvNxRWxbBv/TZSv4mVG6NesmZ+GSirLvR6EQNESQ==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011005",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEK67kIIuRjLvkJBiI9EB/ElwQiD370vr+aTevGycqoiGberVbABu+DaLF0Dpy8tPpA==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011006",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEM6Ld0MxFa3HbyFF5B3iRWZtyDZZNC6aoZqSakr4KQguUI0pQ/XGQhuz3Dj/aMkK2Q==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011007",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEAogJFsVvXnBSBxpM38Zu4IX2d0JO0jDajJolOPv0NPyVAiU5GOedAZ7RimYzKi8rA==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011008",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEDzX/CYDcta/rEptaMtg56H6w9OwHrq/QBmGZBABSlbzIhXoUQoD9pgvUHVHiO6Tow==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011009",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEPJEYFcejDfq35/+8UkJCGeM887u8txQF9sc+w2P4YNidJtT6xHnpDOLQ9TtTBOJSg==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011010",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEAb0iwGdSGeXo5T4eALq1Be79mSVrq4EbqKCiFDOh0GC8i4PDt/eSl1Ukr6ceuXeOg==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011011",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEAsk2NujX1eRrKxXnc6PWVdYeOt9Wry42yTD3dEWmxGFDghFTY5rlLkc0DFr8r5fBw==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011012",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAED0UMgrRsp/+YTXkXMJyBOxUBI7Dl+/BKTvFccQse5JAuRKFNmhS7jR2m+ja57A3bQ==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011013",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEPQVk0OLp2tf2WKBBnK8HO+I993TnOtoLwjSdLSsuUtmDHmvuWXe/Na+IDDN+owFQQ==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011014",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEK8lQK7YejskdnpwPNNnwq5cb9y4YLlewjHjE8QDBwyezWZAQVsXxHBFGOp6mwNmjA==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011015",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEFWwF5ree2GHyc45rUDxT3P/Hretwy8x1dwGh8SDoXoOftZsnVMZUmKdo8e5Fl9fmw==");

            migrationBuilder.UpdateData(
                table: "Ogrenciler",
                keyColumn: "OgrenciNo",
                keyValue: "22118011045",
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEIOiebFy2q/mJ7oCnpdQRNvN0cpHycdOYMb76qVZrqUdkZeVy8i+tpOqZYlusfbUEQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SifreHash",
                table: "Ogrenciler");
        }
    }
}
