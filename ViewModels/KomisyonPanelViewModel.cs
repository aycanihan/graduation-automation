using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class KomisyonPanelViewModel
{
    public PersonelUstBarViewModel UstBar { get; set; } = new();

    // Komisyon incelemesindeki başvurular (en eski üstte).
    public List<KomisyonBasvuruSatiri> Basvurular { get; set; } = new();

    // Aktif komisyon üyesi sayısı ("2/5 onay" gösterimi için).
    public int ToplamUye { get; set; }

    public int OyBekleyenSayisi => Basvurular.Count(b => b.BenimOyum is null);
}

public class KomisyonBasvuruSatiri
{
    public int BasvuruId { get; set; }
    public string OgrenciNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public decimal? Gano { get; set; }
    public DateTime BasvuruTarihi { get; set; }
    public int OnaySayisi { get; set; }
    public int RetSayisi { get; set; }

    // Giriş yapan üyenin oyu; oy vermediyse null.
    public KomisyonKararTuru? BenimOyum { get; set; }
}
