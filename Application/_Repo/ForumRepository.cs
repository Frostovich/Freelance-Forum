using Microsoft.EntityFrameworkCore;
using forum.DomainEntities;
using forum.DomainEntities.Aggregate.Topic;
using forum.DomainEntities.IRepositories.Forum;
namespace forum.Application;


public class ForumRepository : IForumRepository
{
    private readonly Dbcontext _context;
    private readonly ILogger<ForumRepository> _logger;

    public ForumRepository(Dbcontext context, ILogger<ForumRepository> logger)
    {
        _context = context;
        _logger = logger;
    }
    public async Task<Topic> CreateTopic(string title, string description, CancellationToken ct)
    {
        var topic = new Topic
        {
            TopicContent =  description,
            TopicTitle = title
        };
        try
        {
            await _context.Set<Topic>().AddAsync(topic);
            await _context.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            throw new Exception(($"Error creating topic: {ex.Message}"));
        }
        return topic;
    }

    public async Task<Topic> GetTopic(Guid topicId, string topicTitle, CancellationToken ct = default)
    {
        try
        { 
           var findTopic =  await _context.Set<Topic>().FindAsync(topicId);
            await _context.SaveChangesAsync(ct);
            return findTopic;
        }
        catch (Exception ex)
        {
            throw new Exception(($"Error getting topic: {ex.Message}"));
        }
        
    }

    public async Task<Topic> UpdateTopic(Guid id, string title, string description, CancellationToken ct)
    {
        var topic = new Topic
        {
            TopicTitle = title,
            TopicContent =  description,
            Topicid = Guid.NewGuid()
        };
        try
        {
            var update =  _context.Set<Topic>().Update(topic);
             await _context.SaveChangesAsync(ct);
             return topic ;
        }
        catch (Exception ex)
        {
            throw new Exception("cant update topic", ex);
        }
    }

    public async Task<Topic> DeleteTopic(Guid topicId, CancellationToken ct )
    {
        try
        {
            var topic = new Topic
            {
                Topicid = Guid.NewGuid()
            };
           var delete=  await _context.Set<Topic>().Where(t => t.Topicid == topicId).ExecuteDeleteAsync(ct);
           return topic;
        }
        catch (Exception e)
        {
            throw new Exception("cant delete topic", e);
        }
    }
}