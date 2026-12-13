using System.Globalization;
using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using MezuniyetOtomasyonu.Services;
using MezuniyetOtomasyonu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Controllers;

public class YoneticiController : Controller
{
    // Oturum kapanırken hâlâ danışman/komisyon aşamasında olan başvurular (panelde uyarı için sayılır).
    private static readonly BasvuruDurumu[] SurectekiDurumlar =
    {
        BasvuruDurumu.Basvuruldu,
        BasvuruDurumu.DanismanIncelemesinde,
        BasvuruDurumu.DanismanIadeEtti,
        BasvuruDurumu.KomisyonIncelemesinde
    };

    private readonly ApplicationDbContext _db;
    private readonly MezuniyetService _mezuniyet;

    public YoneticiController(ApplicationDbContext db, MezuniyetService mezuniyet)
    {
        _db = db;
        _mezuniyet = mezuniyet;
    }

    // Session'da bölüm başkanı rolüyle giriş yapmış, hâlâ aktif bir kullanıcı varsa onu döndürür.
    private async Task<Kullanici?> OturumdakiBaskan()
    {
        var kullaniciId = HttpContext.Session.GetInt32(AccountController.KullaniciIdSessionKey);
        var rol = HttpContext.Session.GetString(AccountController.RolSessionKey);

        if (kullaniciId is null || rol != nameof(KullaniciRol.BolumBaskani))
        {
            return null;
        }

        var baskan = await _db.Kullanicilar.AsNoTracking()
            .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.Rol == KullaniciRol.BolumBaskani && k.Aktif);

        // Session'daki kullanıcı artık yoksa oturumu kapat (giriş sayfasıyla döngüye girmesin).
        if (baskan is null)
        {
            HttpContext.Session.Clear();
        }

