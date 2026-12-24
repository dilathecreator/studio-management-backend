using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Giriş ekranının kullanıcı adı ve şifre kontrolü isteğini karşılar.
[ApiController]
[Route("api/auth")]
public class AuthController(AuthService service) : ControllerBase
{
    // Doğruysa 200 ve kullanıcı adı, yanlışsa 401 döner.
    [HttpPost("login")]
    public ActionResult<LoginResultDto> Login(LoginRequest request)
    {
        return Ok(service.Login(request));
    }
}
