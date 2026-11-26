namespace MezuniyetOtomasyonu.Models;

public static class BasvuruKurallari
{
    // Bu durumlardaki başvurular sonuçlanmış sayılır; öğrenci yeni başvuru başlatabilir.
    public static readonly BasvuruDurumu[] SonuclanmisDurumlar =
    {
        BasvuruDurumu.DanismanReddetti,
        BasvuruDurumu.MezunEdildi
    };

    public static bool SonuclandiMi(this BasvuruDurumu durum) => SonuclanmisDurumlar.Contains(durum);

    // Bu durumlardaki başvurular danışman kararı bekler.
    public static readonly BasvuruDurumu[] DanismanBekleyenDurumlar =
    {
        BasvuruDurumu.Basvuruldu,
        BasvuruDurumu.DanismanIncelemesinde
    };

    public static bool DanismanKarariBekliyorMu(this BasvuruDurumu durum) => DanismanBekleyenDurumlar.Contains(durum);

    // Komisyon incelemesindeki başvuru bu kadar onay oyu alınca komisyon onaylamış sayılır.
    public const int KomisyonOnayEsigi = 3;
}
