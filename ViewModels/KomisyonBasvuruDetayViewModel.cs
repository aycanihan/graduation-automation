using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class KomisyonBasvuruDetayViewModel
{
    public PersonelUstBarViewModel UstBar { get; set; } = new();

    public int BasvuruId { get; set; }
    public DateTime BasvuruTarihi { get; set; }
    public BasvuruDurumu Durum { get; set; }
    public bool? MezuniyetUygun { get; set; }
    public DateOnly? OturumTarihi { get; set; }

    public string OgrenciNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public decimal? Gano { get; set; }
    public string? Bolum { get; set; }
    public CalismaDurumu? CalismaDurumu { get; set; }
    public string? CalistigiYer { get; set; }
    public string? Eposta { get; set; }
    public string? Telefon { get; set; }

    // Başvurunun son danışman onayı (yoksa null).
    public string? DanismanAdi { get; set; }
    public DateTime? DanismanOnayTarihi { get; set; }
    public string? DanismanNotu { get; set; }

    // Her aktif üye (ve oy vermiş eski üyeler) için bir satır; Karar null ise henüz oy vermedi.
    public List<KomisyonOySatiri> Oylar { get; set; } = new();

    public int ToplamUye { get; set; }

    public KomisyonOySatiri? BenimOyum => Oylar.FirstOrDefault(o => o.BenimMi && o.Karar is not null);

    public int OnaySayisi => Oylar.Count(o => o.Karar == KomisyonKararTuru.Onay);
    public int RetSayisi => Oylar.Count(o => o.Karar == KomisyonKararTuru.Ret);

    public bool OyVerebilir => Durum == BasvuruDurumu.KomisyonIncelemesinde && BenimOyum is null;
}

public class KomisyonOySatiri
{
    public string UyeAdi { get; set; } = "";
    public bool BenimMi { get; set; }
    public KomisyonKararTuru? Karar { get; set; }
    public string? Aciklama { get; set; }
    public DateTime? KararTarihi { get; set; }
}
