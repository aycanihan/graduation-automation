using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MezuniyetOtomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class PersonelSifreleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 1,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEPe/z+PBrLLRokuzQmMe22WNA91iR+Sq+cr/BJ3pWKs71YMO+pIWgz5KjxxH7MCKGw==");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 2,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEK3uZwgJPhiOJeKcAvOqG0HjuMH2Lglvt/CB1IT3dWALqoPIe/2v8t+59qquma8zFg==");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 3,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEBKMvXjMw6CjCKKZd9kq0zz6oLePC5gW0xxGf6o9Rts1yY4dAdpio/ZRO+cTa31kqw==");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 4,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEN4puINPDYDaJzHLznbmZ4dD+B6ypfNqqQbeRKJqeVsGkIQgvbLqfQJI2qbLUHNNbA==");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 5,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEJrHFAjDysC96w9BpgCB/czKKudArxRMWM2t0m5uNTSH+NsFwrPk0EHsVjShzXPgQg==");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 6,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEPnP31fpew31w0K9EyG2o3pQ6hOaSPFAwbZ5pNllkUDuj+dkuRbw5YnRU0noD6VSNw==");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 7,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEGm96fWGum9vBwR5QnGBClIPO2scPsGuj9C1hiim5OD/XrdFw1rsNweVH7wGIvmBCA==");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 8,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEOw6x+DbBBreyGr3ofMva6OR7E6ZuN6x1ESo8U5Gs8W8gLnao731L8iB/taJ5iL+zg==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 1,
                column: "SifreHash",
                value: null);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 2,
                column: "SifreHash",
                value: null);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 3,
                column: "SifreHash",
                value: null);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 4,
                column: "SifreHash",
                value: null);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 5,
                column: "SifreHash",
                value: null);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 6,
                column: "SifreHash",
                value: null);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 7,
                column: "SifreHash",
                value: null);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 8,
                column: "SifreHash",
                value: null);
        }
    }
}
