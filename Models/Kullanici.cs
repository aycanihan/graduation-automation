using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

public class Kullanici
{
    public int KullaniciId { get; set; }

    [Required, MaxLength(150)]
    public string AdSoyad { get; set; } = null!;

    [MaxLength(50)]
    public string? Unvan { get; set; }

    [Required, MaxLength(150)]
    public string Eposta { get; set; } = null!;

    [MaxLength(256)]
    public string? SifreHash { get; set; }

    public KullaniciRol Rol { get; set; }

    public bool Aktif { get; set; } = true;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public ICollection<Ogrenci> DanismanOlduguOgrenciler { get; set; } = new List<Ogrenci>();
    public ICollection<Oturum> SonlandirdigiOturumlar { get; set; } = new List<Oturum>();
    public ICollection<DanismanKarar> DanismanKararlari { get; set; } = new List<DanismanKarar>();
    public ICollection<KomisyonOy> KomisyonOylari { get; set; } = new List<KomisyonOy>();
    public ICollection<MezuniyetListesi> OlusturduguListeler { get; set; } = new List<MezuniyetListesi>();
    public ICollection<IslemLog> IslemLoglari { get; set; } = new List<IslemLog>();
}
