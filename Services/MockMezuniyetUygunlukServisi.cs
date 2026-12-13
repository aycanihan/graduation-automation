// Gerçek üniversite web servisi geldiğinde bu sınıf yerine gerçek implementasyon DI'da kaydedilecek
namespace MezuniyetOtomasyonu.Services;

// Mock: sistemde mezuniyet uygunluğunu üreten bir kaynak yok (Basvuru.MezuniyetUygun hiçbir yerde
// doldurulmuyor, seed'de de yok). Mevcut davranışla birebir aynı kalması için her zaman "bilgi yok" (null) döner;
// danışman ve komisyon ekranları bu durumda "—" gösterir.
public class MockMezuniyetUygunlukServisi : IMezuniyetUygunlukServisi
{
    public Task<bool?> MezuniyeteUygunMuAsync(string ogrenciNo, CancellationToken ct = default) =>
        Task.FromResult<bool?>(null);
}
