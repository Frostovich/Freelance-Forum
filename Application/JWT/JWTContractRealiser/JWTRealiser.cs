namespace forum.Application.JWT.JWTContractRealiser;

// Путь: Application/Infrastructure/Security/InMemoryJwtTokenGenerator.cs
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DomainEntities;
using Microsoft.Extensions.Options;
using JWTContract;



public class InMemoryJwtTokenGenerator : IJwtTokenGenerator
{
    private readonly JwtOptions _options;

    public InMemoryJwtTokenGenerator(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public string GenerateToken(User user)
    {
        
        var header = new { alg = "HS256", typ = "JWT" };
        var headerJson = JsonSerializer.Serialize(header);
        var encodedHeader = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));

        
        var now = DateTimeOffset.UtcNow;
        var payload = new
        {
            sub = user.Id.ToString(),
            username = user.Username,
            email = user.Email.Value, // Чтение из твоего Value Object
            exp = now.AddMinutes(_options.ExpiryMinutes).ToUnixTimeSeconds(),
            iat = now.ToUnixTimeSeconds()
        };
        var payloadJson = JsonSerializer.Serialize(payload);
        var encodedPayload = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));

        
        var message = $"{encodedHeader}.{encodedPayload}";
        var keyBytes = Encoding.UTF8.GetBytes(_options.SecretKey);

        using var hmac = new HMACSHA256(keyBytes);
        var signatureBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
        var encodedSignature = Base64UrlEncode(signatureBytes);

        
        return $"{message}.{encodedSignature}";
    }

    private static string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }
}