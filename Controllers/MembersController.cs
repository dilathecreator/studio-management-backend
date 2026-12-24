using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Üye, ders kaydı ve aidat isteklerini ilgili servislere yönlendirir.
[ApiController]
[Route("api/members")]
public class MembersController(
    MemberService members,
    MemberLessonService lessons,
    MembershipFeeService fees) : ControllerBase
{
    [HttpGet("getMembers")]
    public ActionResult<IReadOnlyList<MemberDto>> GetMembers()
    {
        // Listeyi MemberService'ten alıp 200 OK ile arayüze döndürür.
        return Ok(members.GetMembers());
    }

    [HttpGet("getMemberById/{id:int}")]
    public ActionResult<MemberDto> GetById(int id)
    {
        return Ok(members.GetById(id));
    }

    [HttpPost("createMember")]
    public ActionResult<MemberDto> Create(MemberRequest request)
    {
        var member = members.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
    }

    [HttpPut("updateMember/{id:int}")]
    public ActionResult<MemberDto> Update(int id, MemberRequest request)
    {
        return Ok(members.Update(id, request));
    }

    // 204 No Content: silme başarılı, gönderilecek veri yok.
    [HttpDelete("deleteMember/{id:int}")]
    public IActionResult Delete(int id)
    {
        members.Delete(id);
        return NoContent();
    }

    [HttpGet("getMemberLessons/{id:int}")]
    public ActionResult<MemberLessonsDto> GetLessons(int id)
    {
        return Ok(lessons.GetLessons(id));
    }

    [HttpPut("updateMemberLessons/{id:int}")]
    public ActionResult<MemberLessonsDto> UpdateLessons(int id, MemberLessonsRequest request)
    {
        return Ok(lessons.UpdateLessons(id, request));
    }

    [HttpGet("getMemberMonthlyFee/{id:int}")]
    public ActionResult<MonthlyFeeDto> GetMonthlyFee(int id)
    {
        return Ok(fees.GetMonthlyFee(id));
    }

    [HttpPut("updateMemberMonthlyFee/{id:int}")]
    public ActionResult<MonthlyFeeDto> UpdateMonthlyFee(int id, MonthlyFeeRequest request)
    {
        return Ok(fees.UpdateMonthlyFee(id, request));
    }

    [HttpGet("getMemberDue/{id:int}/{period}")]
    public ActionResult<MembershipDueDto> GetDue(int id, string period)
    {
        return Ok(fees.GetDue(id, period));
    }

    [HttpPut("updateMemberDue/{id:int}/{period}")]
    public ActionResult<MembershipDueDto> UpdateDue(int id, string period, MembershipDueRequest request)
    {
        return Ok(fees.UpdateDue(id, period, request));
    }

    // Bir dönem için bütün üyelerin aidat durumu (Finans sayfası, tek istek).
    [HttpGet("getDues")]
    public ActionResult<IReadOnlyList<MemberDueRowDto>> GetDues([FromQuery] string period)
    {
        return Ok(fees.GetDuesForPeriod(period));
    }

    // Üyenin aidat geçmişi.
    [HttpGet("getMemberDues/{id:int}")]
    public ActionResult<IReadOnlyList<MembershipDueDto>> GetMemberDues(int id)
    {
        return Ok(fees.GetMemberDues(id));
    }

    // Hatalı aidat kaydını siler.
    [HttpDelete("deleteMemberDue/{id:int}/{period}")]
    public IActionResult DeleteDue(int id, string period)
    {
        fees.DeleteDue(id, period);
        return NoContent();
    }

    // Seçilen ay için eksik aidat kayıtlarını oluşturur: /api/members/createMonthlyDues?period=2026-12
    [HttpPost("createMonthlyDues")]
    public ActionResult<CreatedCountDto> CreateMonthlyDues([FromQuery] string period)
    {
        return Ok(fees.CreateMonthlyDues(period));
    }
}
