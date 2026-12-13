namespace MezuniyetOtomasyonu.Services;

// Öğrenci numarasından mezuniyete uygunluk bilgisini getirir
// (true: uygun, false: uygun değil, null: bilgi yok / belirlenemedi).
public interface IMezuniyetUygunlukServisi
{
    Task<bool?> MezuniyeteUygunMuAsync(string ogrenciNo, CancellationToken ct = default);
}
