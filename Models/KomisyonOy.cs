using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

public class KomisyonOy
{
    [Key]
    public int OyId { get; set; }

    public int BasvuruId { get; set; }

    public int UyeId { get; set; }

    public KomisyonKararTuru Karar { get; set; }

    [MaxLength(1000)]
    public string? Aciklama { get; set; }

    public DateTime KararTarihi { get; set; } = DateTime.Now;

    public Basvuru Basvuru { get; set; } = null!;
    public Kullanici Uye { get; set; } = null!;
}
