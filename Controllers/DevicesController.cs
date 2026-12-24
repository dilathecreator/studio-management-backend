using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Salonlardaki cihazları listeler; cihaz ekleme, güncelleme ve silme isteklerini servise iletir.
[ApiController]
[Route("api/devices")]
public class DevicesController(DeviceService service) : ControllerBase
{
    // roomId verilirse yalnızca o salonun cihazları döner: /api/devices/getDevices?roomId=1
    [HttpGet("getDevices")]
    public ActionResult<IReadOnlyList<DeviceDto>> GetDevices([FromQuery] int? roomId)
    {
        return Ok(service.GetDevices(roomId));
    }

    [HttpPost("createDevice")]
    public ActionResult<DeviceDto> Create(DeviceRequest request)
    {
        var device = service.Create(request);
        return CreatedAtAction(nameof(GetDevices), new { roomId = device.RoomId }, device);
    }

    [HttpPut("updateDevice/{id:int}")]
    public ActionResult<DeviceDto> Update(int id, DeviceRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteDevice/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
