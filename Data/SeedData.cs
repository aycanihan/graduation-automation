using MezuniyetOtomasyonu.Models;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Data;

// Test amaçlı örnek veriler. HasData sabit değer ister; bu yüzden ID'ler ve tarihler elle verilir
// (DateTime.Now kullanılırsa her yeni migration bu kayıtları "değişmiş" sayar).
public static class SeedData
{
    private static readonly DateTime SeedTarihi = new(2026, 10, 20);

    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kullanici>().HasData(
            new Kullanici { KullaniciId = 1, AdSoyad = "Dr. Öğr. Üyesi Deniz Aksoy", Unvan = "Dr. Öğr. Üyesi", Eposta = "daksoy@example.edu", Rol = KullaniciRol.Danisman, Aktif = true, OlusturmaTarihi = SeedTarihi },

            new Kullanici { KullaniciId = 2, AdSoyad = "Prof. Dr. Kemal Ercan", Unvan = "Prof. Dr.", Eposta = "kercan@example.edu", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 3, AdSoyad = "Doç. Dr. Selin Toprak", Unvan = "Doç. Dr.", Eposta = "stoprak@example.edu", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 4, AdSoyad = "Dr. Öğr. Üyesi Burak Esen", Unvan = "Dr. Öğr. Üyesi", Eposta = "besen@example.edu", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 5, AdSoyad = "Dr. Öğr. Üyesi Derya Kılınç", Unvan = "Dr. Öğr. Üyesi", Eposta = "dkilinc@example.edu", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 6, AdSoyad = "Doç. Dr. Cem Uysal", Unvan = "Doç. Dr.", Eposta = "cuysal@example.edu", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },

            new Kullanici { KullaniciId = 7, AdSoyad = "Prof. Dr. Levent Akın", Unvan = "Prof. Dr.", Eposta = "lakin@example.edu", Rol = KullaniciRol.BolumBaskani, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 8, AdSoyad = "Gül Tekin", Eposta = "gtekin@example.edu", Rol = KullaniciRol.BolumSekreteri, Aktif = true, OlusturmaTarihi = SeedTarihi }
        );

        const string bolum = "Bilgisayar Mühendisliği";
        modelBuilder.Entity<Ogrenci>().HasData(
            new Ogrenci { OgrenciNo = "20260000001", AdSoyad = "Can Yalçın", Gano = 3.12m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "20260000002", AdSoyad = "Ece Duman", Gano = 2.87m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "20260000003", AdSoyad = "Onur Bilgin", Gano = 3.45m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "20260000004", AdSoyad = "Melis Karaca", Gano = 2.65m, Bolum = bolum, DanismanId = 1 }
        );

        modelBuilder.Entity<Oturum>().HasData(
            new Oturum { OturumId = 1, PlanlananTarih = new DateOnly(2026, 10, 15), Tip = OturumTipi.AyinOrtasi, Durum = OturumDurumu.Planli },
            new Oturum { OturumId = 2, PlanlananTarih = new DateOnly(2026, 10, 31), Tip = OturumTipi.AySonu, Durum = OturumDurumu.Planli },
            // Bolum baskani tarafindan olusturulan kalici oturumlar
            new Oturum { OturumId = 3, PlanlananTarih = new DateOnly(2026, 11, 15), Tip = OturumTipi.AyinOrtasi, Durum = OturumDurumu.Planli },
            new Oturum { OturumId = 4, PlanlananTarih = new DateOnly(2026, 11, 30), Tip = OturumTipi.AySonu, Durum = OturumDurumu.Planli }
        );
    }
}
