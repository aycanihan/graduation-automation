using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

public class MezuniyetListesi
{
    [Key]
    public int ListeId { get; set; }

    public int OturumId { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public int? OlusturanId { get; set; }

    public Oturum Oturum { get; set; } = null!;
    public Kullanici? Olusturan { get; set; }
    public ICollection<MezuniyetListesiOgrenci> Ogrenciler { get; set; } = new List<MezuniyetListesiOgrenci>();
}
