using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

// Bileşik PK (ListeId, OgrenciNo) ApplicationDbContext içinde tanımlanır.
public class MezuniyetListesiOgrenci
{
    public int ListeId { get; set; }

    [MaxLength(20)]
    public string OgrenciNo { get; set; } = null!;

    public MezuniyetListesi Liste { get; set; } = null!;
    public Ogrenci Ogrenci { get; set; } = null!;
}
