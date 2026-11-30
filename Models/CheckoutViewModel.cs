using System.ComponentModel.DataAnnotations;

namespace ASPMVC.Models;

public enum DeliveryMethod
{
    [Display(Name = "Kurier (15,00 zł)")] Courier,
    [Display(Name = "Paczkomat (10,00 zł)")] ParcelLocker,
}

public enum PaymentMethod
{
    [Display(Name = "Przelew tradycyjny")] Transfer,
    [Display(Name = "BLIK")] Blik,
}

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Podaj imię i nazwisko.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Imię i nazwisko: od {2} do {1} znaków.")]
    [Display(Name = "Imię i nazwisko")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj adres e-mail.")]
    [EmailAddress(ErrorMessage = "Niepoprawny adres e-mail.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj numer telefonu.")]
    [RegularExpression(@"^(\+48)?\s?\d{3}[\s-]?\d{3}[\s-]?\d{3}$", ErrorMessage = "Telefon w formacie 123 456 789 lub +48 123 456 789.")]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj ulicę i numer budynku.")]
    [StringLength(150)]
    [Display(Name = "Adres")]
    public string Address { get; set; } = string.Empty;

    public List<CartItem> Items { get; set; } = new();
    public decimal ItemsTotal => Items.Sum(i => i.LineTotal);
}
