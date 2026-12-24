using System.ComponentModel.DataAnnotations;

namespace StudioManagement.DTOs;

// Seçim listeleriyle eğitmen ücreti için API’nin aldığı ve gönderdiği alanları tanımlar.
public record LookupDto(int Id, string Name);
public record TrainerFeeDto(int TrainerId, decimal HourlyFee, string Currency);

public class TrainerFeeRequest
{
    [Required(ErrorMessage = "Saatlik ücret zorunludur.")]
    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Ücret 0 ile 1000000 arasında olmalıdır.")]
    public decimal? HourlyFee { get; set; }
}

// Yeni salon eklerken gönderilen alan.
public class RoomRequest
{
    [Required(ErrorMessage = "Salon adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Salon adı 2-100 karakter olmalıdır.")]
    public string Name { get; set; } = "";
}

// Yeni eğitmen eklerken gönderilen alanlar.
public class TrainerRequest
{
    [Required(ErrorMessage = "Eğitmen adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Eğitmen adı 2-100 karakter olmalıdır.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Saatlik ücret zorunludur.")]
    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Ücret 0 ile 1000000 arasında olmalıdır.")]
    public decimal? HourlyFee { get; set; }
}

// Cihaz listesinde salonun adı da gönderilir; arayüz ayrıca salon araması yapmaz.
public record DeviceDto(int Id, string Name, int RoomId, string Room, int Quantity);

public class DeviceRequest
{
    [Required(ErrorMessage = "Cihaz adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Cihaz adı 2-100 karakter olmalıdır.")]
    public string Name { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir salon kimliği girin.")]
    public int RoomId { get; set; }

    [Range(1, 1000, ErrorMessage = "Adet 1 ile 1000 arasında olmalıdır.")]
    public int Quantity { get; set; }
}

// Yeni ders türü eklerken gönderilen alan.
public class LessonTypeRequest
{
    [Required(ErrorMessage = "Ders adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ders adı 2-100 karakter olmalıdır.")]
    public string Name { get; set; } = "";
}
