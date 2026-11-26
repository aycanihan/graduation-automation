using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

public class IslemLog
{
    [Key]
    public long LogId { get; set; }

    public int? BasvuruId { get; set; }

    public int? KullaniciId { get; set; }

    // Bilinçli olarak FK değil: öğrenci kaydı değişse/silinse de log kalır.
    [MaxLength(20)]
    public string? OgrenciNo { get; set; }

    [Required, MaxLength(100)]
    public string Islem { get; set; } = null!;

    public string? Detay { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    public Basvuru? Basvuru { get; set; }
    public Kullanici? Kullanici { get; set; }
}
