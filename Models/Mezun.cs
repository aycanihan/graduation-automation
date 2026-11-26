using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

public class Mezun
{
    public int MezunId { get; set; }

    [Required, MaxLength(20)]
    public string OgrenciNo { get; set; } = null!;

    [Required, MaxLength(150)]
    public string AdSoyad { get; set; } = null!;

    [MaxLength(150)]
    public string? Bolum { get; set; }

    public decimal? Gano { get; set; }

    public CalismaDurumu? CalismaDurumu { get; set; }

    [MaxLength(200)]
    public string? CalistigiYer { get; set; }

    [MaxLength(150)]
    public string? Eposta { get; set; }

    [MaxLength(20)]
    public string? Telefon { get; set; }

    public int OturumId { get; set; }

    public DateTime MezuniyetTarihi { get; set; }

    public Ogrenci Ogrenci { get; set; } = null!;
    public Oturum Oturum { get; set; } = null!;
}
