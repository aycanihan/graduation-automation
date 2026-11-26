using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class OgrenciBasvuruDetayViewModel
{
    public DateTime BasvuruTarihi { get; set; }
    public BasvuruDurumu Durum { get; set; }
    public DateOnly? OturumTarihi { get; set; }

    public string OgrenciNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public decimal? Gano { get; set; }
    public string? Bolum { get; set; }
    public CalismaDurumu? CalismaDurumu { get; set; }
    public string? CalistigiYer { get; set; }
    public string? Eposta { get; set; }
    public string? Telefon { get; set; }

    // Başvurunun en son danışman kararı (yoksa null).
    public string? DanismanAdi { get; set; }
    public DanismanKararTuru? DanismanKarari { get; set; }
    public string? DanismanGerekcesi { get; set; }
    public DateTime? DanismanKararTarihi { get; set; }

    // Yalnızca oy vermiş üyeler, en eski oy üstte.
    public List<OgrenciKomisyonOySatiri> Oylar { get; set; } = new();

    public int ToplamUye { get; set; }

    public int OnaySayisi => Oylar.Count(o => o.Karar == KomisyonKararTuru.Onay);

    // Başvuruya ait işlem kayıtları, en eski üstte.
    public List<OgrenciBasvuruGecmisSatiri> Gecmis { get; set; } = new();
}

public class OgrenciKomisyonOySatiri
{
    public string UyeAdi { get; set; } = "";
    public KomisyonKararTuru Karar { get; set; }
    public DateTime KararTarihi { get; set; }
}

public class OgrenciBasvuruGecmisSatiri
{
    public string Islem { get; set; } = "";
    public string Kim { get; set; } = "";
    public DateTime Tarih { get; set; }
}
