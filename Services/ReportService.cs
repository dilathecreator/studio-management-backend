using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Finans raporunu hazırlar. Bütün toplamlar gerçek kayıtlardan, API'de hesaplanır:
// - Aylık tahsilat ve bekleyen aidat: o dönemin aidat kayıtları (ödenen / ödenmeyen ayrı)
// - Haftalık tahsilat: ödeme tarihi (paid_at) seçilen hafta içinde olan aidatlar
// - Eğitmen gideri: o aydaki oturum sayısı × eğitmenin saatlik ücreti (her oturum 1 saat)
// - Diğer gelir/gider: gelir-gider kayıtları
public class ReportService(IStudioRepository repository, StudioClock clock)
{
    public FinanceReportDto GetFinanceReport(string? period, DateOnly? weekStart)
    {
        period ??= clock.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        MembershipFeeService.ValidatePeriod(period);

        var monthStart = DateOnly.ParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
        var week = Monday(weekStart ?? clock.Today);

        var dues = repository.GetDueTotals(period);
        var payments = repository.GetPaymentsBetween(week, week.AddDays(6));
        var trainerCosts = repository.GetTrainerCosts(monthStart, monthEnd);
        var entries = repository.GetFinanceEntries(period);

        var trainerCost = trainerCosts.Sum(x => x.Total);
        var otherIncome = entries.Where(x => x.Kind == "income").Sum(x => x.Amount);
        var otherExpense = entries.Where(x => x.Kind == "expense").Sum(x => x.Amount);
        var totalIncome = dues.Collected + otherIncome;
        var totalExpense = trainerCost + otherExpense;

        return new FinanceReportDto(period,
            dues.Collected, dues.Pending, dues.PaidCount, dues.PendingCount,
            week, week.AddDays(6), payments.Amount, payments.Count,
            trainerCost, otherIncome, otherExpense, totalIncome, totalExpense, totalIncome - totalExpense,
            trainerCosts.Select(x => new TrainerCostDto(x.TrainerId, x.Name, x.SessionCount, x.Total)).ToArray(),
            "TRY");
    }

    // Haftanın pazartesi günü (hafta pazartesi başlar, pazar biter).
    private static DateOnly Monday(DateOnly day) => day.AddDays(-(((int)day.DayOfWeek + 6) % 7));
}
