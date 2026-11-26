namespace MezuniyetOtomasyonu.Models;

public class Oturum
{
    public int OturumId { get; set; }

    public DateOnly PlanlananTarih { get; set; }

    public OturumTipi Tip { get; set; }

    public OturumDurumu Durum { get; set; } = OturumDurumu.Planli;

    public DateTime? SonlandirmaTarihi { get; set; }

    public int? SonlandiranId { get; set; }

    public Kullanici? Sonlandiran { get; set; }
    public ICollection<Basvuru> Basvurular { get; set; } = new List<Basvuru>();
    public ICollection<MezuniyetListesi> MezuniyetListeleri { get; set; } = new List<MezuniyetListesi>();
    public ICollection<Mezun> Mezunlar { get; set; } = new List<Mezun>();
}
