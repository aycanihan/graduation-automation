using System.ComponentModel.DataAnnotations;

namespace MezuniyetOtomasyonu.ViewModels;

public class GirisViewModel
{
    [Required(ErrorMessage = "Öğrenci numarası gerekli.")]
    [Display(Name = "Öğrenci numarası")]
    public string OgrenciNo { get; set; } = "";

    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string? Sifre { get; set; }
}
