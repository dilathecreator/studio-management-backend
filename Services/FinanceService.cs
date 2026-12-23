using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Aidat ve eğitmen ücreti dışındaki gelir-gider kayıtlarını (kira, fatura, ürün satışı) yönetir.
public class FinanceService(IStudioRepository repository)
{
    private static readonly string[] Kinds = ["income", "expense"];

    public IReadOnlyList<FinanceEntryDto> GetEntries(string? period)
    {
        if (period is not null && !Regex.IsMatch(period, "^[0-9]{4}-(0[1-9]|1[0-2])$"))
            throw new ValidationException("Dönem yyyy-MM biçiminde olmalıdır; örnek: 2026-12.");
        return repository.GetFinanceEntries(period).Select(ToDto).ToArray();
    }

    public FinanceEntryDto Create(FinanceEntryRequest request)
    {
        if (request.Date is null) throw new ValidationException("Geçerli bir tarih girin (yyyy-MM-dd).");
        var kind = request.Kind?.Trim().ToLowerInvariant() ?? "";
        if (!Kinds.Contains(kind)) throw new ValidationException("Tür income (gelir) veya expense (gider) olmalıdır.");
        var amount = InputRules.Money(request.Amount, "Tutar");
        if (amount == 0) throw new ValidationException("Tutar sıfırdan büyük olmalıdır.");
        var entry = new FinanceEntry(0, request.Date.Value, InputRules.Name(request.Title, "Açıklama"), kind, amount);
        return ToDto(repository.AddFinanceEntry(entry));
    }

    public void Delete(int id)
    {
        if (!repository.GetFinanceEntries().Any(x => x.Id == id)) throw new KeyNotFoundException("Kayıt bulunamadı.");
        repository.DeleteFinanceEntry(id);
    }

    private static FinanceEntryDto ToDto(FinanceEntry entry) =>
        new(entry.Id, entry.Date, entry.Title, entry.Kind, entry.Amount, "TRY");
}
