using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class PersonelUstBarViewModel
{
    public string AdSoyad { get; set; } = "";
    public string? Unvan { get; set; }
    public KullaniciRol Rol { get; set; }

    // "Dr. Öğr. Üyesi Züleyha Yılmaz Acar" -> "Züleyha Yılmaz Acar"
    public string UnvansizAd =>
        !string.IsNullOrEmpty(Unvan) && AdSoyad.StartsWith(Unvan) ? AdSoyad[Unvan.Length..].Trim() : AdSoyad;

    public string BasHarfler =>
        string.Concat(UnvansizAd.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => p[0]));

    public static PersonelUstBarViewModel Olustur(Kullanici kullanici) => new()
    {
        AdSoyad = kullanici.AdSoyad,
        Unvan = kullanici.Unvan,
        Rol = kullanici.Rol
    };
}
