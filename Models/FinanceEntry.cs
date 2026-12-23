namespace StudioManagement.Models;

// Aidat ve eğitmen ücreti dışındaki gelir veya gider kaydıdır (ör. kira, ürün satışı).
// Kind yalnızca "income" (gelir) veya "expense" (gider) olabilir.
public record FinanceEntry(
    int Id,
    DateOnly Date,
    string Title,
    string Kind,
    decimal Amount);
