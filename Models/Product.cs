using System.ComponentModel.DataAnnotations;

namespace ASPMVC.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Podaj nazwę produktu.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od {2} do {1} znaków.")]
    [Display(Name = "Nazwa")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj opis produktu.")]
    [StringLength(2000, ErrorMessage = "Opis może mieć maksymalnie {1} znaków.")]
    [Display(Name = "Opis")]
    public string Description { get; set; } = string.Empty;


    [Required(ErrorMessage = "Podaj cenę.")]
    [Range(0.01, 100000, ErrorMessage = "Cena musi być z przedziału {1}–{2} zł.")]
    [Display(Name = "Cena (zł)")]
    public decimal Price { get; set; } // currency info here too

    [Required(ErrorMessage = "Wybierz kategorię.")]
    [Display(Name = "Kategoria")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj stan magazynowy.")]
    [Range(0, 10000, ErrorMessage = "Stan magazynowy musi być z przedziału {1}–{2}.")]
    [Display(Name = "Stan magazynowy")]
    public int Stock { get; set; }
}
