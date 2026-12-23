using System.ComponentModel.DataAnnotations;

namespace StudioManagement.DTOs;

// Gelir-gider kayıtlarının API'de gönderilen ve alınan alanları.
public record FinanceEntryDto(int Id, DateOnly Date, string Title, string Kind, decimal Amount, string Currency);

public class FinanceEntryRequest
{
    [Required(ErrorMessage = "Tarih zorunludur (yyyy-MM-dd).")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Açıklama 2-100 karakter olmalıdır.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Tür zorunludur: income (gelir) veya expense (gider).")]
    public string Kind { get; set; } = "";

    [Required(ErrorMessage = "Tutar zorunludur.")]
    // Sınırlar tam sayı yazılır: "0.01" gibi ondalıklı metin Türkçe sistemde (virgüllü) okunamaz.
    // Sıfır tutarı FinanceService ayrıca reddeder.
    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Tutar 0 ile 1000000 arasında olmalıdır.")]
    public decimal? Amount { get; set; }
}
