// Gerçek üniversite web servisi geldiğinde bu sınıf yerine gerçek implementasyon DI'da kaydedilecek
using MezuniyetOtomasyonu.Data;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Services;

// Mock: bilgiyi yerel Ogrenci tablosundan (seed verisi) okur.
public class MockOgrenciBilgiServisi : IOgrenciBilgiServisi
{
    private readonly ApplicationDbContext _db;

    public MockOgrenciBilgiServisi(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<OgrenciBilgiDto?> OgrenciBilgisiGetirAsync(string ogrenciNo, CancellationToken ct = default) =>
        _db.Ogrenciler
            .AsNoTracking()
            .Where(o => o.OgrenciNo == ogrenciNo)
            .Select(o => new OgrenciBilgiDto(o.OgrenciNo, o.AdSoyad, o.Gano, o.Bolum))
            .FirstOrDefaultAsync(ct);
}
