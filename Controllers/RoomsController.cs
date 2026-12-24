using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Salonları listeler; salon ekleme, güncelleme ve silme isteklerini servise iletir.
[ApiController]
[Route("api/rooms")]
public class RoomsController(RoomService service) : ControllerBase
{
    [HttpGet("getRooms")]
    public ActionResult<IReadOnlyList<LookupDto>> GetRooms()
    {
        return Ok(service.GetRooms());
    }

    [HttpPost("createRoom")]
    public ActionResult<LookupDto> Create(RoomRequest request)
    {
        var room = service.Create(request);
        return CreatedAtAction(nameof(GetRooms), null, room);
    }

    [HttpPut("updateRoom/{id:int}")]
    public ActionResult<LookupDto> Update(int id, RoomRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteRoom/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
