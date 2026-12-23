namespace StudioManagement.Models;

// Bir salonda bulunan cihazı (ör. reformer aleti) ve kaç adet olduğunu tutar.
public record Device(
    int Id,
    string Name,
    int RoomId,
    int Quantity);
