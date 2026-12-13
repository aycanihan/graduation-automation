using System.Globalization;
using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Services;

// Uygulama açılışında (migration'lardan sonra, arka plan görevleri başlamadan önce) çalışır.
// Veritabanında hiç başvuru ve mezun yoksa raporların ve panellerin dolu görünmesi için tutarlı demo verisi ekler:
// birkaç oturuma dağılmış mezunlar + danışmanda/komisyonda bekleyen ve reddedilmiş başvurular.
// Veri varsa hiçbir şeye dokunmaz. Tamamı tek transaction'da yazılır: ya hepsi ya hiçbiri.
public class DemoVeriInitializer
{
    private const int DanismanId = 1;
    private const int BaskanId = 7;
    private static readonly int[] KomisyonUyeleri = { 2, 3, 4, 5, 6 };

    private record MezuniyetGrubu(DateOnly Tarih, OturumTipi Tip, string[] OgrenciNolar);

    // Grafik birden çok oturuma dağılsın diye mezunlar dört GEÇMİŞ oturuma bölünür
    // (ileri tarihli oturumlar kapatılmaz; bkz. YukleAsync içindeki tarih kontrolü).
    private static readonly MezuniyetGrubu[] Mezuniyetler =
    {
        new(new DateOnly(2026, 10, 15), OturumTipi.AyinOrtasi, new[] { "22118011045", "22118011003" }),
        new(new DateOnly(2026, 10, 31), OturumTipi.AySonu, new[] { "22118011005", "22118011007", "22118011010" }),
        new(new DateOnly(2026, 11, 15), OturumTipi.AyinOrtasi, new[] { "22118011011", "22118011012" }),
        new(new DateOnly(2026, 11, 30), OturumTipi.AySonu, new[] { "22118011013", "22118011014" })
    };

    // Komisyonda bekleyen başvurular ve aldıkları (eşiğin altındaki) onay oyu sayısı.
    private static readonly (string OgrenciNo, int OySayisi)[] KomisyondaBekleyenler =
    {
        ("22118011002", 2),
        ("22118011009", 1)
    };

    private static readonly string[] DanismandaBekleyenler = { "22118011006", "22118011015" };

    private const string ReddedilenOgrenci = "22118011008";
    private const string RetGerekcesi =
        "Zorunlu derslerden Bitirme Projesi II tamamlanmamış; AKTS kredisi mezuniyet için yetersiz (234/240).";

    private static readonly string[] IsYerleri = { "Aselsan, Ankara", "Havelsan, Ankara", "Trendyol, İstanbul", "Konya Teknokent" };

    private readonly ApplicationDbContext _db;
    private readonly MezuniyetService _mezuniyet;
    private readonly ILogger<DemoVeriInitializer> _logger;

    public DemoVeriInitializer(ApplicationDbContext db, MezuniyetService mezuniyet, ILogger<DemoVeriInitializer> logger)
    {
        _db = db;
        _mezuniyet = mezuniyet;
        _logger = logger;
    }

