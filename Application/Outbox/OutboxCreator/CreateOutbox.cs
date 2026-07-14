using forum.Application.ApplicationUnitOfWork;
using forum.Application.Outbox.OutboxTable;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace forum.Application.Outbox.OutboxCreator;

public class CreateOutbox
{
    private readonly Dbcontext _dbcontext;
    private readonly UnitOfWork _unitOfWork;

    public CreateOutbox(Dbcontext dbcontext, UnitOfWork unitOfWork)
    {
        _dbcontext = dbcontext;
        _unitOfWork = unitOfWork;
    }
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() } // Сериализуем Enums как строки
    };


    public void Enqueue<TEvent>(TEvent messageEvent) where TEvent : class
    {
        ArgumentNullException.ThrowIfNull(messageEvent);

        
        var content = JsonSerializer.Serialize(messageEvent, SerializerOptions);
        var type = typeof(TEvent);
        var typeName = $"{type.FullName}, {type.Assembly.GetName().Name}";

        var outboxMessage = new OutboxMessage(content, typeName);

        _dbcontext.OutboxMessages.Add(outboxMessage);
        _unitOfWork.SaveCommitAsync();
    }
}