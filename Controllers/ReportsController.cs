using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Finans raporunu döndürür. Hesap ReportService'te, toplamlar repository'de tek sorguyla yapılır.
[ApiController]
[Route("api/reports")]
public class ReportsController(ReportService service) : ControllerBase
{
    // Örnek: /api/reports/getFinanceReport?period=2026-12&weekStart=2026-12-21
    // İkisi de isteğe bağlı: verilmezse bu ay ve bu hafta kullanılır.
    [HttpGet("getFinanceReport")]
    public ActionResult<FinanceReportDto> GetFinanceReport([FromQuery] string? period, [FromQuery] DateOnly? weekStart)
    {
        return Ok(service.GetFinanceReport(period, weekStart));
    }
}
