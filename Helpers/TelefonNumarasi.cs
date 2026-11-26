using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.Helpers;

public static class TelefonNumarasi
{
    private const string IzinVerilenAyiraclar = " -().+";

    /// <summary>
    /// Türkiye cep numarasını "05XXXXXXXXX" (11 hane) biçimine çevirir; geçersizse null döner.
    /// Kabul edilenler: 5321234567, 05321234567, +90 532 123 45 67, 0532-123-45-67 vb.
    /// </summary>
    public static string? Normalize(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return null;
        }

        if (deger.Any(c => !char.IsAsciiDigit(c) && !IzinVerilenAyiraclar.Contains(c)))
        {
            return null;
        }

        var rakamlar = new string(deger.Where(char.IsAsciiDigit).ToArray());

        if (rakamlar.Length == 12 && rakamlar.StartsWith("90"))
        {
            rakamlar = rakamlar[2..];
        }

        if (rakamlar.Length == 10 && rakamlar[0] == '5')
        {
            rakamlar = "0" + rakamlar;
        }

        return rakamlar.Length == 11 && rakamlar.StartsWith("05") ? rakamlar : null;
    }

    /// <summary>"05321234567" → "0532 123 45 67"</summary>
    public static string Bicimlendir(string telefon) =>
        telefon.Length == 11
            ? $"{telefon[..4]} {telefon[4..7]} {telefon[7..9]} {telefon[9..]}"
            : telefon;
}

public class TurkiyeCepTelefonuAttribute : ValidationAttribute
{
    public TurkiyeCepTelefonuAttribute()
        : base("Geçerli bir cep telefonu gir (ör. 0532 123 45 67).")
    {
    }

    // Boş değer Required'ın işi; burada yalnızca format kontrol edilir.
    public override bool IsValid(object? value) =>
        value is not string s || string.IsNullOrWhiteSpace(s) || TelefonNumarasi.Normalize(s) is not null;
}
