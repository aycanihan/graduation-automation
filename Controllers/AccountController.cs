using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using MezuniyetOtomasyonu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Controllers;

public class AccountController : Controller
{
    public const string OgrenciNoSessionKey = "OgrenciNo";
    public const string KullaniciIdSessionKey = "KullaniciId";
    public const string RolSessionKey = "Rol";

    private readonly ApplicationDbContext _db;

    public AccountController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Giris()
    {
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString(OgrenciNoSessionKey)))
        {
            return RedirectToAction("Panel", "Ogrenci");
        }

        return View(new GirisViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Mock giriş: şifre kontrol edilmiyor.
        // Üniversite kimlik doğrulama servisi burada devreye girecek.
        var ogrenciNo = model.OgrenciNo.Trim();
        var ogrenciVar = await _db.Ogrenciler.AnyAsync(o => o.OgrenciNo == ogrenciNo);

        if (!ogrenciVar)
        {
            ModelState.AddModelError(string.Empty, "Öğrenci bulunamadı.");
            return View(model);
        }

        HttpContext.Session.SetString(OgrenciNoSessionKey, ogrenciNo);
        return RedirectToAction("Panel", "Ogrenci");
    }

    // Gerçekte üniversite kimlik doğrulaması olacak, şimdilik test amaçlı:
    // seed'deki personelden biri seçilerek giriş yapılır.
    [HttpGet]
    public async Task<IActionResult> PersonelGiris()
    {
        var rolMetni = HttpContext.Session.GetString(RolSessionKey);
        if (HttpContext.Session.GetInt32(KullaniciIdSessionKey) is not null
            && Enum.TryParse<KullaniciRol>(rolMetni, out var oturumRolu))
        {
            return PersonelAnaSayfasinaYonlendir(oturumRolu);
        }

        var model = new PersonelGirisViewModel();
        await PersonelListesiniDoldur(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PersonelGiris(PersonelGirisViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PersonelListesiniDoldur(model);
            return View(model);
        }

        var kullanici = await _db.Kullanicilar
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.KullaniciId == model.KullaniciId && k.Aktif);

        if (kullanici is null)
        {
            ModelState.AddModelError(string.Empty, "Personel bulunamadı.");
            await PersonelListesiniDoldur(model);
            return View(model);
        }

        // Önceki (öğrenci ya da başka personel) oturumu kalmasın.
        HttpContext.Session.Clear();
        HttpContext.Session.SetInt32(KullaniciIdSessionKey, kullanici.KullaniciId);
        HttpContext.Session.SetString(RolSessionKey, kullanici.Rol.ToString());

        return PersonelAnaSayfasinaYonlendir(kullanici.Rol);
    }

    // Sekreter ekranı hazır olana kadar bölüm sekreteri boş panele gider.
    private IActionResult PersonelAnaSayfasinaYonlendir(KullaniciRol rol) => rol switch
    {
        KullaniciRol.Danisman => RedirectToAction("Panel", "Danisman"),
        KullaniciRol.KomisyonUyesi => RedirectToAction("Panel", "Komisyon"),
        KullaniciRol.BolumBaskani => RedirectToAction("Panel", "Yonetici"),
        _ => RedirectToAction("Panel", "Personel")
    };

    private async Task PersonelListesiniDoldur(PersonelGirisViewModel model)
    {
        var personeller = await _db.Kullanicilar
            .AsNoTracking()
            .Where(k => k.Aktif)
            .ToListAsync();

        // Rol DB'de string tutulduğundan sıralama bellekte, enum sırasıyla yapılır.
        model.Personeller = personeller
            .OrderBy(k => k.Rol)
            .ThenBy(k => k.AdSoyad)
            .Select(k => new SelectListItem($"{k.AdSoyad} · {k.Rol.Metin()}", k.KullaniciId.ToString()))
            .ToList();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cikis()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Giris));
    }
}
