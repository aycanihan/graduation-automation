using MezuniyetOtomasyonu.Models;

namespace MezuniyetOtomasyonu.ViewModels;

public class YoneticiRaporlarViewModel
{
    public PersonelUstBarViewModel UstBar { get; set; } = new();

    // Mezun sayılarını süzen tarih aralığı (mezuniyet / oturum tarihine göre, iki uç dahil).
    public DateOnly? Baslangic { get; set; }
    public DateOnly? Bitis { get; set; }
    public string? FiltreHatasi { get; set; }

    public bool Filtreli => Baslangic.HasValue || Bitis.HasValue;

    // Özet kartları
    public int ToplamMezun { get; set; }
    public int BuDonemMezun { get; set; }
    public DateOnly? BuDonemTarihi { get; set; }
    public OturumTipi? BuDonemTipi { get; set; }
    public int BekleyenBasvuru { get; set; }
    public int ToplamBasvuru { get; set; }

    public List<RaporOturumSatiri> Donemler { get; set; } = new();
    public List<RaporDurumSatiri> DurumDagilimi { get; set; } = new();
}

public class RaporOturumSatiri
{
    public DateOnly Tarih { get; set; }
    public OturumTipi Tip { get; set; }
    public int MezunSayisi { get; set; }
}

public class RaporDurumSatiri
{
    public BasvuruDurumu Durum { get; set; }
    public int Adet { get; set; }
}
