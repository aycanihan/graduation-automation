using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Models;

public class Ogrenci
{
    [Key, MaxLength(20)]
    public string OgrenciNo { get; set; } = null!;

    [Required, MaxLength(150)]
    public string AdSoyad { get; set; } = null!;

    public decimal? Gano { get; set; }

    [MaxLength(150)]
    public string? Bolum { get; set; }

    public int? DanismanId { get; set; }

    public CalismaDurumu? CalismaDurumu { get; set; }

    [MaxLength(200)]
    public string? CalistigiYer { get; set; }

    [MaxLength(150)]
    public string? Eposta { get; set; }

    [MaxLength(20)]
    public string? Telefon { get; set; }

    public DateTime? GuncellenmeTarihi { get; set; }

    // PasswordHasher<Ogrenci> ile üretilmiş hash; düz metin şifre saklanmaz.
    [MaxLength(256)]
    public string? SifreHash { get; set; }

    public Kullanici? Danisman { get; set; }
    public ICollection<Basvuru> Basvurular { get; set; } = new List<Basvuru>();
    public ICollection<MezuniyetListesiOgrenci> ListeKayitlari { get; set; } = new List<MezuniyetListesiOgrenci>();
    public Mezun? Mezun { get; set; }
}
