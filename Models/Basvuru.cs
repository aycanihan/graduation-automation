using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

public class Basvuru
{
    public int BasvuruId { get; set; }

    [Required, MaxLength(20)]
    public string OgrenciNo { get; set; } = null!;

    public int? OturumId { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public bool? MezuniyetUygun { get; set; }

    public BasvuruDurumu Durum { get; set; } = BasvuruDurumu.Basvuruldu;

    public Ogrenci Ogrenci { get; set; } = null!;
    public Oturum? Oturum { get; set; }
    public ICollection<DanismanKarar> DanismanKararlari { get; set; } = new List<DanismanKarar>();
    public ICollection<KomisyonOy> KomisyonOylari { get; set; } = new List<KomisyonOy>();
    public ICollection<IslemLog> IslemLoglari { get; set; } = new List<IslemLog>();
}
