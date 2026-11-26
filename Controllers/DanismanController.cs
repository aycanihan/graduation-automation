using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using MezuniyetOtomasyonu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Controllers;

public class DanismanController : Controller
{
    private const int GerekceMaxUzunluk = 1000;

    private readonly ApplicationDbContext _db;

    public DanismanController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Session'da danışman rolüyle giriş yapmış, hâlâ aktif bir kullanıcı varsa onu döndürür.
    private async Task<Kullanici?> OturumdakiDanisman()
    {
        var kullaniciId = HttpContext.Session.GetInt32(AccountController.KullaniciIdSessionKey);
        var rol = HttpContext.Session.GetString(AccountController.RolSessionKey);

        if (kullaniciId is null || rol != nameof(KullaniciRol.Danisman))
        {
            return null;
        }

        var danisman = await _db.Kullanicilar.AsNoTracking()
            .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.Rol == KullaniciRol.Danisman && k.Aktif);

        // Session'daki kullanıcı artık yoksa oturumu kapat (giriş sayfasıyla döngüye girmesin).
        if (danisman is null)
        {
            HttpContext.Session.Clear();
        }

        return danisman;
    }

    private IActionResult GiriseYonlendir() => RedirectToAction("PersonelGiris", "Account");

    public async Task<IActionResult> Panel()
    {
        var danisman = await OturumdakiDanisman();
        if (danisman is null)
        {
            return GiriseYonlendir();
        }

        var bekleyenler = await _db.Basvurular
            .AsNoTracking()
            .Where(b => b.Ogrenci.DanismanId == danisman.KullaniciId
                        && BasvuruKurallari.DanismanBekleyenDurumlar.Contains(b.Durum))
            .OrderBy(b => b.OlusturmaTarihi)
            .Select(b => new DanismanBasvuruSatiri
            {
                BasvuruId = b.BasvuruId,
                OgrenciNo = b.OgrenciNo,
                AdSoyad = b.Ogrenci.AdSoyad,
                Gano = b.Ogrenci.Gano,
                BasvuruTarihi = b.OlusturmaTarihi,
                Durum = b.Durum
            })
            .ToListAsync();

        var sonuclananlar = await _db.DanismanKararlari
            .AsNoTracking()
            .Where(k => k.DanismanId == danisman.KullaniciId)
            .OrderByDescending(k => k.KararTarihi)
            .Select(k => new DanismanBasvuruSatiri
            {
                BasvuruId = k.BasvuruId,
                OgrenciNo = k.Basvuru.OgrenciNo,
                AdSoyad = k.Basvuru.Ogrenci.AdSoyad,
                Gano = k.Basvuru.Ogrenci.Gano,
                BasvuruTarihi = k.Basvuru.OlusturmaTarihi,
                Durum = k.Basvuru.Durum,
                Karar = k.Karar,
                KararTarihi = k.KararTarihi
            })
            .ToListAsync();

        return View(new DanismanPanelViewModel
        {
            UstBar = PersonelUstBarViewModel.Olustur(danisman),
            Bekleyenler = bekleyenler,
            Sonuclananlar = sonuclananlar
        });
    }

    [HttpGet]
    public async Task<IActionResult> BasvuruDetay(int id)
    {
        var danisman = await OturumdakiDanisman();
        if (danisman is null)
        {
            return GiriseYonlendir();
        }

        var model = await _db.Basvurular
            .AsNoTracking()
            .Where(b => b.BasvuruId == id && b.Ogrenci.DanismanId == danisman.KullaniciId)
            .Select(b => new DanismanBasvuruDetayViewModel
            {
                BasvuruId = b.BasvuruId,
                BasvuruTarihi = b.OlusturmaTarihi,
                Durum = b.Durum,
                MezuniyetUygun = b.MezuniyetUygun,
                OturumTarihi = b.Oturum != null ? (DateOnly?)b.Oturum.PlanlananTarih : null,
                OgrenciNo = b.OgrenciNo,
                AdSoyad = b.Ogrenci.AdSoyad,
                Gano = b.Ogrenci.Gano,
                Bolum = b.Ogrenci.Bolum,
                CalismaDurumu = b.Ogrenci.CalismaDurumu,
                CalistigiYer = b.Ogrenci.CalistigiYer,
                Eposta = b.Ogrenci.Eposta,
                Telefon = b.Ogrenci.Telefon
            })
            .FirstOrDefaultAsync();

        // Başvuru yoksa ya da başka bir danışmanın öğrencisine aitse gösterilmez.
        if (model is null)
        {
            TempData["Hata"] = "Başvuru bulunamadı.";
            return RedirectToAction(nameof(Panel));
        }

        model.UstBar = PersonelUstBarViewModel.Olustur(danisman);
        model.Kararlar = await _db.DanismanKararlari
            .AsNoTracking()
            .Where(k => k.BasvuruId == id)
            .OrderByDescending(k => k.KararTarihi)
            .ToListAsync();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Onayla(int id, string? gerekce) =>
        KararKaydet(id, DanismanKararTuru.Onay, gerekce);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> IadeEt(int id, string? gerekce) =>
        KararKaydet(id, DanismanKararTuru.Iade, gerekce);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reddet(int id, string? gerekce) =>
        KararKaydet(id, DanismanKararTuru.Ret, gerekce);

    private async Task<IActionResult> KararKaydet(int basvuruId, DanismanKararTuru karar, string? gerekce)
    {
        var danisman = await OturumdakiDanisman();
        if (danisman is null)
        {
            return GiriseYonlendir();
        }

        var basvuru = await _db.Basvurular
            .Include(b => b.Ogrenci)
            .FirstOrDefaultAsync(b => b.BasvuruId == basvuruId && b.Ogrenci.DanismanId == danisman.KullaniciId);

        if (basvuru is null)
        {
            TempData["Hata"] = "Başvuru bulunamadı.";
            return RedirectToAction(nameof(Panel));
        }

        // Arayüzde butonlar yalnızca bekleyen başvurularda görünse de kural sunucuda da uygulanır.
        if (!basvuru.Durum.DanismanKarariBekliyorMu())
        {
            TempData["Hata"] = "Bu başvuru için zaten karar verilmiş.";
            return RedirectToAction(nameof(BasvuruDetay), new { id = basvuruId });
        }

        gerekce = string.IsNullOrWhiteSpace(gerekce) ? null : gerekce.Trim();

        if (karar != DanismanKararTuru.Onay && gerekce is null)
        {
            TempData["Hata"] = karar == DanismanKararTuru.Iade
                ? "İade etmek için gerekçe yazmalısın."
                : "Reddetmek için gerekçe yazmalısın.";
            return RedirectToAction(nameof(BasvuruDetay), new { id = basvuruId });
        }

        if (gerekce is { Length: > GerekceMaxUzunluk })
        {
            TempData["Hata"] = $"Gerekçe en fazla {GerekceMaxUzunluk} karakter olabilir.";
            return RedirectToAction(nameof(BasvuruDetay), new { id = basvuruId });
        }

        var (yeniDurum, islem) = karar switch
        {
            DanismanKararTuru.Onay => (BasvuruDurumu.KomisyonIncelemesinde, "Danışman başvuruyu onayladı"),
            DanismanKararTuru.Iade => (BasvuruDurumu.DanismanIadeEtti, "Danışman başvuruyu iade etti"),
            _ => (BasvuruDurumu.DanismanReddetti, "Danışman başvuruyu reddetti")
        };

        var simdi = DateTime.Now;
        var oncekiDurum = basvuru.Durum;

        _db.DanismanKararlari.Add(new DanismanKarar
        {
            BasvuruId = basvuru.BasvuruId,
            DanismanId = danisman.KullaniciId,
            Karar = karar,
            Gerekce = gerekce,
            KararTarihi = simdi
        });

        basvuru.Durum = yeniDurum;

        _db.IslemLoglari.Add(new IslemLog
        {
            BasvuruId = basvuru.BasvuruId,
            KullaniciId = danisman.KullaniciId,
            OgrenciNo = basvuru.OgrenciNo,
            Islem = islem,
            Detay = $"Durum: {oncekiDurum} -> {yeniDurum}" + (gerekce is null ? "" : $". Gerekçe: {gerekce}"),
            Tarih = simdi
        });

        // Karar, durum ve log tek SaveChanges ile (tek transaction) yazılır.
        await _db.SaveChangesAsync();

        TempData["Bilgi"] = karar switch
        {
            DanismanKararTuru.Onay => $"{basvuru.Ogrenci.AdSoyad} için onay kaydedildi. Başvuru komisyona iletildi.",
            DanismanKararTuru.Iade => $"{basvuru.Ogrenci.AdSoyad} için iade kaydedildi.",
            _ => $"{basvuru.Ogrenci.AdSoyad} için ret kaydedildi."
        };
        return RedirectToAction(nameof(Panel));
    }
}
