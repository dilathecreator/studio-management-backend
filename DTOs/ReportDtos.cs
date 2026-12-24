namespace StudioManagement.DTOs;

// Finans raporu: bütün toplamlar API'de, gerçek kayıtlardan hesaplanır.
// Tahsilat (ödenen) ile bekleyen aidat ayrı alanlardadır.
public record FinanceReportDto(
    string Period,
    decimal MonthCollected,
    decimal MonthPending,
    int MonthPaidCount,
    int MonthPendingCount,
    DateOnly WeekStart,
    DateOnly WeekEnd,
    decimal WeekCollected,
    int WeekPaymentCount,
    decimal TrainerCost,
    decimal OtherIncome,
    decimal OtherExpense,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal Net,
    IReadOnlyList<TrainerCostDto> TrainerCosts,
    string Currency);

public record TrainerCostDto(int TrainerId, string Name, int SessionCount, decimal Total);
