using MezuniyetOtomasyonu.Models;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Data;

// Test amaçlı örnek veriler. HasData sabit değer ister; bu yüzden ID'ler ve tarihler elle verilir
// (DateTime.Now kullanılırsa her yeni migration bu kayıtları "değişmiş" sayar).
public static class SeedData
{
    private static readonly DateTime SeedTarihi = new(2026, 10, 20);

    // Personel test şifresi: "1234". Düz metin saklanmaz; aşağıdaki SifreHash değerleri
    // PasswordHasher<Kullanici> (Identity V3, PBKDF2) ile bir kez üretilip sabitlendi.
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kullanici>().HasData(
            new Kullanici { KullaniciId = 1, SifreHash = "AQAAAAIAAYagAAAAEPe/z+PBrLLRokuzQmMe22WNA91iR+Sq+cr/BJ3pWKs71YMO+pIWgz5KjxxH7MCKGw==", AdSoyad = "Dr. Öğr. Üyesi Züleyha Yılmaz Acar", Unvan = "Dr. Öğr. Üyesi", Eposta = "zyilmaz@selcuk.edu.tr", Rol = KullaniciRol.Danisman, Aktif = true, OlusturmaTarihi = SeedTarihi },

            new Kullanici { KullaniciId = 2, SifreHash = "AQAAAAIAAYagAAAAEK3uZwgJPhiOJeKcAvOqG0HjuMH2Lglvt/CB1IT3dWALqoPIe/2v8t+59qquma8zFg==", AdSoyad = "Prof. Dr. Mehmet Öztürk", Unvan = "Prof. Dr.", Eposta = "mozturk@selcuk.edu.tr", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 3, SifreHash = "AQAAAAIAAYagAAAAEBKMvXjMw6CjCKKZd9kq0zz6oLePC5gW0xxGf6o9Rts1yY4dAdpio/ZRO+cTa31kqw==", AdSoyad = "Doç. Dr. Fatma Çelik", Unvan = "Doç. Dr.", Eposta = "fcelik@selcuk.edu.tr", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 4, SifreHash = "AQAAAAIAAYagAAAAEN4puINPDYDaJzHLznbmZ4dD+B6ypfNqqQbeRKJqeVsGkIQgvbLqfQJI2qbLUHNNbA==", AdSoyad = "Dr. Öğr. Üyesi Hasan Koç", Unvan = "Dr. Öğr. Üyesi", Eposta = "hkoc@selcuk.edu.tr", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 5, SifreHash = "AQAAAAIAAYagAAAAEJrHFAjDysC96w9BpgCB/czKKudArxRMWM2t0m5uNTSH+NsFwrPk0EHsVjShzXPgQg==", AdSoyad = "Dr. Öğr. Üyesi Emine Aydın", Unvan = "Dr. Öğr. Üyesi", Eposta = "eaydin@selcuk.edu.tr", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 6, SifreHash = "AQAAAAIAAYagAAAAEPnP31fpew31w0K9EyG2o3pQ6hOaSPFAwbZ5pNllkUDuj+dkuRbw5YnRU0noD6VSNw==", AdSoyad = "Doç. Dr. Mustafa Kurt", Unvan = "Doç. Dr.", Eposta = "mkurt@selcuk.edu.tr", Rol = KullaniciRol.KomisyonUyesi, Aktif = true, OlusturmaTarihi = SeedTarihi },

            new Kullanici { KullaniciId = 7, SifreHash = "AQAAAAIAAYagAAAAEGm96fWGum9vBwR5QnGBClIPO2scPsGuj9C1hiim5OD/XrdFw1rsNweVH7wGIvmBCA==", AdSoyad = "Prof. Dr. Ahmet Demir", Unvan = "Prof. Dr.", Eposta = "ademir@selcuk.edu.tr", Rol = KullaniciRol.BolumBaskani, Aktif = true, OlusturmaTarihi = SeedTarihi },
            new Kullanici { KullaniciId = 8, SifreHash = "AQAAAAIAAYagAAAAEOw6x+DbBBreyGr3ofMva6OR7E6ZuN6x1ESo8U5Gs8W8gLnao731L8iB/taJ5iL+zg==", AdSoyad = "Ayşe Kaya", Eposta = "akaya@selcuk.edu.tr", Rol = KullaniciRol.BolumSekreteri, Aktif = true, OlusturmaTarihi = SeedTarihi }
        );

