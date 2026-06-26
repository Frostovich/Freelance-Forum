

namespace forum.DomainEntities.IRepositories.Forum;

public interface IForumRepository
{
    public Task<Topic> CreateTopic(string title, string description, CancellationToken ct);
    public Task<Topic> UpdateTopic(int id, string title, string description, CancellationToken ct);
    public Task<Topic> DeleteTopic(int id, CancellationToken ct);
    public Task<Topic> GetTopic(int id, string topicTitleб , CancellationToken ct);
}