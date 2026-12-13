namespace MezuniyetOtomasyonu.Services;

// Uygulama açılışında bir kez, sonra her 6 saatte bir:
// 1) İleri tarihli planlı oturumları hazır tutar (ayın 15'i ve son günü).
// 2) Tarihi geçmiş planlı oturumların mezuniyet listesini oluşturur (kapalıyken kaçırılanlar dahil).
// Singleton olduğu için DbContext doğrudan enjekte edilmez; her iş için yeni scope açılır.
public class OturumOtomasyonuService : BackgroundService
{
    private static readonly TimeSpan Periyot = TimeSpan.FromHours(6);
    private const int IleriAySayisi = 2;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OturumOtomasyonuService> _logger;

    public OturumOtomasyonuService(IServiceScopeFactory scopeFactory, ILogger<OturumOtomasyonuService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Periyot);

        do
        {
            await DonguCalistir(stoppingToken);
        }
        while (await BekleAsync(timer, stoppingToken));
    }

    private static async Task<bool> BekleAsync(PeriodicTimer timer, CancellationToken ct)
    {
        try
        {
            return await timer.WaitForNextTickAsync(ct);
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }

    private async Task DonguCalistir(CancellationToken ct)
    {
        // Hatalar loglanır ama servisi (ve uygulamayı) durdurmaz; bir sonraki döngüde tekrar denenir.
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var servis = scope.ServiceProvider.GetRequiredService<MezuniyetService>();
            var olusturulan = await servis.IleriOturumlariHazirlaAsync(IleriAySayisi, ct);
            if (olusturulan > 0)
            {
                _logger.LogInformation("Otomatik olarak {Sayi} ileri tarihli oturum oluşturuldu.", olusturulan);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İleri tarihli oturumlar hazırlanırken hata oluştu.");
        }

        List<int> oturumIdleri;
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            oturumIdleri = await scope.ServiceProvider.GetRequiredService<MezuniyetService>()
                .TarihiGelenPlanliOturumIdleriAsync(ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tarihi gelen oturumlar okunurken hata oluştu.");
            return;
        }

        foreach (var oturumId in oturumIdleri)
        {
            // Her oturum ayrı scope/DbContext ile işlenir: biri hata verirse diğerleri etkilenmez.
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var sonuc = await scope.ServiceProvider.GetRequiredService<MezuniyetService>()
                    .ListeOlusturAsync(oturumId, kullaniciId: null, ct);

                if (sonuc.Durum == ListeOlusturmaDurumu.Olusturuldu)
                {
                    _logger.LogInformation(
                        "Oturum {OturumId} için mezuniyet listesi otomatik oluşturuldu: {Liste} öğrenci, {Yeni} yeni mezun, {Atlanan} atlandı.",
                        oturumId, sonuc.ListedekiSayisi, sonuc.YeniMezun, sonuc.Atlanan);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Oturum {OturumId} için mezuniyet listesi otomatik oluşturulamadı.", oturumId);
            }
        }
    }
}