        // Öğrenci test şifresi: "1234". SifreHash değerleri PasswordHasher<Ogrenci> (Identity V3, PBKDF2)
        // ile bir kez üretilip sabitlendi; düz metin saklanmaz.
        const string bolum = "Bilgisayar Mühendisliği";
        modelBuilder.Entity<Ogrenci>().HasData(
            new Ogrenci { OgrenciNo = "22118011045", SifreHash = "AQAAAAIAAYagAAAAEIOiebFy2q/mJ7oCnpdQRNvN0cpHycdOYMb76qVZrqUdkZeVy8i+tpOqZYlusfbUEQ==", AdSoyad = "Göktürk Demirhan", Gano = 3.12m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011002", SifreHash = "AQAAAAIAAYagAAAAEMjxXKeDXxMxZFbD5h/+46jtg0IruJfcN95ySqYmzLMucmnRM+KsM5w526/vFFPVyw==", AdSoyad = "Elif Şahin", Gano = 2.87m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011003", SifreHash = "AQAAAAIAAYagAAAAEEbquehVqU3+b3vsgYausCEknyGqPPJhOtxTh/om1iAHFNCnZekE2z9XzsrZSH40qg==", AdSoyad = "Mert Yıldız", Gano = 3.45m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011004", SifreHash = "AQAAAAIAAYagAAAAEJ4dS9ESLjTiyI2dKAHuqDO89TrvNxRWxbBv/TZSv4mVG6NesmZ+GSirLvR6EQNESQ==", AdSoyad = "Zeynep Arslan", Gano = 2.65m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011005", SifreHash = "AQAAAAIAAYagAAAAEK67kIIuRjLvkJBiI9EB/ElwQiD370vr+aTevGycqoiGberVbABu+DaLF0Dpy8tPpA==", AdSoyad = "Emre Doğan", Gano = 3.28m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011006", SifreHash = "AQAAAAIAAYagAAAAEM6Ld0MxFa3HbyFF5B3iRWZtyDZZNC6aoZqSakr4KQguUI0pQ/XGQhuz3Dj/aMkK2Q==", AdSoyad = "Selin Aktaş", Gano = 2.94m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011007", SifreHash = "AQAAAAIAAYagAAAAEAogJFsVvXnBSBxpM38Zu4IX2d0JO0jDajJolOPv0NPyVAiU5GOedAZ7RimYzKi8rA==", AdSoyad = "Burak Özkan", Gano = 3.61m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011008", SifreHash = "AQAAAAIAAYagAAAAEDzX/CYDcta/rEptaMtg56H6w9OwHrq/QBmGZBABSlbzIhXoUQoD9pgvUHVHiO6Tow==", AdSoyad = "Büşra Kılıç", Gano = 2.41m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011009", SifreHash = "AQAAAAIAAYagAAAAEPJEYFcejDfq35/+8UkJCGeM887u8txQF9sc+w2P4YNidJtT6xHnpDOLQ9TtTBOJSg==", AdSoyad = "Yusuf Çetin", Gano = 3.05m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011010", SifreHash = "AQAAAAIAAYagAAAAEAb0iwGdSGeXo5T4eALq1Be79mSVrq4EbqKCiFDOh0GC8i4PDt/eSl1Ukr6ceuXeOg==", AdSoyad = "Deniz Korkmaz", Gano = 3.37m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011011", SifreHash = "AQAAAAIAAYagAAAAEAsk2NujX1eRrKxXnc6PWVdYeOt9Wry42yTD3dEWmxGFDghFTY5rlLkc0DFr8r5fBw==", AdSoyad = "Ceren Aydemir", Gano = 3.74m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011012", SifreHash = "AQAAAAIAAYagAAAAED0UMgrRsp/+YTXkXMJyBOxUBI7Dl+/BKTvFccQse5JAuRKFNmhS7jR2m+ja57A3bQ==", AdSoyad = "Oğuzhan Polat", Gano = 2.78m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011013", SifreHash = "AQAAAAIAAYagAAAAEPQVk0OLp2tf2WKBBnK8HO+I993TnOtoLwjSdLSsuUtmDHmvuWXe/Na+IDDN+owFQQ==", AdSoyad = "İrem Bulut", Gano = 3.19m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011014", SifreHash = "AQAAAAIAAYagAAAAEK8lQK7YejskdnpwPNNnwq5cb9y4YLlewjHjE8QDBwyezWZAQVsXxHBFGOp6mwNmjA==", AdSoyad = "Kerem Şimşek", Gano = 2.96m, Bolum = bolum, DanismanId = 1 },
            new Ogrenci { OgrenciNo = "22118011015", SifreHash = "AQAAAAIAAYagAAAAEFWwF5ree2GHyc45rUDxT3P/Hretwy8x1dwGh8SDoXoOftZsnVMZUmKdo8e5Fl9fmw==", AdSoyad = "Nazlı Erdem", Gano = 3.52m, Bolum = bolum, DanismanId = 1 }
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
