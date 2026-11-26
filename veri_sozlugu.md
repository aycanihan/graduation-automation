# Veritabanı Veri Sözlüğü – MezuniyetOtomasyonu

Kaynaklar: `Models/*.cs`, `Data/ApplicationDbContext.cs` ve `Migrations/ApplicationDbContextModelSnapshot.cs`. Veritabanı SQL Server (LocalDB) üzerinde çalışır ve EF Core Code-First ile oluşturulur.

Genel kurallar:
- Enum alanlar veritabanında okunabilir metin (`nvarchar`) olarak tutulur (`HasConversion<string>()`).
- Tüm yabancı anahtarlarda silme davranışı **Restrict**'tir. Cascade delete kapalıdır.
- `int` PK'ler IDENTITY (otomatik artan) alanlardır. Bunun tek istisnası `Ogrenciler.OgrenciNo`'dur: doğal anahtar olarak elle verilir.
- "Boş olabilir" sütunu, alanın NULL değer alıp alamayacağını gösterir.

## 1. Kullanicilar

Personel (danışman, komisyon üyesi, bölüm başkanı, bölüm sekreteri) hesapları.

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| KullaniciId | int, IDENTITY | **PK** |
| AdSoyad | nvarchar(150), zorunlu | Unvanla birlikte ad soyad |
| Unvan | nvarchar(50), boş olabilir | Akademik unvan (Prof. Dr., Doç. Dr. …) |
| Eposta | nvarchar(150), zorunlu | **Unique index** |
| SifreHash | nvarchar(256), boş olabilir | Şifre özeti (şu an mock giriş; kullanılmıyor) |
| Rol | nvarchar(30), zorunlu | Enum `KullaniciRol`: Danisman, KomisyonUyesi, BolumBaskani, BolumSekreteri |
| Aktif | bit | Yalnızca aktif kullanıcılar giriş yapabilir ve oy sayısına dahil edilir |
| OlusturmaTarihi | datetime2 | Kayıt tarihi |

## 2. Ogrenciler

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| OgrenciNo | nvarchar(20) | **PK** (doğal anahtar) |
| AdSoyad | nvarchar(150), zorunlu | |
| Gano | decimal(3,2), boş olabilir | Genel not ortalaması |
| Bolum | nvarchar(150), boş olabilir | |
| DanismanId | int, boş olabilir | **FK → Kullanicilar.KullaniciId** |
| CalismaDurumu | nvarchar(20), boş olabilir | Enum `CalismaDurumu`: Calisiyor, Calismiyor |
| CalistigiYer | nvarchar(200), boş olabilir | Yalnızca "Calisiyor" seçildiğinde zorunludur |
| Eposta | nvarchar(150), boş olabilir | İletişim e-postası (başvuru için zorunlu) |
| Telefon | nvarchar(20), boş olabilir | `05XXXXXXXXX` biçiminde normalize edilir (başvuru için zorunlu) |
| GuncellenmeTarihi | datetime2, boş olabilir | İletişim bilgilerinin son güncellenme tarihi |

## 3. Oturumlar

Mezuniyet oturumları (ayın ortası / ay sonu).

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| OturumId | int, IDENTITY | **PK** |
| PlanlananTarih | date | Oturum tarihi |
| Tip | nvarchar(20), zorunlu | Enum `OturumTipi`: AyinOrtasi, AySonu |
| Durum | nvarchar(20), zorunlu | Enum `OturumDurumu`: Planli, Acik, Sonlandirildi |
| SonlandirmaTarihi | datetime2, boş olabilir | Liste oluşturulup oturumun kapatıldığı an |
| SonlandiranId | int, boş olabilir | **FK → Kullanicilar.KullaniciId** (oturumu kapatan bölüm başkanı) |

## 4. Basvurular

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| BasvuruId | int, IDENTITY | **PK** |
| OgrenciNo | nvarchar(20), zorunlu | **FK → Ogrenciler.OgrenciNo** |
| OturumId | int, boş olabilir | **FK → Oturumlar.OturumId** (ileri tarihli en yakın planlı oturum) |
| OlusturmaTarihi | datetime2 | Başvuru tarihi |
| MezuniyetUygun | bit, boş olabilir | Mezuniyete uygunluk bilgisi (henüz girilmemişse NULL) |
| Durum | nvarchar(30), zorunlu | Enum `BasvuruDurumu`: Taslak, Basvuruldu, DanismanIncelemesinde, DanismanIadeEtti, DanismanReddetti, KomisyonIncelemesinde, KomisyonOnayladi, ListeyeEklendi, MezunEdildi |

