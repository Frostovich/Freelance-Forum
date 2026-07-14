namespace forum.Application.JWT.JWTValidator;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using JWTContract;


public class TokenValidationResult
{
    public bool IsValid { get; init; }
    public string? Error { get; init; }
    public Guid UserId { get; init; }
    public string? Username { get; init; }
    public string? Email { get; init; }
}

public interface IJwtTokenValidator
{
    TokenValidationResult ValidateToken(string token);
}

public class InMemoryJwtTokenValidator : IJwtTokenValidator
{
    private readonly JwtOptions _options;

    public InMemoryJwtTokenValidator(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public TokenValidationResult ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return new TokenValidationResult { IsValid = false, Error = "Токен пуст или отсутствует." };
        }

        
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return new TokenValidationResult { IsValid = false, Error = "Некорректный формат JWT." };
        }

        var encodedHeader = parts[0];
        var encodedPayload = parts[1];
        var encodedSignature = parts[2];

        try
        {
            
            var headerJson = Encoding.UTF8.GetString(Base64UrlDecode(encodedHeader));
            using var headerDoc = JsonDocument.Parse(headerJson);
            var rootHeader = headerDoc.RootElement;

            if (!rootHeader.TryGetProperty("alg", out var algProp) || algProp.GetString() != "HS256")
            {
                return new TokenValidationResult { IsValid = false, Error = "Неподдерживаемый алгоритм подписи токена." };
            }

            
            var message = $"{encodedHeader}.{encodedPayload}";
            var keyBytes = Encoding.UTF8.GetBytes(_options.SecretKey);
            
            byte[] computedSignatureBytes;
            using (var hmac = new HMACSHA256(keyBytes))
            {
                computedSignatureBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
            }

            
            byte[] incomingSignatureBytes = Base64UrlDecode(encodedSignature);

            
            if (!CryptographicOperations.FixedTimeEquals(computedSignatureBytes, incomingSignatureBytes))
            {
                return new TokenValidationResult { IsValid = false, Error = "Неверная подпись токена." };
            }

            
            var payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(encodedPayload));
            using var payloadDoc = JsonDocument.Parse(payloadJson);
            var rootPayload = payloadDoc.RootElement;

            
            if (!rootPayload.TryGetProperty("exp", out var expProp) || !expProp.TryGetInt64(out var exp))
            {
                return new TokenValidationResult { IsValid = false, Error = "Отсутствует метка времени жизни токена." };
            }

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (now > exp)
            {
                return new TokenValidationResult { IsValid = false, Error = "Срок действия токена истек." };
            }

            
            if (!rootPayload.TryGetProperty("iss", out var issProp) || issProp.GetString() != _options.Issuer)
            {
                return new TokenValidationResult { IsValid = false, Error = "Неверный издатель токена (iss mismatch)." };
            }

            
            if (!rootPayload.TryGetProperty("aud", out var audProp) || audProp.GetString() != _options.Audience)
            {
                return new TokenValidationResult { IsValid = false, Error = "Неверная аудитория токена (aud mismatch)." };
            }

            
            var userIdStr = rootPayload.GetProperty("sub").GetString() ?? throw new Exception("Sub claim is missing");
            var username = rootPayload.GetProperty("username").GetString() ?? throw new Exception("Username claim is missing");
            var email = rootPayload.GetProperty("email").GetString() ?? throw new Exception("Email claim is missing");

            return new TokenValidationResult
            {
                IsValid = true,
                UserId = Guid.Parse(userIdStr),
                Username = username,
                Email = email
            };
        }
        catch (JsonException)
        {
            return new TokenValidationResult { IsValid = false, Error = "Нарушена структура JSON внутри токена." };
        }
        catch (FormatException)
        {
            return new TokenValidationResult { IsValid = false, Error = "Ошибка при декодировании Base64 структуры." };
        }
        catch (Exception ex)
        {
            return new TokenValidationResult { IsValid = false, Error = $"Критическая ошибка валидации: {ex.Message}" };
        }
    }

    private static byte[] Base64UrlDecode(string input)
    {
        string output = input.Replace('-', '+').Replace('_', '/');
        switch (output.Length % 4)
        {
            case 2: output += "=="; break;
            case 3: output += "="; break;
        }
        return Convert.FromBase64String(output);
    }
}