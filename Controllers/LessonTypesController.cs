using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Ders türlerini listeler; ders türü ekleme ve silme isteklerini servise iletir.
[ApiController]
[Route("api/lesson-types")]
public class LessonTypesController(LessonTypeService service) : ControllerBase
{
    [HttpGet("getLessonTypes")]
    public ActionResult<IReadOnlyList<LookupDto>> GetLessonTypes()
    {
        return Ok(service.GetLessonTypes());
    }

    [HttpPost("createLessonType")]
    public ActionResult<LookupDto> Create(LessonTypeRequest request)
    {
        var lessonType = service.Create(request);
        return CreatedAtAction(nameof(GetLessonTypes), null, lessonType);
    }

    [HttpDelete("deleteLessonType/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
