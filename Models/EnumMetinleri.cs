namespace MezuniyetOtomasyonu.Models;

// Enum değerlerinin arayüzde gösterilecek Türkçe karşılıkları.
public static class EnumMetinleri
{
    public static string Metin(this BasvuruDurumu durum) => durum switch
    {
        BasvuruDurumu.Taslak => "Taslak",
        BasvuruDurumu.Basvuruldu => "Başvurun alındı",
        BasvuruDurumu.DanismanIncelemesinde => "Danışman incelemesinde",
        BasvuruDurumu.DanismanIadeEtti => "Danışman iade etti",
        BasvuruDurumu.DanismanReddetti => "Danışman reddetti",
        BasvuruDurumu.KomisyonIncelemesinde => "Komisyon incelemesinde",
        BasvuruDurumu.KomisyonOnayladi => "Komisyon onayladı",
        BasvuruDurumu.ListeyeEklendi => "Mezuniyet listesine eklendin",
        BasvuruDurumu.MezunEdildi => "Mezun oldun",
        _ => durum.ToString()
    };

    // Personel ekranları için nötr (öğrenciye hitap etmeyen) karşılıklar.
    public static string PersonelMetin(this BasvuruDurumu durum) => durum switch
    {
        BasvuruDurumu.Taslak => "Taslak",
        BasvuruDurumu.Basvuruldu => "Başvuruldu",
        BasvuruDurumu.DanismanIncelemesinde => "Danışman incelemesinde",
        BasvuruDurumu.DanismanIadeEtti => "Danışman iade etti",
        BasvuruDurumu.DanismanReddetti => "Danışman reddetti",
        BasvuruDurumu.KomisyonIncelemesinde => "Komisyon incelemesinde",
        BasvuruDurumu.KomisyonOnayladi => "Komisyon onayladı",
        BasvuruDurumu.ListeyeEklendi => "Mezuniyet listesinde",
        BasvuruDurumu.MezunEdildi => "Mezun edildi",
        _ => durum.ToString()
    };

    public static string Metin(this CalismaDurumu durum) => durum switch
    {
        CalismaDurumu.Calisiyor => "Çalışıyor",
        CalismaDurumu.Calismiyor => "Çalışmıyor",
        _ => durum.ToString()
    };

    public static string Metin(this KullaniciRol rol) => rol switch
    {
        KullaniciRol.Danisman => "Danışman",
        KullaniciRol.KomisyonUyesi => "Komisyon üyesi",
        KullaniciRol.BolumBaskani => "Bölüm başkanı",
        KullaniciRol.BolumSekreteri => "Bölüm sekreteri",
        _ => rol.ToString()
    };

    public static string Metin(this DanismanKararTuru karar) => karar switch
    {
        DanismanKararTuru.Onay => "Onayladın",
        DanismanKararTuru.Iade => "İade ettin",
        DanismanKararTuru.Ret => "Reddettin",
        _ => karar.ToString()
    };

    // Öğrenci ekranı için: kararı danışmanın verdiğini anlatan karşılıklar.
    public static string OgrenciMetin(this DanismanKararTuru karar) => karar switch
    {
        DanismanKararTuru.Onay => "Onayladı",
        DanismanKararTuru.Iade => "İade etti",
        DanismanKararTuru.Ret => "Reddetti",
        _ => karar.ToString()
    };

    public static string Metin(this OturumTipi tip) => tip switch
    {
        OturumTipi.AyinOrtasi => "Ayın ortası",
        OturumTipi.AySonu => "Ay sonu",
        _ => tip.ToString()
    };

    public static string Metin(this OturumDurumu durum) => durum switch
    {
        OturumDurumu.Planli => "Planlı",
        OturumDurumu.Acik => "Açık",
        OturumDurumu.Sonlandirildi => "Sonlandırıldı",
        _ => durum.ToString()
    };

    public static string Metin(this KomisyonKararTuru karar) => karar switch
    {
        KomisyonKararTuru.Onay => "Onay",
        KomisyonKararTuru.Ret => "Ret",
        _ => karar.ToString()
    };
}
