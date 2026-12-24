namespace StudioManagement.Models;

// Üyenin belirli bir aya ait ödeme tutarını ve ödeme durumunu temsil eder.
// PaidAt: ödemenin alındığı gün. Haftalık tahsilat raporu bu tarihe göre hesaplanır; ödenmemişse boştur.
public record MembershipDue(
    int MemberId,
    string Period,
    decimal Amount,
    bool IsPaid,
    DateOnly? PaidAt = null);
