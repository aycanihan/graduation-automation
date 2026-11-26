using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MezuniyetOtomasyonu.ViewModels;

public class PersonelGirisViewModel
{
    [Required(ErrorMessage = "Bir personel seç.")]
    [Display(Name = "Personel")]
    public int? KullaniciId { get; set; }

    // Dropdown seçenekleri; formdan bağlanmaz.
    [BindNever]
    public List<SelectListItem> Personeller { get; set; } = new();
}
