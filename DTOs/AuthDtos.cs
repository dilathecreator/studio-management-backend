using System.ComponentModel.DataAnnotations;

namespace StudioManagement.DTOs;

// Giriş ekranının gönderdiği kullanıcı adı ve şifre.
public class LoginRequest
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Password { get; set; } = "";
}

// Giriş başarılıysa arayüze dönen bilgi.
public record LoginResultDto(string Username);
