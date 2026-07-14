// Путь: Application/Infrastructure/Security/JwtOptions.cs
namespace forum.Application.JWT.JWTContract;
using forum.DomainEntities;
public class JwtOptions
{
    public string SecretKey { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public int ExpiryMinutes { get; set; }
}

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
