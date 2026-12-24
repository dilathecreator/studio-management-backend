using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Varsayılan aylık aidatı ve her aya ait gerçek ödeme kaydını ayrı yönetir.
public class MembershipFeeService(IStudioRepository repository, MemberService members, StudioClock clock)
{
    public MonthlyFeeDto GetMonthlyFee(int id) => new(id, members.GetRequiredMember(id).MonthlyFee, "TRY");

    // Aylık aidat tutarını değiştirir; örneğin Aralık ayına ait bir ödeme kaydı oluşturmaz.
    public MonthlyFeeDto UpdateMonthlyFee(int id, MonthlyFeeRequest request)
    {
        members.GetRequiredMember(id);
        repository.UpdateMonthlyFee(id, InputRules.Money(request.MonthlyFee, "Aylık aidat"));
        return GetMonthlyFee(id);
    }

    public MembershipDueDto GetDue(int id, string period)
    {
        var member = members.GetRequiredMember(id);
        ValidatePeriod(period);
        var due = repository.GetDue(id, period);
        // Kayıt yoksa sadece önerilen tutar gösterilir; ödeme yapılmış sayılmaz.
        return new MembershipDueDto(id, period, due?.Amount ?? member.MonthlyFee,
            due?.IsPaid ?? false, due is not null, "TRY", due?.PaidAt);
    }

    public MembershipDueDto UpdateDue(int id, string period, MembershipDueRequest request)
    {
        members.GetRequiredMember(id);
        ValidatePeriod(period);
        var amount = InputRules.Money(request.Amount, "Dönem tutarı");
        if (request.IsPaid is null) throw new ValidationException("isPaid alanı zorunludur.");
        // Ödeme tarihi: yeni ödendiyse bugün; zaten ödenmişse eski tarih korunur; ödenmedi yapılırsa silinir.
        var existing = repository.GetDue(id, period);
        DateOnly? paidAt = request.IsPaid.Value ? (existing?.IsPaid == true ? existing.PaidAt ?? clock.Today : clock.Today) : null;
        repository.SaveDue(new MembershipDue(id, period, amount, request.IsPaid.Value, paidAt));
        return GetDue(id, period);
    }

    // Bir dönem için bütün üyelerin aidat durumu. Üye listesi ve o dönemin kayıtları iki sorguyla alınır;
    // her üye için ayrı istek atılmaz (performans).
    public IReadOnlyList<MemberDueRowDto> GetDuesForPeriod(string period)
    {
        ValidatePeriod(period);
        var records = repository.GetDues(period).ToDictionary(x => x.MemberId);
        return repository.GetMembers().Select(member =>
        {
            var due = records.GetValueOrDefault(member.Id);
            return new MemberDueRowDto(member.Id, member.Name, period, due?.Amount ?? member.MonthlyFee,
                due?.IsPaid ?? false, due is not null, due?.PaidAt, "TRY");
        }).ToArray();
    }

    // Üyenin bütün aidat kayıtları (yeniden eskiye): aidat geçmişi.
    public IReadOnlyList<MembershipDueDto> GetMemberDues(int id)
    {
        members.GetRequiredMember(id);
        return repository.GetMemberDues(id)
            .Select(x => new MembershipDueDto(x.MemberId, x.Period, x.Amount, x.IsPaid, true, "TRY", x.PaidAt)).ToArray();
    }

    // Hatalı girilen bir aidat kaydını siler. Üye ve diğer aylar etkilenmez.
    public void DeleteDue(int id, string period)
    {
        members.GetRequiredMember(id);
        ValidatePeriod(period);
        if (repository.GetDue(id, period) is null) throw new KeyNotFoundException("Bu döneme ait aidat kaydı yok.");
        repository.DeleteDue(id, period);
    }

    // Seçilen ay için, aylık aidatı tanımlı olup kaydı olmayan her üyeye "bekliyor" durumunda aidat oluşturur.
    // Mevcut kayıtlara dokunmaz; tekrar çalıştırmak çift kayıt üretmez.
    public CreatedCountDto CreateMonthlyDues(string period)
    {
        ValidatePeriod(period);
        var recorded = repository.GetDues(period).Select(x => x.MemberId).ToHashSet();
        var created = 0;
        foreach (var member in repository.GetMembers().Where(m => m.MonthlyFee > 0 && !recorded.Contains(m.Id)))
        {
            repository.SaveDue(new MembershipDue(member.Id, period, member.MonthlyFee, false));
            created++;
        }
        return new CreatedCountDto(period, created);
    }

    internal static void ValidatePeriod(string period)
    {
        if (period.Length != 7 || !DateOnly.TryParseExact(period + "-01", "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new ValidationException("Dönem yyyy-MM biçiminde olmalıdır; örnek: 2026-12.");
    }
}