    public async Task YukleAsync(CancellationToken ct = default)
    {
        if (await _db.Basvurular.AnyAsync(ct) || await _db.Mezunlar.AnyAsync(ct))
        {
            _logger.LogInformation("Veritabanında başvuru/mezun var; demo veri eklenmedi.");
            return;
        }

        var gerekliNolar = Mezuniyetler.SelectMany(m => m.OgrenciNolar)
            .Concat(KomisyondaBekleyenler.Select(k => k.OgrenciNo))
            .Concat(DanismandaBekleyenler)
            .Append(ReddedilenOgrenci)
            .ToList();

        var ogrenciler = await _db.Ogrenciler
            .Where(o => gerekliNolar.Contains(o.OgrenciNo))
            .ToDictionaryAsync(o => o.OgrenciNo, ct);

        var gerekliPersonel = KomisyonUyeleri.Append(DanismanId).Append(BaskanId).ToList();
        var personelSayisi = await _db.Kullanicilar.CountAsync(k => gerekliPersonel.Contains(k.KullaniciId), ct);

        // Seed beklenenden farklıysa (öğrenci/personel eksik) yarım veri üretmek yerine hiç eklenmez.
        if (ogrenciler.Count != gerekliNolar.Count || personelSayisi != gerekliPersonel.Count)
        {
            _logger.LogWarning("Demo veri için gereken öğrenci/personel seed'de bulunamadı; demo veri eklenmedi.");
            return;
        }

        var toplamUye = await _db.Kullanicilar.CountAsync(k => k.Rol == KullaniciRol.KomisyonUyesi && k.Aktif, ct);

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        var sira = 0;

        // 1) Mezuniyetler: her oturum için onaylı başvurular hazırlanır, liste ortak servisle oluşturulur.
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var eklenenMezun = 0;
        var eklenenOturum = 0;

        foreach (var grup in Mezuniyetler)
        {
            // Tarihi henüz gelmemiş oturum demo için kapatılmaz (gelecekteki oturum "Sonlandırıldı" görünmesin).
            if (grup.Tarih >= bugun)
            {
                _logger.LogWarning("Demo veri: {Tarih} oturumu henüz geçmedi, bu gruptaki mezunlar atlandı.", grup.Tarih);
                continue;
            }

            var oturum = await OturumGetirVeyaOlustur(grup.Tarih, grup.Tip, ct);
            if (oturum.Durum != OturumDurumu.Planli)
            {
                _logger.LogWarning("Demo veri: {Tarih} oturumu planlı değil, bu gruptaki mezunlar atlandı.", grup.Tarih);
                continue;
            }

            var oturumTarihi = grup.Tarih.ToDateTime(new TimeOnly(10, 0));
            foreach (var no in grup.OgrenciNolar)
            {
                var ogrenci = ogrenciler[no];
                var basvuruTarihi = oturumTarihi.AddDays(-21);
                IletisimDoldur(ogrenci, sira++, basvuruTarihi.AddDays(-1));

                var basvuru = BasvuruOlustur(ogrenci, oturum, basvuruTarihi, BasvuruDurumu.KomisyonOnayladi);
                DanismanKarariEkle(basvuru, DanismanKararTuru.Onay, null, BasvuruDurumu.KomisyonIncelemesinde, basvuruTarihi.AddDays(5));

                // Eşiğe (3 onay) ulaşan oylar; üyeler öğrenciden öğrenciye değişir.
                var uyeler = Enumerable.Range(0, BasvuruKurallari.KomisyonOnayEsigi)
                    .Select(i => KomisyonUyeleri[(sira + i) % KomisyonUyeleri.Length])
                    .ToArray();
                for (var i = 0; i < uyeler.Length; i++)
                {
                    KomisyonOyuEkle(basvuru, uyeler[i], i + 1, toplamUye, basvuruTarihi.AddDays(9 + i));
                }

                Log(basvuru, uyeler[^1], "Komisyon başvuruyu onayladı",
                    $"Durum: {BasvuruDurumu.KomisyonIncelemesinde} -> {BasvuruDurumu.KomisyonOnayladi}. Onay: {uyeler.Length}/{toplamUye}",
                    basvuruTarihi.AddDays(9 + uyeler.Length - 1));
            }

            await _db.SaveChangesAsync(ct);

            // Liste oluşturma mantığı controller ve otomatik görevle aynı: Mezun + Liste + ListeÖğrenci + durumlar + loglar.
            var listeOncesi = DateTime.Now;
            var sonuc = await _mezuniyet.ListeOlusturAsync(oturum.OturumId, BaskanId, ct);
            if (sonuc.Durum != ListeOlusturmaDurumu.Olusturuldu)
            {
                throw new InvalidOperationException($"Demo veri: {grup.Tarih} oturumu için liste oluşturulamadı ({sonuc.Durum}).");
            }

            eklenenMezun += sonuc.YeniMezun;
            eklenenOturum++;

            // Liste "şimdi" yerine oturum günü oluşturulmuş gibi tarihlenir: panel/rapor gerçekçi görünür ve
            // "Bu dönem" kartı sonradan otomatik kapanan boş oturumlara kaymaz.
            var sonlandirma = grup.Tarih.ToDateTime(new TimeOnly(16, 0));
            await _db.Oturumlar.Where(o => o.OturumId == oturum.OturumId)
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.SonlandirmaTarihi, sonlandirma), ct);
            await _db.MezuniyetListeleri.Where(l => l.OturumId == oturum.OturumId)
                .ExecuteUpdateAsync(s => s.SetProperty(l => l.OlusturmaTarihi, sonlandirma), ct);
            await _db.IslemLoglari.Where(l => l.Tarih >= listeOncesi)
                .ExecuteUpdateAsync(s => s.SetProperty(l => l.Tarih, sonlandirma), ct);
        }

        // 2) Süreçteki başvurular en yakın ileri tarihli planlı oturuma bağlanır (öğrencinin başvuru kuralıyla aynı).
        await _mezuniyet.IleriOturumlariHazirlaAsync(2, ct);
        var ileriOturum = await _db.Oturumlar
            .Where(o => o.Durum == OturumDurumu.Planli && o.PlanlananTarih > bugun)
            .OrderBy(o => o.PlanlananTarih)
            .FirstOrDefaultAsync(ct);

        var simdi = DateTime.Now;

        foreach (var (no, oySayisi) in KomisyondaBekleyenler)
        {
            var ogrenci = ogrenciler[no];
            var basvuruTarihi = simdi.AddDays(-8);
            IletisimDoldur(ogrenci, sira++, basvuruTarihi.AddDays(-1));

            var basvuru = BasvuruOlustur(ogrenci, ileriOturum, basvuruTarihi, BasvuruDurumu.KomisyonIncelemesinde);
            DanismanKarariEkle(basvuru, DanismanKararTuru.Onay, null, BasvuruDurumu.KomisyonIncelemesinde, basvuruTarihi.AddDays(2));
            for (var i = 0; i < oySayisi; i++)
            {
                KomisyonOyuEkle(basvuru, KomisyonUyeleri[(sira + i) % KomisyonUyeleri.Length], i + 1, toplamUye, basvuruTarihi.AddDays(4 + i));
            }
        }

        foreach (var no in DanismandaBekleyenler)
        {
            var ogrenci = ogrenciler[no];
            var basvuruTarihi = simdi.AddDays(-3);
            IletisimDoldur(ogrenci, sira++, basvuruTarihi.AddDays(-1));
            BasvuruOlustur(ogrenci, ileriOturum, basvuruTarihi, BasvuruDurumu.Basvuruldu);
        }

        {
            var ogrenci = ogrenciler[ReddedilenOgrenci];
            var basvuruTarihi = simdi.AddDays(-12);
            IletisimDoldur(ogrenci, sira++, basvuruTarihi.AddDays(-1));
            var basvuru = BasvuruOlustur(ogrenci, ileriOturum, basvuruTarihi, BasvuruDurumu.DanismanReddetti);
            DanismanKarariEkle(basvuru, DanismanKararTuru.Ret, RetGerekcesi, BasvuruDurumu.DanismanReddetti, basvuruTarihi.AddDays(3));
        }

        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        _logger.LogInformation(
            "Demo veri eklendi: {Mezun} mezun ({Oturum} oturum), {Komisyon} komisyonda, {Danisman} danışmanda, 1 reddedilmiş başvuru.",
            eklenenMezun, eklenenOturum,
            KomisyondaBekleyenler.Length, DanismandaBekleyenler.Length);
    }

    private async Task<Oturum> OturumGetirVeyaOlustur(DateOnly tarih, OturumTipi tip, CancellationToken ct)
    {
        var oturum = await _db.Oturumlar.FirstOrDefaultAsync(o => o.PlanlananTarih == tarih, ct);
        if (oturum is not null)
        {
            return oturum;
        }

        oturum = new Oturum { PlanlananTarih = tarih, Tip = tip, Durum = OturumDurumu.Planli };
        _db.Oturumlar.Add(oturum);
        await _db.SaveChangesAsync(ct);
        return oturum;
    }

    // Başvuru yapabilmek için gereken iletişim bilgileri (öğrencinin "Bilgilerini tamamla" adımı).
    private static void IletisimDoldur(Ogrenci ogrenci, int sira, DateTime tarih)
    {
        if (ogrenci.CalismaDurumu is not null && ogrenci.Eposta is not null && ogrenci.Telefon is not null)
        {
            return;
        }

        var calisiyor = sira % 3 == 0;
        ogrenci.CalismaDurumu = calisiyor ? CalismaDurumu.Calisiyor : CalismaDurumu.Calismiyor;
        ogrenci.CalistigiYer = calisiyor ? IsYerleri[sira / 3 % IsYerleri.Length] : null;
        ogrenci.Eposta = $"{AsciiAd(ogrenci.AdSoyad)}@gmail.com";
        ogrenci.Telefon = $"0532{(1110000 + sira * 137):D7}";
        ogrenci.GuncellenmeTarihi = tarih;
    }

    private static string AsciiAd(string adSoyad)
    {
        var harfler = adSoyad.ToLower(CultureInfo.GetCultureInfo("tr-TR"))
            .Replace('ç', 'c').Replace('ğ', 'g').Replace('ı', 'i')
            .Replace('ö', 'o').Replace('ş', 's').Replace('ü', 'u');
        return string.Join('.', harfler.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    private Basvuru BasvuruOlustur(Ogrenci ogrenci, Oturum? oturum, DateTime tarih, BasvuruDurumu durum)
    {
        var basvuru = new Basvuru
        {
            OgrenciNo = ogrenci.OgrenciNo,
            OturumId = oturum?.OturumId,
            OlusturmaTarihi = tarih,
            Durum = durum
        };
        _db.Basvurular.Add(basvuru);

        Log(basvuru, null, "Mezuniyet başvurusu oluşturuldu",
            oturum is null
                ? "Planlı oturum bulunamadı; oturum atanmadı."
                : $"Oturum: {oturum.PlanlananTarih.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)} ({oturum.Tip})",
            tarih);
        return basvuru;
    }

    private void DanismanKarariEkle(Basvuru basvuru, DanismanKararTuru karar, string? gerekce, BasvuruDurumu yeniDurum, DateTime tarih)
    {
        basvuru.DanismanKararlari.Add(new DanismanKarar
        {
            DanismanId = DanismanId,
            Karar = karar,
            Gerekce = gerekce,
            KararTarihi = tarih
        });

        var islem = karar == DanismanKararTuru.Onay ? "Danışman başvuruyu onayladı" : "Danışman başvuruyu reddetti";
        Log(basvuru, DanismanId, islem,
            $"Durum: {BasvuruDurumu.Basvuruldu} -> {yeniDurum}" + (gerekce is null ? "" : $". Gerekçe: {gerekce}"),
            tarih);
    }

    private void KomisyonOyuEkle(Basvuru basvuru, int uyeId, int onaySayisi, int toplamUye, DateTime tarih)
    {
        basvuru.KomisyonOylari.Add(new KomisyonOy
        {
            UyeId = uyeId,
            Karar = KomisyonKararTuru.Onay,
            KararTarihi = tarih
        });
        Log(basvuru, uyeId, "Komisyon üyesi onay oyu verdi", $"Onay: {onaySayisi}/{toplamUye}", tarih);
    }

    private void Log(Basvuru basvuru, int? kullaniciId, string islem, string detay, DateTime tarih) =>
        _db.IslemLoglari.Add(new IslemLog
        {
            Basvuru = basvuru,
            KullaniciId = kullaniciId,
            OgrenciNo = basvuru.OgrenciNo,
            Islem = islem,
            Detay = detay,
            Tarih = tarih
        });
}
