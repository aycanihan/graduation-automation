using System.Globalization;
using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Helpers;
using MezuniyetOtomasyonu.Models;
using MezuniyetOtomasyonu.Services;
using MezuniyetOtomasyonu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Controllers;

public class OgrenciController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IOgrenciBilgiServisi _ogrenciBilgi;
    private readonly IMezuniyetUygunlukServisi _uygunluk;

    public OgrenciController(ApplicationDbContext db, IOgrenciBilgiServisi ogrenciBilgi, IMezuniyetUygunlukServisi uygunluk)
    {
        _db = db;
        _ogrenciBilgi = ogrenciBilgi;
        _uygunluk = uygunluk;
    }

    private string? OturumdakiOgrenciNo => HttpContext.Session.GetString(AccountController.OgrenciNoSessionKey);

    private IActionResult GiriseYonlendir()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Giris", "Account");
    }

    public async Task<IActionResult> Panel()
    {
        var ogrenciNo = OturumdakiOgrenciNo;
        if (string.IsNullOrEmpty(ogrenciNo))
        {
            return GiriseYonlendir();
        }

        var model = await _db.Ogrenciler
            .AsNoTracking()
            .Where(o => o.OgrenciNo == ogrenciNo)
            .Select(o => new OgrenciPanelViewModel
            {
                OgrenciNo = o.OgrenciNo,
                AdSoyad = o.AdSoyad,
                Gano = o.Gano,
                Bolum = o.Bolum,
                DanismanAdi = o.Danisman != null ? o.Danisman.AdSoyad : null,
                CalismaDurumu = o.CalismaDurumu,
                CalistigiYer = o.CalistigiYer,
                Eposta = o.Eposta,
                Telefon = o.Telefon
            })
            .FirstOrDefaultAsync();

        // Session'daki öğrenci artık yoksa oturumu kapat.
        if (model is null)
        {
            return GiriseYonlendir();
        }

        // Ad-soyad, GANO ve bölüm öğrenci bilgi servisinden gelir (servis yanıt vermezse yerel kayıt kalır).
        if (await _ogrenciBilgi.OgrenciBilgisiGetirAsync(ogrenciNo) is { } bilgi)
        {
            model.AdSoyad = bilgi.AdSoyad;
            model.Gano = bilgi.Gano;
            model.Bolum = bilgi.Bolum;
        }

        var sonBasvuru = await _db.Basvurular
            .AsNoTracking()
            .Where(b => b.OgrenciNo == ogrenciNo)
            .OrderByDescending(b => b.OlusturmaTarihi)
            .Select(b => new
            {
                b.Durum,
                b.OlusturmaTarihi,
                OturumTarihi = b.Oturum != null ? (DateOnly?)b.Oturum.PlanlananTarih : null
            })
            .FirstOrDefaultAsync();

        if (sonBasvuru is not null)
        {
            model.BasvuruDurumu = sonBasvuru.Durum;
            model.BasvuruTarihi = sonBasvuru.OlusturmaTarihi;
            model.OturumTarihi = sonBasvuru.OturumTarihi;
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> BasvuruDetay()
    {
        var ogrenciNo = OturumdakiOgrenciNo;
        if (string.IsNullOrEmpty(ogrenciNo))
        {
            return GiriseYonlendir();
        }

        // Id alınmaz: yalnızca oturumdaki öğrencinin en son başvurusu gösterilir.
        var basvuru = await _db.Basvurular
            .AsNoTracking()
            .Where(b => b.OgrenciNo == ogrenciNo)
            .OrderByDescending(b => b.OlusturmaTarihi)
            .Select(b => new
            {
                b.BasvuruId,
                Model = new OgrenciBasvuruDetayViewModel
                {
                    BasvuruTarihi = b.OlusturmaTarihi,
                    Durum = b.Durum,
                    OturumTarihi = b.Oturum != null ? (DateOnly?)b.Oturum.PlanlananTarih : null,
                    OgrenciNo = b.OgrenciNo,
                    AdSoyad = b.Ogrenci.AdSoyad,
                    Gano = b.Ogrenci.Gano,
                    Bolum = b.Ogrenci.Bolum,
                    CalismaDurumu = b.Ogrenci.CalismaDurumu,
                    CalistigiYer = b.Ogrenci.CalistigiYer,
                    Eposta = b.Ogrenci.Eposta,
                    Telefon = b.Ogrenci.Telefon
                }
            })
            .FirstOrDefaultAsync();

        if (basvuru is null)
        {
            TempData["Hata"] = "Görüntülenecek bir başvurun yok.";
            return RedirectToAction(nameof(Panel));
        }

        var basvuruId = basvuru.BasvuruId;
        var model = basvuru.Model;

        // Ad-soyad, GANO ve bölüm öğrenci bilgi servisinden gelir (servis yanıt vermezse yerel kayıt kalır).
        if (await _ogrenciBilgi.OgrenciBilgisiGetirAsync(ogrenciNo) is { } bilgi)
        {
            model.AdSoyad = bilgi.AdSoyad;
            model.Gano = bilgi.Gano;
            model.Bolum = bilgi.Bolum;
        }

        var danismanKarari = await _db.DanismanKararlari
            .AsNoTracking()
            .Where(k => k.BasvuruId == basvuruId)
            .OrderByDescending(k => k.KararTarihi)
            .Select(k => new { k.Danisman.AdSoyad, k.Karar, k.Gerekce, k.KararTarihi })
            .FirstOrDefaultAsync();

        if (danismanKarari is not null)
        {
            model.DanismanAdi = danismanKarari.AdSoyad;
            model.DanismanKarari = danismanKarari.Karar;
            model.DanismanGerekcesi = danismanKarari.Gerekce;
            model.DanismanKararTarihi = danismanKarari.KararTarihi;
        }

        model.Oylar = await _db.KomisyonOylari
            .AsNoTracking()
            .Where(o => o.BasvuruId == basvuruId)
            .OrderBy(o => o.KararTarihi)
            .Select(o => new OgrenciKomisyonOySatiri
            {
                UyeAdi = o.Uye.AdSoyad,
                Karar = o.Karar,
                KararTarihi = o.KararTarihi
            })
            .ToListAsync();

        model.ToplamUye = await _db.Kullanicilar
            .CountAsync(k => k.Rol == KullaniciRol.KomisyonUyesi && k.Aktif);

        // Kullanıcısı olmayan kayıtları öğrencinin kendisi oluşturmuştur (ör. başvuru başlatma).
        model.Gecmis = await _db.IslemLoglari
            .AsNoTracking()
            .Where(l => l.BasvuruId == basvuruId)
            .OrderBy(l => l.Tarih)
            .ThenBy(l => l.LogId)
            .Select(l => new OgrenciBasvuruGecmisSatiri
            {
                Islem = l.Islem,
                Kim = l.Kullanici != null ? l.Kullanici.AdSoyad : "Sen",
                Tarih = l.Tarih
            })
            .ToListAsync();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> BilgileriDuzenle()
    {
        var ogrenciNo = OturumdakiOgrenciNo;
        if (string.IsNullOrEmpty(ogrenciNo))
        {
            return GiriseYonlendir();
        }

        var ogrenci = await _db.Ogrenciler.AsNoTracking().FirstOrDefaultAsync(o => o.OgrenciNo == ogrenciNo);
        if (ogrenci is null)
        {
            return GiriseYonlendir();
        }

        return View(new BilgileriDuzenleViewModel
        {
            AdSoyad = ogrenci.AdSoyad,
            CalismaDurumu = ogrenci.CalismaDurumu,
            CalistigiYer = ogrenci.CalistigiYer,
            Eposta = ogrenci.Eposta,
            Telefon = ogrenci.Telefon is null ? null : TelefonNumarasi.Bicimlendir(ogrenci.Telefon)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BilgileriDuzenle(BilgileriDuzenleViewModel model)
    {
        var ogrenciNo = OturumdakiOgrenciNo;
        if (string.IsNullOrEmpty(ogrenciNo))
        {
            return GiriseYonlendir();
        }

        var ogrenci = await _db.Ogrenciler.FirstOrDefaultAsync(o => o.OgrenciNo == ogrenciNo);
        if (ogrenci is null)
        {
            return GiriseYonlendir();
        }

        if (model.CalismaDurumu == CalismaDurumu.Calisiyor && string.IsNullOrWhiteSpace(model.CalistigiYer))
        {
            ModelState.AddModelError(nameof(model.CalistigiYer), "Çalıştığın yeri yaz.");
        }

        if (!ModelState.IsValid)
        {
            model.AdSoyad = ogrenci.AdSoyad;
            return View(model);
        }

        ogrenci.CalismaDurumu = model.CalismaDurumu;
        ogrenci.CalistigiYer = model.CalismaDurumu == CalismaDurumu.Calisiyor ? model.CalistigiYer!.Trim() : null;
        ogrenci.Eposta = model.Eposta!.Trim();
        ogrenci.Telefon = TelefonNumarasi.Normalize(model.Telefon);
        ogrenci.GuncellenmeTarihi = DateTime.Now;

        await _db.SaveChangesAsync();

        TempData["Bilgi"] = "İletişim bilgilerin kaydedildi.";
        return RedirectToAction(nameof(Panel));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BasvuruBaslat()
    {
        var ogrenciNo = OturumdakiOgrenciNo;
        if (string.IsNullOrEmpty(ogrenciNo))
        {
            return GiriseYonlendir();
        }

        var ogrenci = await _db.Ogrenciler.AsNoTracking().FirstOrDefaultAsync(o => o.OgrenciNo == ogrenciNo);
        if (ogrenci is null)
        {
            return GiriseYonlendir();
        }

        // Arayüzde buton pasif olsa da kural sunucuda da uygulanır.
        if (ogrenci.CalismaDurumu is null || string.IsNullOrWhiteSpace(ogrenci.Eposta) || string.IsNullOrWhiteSpace(ogrenci.Telefon))
        {
            TempData["Hata"] = "Önce iletişim bilgilerini tamamla.";
            return RedirectToAction(nameof(Panel));
        }

        var aktifBasvuruVar = await _db.Basvurular.AnyAsync(b =>
            b.OgrenciNo == ogrenciNo && !BasvuruKurallari.SonuclanmisDurumlar.Contains(b.Durum));
        if (aktifBasvuruVar)
        {
            TempData["Hata"] = "Devam eden bir mezuniyet başvurun zaten var.";
            return RedirectToAction(nameof(Panel));
        }

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var oturum = await _db.Oturumlar
            .AsNoTracking()
            .Where(o => o.Durum == OturumDurumu.Planli && o.PlanlananTarih > bugun)
            .OrderBy(o => o.PlanlananTarih)
            .FirstOrDefaultAsync();

        var simdi = DateTime.Now;
        var basvuru = new Basvuru
        {
            OgrenciNo = ogrenciNo,
            OturumId = oturum?.OturumId,
            // Uygunluk başvuru anında servisten alınıp başvuruya yazılır; danışman/komisyon bu değeri görür.
            // Mock null döndüğü için davranış öncekiyle aynı (alan boş kalır).
            MezuniyetUygun = await _uygunluk.MezuniyeteUygunMuAsync(ogrenciNo),
            OlusturmaTarihi = simdi,
            Durum = BasvuruDurumu.Basvuruldu
        };

        _db.Basvurular.Add(basvuru);
        _db.IslemLoglari.Add(new IslemLog
        {
            Basvuru = basvuru,
            OgrenciNo = ogrenciNo,
            Islem = "Mezuniyet başvurusu oluşturuldu",
            Detay = oturum is null
                ? "Planlı oturum bulunamadı; oturum atanmadı."
                : $"Oturum: {oturum.PlanlananTarih.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)} ({oturum.Tip})",
            Tarih = simdi
        });

        // Başvuru ve log tek SaveChanges ile (tek transaction) yazılır.
        await _db.SaveChangesAsync();

        TempData["Bilgi"] = "Mezuniyet başvurun oluşturuldu.";
        return RedirectToAction(nameof(Panel));
    }
}
