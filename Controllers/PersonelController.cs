using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Controllers;

// Eski /Personel/Panel bağlantıları için yönlendirici: personeli rolüne ait panele gönderir.
// (Bölüm sekreteri için geçici "yakında" sayfası kaldırıldı; artık /Sekreter/Panel var.)
public class PersonelController : Controller
{
    private readonly ApplicationDbContext _db;

    public PersonelController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Panel()
    {
        var kullaniciId = HttpContext.Session.GetInt32(AccountController.KullaniciIdSessionKey);
        if (kullaniciId is null)
        {
            return RedirectToAction("PersonelGiris", "Account");
        }

        var kullanici = await _db.Kullanicilar.AsNoTracking()
            .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.Aktif);

        var hedef = kullanici?.Rol switch
        {
            KullaniciRol.Danisman => "Danisman",
            KullaniciRol.KomisyonUyesi => "Komisyon",
            KullaniciRol.BolumBaskani => "Yonetici",
            KullaniciRol.BolumSekreteri => "Sekreter",
            _ => null
        };

        // Personel artık yoksa ya da rolü tanınmıyorsa oturumu kapat (giriş sayfasıyla döngüye girmesin).
        if (hedef is null)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("PersonelGiris", "Account");
        }

        return RedirectToAction("Panel", hedef);
    }
}
