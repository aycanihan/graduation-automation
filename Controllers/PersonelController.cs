using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using MezuniyetOtomasyonu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Controllers;

// Bölüm sekreteri ekranı yapılana kadar geçici panel.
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

        // Session'daki personel artık yoksa oturumu kapat.
        if (kullanici is null)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("PersonelGiris", "Account");
        }

        if (kullanici.Rol == KullaniciRol.Danisman)
        {
            return RedirectToAction("Panel", "Danisman");
        }

        if (kullanici.Rol == KullaniciRol.KomisyonUyesi)
        {
            return RedirectToAction("Panel", "Komisyon");
        }

        if (kullanici.Rol == KullaniciRol.BolumBaskani)
        {
            return RedirectToAction("Panel", "Yonetici");
        }

        return View(PersonelUstBarViewModel.Olustur(kullanici));
    }
}
