using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class YoneticiMezunlarViewModel
{
    public PersonelUstBarViewModel UstBar { get; set; } = new();

    // Ad veya öğrenci numarasında aranan metin.
    public string? Arama { get; set; }

    public List<YoneticiMezunSatiri> Mezunlar { get; set; } = new();

    // Filtre uygulanmadan toplam mezun sayısı.
    public int ToplamMezun { get; set; }

    public bool Filtreli => !string.IsNullOrWhiteSpace(Arama);
}

public class YoneticiMezunSatiri
{
    public string OgrenciNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string? Bolum { get; set; }
    public decimal? Gano { get; set; }
    public DateOnly OturumTarihi { get; set; }
    public OturumTipi OturumTipi { get; set; }
    public DateTime MezuniyetTarihi { get; set; }
}
