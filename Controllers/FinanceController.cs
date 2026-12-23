using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Gelir-gider kayıtlarını listeler; kayıt ekleme ve silme isteklerini servise iletir.
[ApiController]
[Route("api/finance")]
public class FinanceController(FinanceService service) : ControllerBase
{
    // period verilirse yalnızca o ayın kayıtları döner: /api/finance/getEntries?period=2026-12
    [HttpGet("getEntries")]
    public ActionResult<IReadOnlyList<FinanceEntryDto>> GetEntries([FromQuery] string? period)
    {
        return Ok(service.GetEntries(period));
    }

    [HttpPost("createEntry")]
    public ActionResult<FinanceEntryDto> Create(FinanceEntryRequest request)
    {
        var entry = service.Create(request);
        return CreatedAtAction(nameof(GetEntries), new { period = entry.Date.ToString("yyyy-MM", CultureInfo.InvariantCulture) }, entry);
    }

    [HttpDelete("deleteEntry/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
