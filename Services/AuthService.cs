using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using StudioManagement.DTOs;

namespace StudioManagement.Services;

// Giriş ekranındaki kullanıcı adı ve şifreyi, ayarlardaki (Auth:Username, Auth:Password) değerlerle karşılaştırır.
// Şifre kodda veya appsettings.json'da durmaz; user-secrets ya da ortam değişkeninden okunur.
// Not: Bu basit bir giriş kontrolüdür; diğer API adreslerini korumaz.
public class AuthService(IConfiguration configuration)
{
    public LoginResultDto Login(LoginRequest request)
    {
        var username = configuration["Auth:Username"];
        var password = configuration["Auth:Password"];
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            throw new ValidationException("Giriş şifresi ayarlanmamış. API klasöründe: dotnet user-secrets set \"Auth:Password\" \"<şifre>\"");

        // Sabit süreli karşılaştırma: yanıt süresinden şifrenin kaç harfinin doğru olduğu anlaşılamaz.
        var userMatches = SameText(request.Username.Trim(), username);
        var passwordMatches = SameText(request.Password, password);
        if (!userMatches || !passwordMatches)
            throw new UnauthorizedAccessException("Kullanıcı adı veya şifre hatalı.");
        return new LoginResultDto(username);
    }

    private static bool SameText(string given, string expected) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(given), Encoding.UTF8.GetBytes(expected));
}
