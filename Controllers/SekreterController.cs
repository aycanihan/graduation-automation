using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using MezuniyetOtomasyonu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Controllers;

// Bölüm sekreteri: oturumda mezun olan/olacak öğrencilerin yalnızca numara, ad soyad ve GANO bilgisini görür (doküman madde 8).
public class SekreterController : Controller
{
    private readonly ApplicationDbContext _db;

    public SekreterController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Session'da bölüm sekreteri rolüyle giriş yapmış, hâlâ aktif bir kullanıcı varsa onu döndürür.
    private async Task<Kullanici?> OturumdakiSekreter()
    {
        var kullaniciId = HttpContext.Session.GetInt32(AccountController.KullaniciIdSessionKey);
        var rol = HttpContext.Session.GetString(AccountController.RolSessionKey);

        if (kullaniciId is null || rol != nameof(KullaniciRol.BolumSekreteri))
        {
            return null;
        }

        var sekreter = await _db.Kullanicilar.AsNoTracking()
            .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.Rol == KullaniciRol.BolumSekreteri && k.Aktif);

        // Session'daki kullanıcı artık yoksa oturumu kapat (giriş sayfasıyla döngüye girmesin).
        if (sekreter is null)
        {
            HttpContext.Session.Clear();
        }

        return sekreter;
    }

    // Giriş sayfası, oturumu açık başka bir personeli kendi paneline yönlendirir.
    private IActionResult GiriseYonlendir() => RedirectToAction("PersonelGiris", "Account");

    [HttpGet]
    public async Task<IActionResult> Panel(int? oturumId)
    {
        var sekreter = await OturumdakiSekreter();
        if (sekreter is null)
        {
            return GiriseYonlendir();
        }

        // Sonlandırılmış oturumda mezun kayıtları, henüz sonlandırılmamış oturumda mezun olmaya hazır
        // (komisyonca onaylanmış) başvurular sayılır.
        var oturumlar = await _db.Oturumlar
            .AsNoTracking()
            .OrderByDescending(o => o.PlanlananTarih)
            .Select(o => new SekreterOturumSecenegi
            {
                OturumId = o.OturumId,
                Tarih = o.PlanlananTarih,
                Tip = o.Tip,
                Durum = o.Durum,
                OgrenciSayisi = o.Durum == OturumDurumu.Sonlandirildi
                    ? o.Mezunlar.Count()
                    : o.Basvurular.Count(b => b.Durum == BasvuruDurumu.KomisyonOnayladi)
            })
            .ToListAsync();

        SekreterOturumSecenegi? secili = null;
        if (oturumId is { } id)
        {
            secili = oturumlar.FirstOrDefault(o => o.OturumId == id);
            if (secili is null)
            {
                TempData["Hata"] = "Oturum bulunamadı. En son sonlandırılan oturum gösteriliyor.";
            }
        }

        if (secili is null)
        {
            // Varsayılan: en son sonlandırılan oturum; hiç yoksa en yakın ileri tarihli oturum.
            var sonSonlandirilanId = await _db.Oturumlar
                .AsNoTracking()
                .Where(o => o.Durum == OturumDurumu.Sonlandirildi)
                .OrderByDescending(o => o.SonlandirmaTarihi)
                .ThenByDescending(o => o.PlanlananTarih)
                .Select(o => (int?)o.OturumId)
                .FirstOrDefaultAsync();

            var bugun = DateOnly.FromDateTime(DateTime.Today);
            secili = oturumlar.FirstOrDefault(o => o.OturumId == sonSonlandirilanId)
                     ?? oturumlar.Where(o => o.Tarih >= bugun).MinBy(o => o.Tarih)
                     ?? oturumlar.FirstOrDefault();
        }

        var model = new SekreterPanelViewModel
        {
            UstBar = PersonelUstBarViewModel.Olustur(sekreter),
            Oturumlar = oturumlar,
            SeciliOturum = secili
        };

        if (secili is not null)
        {
            // Sorgular yalnızca üç alanı çeker; iletişim, başvuru ve karar bilgisi bu ekrana hiç gelmez.
            model.Ogrenciler = secili.Sonlandirildi
                ? await _db.Mezunlar
                    .AsNoTracking()
                    .Where(m => m.OturumId == secili.OturumId)
                    .OrderBy(m => m.AdSoyad)
                    .Select(m => new SekreterOgrenciSatiri { OgrenciNo = m.OgrenciNo, AdSoyad = m.AdSoyad, Gano = m.Gano })
                    .ToListAsync()
                : await _db.Basvurular
                    .AsNoTracking()
                    .Where(b => b.OturumId == secili.OturumId && b.Durum == BasvuruDurumu.KomisyonOnayladi)
                    .OrderBy(b => b.Ogrenci.AdSoyad)
                    .Select(b => new SekreterOgrenciSatiri { OgrenciNo = b.OgrenciNo, AdSoyad = b.Ogrenci.AdSoyad, Gano = b.Ogrenci.Gano })
                    .ToListAsync();
        }

        return View(model);
    }
}
