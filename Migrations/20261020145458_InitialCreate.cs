using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MezuniyetOtomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    KullaniciId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Unvan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Eposta = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SifreHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Rol = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.KullaniciId);
                });

            migrationBuilder.CreateTable(
                name: "Ogrenciler",
                columns: table => new
                {
                    OgrenciNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AdSoyad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Gano = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: true),
                    Bolum = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DanismanId = table.Column<int>(type: "int", nullable: true),
                    CalismaDurumu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CalistigiYer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Eposta = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ogrenciler", x => x.OgrenciNo);
                    table.ForeignKey(
                        name: "FK_Ogrenciler_Kullanicilar_DanismanId",
                        column: x => x.DanismanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Oturumlar",
                columns: table => new
                {
                    OturumId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanlananTarih = table.Column<DateOnly>(type: "date", nullable: false),
                    Tip = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SonlandirmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SonlandiranId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oturumlar", x => x.OturumId);
                    table.ForeignKey(
                        name: "FK_Oturumlar_Kullanicilar_SonlandiranId",
                        column: x => x.SonlandiranId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Basvurular",
                columns: table => new
                {
                    BasvuruId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OturumId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MezuniyetUygun = table.Column<bool>(type: "bit", nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basvurular", x => x.BasvuruId);
                    table.ForeignKey(
                        name: "FK_Basvurular_Ogrenciler_OgrenciNo",
                        column: x => x.OgrenciNo,
                        principalTable: "Ogrenciler",
                        principalColumn: "OgrenciNo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Basvurular_Oturumlar_OturumId",
                        column: x => x.OturumId,
                        principalTable: "Oturumlar",
                        principalColumn: "OturumId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MezuniyetListeleri",
                columns: table => new
                {
                    ListeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OturumId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MezuniyetListeleri", x => x.ListeId);
                    table.ForeignKey(
                        name: "FK_MezuniyetListeleri_Kullanicilar_OlusturanId",
                        column: x => x.OlusturanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MezuniyetListeleri_Oturumlar_OturumId",
                        column: x => x.OturumId,
                        principalTable: "Oturumlar",
                        principalColumn: "OturumId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Mezunlar",
                columns: table => new
                {
                    MezunId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AdSoyad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Bolum = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Gano = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: true),
                    CalismaDurumu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CalistigiYer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Eposta = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OturumId = table.Column<int>(type: "int", nullable: false),
                    MezuniyetTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mezunlar", x => x.MezunId);
                    table.ForeignKey(
                        name: "FK_Mezunlar_Ogrenciler_OgrenciNo",
                        column: x => x.OgrenciNo,
                        principalTable: "Ogrenciler",
                        principalColumn: "OgrenciNo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Mezunlar_Oturumlar_OturumId",
                        column: x => x.OturumId,
                        principalTable: "Oturumlar",
                        principalColumn: "OturumId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DanismanKararlari",
                columns: table => new
                {
                    KararId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BasvuruId = table.Column<int>(type: "int", nullable: false),
                    DanismanId = table.Column<int>(type: "int", nullable: false),
                    Karar = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Gerekce = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    KararTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanismanKararlari", x => x.KararId);
                    table.ForeignKey(
                        name: "FK_DanismanKararlari_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "BasvuruId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanismanKararlari_Kullanicilar_DanismanId",
                        column: x => x.DanismanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IslemLoglari",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BasvuruId = table.Column<int>(type: "int", nullable: true),
                    KullaniciId = table.Column<int>(type: "int", nullable: true),
                    OgrenciNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Islem = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Detay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IslemLoglari", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_IslemLoglari_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "BasvuruId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IslemLoglari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KomisyonOylari",
                columns: table => new
                {
                    OyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BasvuruId = table.Column<int>(type: "int", nullable: false),
                    UyeId = table.Column<int>(type: "int", nullable: false),
                    Karar = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    KararTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KomisyonOylari", x => x.OyId);
                    table.ForeignKey(
                        name: "FK_KomisyonOylari_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "BasvuruId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KomisyonOylari_Kullanicilar_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MezuniyetListesiOgrencileri",
                columns: table => new
                {
                    ListeId = table.Column<int>(type: "int", nullable: false),
                    OgrenciNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MezuniyetListesiOgrencileri", x => new { x.ListeId, x.OgrenciNo });
                    table.ForeignKey(
                        name: "FK_MezuniyetListesiOgrencileri_MezuniyetListeleri_ListeId",
                        column: x => x.ListeId,
                        principalTable: "MezuniyetListeleri",
                        principalColumn: "ListeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MezuniyetListesiOgrencileri_Ogrenciler_OgrenciNo",
                        column: x => x.OgrenciNo,
                        principalTable: "Ogrenciler",
                        principalColumn: "OgrenciNo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_OgrenciNo",
                table: "Basvurular",
                column: "OgrenciNo");

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_OturumId",
                table: "Basvurular",
                column: "OturumId");

            migrationBuilder.CreateIndex(
                name: "IX_DanismanKararlari_BasvuruId",
                table: "DanismanKararlari",
                column: "BasvuruId");

            migrationBuilder.CreateIndex(
                name: "IX_DanismanKararlari_DanismanId",
                table: "DanismanKararlari",
                column: "DanismanId");

            migrationBuilder.CreateIndex(
                name: "IX_IslemLoglari_BasvuruId",
                table: "IslemLoglari",
                column: "BasvuruId");

            migrationBuilder.CreateIndex(
                name: "IX_IslemLoglari_KullaniciId",
                table: "IslemLoglari",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_KomisyonOylari_BasvuruId_UyeId",
                table: "KomisyonOylari",
                columns: new[] { "BasvuruId", "UyeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KomisyonOylari_UyeId",
                table: "KomisyonOylari",
                column: "UyeId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_Eposta",
                table: "Kullanicilar",
                column: "Eposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MezuniyetListeleri_OlusturanId",
                table: "MezuniyetListeleri",
                column: "OlusturanId");

            migrationBuilder.CreateIndex(
                name: "IX_MezuniyetListeleri_OturumId",
                table: "MezuniyetListeleri",
                column: "OturumId");

            migrationBuilder.CreateIndex(
                name: "IX_MezuniyetListesiOgrencileri_OgrenciNo",
                table: "MezuniyetListesiOgrencileri",
                column: "OgrenciNo");

            migrationBuilder.CreateIndex(
                name: "IX_Mezunlar_OgrenciNo",
                table: "Mezunlar",
                column: "OgrenciNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mezunlar_OturumId",
                table: "Mezunlar",
                column: "OturumId");

            migrationBuilder.CreateIndex(
                name: "IX_Ogrenciler_DanismanId",
                table: "Ogrenciler",
                column: "DanismanId");

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_SonlandiranId",
                table: "Oturumlar",
                column: "SonlandiranId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanismanKararlari");

            migrationBuilder.DropTable(
                name: "IslemLoglari");

            migrationBuilder.DropTable(
                name: "KomisyonOylari");

            migrationBuilder.DropTable(
                name: "MezuniyetListesiOgrencileri");

            migrationBuilder.DropTable(
                name: "Mezunlar");

            migrationBuilder.DropTable(
                name: "Basvurular");

            migrationBuilder.DropTable(
                name: "MezuniyetListeleri");

            migrationBuilder.DropTable(
                name: "Ogrenciler");

            migrationBuilder.DropTable(
                name: "Oturumlar");

            migrationBuilder.DropTable(
                name: "Kullanicilar");
        }
    }
}