## 5. DanismanKararlari

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| KararId | int, IDENTITY | **PK** |
| BasvuruId | int | **FK → Basvurular.BasvuruId** |
| DanismanId | int | **FK → Kullanicilar.KullaniciId** |
| Karar | nvarchar(10), zorunlu | Enum `DanismanKararTuru`: Onay, Iade, Ret |
| Gerekce | nvarchar(1000), boş olabilir | İade ve ret için zorunlu (kural controller'da) |
| KararTarihi | datetime2 | |

## 6. KomisyonOylari

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| OyId | int, IDENTITY | **PK** |
| BasvuruId | int | **FK → Basvurular.BasvuruId**. **Unique (BasvuruId, UyeId)**: bir üye bir başvuruya tek oy verir |
| UyeId | int | **FK → Kullanicilar.KullaniciId** (komisyon üyesi) |
| Karar | nvarchar(10), zorunlu | Enum `KomisyonKararTuru`: Onay, Ret |
| Aciklama | nvarchar(1000), boş olabilir | |
| KararTarihi | datetime2 | |

## 7. MezuniyetListeleri

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| ListeId | int, IDENTITY | **PK** |
| OturumId | int | **FK → Oturumlar.OturumId** |
| OlusturmaTarihi | datetime2 | |
| OlusturanId | int, boş olabilir | **FK → Kullanicilar.KullaniciId** (listeyi oluşturan bölüm başkanı) |

## 8. MezuniyetListesiOgrencileri

Liste ile öğrenci arasındaki çoka-çok ilişkiyi kuran ara tablo.

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| ListeId | int | **PK (bileşik)**, **FK → MezuniyetListeleri.ListeId** |
| OgrenciNo | nvarchar(20) | **PK (bileşik)**, **FK → Ogrenciler.OgrenciNo** |

## 9. Mezunlar

Mezun edilen öğrencinin mezuniyet anındaki bilgilerinin anlık kopyası.

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| MezunId | int, IDENTITY | **PK** |
| OgrenciNo | nvarchar(20), zorunlu | **FK → Ogrenciler.OgrenciNo**. **Unique index** (1–1 ilişki) |
| AdSoyad | nvarchar(150), zorunlu | |
| Bolum | nvarchar(150), boş olabilir | |
| Gano | decimal(3,2), boş olabilir | |
| CalismaDurumu | nvarchar(20), boş olabilir | Enum `CalismaDurumu` |
| CalistigiYer | nvarchar(200), boş olabilir | |
| Eposta | nvarchar(150), boş olabilir | |
| Telefon | nvarchar(20), boş olabilir | |
| OturumId | int | **FK → Oturumlar.OturumId** (mezun olduğu oturum) |
| MezuniyetTarihi | datetime2 | Oturumun planlanan tarihi |

## 10. IslemLoglari

Denetim (audit) kayıtları.

| Alan | Tip | Açıklama/Anahtar |
|---|---|---|
| LogId | bigint, IDENTITY | **PK** |
| BasvuruId | int, boş olabilir | **FK → Basvurular.BasvuruId** |
| KullaniciId | int, boş olabilir | **FK → Kullanicilar.KullaniciId** (NULL ise işlemi öğrenci yapmıştır) |
| OgrenciNo | nvarchar(20), boş olabilir | **Bilinçli olarak FK değil**: öğrenci kaydı değişse de log korunur |
| Islem | nvarchar(100), zorunlu | İşlem adı (ör. "Danışman başvuruyu onayladı") |
| Detay | nvarchar(max), boş olabilir | Durum geçişi, gerekçe, oy sayısı vb. |
| Tarih | datetime2 | |

## Tablolar arası ilişkiler

| FK alanı | Hedef tablo | İlişki |
|---|---|---|
| Ogrenciler.DanismanId | Kullanicilar.KullaniciId | Bir danışmanın birden çok öğrencisi olur (1–N, isteğe bağlı) |
| Oturumlar.SonlandiranId | Kullanicilar.KullaniciId | Bir kullanıcı birden çok oturumu sonlandırabilir (1–N, isteğe bağlı) |
| Basvurular.OgrenciNo | Ogrenciler.OgrenciNo | Bir öğrencinin birden çok başvurusu olabilir (1–N) |
| Basvurular.OturumId | Oturumlar.OturumId | Bir oturumda birden çok başvuru olur (1–N, isteğe bağlı) |
| DanismanKararlari.BasvuruId | Basvurular.BasvuruId | Bir başvuruya birden çok danışman kararı verilebilir, ör. iade sonrası (1–N) |
| DanismanKararlari.DanismanId | Kullanicilar.KullaniciId | 1–N |
| KomisyonOylari.BasvuruId | Basvurular.BasvuruId | 1–N, üye başına en fazla bir oy |
| KomisyonOylari.UyeId | Kullanicilar.KullaniciId | 1–N |
| MezuniyetListeleri.OturumId | Oturumlar.OturumId | 1–N |
| MezuniyetListeleri.OlusturanId | Kullanicilar.KullaniciId | 1–N, isteğe bağlı |
| MezuniyetListesiOgrencileri.ListeId | MezuniyetListeleri.ListeId | Liste ile Öğrenci arasında N–N (ara tablo) |
| MezuniyetListesiOgrencileri.OgrenciNo | Ogrenciler.OgrenciNo | Liste ile Öğrenci arasında N–N (ara tablo) |
| Mezunlar.OgrenciNo | Ogrenciler.OgrenciNo | 1–1 (unique) |
| Mezunlar.OturumId | Oturumlar.OturumId | 1–N |
| IslemLoglari.BasvuruId | Basvurular.BasvuruId | 1–N, isteğe bağlı |
| IslemLoglari.KullaniciId | Kullanicilar.KullaniciId | 1–N, isteğe bağlı |

Toplam 16 yabancı anahtar vardır. `Kullanicilar` tablosu 6 farklı FK tarafından referans alınan merkezi tablodur.
