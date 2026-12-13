-- =====================================================================
-- MezuniyetOtomasyonuDb örnek sorgular
-- Çalıştırma: SSMS'te F5, VS Code (mssql eklentisi) ile Ctrl+Shift+E.
-- Tek bir sorguyu seçip çalıştırırsanız yalnızca o sorgu çalışır.
-- Not: Durum/Tip/Rol gibi enum alanları veritabanında metin olarak tutulur
-- (ör. 'MezunEdildi', 'Sonlandirildi'), bu yüzden sonuçlar doğrudan okunabilir.
-- =====================================================================

USE MezuniyetOtomasyonuDb;
GO


-- 1) Veritabanındaki tüm tablolar (EF Core migration geçmişi tablosu dahil)
SELECT TABLE_NAME AS Tablo
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;


-- 2) Öğrenciler: numara, ad soyad, GANO ve bölüm (GANO'ya göre yüksekten düşüğe)
SELECT OgrenciNo, AdSoyad, Gano, Bolum
FROM Ogrenciler
ORDER BY Gano DESC, AdSoyad;


-- 3) Başvurular ve güncel durumları (en yeni başvuru üstte)
SELECT BasvuruId, OgrenciNo, OturumId, Durum, OlusturmaTarihi
FROM Basvurular
ORDER BY OlusturmaTarihi DESC;

-- 3b) Başvuruların duruma göre dağılımı (rapor ekranındaki tablonun SQL karşılığı)
SELECT Durum, COUNT(*) AS Adet
FROM Basvurular
GROUP BY Durum
ORDER BY Adet DESC;


-- 4) Danışman kararları: hangi danışman, hangi öğrencinin başvurusuna, ne karar verdi ve gerekçesi
SELECT d.KararId, d.BasvuruId, o.AdSoyad AS Ogrenci, k.AdSoyad AS Danisman,
       d.Karar, d.Gerekce, d.KararTarihi
FROM DanismanKararlari d
JOIN Kullanicilar k ON k.KullaniciId = d.DanismanId
JOIN Basvurular b   ON b.BasvuruId = d.BasvuruId
JOIN Ogrenciler o   ON o.OgrenciNo = b.OgrenciNo
ORDER BY d.KararTarihi DESC;


-- 5) Komisyon oyları - üye başına özet: her üyenin kaç onay / ret oyu verdiği
SELECT k.AdSoyad AS KomisyonUyesi,
       COUNT(oy.OyId) AS ToplamOy,
       SUM(CASE WHEN oy.Karar = 'Onay' THEN 1 ELSE 0 END) AS Onay,
       SUM(CASE WHEN oy.Karar = 'Ret'  THEN 1 ELSE 0 END) AS Ret
FROM Kullanicilar k
LEFT JOIN KomisyonOylari oy ON oy.UyeId = k.KullaniciId
WHERE k.Rol = 'KomisyonUyesi'
GROUP BY k.KullaniciId, k.AdSoyad
ORDER BY ToplamOy DESC, k.AdSoyad;

-- 5b) Komisyon oyları - ayrıntı: hangi üye, hangi öğrencinin başvurusuna, ne oy verdi
SELECT oy.BasvuruId, o.AdSoyad AS Ogrenci, k.AdSoyad AS KomisyonUyesi, oy.Karar, oy.KararTarihi
FROM KomisyonOylari oy
JOIN Kullanicilar k ON k.KullaniciId = oy.UyeId
JOIN Basvurular b   ON b.BasvuruId = oy.BasvuruId
JOIN Ogrenciler o   ON o.OgrenciNo = b.OgrenciNo
ORDER BY oy.BasvuruId, oy.KararTarihi;


-- 6) Mezunlar: mezun kaydı (mezuniyet anındaki bilgilerin kopyası) ve mezun olduğu oturum
SELECT m.OgrenciNo, m.AdSoyad, m.Bolum, m.Gano, t.PlanlananTarih AS OturumTarihi, t.Tip AS OturumTipi, m.MezuniyetTarihi
FROM Mezunlar m
JOIN Oturumlar t ON t.OturumId = m.OturumId
ORDER BY m.MezuniyetTarihi, m.AdSoyad;


