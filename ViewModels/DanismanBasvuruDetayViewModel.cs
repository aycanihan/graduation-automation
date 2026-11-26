using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class DanismanBasvuruDetayViewModel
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

    // Bu başvuruya verilmiş danışman kararları (en yeni üstte).
    public List<DanismanKarar> Kararlar { get; set; } = new();

    public bool KararBekliyor => Durum.DanismanKarariBekliyorMu();
}
