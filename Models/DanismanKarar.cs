using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

public class DanismanKarar
{
    [Key]
    public int KararId { get; set; }

    public int BasvuruId { get; set; }

    public int DanismanId { get; set; }

    public DanismanKararTuru Karar { get; set; }

    [MaxLength(1000)]
    public string? Gerekce { get; set; }

    public DateTime KararTarihi { get; set; } = DateTime.Now;

    public Basvuru Basvuru { get; set; } = null!;
    public Kullanici Danisman { get; set; } = null!;
}