-- 7) Oturumlar ve durumları: her oturumdaki başvuru ve mezun sayısıyla
SELECT t.OturumId, t.PlanlananTarih, t.Tip, t.Durum, t.SonlandirmaTarihi,
       (SELECT COUNT(*) FROM Basvurular b WHERE b.OturumId = t.OturumId) AS BasvuruSayisi,
       (SELECT COUNT(*) FROM Mezunlar m   WHERE m.OturumId = t.OturumId) AS MezunSayisi
FROM Oturumlar t
ORDER BY t.PlanlananTarih;


-- 8) İşlem logları - son 20 kayıt (izlenebilirlik: kim, ne zaman, hangi işlemi yaptı)
--    KullaniciId boşsa işlemi öğrenci ya da otomatik görev yapmıştır.
SELECT TOP 20 l.LogId, l.Tarih, l.Islem, l.OgrenciNo, l.BasvuruId,
       COALESCE(k.AdSoyad, N'(öğrenci / otomatik)') AS Kim, l.Detay
FROM IslemLoglari l
LEFT JOIN Kullanicilar k ON k.KullaniciId = l.KullaniciId
ORDER BY l.Tarih DESC, l.LogId DESC;


-- 9) Tabloların ilişkili olduğunu gösteren JOIN: başvuru + öğrenci + danışman + oturum birlikte
--    Basvurular.OgrenciNo -> Ogrenciler, Ogrenciler.DanismanId -> Kullanicilar, Basvurular.OturumId -> Oturumlar (yabancı anahtarlar)
SELECT b.BasvuruId,
       o.OgrenciNo, o.AdSoyad AS Ogrenci, o.Gano,
       d.AdSoyad AS Danisman,
       b.Durum AS BasvuruDurumu,
       t.PlanlananTarih AS OturumTarihi, t.Tip AS OturumTipi, t.Durum AS OturumDurumu
FROM Basvurular b
JOIN Ogrenciler o       ON o.OgrenciNo = b.OgrenciNo
LEFT JOIN Kullanicilar d ON d.KullaniciId = o.DanismanId
LEFT JOIN Oturumlar t    ON t.OturumId = b.OturumId
ORDER BY t.PlanlananTarih, o.AdSoyad;


-- 10) Aynı öğrenci iki kez mezun olamaz (Mezunlar.OgrenciNo UNIQUE)

-- 10a) Kuralı sağlayan benzersiz indeks: IX_Mezunlar_OgrenciNo, is_unique = 1
SELECT i.name AS Indeks, i.is_unique AS Benzersiz, c.name AS Kolon
FROM sys.indexes i
JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
JOIN sys.columns c        ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE i.object_id = OBJECT_ID('Mezunlar') AND i.is_unique = 1 AND i.is_primary_key = 0;

-- 10b) Kontrol: birden fazla mezun kaydı olan öğrenci var mı? (Boş sonuç = kural sağlanıyor)
SELECT OgrenciNo, COUNT(*) AS KayitSayisi
FROM Mezunlar
GROUP BY OgrenciNo
HAVING COUNT(*) > 1;

-- 10c) Kanıt: var olan bir mezunu ikinci kez eklemeyi dener. Veritabanı reddeder
--      (hata 2601: duplicate key ... 'IX_Mezunlar_OgrenciNo'). İşlem her durumda geri alınır; veri değişmez.
BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO Mezunlar (OgrenciNo, AdSoyad, OturumId, MezuniyetTarihi)
    SELECT TOP 1 OgrenciNo, AdSoyad, OturumId, MezuniyetTarihi
    FROM Mezunlar;

    -- Buraya yalnızca tablo boşsa (0 satır) ya da kural yoksa (1 satır eklendi) gelinir.
    DECLARE @eklenen INT = @@ROWCOUNT;
    ROLLBACK TRANSACTION;
    SELECT CASE WHEN @eklenen = 0
                THEN N'Tablo boş; denenecek mezun yok.'
                ELSE N'UYARI: tekrar kayıt eklenebildi, UNIQUE kural eksik! (işlem geri alındı)'
           END AS Sonuc;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    SELECT ERROR_NUMBER() AS HataNo, ERROR_MESSAGE() AS Hata;
END CATCH;


-- 11) İsimle arama (Türkçe karakterler için N öneki gerekir)
SELECT OgrenciNo, AdSoyad, Gano, Bolum
FROM Ogrenciler
WHERE AdSoyad LIKE N'%Göktürk%';
