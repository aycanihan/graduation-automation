using System.Globalization;
using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Services;

public enum ListeOlusturmaDurumu
{
    Olusturuldu,
    OturumBulunamadi,
    ZatenOlusturulmus
}

public record ListeOlusturmaSonucu(ListeOlusturmaDurumu Durum, int ListedekiSayisi = 0, int YeniMezun = 0, int Atlanan = 0);

// Mezuniyet listesi oluşturma ve oturum planlama kuralları tek yerde durur:
// hem bölüm başkanının elle "Listeyi oluştur" işlemi hem de otomatik arka plan görevi bu sınıfı kullanır.
public class MezuniyetService
{
    private const string OtomatikNotu = " (otomatik görev)";

    private readonly ApplicationDbContext _db;

    public MezuniyetService(ApplicationDbContext db)
    {
        _db = db;
    }

    private static string TarihMetni(DateOnly tarih) => tarih.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    /// <summary>
    /// Oturuma bağlı, komisyonca onaylanmış başvuruları mezun eder, listeyi oluşturur ve oturumu sonlandırır.
    /// <paramref name="kullaniciId"/> null ise işlem otomatik görev tarafından yapılmış sayılır.
    /// </summary>
    public async Task<ListeOlusturmaSonucu> ListeOlusturAsync(int oturumId, int? kullaniciId, CancellationToken ct = default)
    {
        var oturum = await _db.Oturumlar.AsNoTracking().FirstOrDefaultAsync(o => o.OturumId == oturumId, ct);
        if (oturum is null)
        {
            return new ListeOlusturmaSonucu(ListeOlusturmaDurumu.OturumBulunamadi);
        }

        if (oturum.Durum != OturumDurumu.Planli)
        {
            return new ListeOlusturmaSonucu(ListeOlusturmaDurumu.ZatenOlusturulmus);
        }

        var simdi = DateTime.Now;
        var not = kullaniciId is null ? OtomatikNotu : "";

        // Liste, mezun kayıtları, durum değişiklikleri ve loglar ya hep birlikte yazılır ya hiç.
        // Çağıran zaten bir transaction açmışsa (ör. demo veri yükleyici) onun içinde çalışılır;
        // yoksa burada açılır ve burada commit edilir.
        await using var tx = _db.Database.CurrentTransaction is null
            ? await _db.Database.BeginTransactionAsync(ct)
            : null;

        // Önce oturum koşullu olarak kapatılır: elle işlem ile otomatik görev aynı anda çalışsa da
        // yalnızca biri liste oluşturur.
        var kapatilan = await _db.Oturumlar
            .Where(o => o.OturumId == oturumId && o.Durum == OturumDurumu.Planli)
            .ExecuteUpdateAsync(s => s
                .SetProperty(o => o.Durum, OturumDurumu.Sonlandirildi)
                .SetProperty(o => o.SonlandirmaTarihi, simdi)
                .SetProperty(o => o.SonlandiranId, kullaniciId), ct);

        if (kapatilan == 0)
        {
            if (tx is not null)
            {
                await tx.RollbackAsync(ct);
            }
            return new ListeOlusturmaSonucu(ListeOlusturmaDurumu.ZatenOlusturulmus);
        }

        var basvurular = await _db.Basvurular
            .Include(b => b.Ogrenci)
            .Where(b => b.OturumId == oturumId && b.Durum == BasvuruDurumu.KomisyonOnayladi)
            .OrderBy(b => b.Ogrenci.AdSoyad)
            .ToListAsync(ct);

        var ogrenciNolar = basvurular.Select(b => b.OgrenciNo).Distinct().ToList();

        // Mezun.OgrenciNo unique: zaten mezun kaydı olan öğrenci için yeni kayıt açılmaz.
        var zatenMezunlar = (await _db.Mezunlar
                .Where(m => ogrenciNolar.Contains(m.OgrenciNo))
                .Select(m => m.OgrenciNo)
                .ToListAsync(ct))
            .ToHashSet();

        var liste = new MezuniyetListesi
        {
            OturumId = oturumId,
            OlusturmaTarihi = simdi,
            OlusturanId = kullaniciId
        };
        _db.MezuniyetListeleri.Add(liste);

        var mezuniyetTarihi = oturum.PlanlananTarih.ToDateTime(TimeOnly.MinValue);
        var oturumMetni = $"{TarihMetni(oturum.PlanlananTarih)} ({oturum.Tip})";
        var listedekiler = new HashSet<string>();
        var yeniMezun = 0;
        var atlanan = 0;

        foreach (var basvuru in basvurular)
        {
            var ogrenci = basvuru.Ogrenci;

            // (ListeId, OgrenciNo) bileşik PK: aynı öğrenci listeye bir kez girer.
            if (listedekiler.Add(ogrenci.OgrenciNo))
            {
                liste.Ogrenciler.Add(new MezuniyetListesiOgrenci { OgrenciNo = ogrenci.OgrenciNo });
            }

            string detay;
            if (zatenMezunlar.Contains(ogrenci.OgrenciNo))
            {
                atlanan++;
                detay = $"Durum: {basvuru.Durum} -> {BasvuruDurumu.MezunEdildi}. Öğrencinin mezun kaydı zaten vardı; yeni kayıt açılmadı.";
            }
            else
            {
                _db.Mezunlar.Add(new Mezun
                {
                    OgrenciNo = ogrenci.OgrenciNo,
                    AdSoyad = ogrenci.AdSoyad,
                    Bolum = ogrenci.Bolum,
                    Gano = ogrenci.Gano,
                    CalismaDurumu = ogrenci.CalismaDurumu,
                    CalistigiYer = ogrenci.CalistigiYer,
                    Eposta = ogrenci.Eposta,
                    Telefon = ogrenci.Telefon,
                    OturumId = oturumId,
                    MezuniyetTarihi = mezuniyetTarihi
                });
                zatenMezunlar.Add(ogrenci.OgrenciNo);
                yeniMezun++;
                detay = $"Durum: {basvuru.Durum} -> {BasvuruDurumu.MezunEdildi}. Oturum: {oturumMetni}";
            }

            basvuru.Durum = BasvuruDurumu.MezunEdildi;

            _db.IslemLoglari.Add(new IslemLog
            {
                BasvuruId = basvuru.BasvuruId,
                KullaniciId = kullaniciId,
                OgrenciNo = ogrenci.OgrenciNo,
                Islem = "Öğrenci mezun edildi",
                Detay = detay + not,
                Tarih = simdi
            });
        }

        _db.IslemLoglari.Add(new IslemLog
        {
            KullaniciId = kullaniciId,
            Islem = "Mezuniyet listesi oluşturuldu",
            Detay = $"Oturum: {oturumMetni}. Listedeki öğrenci: {listedekiler.Count}, yeni mezun: {yeniMezun}"
                    + (atlanan > 0 ? $", zaten mezun olduğu için atlanan: {atlanan}" : "")
                    + not,
            Tarih = simdi
        });

        _db.IslemLoglari.Add(new IslemLog
        {
            KullaniciId = kullaniciId,
            Islem = "Mezuniyet oturumu sonlandırıldı",
            Detay = $"Oturum: {oturumMetni}. Durum: {oturum.Durum} -> {OturumDurumu.Sonlandirildi}" + not,
            Tarih = simdi
        });

        await _db.SaveChangesAsync(ct);
        if (tx is not null)
        {
            await tx.CommitAsync(ct);
        }

        return new ListeOlusturmaSonucu(ListeOlusturmaDurumu.Olusturuldu, listedekiler.Count, yeniMezun, atlanan);
    }

