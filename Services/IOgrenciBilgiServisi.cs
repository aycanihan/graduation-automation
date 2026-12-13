namespace MezuniyetOtomasyonu.Services;

// Üniversitenin öğrenci bilgi sisteminden gelen temel akademik bilgiler.
public record OgrenciBilgiDto(string OgrenciNo, string AdSoyad, decimal? Gano, string? Bolum);

// Öğrenci numarasından ad-soyad, GANO ve bölüm bilgisini getirir.
// Öğrenci bulunamazsa null döner.
public interface IOgrenciBilgiServisi
{
    Task<OgrenciBilgiDto?> OgrenciBilgisiGetirAsync(string ogrenciNo, CancellationToken ct = default);
}
