using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Programı listeler; oturum ekleme, güncelleme ve silme isteklerini servise iletir.
[ApiController]
[Route("api/sessions")]
public class SessionsController(SessionService service) : ControllerBase
{
    [HttpGet("getTodaySessions")]
    public ActionResult<IReadOnlyList<TodaySessionDto>> GetToday()
    {
        return Ok(service.GetToday());
    }

    [HttpGet("getSessions")]
    public ActionResult<IReadOnlyList<SessionDto>> GetSessions([FromQuery] DateOnly? date, [FromQuery] int? roomId)
        => Ok(service.GetSessions(date, roomId));

    [HttpGet("getSessionById/{id:int}")]
    public ActionResult<SessionDto> GetById(int id)
    {
        return Ok(service.GetById(id));
    }

    [HttpPost("createSession")]
    public ActionResult<SessionDto> Create(SessionRequest request)
    {
        var session = service.Create(request);
        // 201 yanıtının Location başlığı, yeni oturumun okunabileceği adresi gösterir.
        return CreatedAtAction(nameof(GetById), new { id = session.Id }, session);
    }

    [HttpPut("updateSession/{id:int}")]
    public ActionResult<SessionDto> Update(int id, SessionRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteSession/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }

    // ---- Üye–oturum kayıtları
    [HttpGet("getSessionMembers/{id:int}")]
    public ActionResult<IReadOnlyList<LookupDto>> GetSessionMembers(int id)
    {
        return Ok(service.GetSessionMembers(id));
    }

    // Gövde: {"memberId": 5}
    [HttpPost("addSessionMember/{id:int}")]
    public ActionResult<IReadOnlyList<LookupDto>> AddSessionMember(int id, SessionMemberRequest request)
    {
        return Ok(service.AddSessionMember(id, request));
    }

    // Yalnızca kaydı kaldırır; üye ve oturum silinmez.
    [HttpDelete("removeSessionMember/{id:int}/{memberId:int}")]
    public IActionResult RemoveSessionMember(int id, int memberId)
    {
        service.RemoveSessionMember(id, memberId);
        return NoContent();
    }

    [HttpGet("getMemberSessions/{memberId:int}")]
    public ActionResult<IReadOnlyList<SessionDto>> GetMemberSessions(int memberId)
    {
        return Ok(service.GetMemberSessions(memberId));
    }
}
