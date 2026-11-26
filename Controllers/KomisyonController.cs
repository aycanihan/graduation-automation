using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using MezuniyetOtomasyonu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Controllers;

public class KomisyonController : Controller
{
    private const int AciklamaMaxUzunluk = 1000;

    private readonly ApplicationDbContext _db;

    public KomisyonController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Session'da komisyon üyesi rolüyle giriş yapmış, hâlâ aktif bir kullanıcı varsa onu döndürür.
    private async Task<Kullanici?> OturumdakiUye()
    {
        var kullaniciId = HttpContext.Session.GetInt32(AccountController.KullaniciIdSessionKey);
        var rol = HttpContext.Session.GetString(AccountController.RolSessionKey);

        if (kullaniciId is null || rol != nameof(KullaniciRol.KomisyonUyesi))
        {
            return null;
        }

        var uye = await _db.Kullanicilar.AsNoTracking()
            .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.Rol == KullaniciRol.KomisyonUyesi && k.Aktif);

        // Session'daki kullanıcı artık yoksa oturumu kapat (giriş sayfasıyla döngüye girmesin).
        if (uye is null)
        {
            HttpContext.Session.Clear();
        }

        return uye;
    }

    private IActionResult GiriseYonlendir() => RedirectToAction("PersonelGiris", "Account");

    private Task<int> AktifUyeSayisi() =>
        _db.Kullanicilar.CountAsync(k => k.Rol == KullaniciRol.KomisyonUyesi && k.Aktif);

    public async Task<IActionResult> Panel()
    {
        var uye = await OturumdakiUye();
        if (uye is null)
        {
            return GiriseYonlendir();
        }

        var basvurular = await _db.Basvurular
            .AsNoTracking()
            .Where(b => b.Durum == BasvuruDurumu.KomisyonIncelemesinde)
            .OrderBy(b => b.OlusturmaTarihi)
            .Select(b => new KomisyonBasvuruSatiri
            {
                BasvuruId = b.BasvuruId,
                OgrenciNo = b.OgrenciNo,
                AdSoyad = b.Ogrenci.AdSoyad,
                Gano = b.Ogrenci.Gano,
                BasvuruTarihi = b.OlusturmaTarihi,
                OnaySayisi = b.KomisyonOylari.Count(o => o.Karar == KomisyonKararTuru.Onay),
                RetSayisi = b.KomisyonOylari.Count(o => o.Karar == KomisyonKararTuru.Ret),
                BenimOyum = b.KomisyonOylari
                    .Where(o => o.UyeId == uye.KullaniciId)
                    .Select(o => (KomisyonKararTuru?)o.Karar)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return View(new KomisyonPanelViewModel
        {
            UstBar = PersonelUstBarViewModel.Olustur(uye),
            Basvurular = basvurular,
            ToplamUye = await AktifUyeSayisi()
        });
    }

    [HttpGet]
    public async Task<IActionResult> BasvuruDetay(int id)
    {
        var uye = await OturumdakiUye();
        if (uye is null)
        {
            return GiriseYonlendir();
        }

        // Komisyondaki başvurular ve üyenin daha önce oy verdiği (sonradan onaylanmış) başvurular görülebilir.
        var model = await _db.Basvurular
            .AsNoTracking()
            .Where(b => b.BasvuruId == id
                        && (b.Durum == BasvuruDurumu.KomisyonIncelemesinde
                            || b.KomisyonOylari.Any(o => o.UyeId == uye.KullaniciId)))
            .Select(b => new KomisyonBasvuruDetayViewModel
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

        if (model is null)
        {
            TempData["Hata"] = "Başvuru bulunamadı.";
            return RedirectToAction(nameof(Panel));
        }

        var danismanOnayi = await _db.DanismanKararlari
            .AsNoTracking()
            .Where(k => k.BasvuruId == id && k.Karar == DanismanKararTuru.Onay)
            .OrderByDescending(k => k.KararTarihi)
            .Select(k => new { k.Danisman.AdSoyad, k.KararTarihi, k.Gerekce })
            .FirstOrDefaultAsync();

        if (danismanOnayi is not null)
        {
            model.DanismanAdi = danismanOnayi.AdSoyad;
            model.DanismanOnayTarihi = danismanOnayi.KararTarihi;
            model.DanismanNotu = danismanOnayi.Gerekce;
        }

        var oylar = await _db.KomisyonOylari
            .AsNoTracking()
            .Where(o => o.BasvuruId == id)
            .Select(o => new { o.UyeId, o.Uye.AdSoyad, o.Karar, o.Aciklama, o.KararTarihi })
            .ToListAsync();

        var uyeler = await _db.Kullanicilar
            .AsNoTracking()
            .Where(k => k.Rol == KullaniciRol.KomisyonUyesi && k.Aktif)
            .Select(k => new { k.KullaniciId, k.AdSoyad })
            .ToListAsync();

        // Oy verenler önce (en eski oy üstte), ardından henüz oy vermemiş aktif üyeler.
        model.Oylar = oylar
            .OrderBy(o => o.KararTarihi)
            .Select(o => new KomisyonOySatiri
            {
                UyeAdi = o.AdSoyad,
                BenimMi = o.UyeId == uye.KullaniciId,
                Karar = o.Karar,
                Aciklama = o.Aciklama,
                KararTarihi = o.KararTarihi
            })
            .Concat(uyeler
                .Where(u => oylar.All(o => o.UyeId != u.KullaniciId))
                .OrderBy(u => u.AdSoyad)
                .Select(u => new KomisyonOySatiri
                {
                    UyeAdi = u.AdSoyad,
                    BenimMi = u.KullaniciId == uye.KullaniciId
                }))
            .ToList();

        model.ToplamUye = uyeler.Count;
        model.UstBar = PersonelUstBarViewModel.Olustur(uye);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Onayla(int id, string? aciklama) =>
        OyKaydet(id, KomisyonKararTuru.Onay, aciklama);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reddet(int id, string? aciklama) =>
        OyKaydet(id, KomisyonKararTuru.Ret, aciklama);

    private async Task<IActionResult> OyKaydet(int basvuruId, KomisyonKararTuru karar, string? aciklama)
    {
        var uye = await OturumdakiUye();
        if (uye is null)
        {
            return GiriseYonlendir();
        }

        var basvuru = await _db.Basvurular
            .AsNoTracking()
            .Where(b => b.BasvuruId == basvuruId)
            .Select(b => new { b.BasvuruId, b.OgrenciNo, b.Durum, b.Ogrenci.AdSoyad })
            .FirstOrDefaultAsync();

        if (basvuru is null)
        {
            TempData["Hata"] = "Başvuru bulunamadı.";
            return RedirectToAction(nameof(Panel));
        }

        // Arayüzde butonlar yalnızca uygun başvurularda görünse de kurallar sunucuda da uygulanır.
        if (basvuru.Durum != BasvuruDurumu.KomisyonIncelemesinde)
        {
            TempData["Hata"] = "Bu başvuru artık komisyon incelemesinde değil.";
            return RedirectToAction(nameof(Panel));
        }

        if (await _db.KomisyonOylari.AnyAsync(o => o.BasvuruId == basvuruId && o.UyeId == uye.KullaniciId))
        {
            TempData["Hata"] = "Bu başvuruya zaten oy verdiniz.";
            return RedirectToAction(nameof(BasvuruDetay), new { id = basvuruId });
        }

        aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim();

        if (aciklama is { Length: > AciklamaMaxUzunluk })
        {
            TempData["Hata"] = $"Açıklama en fazla {AciklamaMaxUzunluk} karakter olabilir.";
            return RedirectToAction(nameof(BasvuruDetay), new { id = basvuruId });
        }

        var simdi = DateTime.Now;
        var toplamUye = await AktifUyeSayisi();
        var oncekiOnay = await _db.KomisyonOylari
            .CountAsync(o => o.BasvuruId == basvuruId && o.Karar == KomisyonKararTuru.Onay);

        _db.KomisyonOylari.Add(new KomisyonOy
        {
            BasvuruId = basvuruId,
            UyeId = uye.KullaniciId,
            Karar = karar,
            Aciklama = aciklama,
            KararTarihi = simdi
        });

        _db.IslemLoglari.Add(new IslemLog
        {
            BasvuruId = basvuruId,
            KullaniciId = uye.KullaniciId,
            OgrenciNo = basvuru.OgrenciNo,
            Islem = karar == KomisyonKararTuru.Onay ? "Komisyon üyesi onay oyu verdi" : "Komisyon üyesi ret oyu verdi",
            Detay = $"Onay: {oncekiOnay + (karar == KomisyonKararTuru.Onay ? 1 : 0)}/{toplamUye}"
                    + (aciklama is null ? "" : $". Açıklama: {aciklama}"),
            Tarih = simdi
        });

        // Oy ve log tek SaveChanges ile (tek transaction) yazılır.
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Yukarıdaki kontrolle aynı anda gelen ikinci oy (BasvuruId, UyeId) unique index'ine takılır.
            if (await _db.KomisyonOylari.AnyAsync(o => o.BasvuruId == basvuruId && o.UyeId == uye.KullaniciId))
            {
                TempData["Hata"] = "Bu başvuruya zaten oy verdiniz.";
                return RedirectToAction(nameof(BasvuruDetay), new { id = basvuruId });
            }

            throw;
        }

        var komisyonOnayladi = false;

        if (karar == KomisyonKararTuru.Onay)
        {
            // Oy kaydedildikten sonra veritabanından yeniden sayılır; eşzamanlı oylar da hesaba katılır.
            var onaySayisi = await _db.KomisyonOylari
                .CountAsync(o => o.BasvuruId == basvuruId && o.Karar == KomisyonKararTuru.Onay);

            if (onaySayisi >= BasvuruKurallari.KomisyonOnayEsigi)
            {
                // Koşullu güncelleme: durum zaten değiştiyse 0 satır döner, log iki kez yazılmaz.
                var guncellenen = await _db.Basvurular
                    .Where(b => b.BasvuruId == basvuruId && b.Durum == BasvuruDurumu.KomisyonIncelemesinde)
                    .ExecuteUpdateAsync(s => s.SetProperty(b => b.Durum, BasvuruDurumu.KomisyonOnayladi));

                if (guncellenen == 1)
                {
                    komisyonOnayladi = true;
                    _db.IslemLoglari.Add(new IslemLog
                    {
                        BasvuruId = basvuruId,
                        KullaniciId = uye.KullaniciId,
                        OgrenciNo = basvuru.OgrenciNo,
                        Islem = "Komisyon başvuruyu onayladı",
                        Detay = $"Durum: {BasvuruDurumu.KomisyonIncelemesinde} -> {BasvuruDurumu.KomisyonOnayladi}. "
                                + $"Onay: {onaySayisi}/{toplamUye}",
                        Tarih = DateTime.Now
                    });
                    await _db.SaveChangesAsync();
                }
            }
        }

        TempData["Bilgi"] = komisyonOnayladi
            ? $"Oyunuz kaydedildi. {basvuru.AdSoyad} {BasvuruKurallari.KomisyonOnayEsigi} onaya ulaştı; başvuru komisyonca onaylandı."
            : $"Oyunuz kaydedildi ({basvuru.AdSoyad}).";
        return RedirectToAction(nameof(Panel));
    }
}
