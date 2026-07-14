// Путь: Application/Infrastructure/Cryptography/BCryptHashProvider.cs
using System.Security.Cryptography;
using System.Text;
using forum.DomainEntities.DomainHashService;
using BCryptNet = BCrypt.Net.BCrypt;

namespace forum.Application.ServiceHash;

public class BCryptHashProvider : IHashProvider
{
    private readonly ILogger<BCryptHashProvider> _logger;
    
    
    private const int DefaultWorkFactor = 11; 
    private const int MinAllowedWorkFactor = 10; 
    private const int MaxAllowedWorkFactor = 14; 

    private readonly int _workFactor;

    public BCryptHashProvider(ILogger<BCryptHashProvider> logger) : this(logger, DefaultWorkFactor)
    {
    }

    public BCryptHashProvider(ILogger<BCryptHashProvider> logger, int workFactor)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        
        if (workFactor < MinAllowedWorkFactor || workFactor > MaxAllowedWorkFactor)
        {
            _logger.LogError(
                "КРИТИЧЕСКАЯ НАСТРОЙКА БЕЗОПАСНОСТИ: Попытка установить небезопасный WorkFactor {RequestedFactor}. " +
                "Разрешенный диапазон: {Min}-{Max}. Значение принудительно сброшено на безопасный дефолт: {Default}.", 
                workFactor, MinAllowedWorkFactor, MaxAllowedWorkFactor, DefaultWorkFactor);
            
            _workFactor = DefaultWorkFactor;
        }
        else
        {
            _workFactor = workFactor;
        }
    }

    public string Secure(string rawPassword)
    {
        if (string.IsNullOrWhiteSpace(rawPassword))
        {
            _logger.LogWarning("Попытка хэширования пустого пароля отклонена.");
            throw new ArgumentException("Пароль не может быть пустым или состоять из пробелов.", nameof(rawPassword));
        }

        try
        {
            return BCryptNet.HashPassword(rawPassword, _workFactor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Критическая ошибка во время генерации хэша пароля.");
            throw new CryptographicException("Не удалось безопасно обработать пароль.", ex);
        }
    }

    public bool Verify(string rawPassword, string hashedPassword)
    {
        
        if (string.IsNullOrWhiteSpace(rawPassword) || string.IsNullOrWhiteSpace(hashedPassword))
        {
            _logger.LogWarning("Проверка пароля отклонена: один из параметров пуст.");
            return false;
        }

        try
        {
            
            bool isMatch = BCryptNet.Verify(rawPassword, hashedPassword);

            
            
            byte[] expectedBytes = Encoding.UTF8.GetBytes(isMatch.ToString());
            byte[] actualBytes = Encoding.UTF8.GetBytes(true.ToString());

            
            bool secureCompare = CryptographicOperations.FixedTimeEquals(expectedBytes, actualBytes);

            if (!secureCompare || !isMatch)
            {
                _logger.LogWarning("Неудачная попытка входа: пароль не совпадает с хэшем.");
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            
            _logger.LogError(ex, "Критическая ошибка при сверке хэша пароля.");
            return false;
        }
    }
}