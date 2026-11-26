using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class DanismanPanelViewModel
{
    public PersonelUstBarViewModel UstBar { get; set; } = new();

    // Danışmanın incelemesini bekleyen başvurular.
    public List<DanismanBasvuruSatiri> Bekleyenler { get; set; } = new();

    // Danışmanın karar verdiği başvurular (en yeni karar üstte).
    public List<DanismanBasvuruSatiri> Sonuclananlar { get; set; } = new();

    public int OnaySayisi => Sonuclananlar.Count(s => s.Karar == DanismanKararTuru.Onay);
    public int IadeSayisi => Sonuclananlar.Count(s => s.Karar == DanismanKararTuru.Iade);
    public int RetSayisi => Sonuclananlar.Count(s => s.Karar == DanismanKararTuru.Ret);
}

public class DanismanBasvuruSatiri
{
    public int BasvuruId { get; set; }
    public string OgrenciNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public decimal? Gano { get; set; }
    public DateTime BasvuruTarihi { get; set; }
    public BasvuruDurumu Durum { get; set; }

    // Yalnızca sonuçlandırılanlar için dolu.
    public DanismanKararTuru? Karar { get; set; }
    public DateTime? KararTarihi { get; set; }
}
