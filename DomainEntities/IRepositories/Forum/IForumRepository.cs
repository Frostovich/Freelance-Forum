

using forum.DomainEntities.Aggregate.Topic;

namespace forum.DomainEntities.IRepositories.Forum;

public interface IForumRepository
{
    public Task<Topic> CreateTopic(string title, string description, CancellationToken ct);
    public Task<Topic> UpdateTopic(Guid id, string title, string description, CancellationToken ct);
    public Task<Topic> DeleteTopic(Guid id, CancellationToken ct);
    public Task<Topic> GetTopic(Guid id, string topicTitle , CancellationToken ct);
}