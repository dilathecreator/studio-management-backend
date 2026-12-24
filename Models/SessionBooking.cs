namespace StudioManagement.Models;

// Bir üyenin belirli bir oturuma (ör. 24 Aralık 17.00 Reformer) kaydıdır.
// Enrollment'tan farkı: Enrollment üyeyi bir ders türüne bağlar, SessionBooking tek bir oturuma.
public record SessionBooking(
    int SessionId,
    int MemberId);