    /// <summary>
    /// Bugünden sonraki, içinde bulunulan ay ve sonraki <paramref name="ileriAySayisi"/> ay için
    /// ayın 15'i (AyinOrtasi) ve son günü (AySonu) oturumlarını oluşturur.
    /// O tarihte (durumu ne olursa olsun) zaten oturum varsa atlanır. Oluşturulan oturum sayısını döndürür.
    /// </summary>
    public async Task<int> IleriOturumlariHazirlaAsync(int ileriAySayisi, CancellationToken ct = default)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var ayBasi = new DateOnly(bugun.Year, bugun.Month, 1);

        var adaylar = new List<(DateOnly Tarih, OturumTipi Tip)>();
        for (var i = 0; i <= ileriAySayisi; i++)
        {
            var ay = ayBasi.AddMonths(i);
            adaylar.Add((new DateOnly(ay.Year, ay.Month, 15), OturumTipi.AyinOrtasi));
            adaylar.Add((new DateOnly(ay.Year, ay.Month, DateTime.DaysInMonth(ay.Year, ay.Month)), OturumTipi.AySonu));
        }

        // Öğrenci başvuruları yalnızca ileri tarihli oturumlara bağlanır; bugün ve öncesi oluşturulmaz.
        adaylar = adaylar.Where(a => a.Tarih > bugun).ToList();
        if (adaylar.Count == 0)
        {
            return 0;
        }

        var tarihler = adaylar.Select(a => a.Tarih).ToList();
        var mevcutTarihler = (await _db.Oturumlar
                .Where(o => tarihler.Contains(o.PlanlananTarih))
                .Select(o => o.PlanlananTarih)
                .ToListAsync(ct))
            .ToHashSet();

        var olusturulan = 0;
        foreach (var (tarih, tip) in adaylar)
        {
            if (mevcutTarihler.Contains(tarih))
            {
                continue;
            }

            _db.Oturumlar.Add(new Oturum
            {
                PlanlananTarih = tarih,
                Tip = tip,
                Durum = OturumDurumu.Planli
            });
            _db.IslemLoglari.Add(new IslemLog
            {
                KullaniciId = null,
                Islem = "Mezuniyet oturumu oluşturuldu",
                Detay = $"Oturum: {TarihMetni(tarih)} ({tip})" + OtomatikNotu,
                Tarih = DateTime.Now
            });
            olusturulan++;
        }

        if (olusturulan > 0)
        {
            // Oturumlar ve loglar tek SaveChanges ile (tek transaction) yazılır.
            await _db.SaveChangesAsync(ct);
        }

        return olusturulan;
    }

    /// <summary>
    /// Planlanan tarihi geçmiş (bugünden önce) olup hâlâ Planli durumdaki oturumlar (catch-up dahil).
    /// Oturum günü boyunca gelen komisyon onayları listeye girsin diye o gün henüz kapatılmaz.
    /// </summary>
    public async Task<List<int>> TarihiGelenPlanliOturumIdleriAsync(CancellationToken ct = default)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        return await _db.Oturumlar
            .AsNoTracking()
            .Where(o => o.Durum == OturumDurumu.Planli && o.PlanlananTarih < bugun)
            .OrderBy(o => o.PlanlananTarih)
            .Select(o => o.OturumId)
            .ToListAsync(ct);
    }
}
