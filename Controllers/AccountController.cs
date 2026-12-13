using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using MezuniyetOtomasyonu.ViewModels;
using Microsoft.AspNetCore.Identity;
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
    private readonly IPasswordHasher<Kullanici> _sifreHasher;
    private readonly IPasswordHasher<Ogrenci> _ogrenciSifreHasher;

    public AccountController(ApplicationDbContext db, IPasswordHasher<Kullanici> sifreHasher, IPasswordHasher<Ogrenci> ogrenciSifreHasher)
    {
        _db = db;
        _sifreHasher = sifreHasher;
        _ogrenciSifreHasher = ogrenciSifreHasher;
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

        var ogrenciNo = model.OgrenciNo.Trim();
        var ogrenci = await _db.Ogrenciler.AsNoTracking()
            .Where(o => o.OgrenciNo == ogrenciNo)
            .Select(o => new Ogrenci { OgrenciNo = o.OgrenciNo, AdSoyad = o.AdSoyad, SifreHash = o.SifreHash })
            .FirstOrDefaultAsync();

        if (ogrenci is null)
        {
            ModelState.AddModelError(string.Empty, "Öğrenci bulunamadı.");
            return View(model);
        }

        // Şifresi tanımlanmamış öğrenci giriş yapamaz; girilen şifre kayıtlı hash ile doğrulanır (personeldeki yöntem).
        var sifreDogru = !string.IsNullOrEmpty(ogrenci.SifreHash)
            && _ogrenciSifreHasher.VerifyHashedPassword(ogrenci, ogrenci.SifreHash, model.Sifre!)
                is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;

        if (!sifreDogru)
        {
            ModelState.AddModelError(nameof(model.Sifre), "Şifre hatalı.");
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

        // Şifresi tanımlanmamış personel giriş yapamaz; girilen şifre kayıtlı hash ile doğrulanır.
        var sifreDogru = !string.IsNullOrEmpty(kullanici.SifreHash)
            && _sifreHasher.VerifyHashedPassword(kullanici, kullanici.SifreHash, model.Sifre!)
                is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;

        if (!sifreDogru)
        {
            ModelState.AddModelError(nameof(model.Sifre), "Şifre hatalı.");
            await PersonelListesiniDoldur(model);
            return View(model);
        }

        // Önceki (öğrenci ya da başka personel) oturumu kalmasın.
        HttpContext.Session.Clear();
        HttpContext.Session.SetInt32(KullaniciIdSessionKey, kullanici.KullaniciId);
        HttpContext.Session.SetString(RolSessionKey, kullanici.Rol.ToString());

        return PersonelAnaSayfasinaYonlendir(kullanici.Rol);
    }

    // Her rol kendi paneline gider. Tanınmayan rol, oturumu kapatan Personel/Panel'e düşer.
    private IActionResult PersonelAnaSayfasinaYonlendir(KullaniciRol rol) => rol switch
    {
        KullaniciRol.Danisman => RedirectToAction("Panel", "Danisman"),
        KullaniciRol.KomisyonUyesi => RedirectToAction("Panel", "Komisyon"),
        KullaniciRol.BolumBaskani => RedirectToAction("Panel", "Yonetici"),
        KullaniciRol.BolumSekreteri => RedirectToAction("Panel", "Sekreter"),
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
