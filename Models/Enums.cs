namespace MezuniyetOtomasyonu.Models;

public enum KullaniciRol
{
    Danisman,
    KomisyonUyesi,
    BolumBaskani,
    BolumSekreteri
}

public enum CalismaDurumu
{
    Calisiyor,
    Calismiyor
}

public enum OturumTipi
{
    AyinOrtasi,
    AySonu
}

public enum OturumDurumu
{
    Planli,
    Acik,
    Sonlandirildi
}

public enum BasvuruDurumu
{
    Taslak,
    Basvuruldu,
    DanismanIncelemesinde,
    DanismanIadeEtti,
    DanismanReddetti,
    KomisyonIncelemesinde,
    KomisyonOnayladi,
    ListeyeEklendi,
    MezunEdildi
}

public enum DanismanKararTuru
{
    Onay,
    Iade,
    Ret
}

public enum KomisyonKararTuru
{
    Onay,
    Ret
}
