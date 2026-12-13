using System.ComponentModel.DataAnnotations;
using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class YoneticiPanelViewModel
{
    public PersonelUstBarViewModel UstBar { get; set; } = new();

    // Tüm oturumlar (en yakın tarih üstte).
    public List<YoneticiOturumSatiri> Oturumlar { get; set; } = new();

    // Oluşturulmuş mezuniyet listeleri (en yeni üstte).
    public List<YoneticiListeSatiri> Listeler { get; set; } = new();

    public int MezunSayisi { get; set; }

    public YeniOturumViewModel YeniOturum { get; set; } = new();

    public int PlanliOturumSayisi => Oturumlar.Count(o => o.Durum == OturumDurumu.Planli);
}

public class YoneticiOturumSatiri
{
    public int OturumId { get; set; }
    public DateOnly PlanlananTarih { get; set; }
    public OturumTipi Tip { get; set; }
    public OturumDurumu Durum { get; set; }
    public DateTime? SonlandirmaTarihi { get; set; }

    // Komisyonca onaylanmış, listeye alınmaya hazır başvurular.
    public int HazirSayisi { get; set; }

    // Hâlâ danışman/komisyon aşamasında olan başvurular.
    public int SurecteSayisi { get; set; }

    // Bu oturumda mezun edilen öğrenciler (liste oluşturulduktan sonra dolar).
    public int MezunSayisi { get; set; }

    public bool ListeOlusturulabilir => Durum == OturumDurumu.Planli;
}

public class YoneticiListeSatiri
{
    public int ListeId { get; set; }
    public DateOnly OturumTarihi { get; set; }
    public OturumTipi OturumTipi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public string? OlusturanAdi { get; set; }
    public int OgrenciSayisi { get; set; }
}

public class YeniOturumViewModel
{
    [Required(ErrorMessage = "Oturum tarihini seçin.")]
    [Display(Name = "Planlanan tarih")]
    public DateOnly? Tarih { get; set; }

    [Required(ErrorMessage = "Oturum tipini seçin.")]
    [Display(Name = "Oturum tipi")]
    public OturumTipi? Tip { get; set; }
}
