using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class OgrenciPanelViewModel
{
    public string OgrenciNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public decimal? Gano { get; set; }
    public string? Bolum { get; set; }
    public string? DanismanAdi { get; set; }

    public CalismaDurumu? CalismaDurumu { get; set; }
    public string? CalistigiYer { get; set; }
    public string? Eposta { get; set; }
    public string? Telefon { get; set; }

    // Öğrencinin en son başvurusu (varsa).
    public BasvuruDurumu? BasvuruDurumu { get; set; }
    public DateTime? BasvuruTarihi { get; set; }
    public DateOnly? OturumTarihi { get; set; }

    public bool BasvuruVar => BasvuruDurumu.HasValue;

    public bool AktifBasvuruVar => BasvuruDurumu is { } durum && !durum.SonuclandiMi();

    public bool IletisimEksik =>
        CalismaDurumu is null || string.IsNullOrWhiteSpace(Eposta) || string.IsNullOrWhiteSpace(Telefon);

    public bool BasvuruBaslatilabilir => !AktifBasvuruVar && !IletisimEksik;

    public string Ad => AdSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? AdSoyad;
}
