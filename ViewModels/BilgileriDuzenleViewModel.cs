using System.ComponentModel.DataAnnotations;
using MezuniyetOtomasyonu.Helpers;
using MezuniyetOtomasyonu.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MezuniyetOtomasyonu.ViewModels;

public class BilgileriDuzenleViewModel
{
    // Yalnızca üst bar için; formdan bağlanmaz.
    [BindNever]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "Çalışma durumunu seç.")]
    [Display(Name = "Çalışma durumu")]
    public CalismaDurumu? CalismaDurumu { get; set; }

    // Yalnızca "Çalışıyor" seçildiğinde zorunlu; kontrolü controller'da.
    [MaxLength(200, ErrorMessage = "En fazla 200 karakter girebilirsin.")]
    [Display(Name = "Çalıştığın yer")]
    public string? CalistigiYer { get; set; }

    [Required(ErrorMessage = "E-posta adresi gerekli.")]
    [MaxLength(150, ErrorMessage = "En fazla 150 karakter girebilirsin.")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", ErrorMessage = "Geçerli bir e-posta adresi gir (ör. ad@ornek.com).")]
    [Display(Name = "E-posta")]
    public string? Eposta { get; set; }

    [Required(ErrorMessage = "Cep telefonu gerekli.")]
    [TurkiyeCepTelefonu]
    [Display(Name = "Cep telefonu")]
    public string? Telefon { get; set; }
}
