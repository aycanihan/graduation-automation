using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class SekreterPanelViewModel
{
    public PersonelUstBarViewModel UstBar { get; set; } = new();

    // Seçilebilecek oturumlar (en yeni tarih üstte).
    public List<SekreterOturumSecenegi> Oturumlar { get; set; } = new();

    public SekreterOturumSecenegi? SeciliOturum { get; set; }

    // Doküman (madde 8) gereği yalnızca numara, ad soyad ve GANO.
    public List<SekreterOgrenciSatiri> Ogrenciler { get; set; } = new();
}

public class SekreterOturumSecenegi
{
    public int OturumId { get; set; }
    public DateOnly Tarih { get; set; }
    public OturumTipi Tip { get; set; }
    public OturumDurumu Durum { get; set; }
    public int OgrenciSayisi { get; set; }

    public bool Sonlandirildi => Durum == OturumDurumu.Sonlandirildi;
}

public class SekreterOgrenciSatiri
{
    public string OgrenciNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public decimal? Gano { get; set; }
}
