using System.ComponentModel.DataAnnotations;

namespace ETicaret.WebUI.Models;

public class CheckoutViewModel
{
    // ---- Teslimat ----
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [RegularExpression(@"^[0-9\s\+\-\(\)]{10,15}$", ErrorMessage = "Geçerli bir telefon girin.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "İl zorunludur.")]
    [StringLength(50)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "İlçe zorunludur.")]
    [StringLength(50)]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres zorunludur.")]
    [StringLength(300)]
    public string AddressLine { get; set; } = string.Empty;

    // ---- Kart (sadece doğrulanır, kaydedilmez) ----
    [Required(ErrorMessage = "Kart üzerindeki isim zorunludur.")]
    [StringLength(100)]
    public string CardHolder { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kart numarası zorunludur.")]
    [RegularExpression(@"^\d{4}\s?\d{4}\s?\d{4}\s?\d{4}$", ErrorMessage = "16 haneli kart numarası girin.")]
    public string CardNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Son kullanma tarihi zorunludur.")]
    [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "AA/YY biçiminde girin (örn. 08/28).")]
    public string ExpiryDate { get; set; } = string.Empty;

    [Required(ErrorMessage = "CVV zorunludur.")]
    [RegularExpression(@"^\d{3,4}$", ErrorMessage = "3 veya 4 haneli CVV girin.")]
    public string Cvv { get; set; } = string.Empty;

    // ---- Sadece gösterim için (formdan gelmez) ----
    public List<CartItemViewModel> Items { get; set; } = new();
    public decimal TotalAmount => Items.Sum(i => i.LineTotal);
}