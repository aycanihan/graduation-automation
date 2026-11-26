-- MezuniyetOtomasyonuDb örnek sorgular
-- Çalıştırmak için: Ctrl+Shift+E (bir sorguyu seçip basarsan sadece o çalışır)

-- Tablolar
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES ORDER BY TABLE_NAME;

-- Oturumlar
SELECT OturumId, PlanlananTarih, Tip, Durum
FROM Oturumlar
ORDER BY PlanlananTarih;

-- Başvurular, öğrenci adı ve oturum tarihiyle
SELECT b.BasvuruId, o.OgrenciNo, o.AdSoyad, b.Durum, t.PlanlananTarih AS OturumTarihi
FROM Basvurular b
JOIN Ogrenciler o ON o.OgrenciNo = b.OgrenciNo
LEFT JOIN Oturumlar t ON t.OturumId = b.OturumId;

-- İsimle arama (Türkçe karakterler için N öneki)
SELECT * FROM Ogrenciler WHERE AdSoyad LIKE N'%Yalçın%';
