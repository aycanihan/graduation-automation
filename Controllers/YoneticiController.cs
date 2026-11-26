using System.Globalization;
using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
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

    public YoneticiController(ApplicationDbContext db)
    {
        _db = db;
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
                SurecteSayisi = o.Basvurular.Count(b => SurectekiDurumlar.Contains(b.Durum))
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
                OlusturanAdi = l.Olusturan != null ? l.Olusturan.AdSoyad : null,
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

        var oturum = await _db.Oturumlar.AsNoTracking().FirstOrDefaultAsync(o => o.OturumId == id);
        if (oturum is null)
        {
            TempData["Hata"] = "Oturum bulunamadı.";
            return RedirectToAction(nameof(Panel));
        }

        // Arayüzde buton yalnızca planlı oturumlarda görünse de kural sunucuda da uygulanır.
        if (oturum.Durum != OturumDurumu.Planli)
        {
            TempData["Hata"] = "Bu oturum için liste zaten oluşturulmuş.";
            return RedirectToAction(nameof(Panel));
        }

        var simdi = DateTime.Now;

        // Liste, mezun kayıtları, durum değişiklikleri ve loglar ya hep birlikte yazılır ya hiç.
        await using var tx = await _db.Database.BeginTransactionAsync();

        // Önce oturum koşullu olarak kapatılır: aynı anda iki istek gelirse yalnızca biri liste oluşturur.
        var kapatilan = await _db.Oturumlar
            .Where(o => o.OturumId == id && o.Durum == OturumDurumu.Planli)
            .ExecuteUpdateAsync(s => s
                .SetProperty(o => o.Durum, OturumDurumu.Sonlandirildi)
                .SetProperty(o => o.SonlandirmaTarihi, simdi)
                .SetProperty(o => o.SonlandiranId, baskan.KullaniciId));

        if (kapatilan == 0)
        {
            await tx.RollbackAsync();
            TempData["Hata"] = "Bu oturum için liste zaten oluşturulmuş.";
            return RedirectToAction(nameof(Panel));
        }

        var basvurular = await _db.Basvurular
            .Include(b => b.Ogrenci)
            .Where(b => b.OturumId == id && b.Durum == BasvuruDurumu.KomisyonOnayladi)
            .OrderBy(b => b.Ogrenci.AdSoyad)
            .ToListAsync();

        var ogrenciNolar = basvurular.Select(b => b.OgrenciNo).Distinct().ToList();

        // Mezun.OgrenciNo unique: zaten mezun kaydı olan öğrenci için yeni kayıt açılmaz.
        var zatenMezunlar = (await _db.Mezunlar
                .Where(m => ogrenciNolar.Contains(m.OgrenciNo))
                .Select(m => m.OgrenciNo)
                .ToListAsync())
            .ToHashSet();

        var liste = new MezuniyetListesi
        {
            OturumId = id,
            OlusturmaTarihi = simdi,
            OlusturanId = baskan.KullaniciId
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
                    OturumId = id,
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
                KullaniciId = baskan.KullaniciId,
                OgrenciNo = ogrenci.OgrenciNo,
                Islem = "Öğrenci mezun edildi",
                Detay = detay,
                Tarih = simdi
            });
        }

        _db.IslemLoglari.Add(new IslemLog
        {
            KullaniciId = baskan.KullaniciId,
            Islem = "Mezuniyet listesi oluşturuldu",
            Detay = $"Oturum: {oturumMetni}. Listedeki öğrenci: {listedekiler.Count}, yeni mezun: {yeniMezun}"
                    + (atlanan > 0 ? $", zaten mezun olduğu için atlanan: {atlanan}" : ""),
            Tarih = simdi
        });

        _db.IslemLoglari.Add(new IslemLog
        {
            KullaniciId = baskan.KullaniciId,
            Islem = "Mezuniyet oturumu sonlandırıldı",
            Detay = $"Oturum: {oturumMetni}. Durum: {oturum.Durum} -> {OturumDurumu.Sonlandirildi}",
            Tarih = simdi
        });

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        TempData["Bilgi"] = $"Liste oluşturuldu: {yeniMezun} öğrenci mezun edildi."
                            + (atlanan > 0 ? $" {atlanan} öğrenci zaten mezun kaydına sahip olduğu için tekrar eklenmedi." : "");
        return RedirectToAction(nameof(Panel));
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
