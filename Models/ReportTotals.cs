namespace StudioManagement.Models;

// Rapor için veritabanında hesaplanan toplamlar. Repository bunları tek sorguyla döndürür.
public record DueTotals(decimal Collected, decimal Pending, int PaidCount, int PendingCount);

public record PaymentTotals(decimal Amount, int Count);

public record TrainerCost(int TrainerId, string Name, int SessionCount, decimal Total);