        return baskan;
    }

    private IActionResult GiriseYonlendir() => RedirectToAction("PersonelGiris", "Account");

    private static string TarihMetni(DateOnly tarih) => tarih.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    public async Task<IActionResult> Panel()
    {
        var baskan = await OturumdakiBaskan();
        if (baskan is null)
        {
            return GiriseYonlendir();
        }

        return View(await PanelModeliOlustur(baskan, new YeniOturumViewModel()));
    }

    private async Task<YoneticiPanelViewModel> PanelModeliOlustur(Kullanici baskan, YeniOturumViewModel yeniOturum)
    {
        var oturumlar = await _db.Oturumlar
            .AsNoTracking()
            .OrderBy(o => o.PlanlananTarih)
            .Select(o => new YoneticiOturumSatiri
            {
                OturumId = o.OturumId,
                PlanlananTarih = o.PlanlananTarih,
                Tip = o.Tip,
                Durum = o.Durum,
                SonlandirmaTarihi = o.SonlandirmaTarihi,
                HazirSayisi = o.Basvurular.Count(b => b.Durum == BasvuruDurumu.KomisyonOnayladi),
                SurecteSayisi = o.Basvurular.Count(b => SurectekiDurumlar.Contains(b.Durum)),
                MezunSayisi = o.Mezunlar.Count()
            })
            .ToListAsync();

        var listeler = await _db.MezuniyetListeleri
            .AsNoTracking()
            .OrderByDescending(l => l.OlusturmaTarihi)
            .Select(l => new YoneticiListeSatiri
            {
                ListeId = l.ListeId,
                OturumTarihi = l.Oturum.PlanlananTarih,
                OturumTipi = l.Oturum.Tip,
                OlusturmaTarihi = l.OlusturmaTarihi,
                OlusturanAdi = l.Olusturan != null ? l.Olusturan.AdSoyad : "Otomatik",
                OgrenciSayisi = l.Ogrenciler.Count
            })
            .ToListAsync();

        return new YoneticiPanelViewModel
        {
            UstBar = PersonelUstBarViewModel.Olustur(baskan),
            Oturumlar = oturumlar,
            Listeler = listeler,
            MezunSayisi = await _db.Mezunlar.CountAsync(),
            YeniOturum = yeniOturum
        };
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OturumEkle([Bind(Prefix = nameof(YoneticiPanelViewModel.YeniOturum))] YeniOturumViewModel model)
    {
        var baskan = await OturumdakiBaskan();
        if (baskan is null)
        {
            return GiriseYonlendir();
        }

        var prefix = nameof(YoneticiPanelViewModel.YeniOturum);

        // Öğrenci başvuruları yalnızca ileri tarihli oturumlara atanır; geçmiş tarih anlamsız.
        if (model.Tarih is { } tarih && tarih <= DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError($"{prefix}.{nameof(model.Tarih)}", "Bugünden sonraki bir tarih seçin.");
        }
        else if (model.Tarih is { } ayniTarih && await _db.Oturumlar.AnyAsync(o => o.PlanlananTarih == ayniTarih))
        {
            ModelState.AddModelError($"{prefix}.{nameof(model.Tarih)}", "Bu tarihte zaten bir oturum var.");
        }

        if (!ModelState.IsValid)
        {
            return View(nameof(Panel), await PanelModeliOlustur(baskan, model));
        }

        var oturum = new Oturum
        {
            PlanlananTarih = model.Tarih!.Value,
            Tip = model.Tip!.Value,
            Durum = OturumDurumu.Planli
        };

        _db.Oturumlar.Add(oturum);
        _db.IslemLoglari.Add(new IslemLog
        {
            KullaniciId = baskan.KullaniciId,
            Islem = "Mezuniyet oturumu oluşturuldu",
            Detay = $"Oturum: {TarihMetni(oturum.PlanlananTarih)} ({oturum.Tip})",
            Tarih = DateTime.Now
        });

        // Oturum ve log tek SaveChanges ile (tek transaction) yazılır.
        await _db.SaveChangesAsync();

        TempData["Bilgi"] = $"{oturum.PlanlananTarih.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("tr-TR"))} oturumu oluşturuldu.";
        return RedirectToAction(nameof(Panel));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ListeOlustur(int id)
    {
        var baskan = await OturumdakiBaskan();
        if (baskan is null)
        {
            return GiriseYonlendir();
        }

        // Erken (elle) liste oluşturma yedek olarak kalır; otomatik görevle aynı ortak mantık kullanılır.
        var sonuc = await _mezuniyet.ListeOlusturAsync(id, baskan.KullaniciId);

        switch (sonuc.Durum)
        {
            case ListeOlusturmaDurumu.OturumBulunamadi:
                TempData["Hata"] = "Oturum bulunamadı.";
                break;
            case ListeOlusturmaDurumu.ZatenOlusturulmus:
                TempData["Hata"] = "Bu oturum için liste zaten oluşturulmuş.";
                break;
            default:
                TempData["Bilgi"] = $"Liste oluşturuldu: {sonuc.YeniMezun} öğrenci mezun edildi."
                                    + (sonuc.Atlanan > 0 ? $" {sonuc.Atlanan} öğrenci zaten mezun kaydına sahip olduğu için tekrar eklenmedi." : "");
                break;
        }

        return RedirectToAction(nameof(Panel));
    }

    // Rapor ekranında "bekleyen" sayılan başvurular: danışman veya komisyon kararı beklenenler.
    private static readonly BasvuruDurumu[] BekleyenDurumlar =
    {
        BasvuruDurumu.Basvuruldu,
        BasvuruDurumu.DanismanIncelemesinde,
        BasvuruDurumu.KomisyonIncelemesinde
    };

    // Durum dağılımı tablosunda gösterilen durumlar (sırasıyla).
    private static readonly BasvuruDurumu[] RaporDurumlari =
    {
        BasvuruDurumu.Basvuruldu,
        BasvuruDurumu.DanismanIncelemesinde,
        BasvuruDurumu.DanismanIadeEtti,
        BasvuruDurumu.DanismanReddetti,
        BasvuruDurumu.KomisyonIncelemesinde,
        BasvuruDurumu.KomisyonOnayladi,
        BasvuruDurumu.MezunEdildi
    };

    // Ters girilmiş aralık (başlangıç > bitiş) filtre olarak uygulanmaz.
    private static bool GecerliAralik(DateOnly? baslangic, DateOnly? bitis) =>
        baslangic is null || bitis is null || baslangic <= bitis;

    // Mezuniyet tarihine göre (iki uç dahil) süzer. MezuniyetTarihi gün başı (00:00) olarak tutulur.
    private static IQueryable<Mezun> MezunlariSuz(IQueryable<Mezun> sorgu, DateOnly? baslangic, DateOnly? bitis)
    {
        if (baslangic is { } bas)
        {
            var alt = bas.ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(m => m.MezuniyetTarihi >= alt);
        }

        if (bitis is { } bit)
        {
            var ust = bit.AddDays(1).ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(m => m.MezuniyetTarihi < ust);
        }

        return sorgu;
    }

    [HttpGet]
    public async Task<IActionResult> Raporlar(DateOnly? baslangic, DateOnly? bitis)
    {
        var baskan = await OturumdakiBaskan();
        if (baskan is null)
        {
            return GiriseYonlendir();
        }

        string? filtreHatasi = null;
        if (!GecerliAralik(baslangic, bitis))
        {
            filtreHatasi = "Başlangıç tarihi bitiş tarihinden sonra olamaz. Filtre uygulanmadı.";
        }

        var model = new YoneticiRaporlarViewModel
        {
            UstBar = PersonelUstBarViewModel.Olustur(baskan),
            Baslangic = baslangic,
            Bitis = bitis,
            FiltreHatasi = filtreHatasi
        };

        // Hatalı aralıkta seçilen değerler formda kalır ama sorgulara uygulanmaz.
        DateOnly? bas = filtreHatasi is null ? baslangic : null;
        DateOnly? bit = filtreHatasi is null ? bitis : null;

        model.ToplamMezun = await MezunlariSuz(_db.Mezunlar, bas, bit).CountAsync();

        // Bu dönem: en son sonlandırılan oturum (aralıktan bağımsız).
        var sonOturum = await _db.Oturumlar
            .AsNoTracking()
            .Where(o => o.Durum == OturumDurumu.Sonlandirildi)
            .OrderByDescending(o => o.SonlandirmaTarihi)
            .ThenByDescending(o => o.PlanlananTarih)
            .Select(o => new { o.PlanlananTarih, o.Tip, MezunSayisi = o.Mezunlar.Count() })
            .FirstOrDefaultAsync();

        if (sonOturum is not null)
        {
            model.BuDonemTarihi = sonOturum.PlanlananTarih;
            model.BuDonemTipi = sonOturum.Tip;
            model.BuDonemMezun = sonOturum.MezunSayisi;
        }

        model.BekleyenBasvuru = await _db.Basvurular.CountAsync(b => BekleyenDurumlar.Contains(b.Durum));
        model.ToplamBasvuru = await _db.Basvurular.CountAsync(b => b.Durum != BasvuruDurumu.Taslak);

        // Dönem bazlı: sonlandırılmış (ya da mezunu olan) oturumlar, oturum tarihine göre süzülür.
        var donemSorgu = _db.Oturumlar.AsNoTracking()
            .Where(o => o.Durum == OturumDurumu.Sonlandirildi || o.Mezunlar.Any());
        if (bas is { } b1)
        {
            donemSorgu = donemSorgu.Where(o => o.PlanlananTarih >= b1);
        }
        if (bit is { } b2)
        {
            donemSorgu = donemSorgu.Where(o => o.PlanlananTarih <= b2);
        }

        model.Donemler = await donemSorgu
            .OrderBy(o => o.PlanlananTarih)
            .Select(o => new RaporOturumSatiri
            {
                Tarih = o.PlanlananTarih,
                Tip = o.Tip,
                MezunSayisi = o.Mezunlar.Count()
            })
            .ToListAsync();

        var durumSayilari = await _db.Basvurular
            .AsNoTracking()
            .Where(b => RaporDurumlari.Contains(b.Durum))
            .GroupBy(b => b.Durum)
            .Select(g => new { Durum = g.Key, Adet = g.Count() })
            .ToDictionaryAsync(x => x.Durum, x => x.Adet);

        model.DurumDagilimi = RaporDurumlari
            .Select(d => new RaporDurumSatiri { Durum = d, Adet = durumSayilari.GetValueOrDefault(d) })
            .ToList();

        return View(model);
    }

    // CSV hücresi: ayraç/tırnak/satır sonu varsa tırnaklanır; =, +, -, @ ile başlayan metin
    // Excel'de formül olarak çalışmasın diye başına ' eklenir.
    private static string CsvHucre(string? deger)
    {
        if (string.IsNullOrEmpty(deger))
        {
            return "";
        }

        if (deger[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            deger = "'" + deger;
        }

        return deger.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
            ? "\"" + deger.Replace("\"", "\"\"") + "\""
            : deger;
    }

    [HttpGet]
    public async Task<IActionResult> MezunlarCsv(DateOnly? baslangic, DateOnly? bitis)
    {
        var baskan = await OturumdakiBaskan();
        if (baskan is null)
        {
            return GiriseYonlendir();
        }

        var tr = CultureInfo.GetCultureInfo("tr-TR");
        var aralikGecerli = GecerliAralik(baslangic, bitis);

        var mezunlar = await MezunlariSuz(_db.Mezunlar.AsNoTracking(),
                aralikGecerli ? baslangic : null,
                aralikGecerli ? bitis : null)
            .OrderByDescending(m => m.MezuniyetTarihi)
            .ThenBy(m => m.AdSoyad)
            .Select(m => new
            {
                m.OgrenciNo,
                m.AdSoyad,
                m.Bolum,
                m.Gano,
                OturumTarihi = m.Oturum.PlanlananTarih,
                OturumTipi = m.Oturum.Tip,
                m.MezuniyetTarihi
            })
            .ToListAsync();

        // Türkçe Excel ayraç olarak ";" ve ondalıkta "," bekler.
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Öğrenci no;Ad soyad;Bölüm;GANO;Oturum;Mezuniyet tarihi");
        foreach (var m in mezunlar)
        {
            sb.Append(CsvHucre(m.OgrenciNo)).Append(';')
              .Append(CsvHucre(m.AdSoyad)).Append(';')
              .Append(CsvHucre(m.Bolum)).Append(';')
              .Append(m.Gano?.ToString("0.00", tr) ?? "").Append(';')
              .Append(CsvHucre($"{m.OturumTarihi.ToString("dd.MM.yyyy", tr)} {m.OturumTipi.Metin()}")).Append(';')
              .Append(m.MezuniyetTarihi.ToString("dd.MM.yyyy", tr))
              .AppendLine();
        }

        // UTF-8 BOM: Excel Türkçe karakterleri (ş, ğ, ı...) doğru okusun.
        var bom = System.Text.Encoding.UTF8.GetPreamble();
        var icerik = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
        var dosya = new byte[bom.Length + icerik.Length];
        bom.CopyTo(dosya, 0);
        icerik.CopyTo(dosya, bom.Length);

        var dosyaAdi = $"mezunlar_{DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.csv";
        return File(dosya, "text/csv; charset=utf-8", dosyaAdi);
    }

    [HttpGet]
    public async Task<IActionResult> Mezunlar(string? arama)
    {
        var baskan = await OturumdakiBaskan();
        if (baskan is null)
        {
            return GiriseYonlendir();
        }

        arama = string.IsNullOrWhiteSpace(arama) ? null : arama.Trim();

        var sorgu = _db.Mezunlar.AsNoTracking();
        if (arama is not null)
        {
            sorgu = sorgu.Where(m => m.AdSoyad.Contains(arama) || m.OgrenciNo.Contains(arama));
        }

        var mezunlar = await sorgu
            .OrderByDescending(m => m.MezuniyetTarihi)
            .ThenBy(m => m.AdSoyad)
            .Select(m => new YoneticiMezunSatiri
            {
                OgrenciNo = m.OgrenciNo,
                AdSoyad = m.AdSoyad,
                Bolum = m.Bolum,
                Gano = m.Gano,
                OturumTarihi = m.Oturum.PlanlananTarih,
                OturumTipi = m.Oturum.Tip,
                MezuniyetTarihi = m.MezuniyetTarihi
            })
            .ToListAsync();

        return View(new YoneticiMezunlarViewModel
        {
            UstBar = PersonelUstBarViewModel.Olustur(baskan),
            Arama = arama,
            Mezunlar = mezunlar,
            ToplamMezun = arama is null ? mezunlar.Count : await _db.Mezunlar.CountAsync()
        });
    }
}
