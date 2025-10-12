namespace cis.Repository;

using cis.Models;

public interface IIdeaRepository
{
    Task<IEnumerable<Idea>> GetAllIdeasAsync();
    Task<IEnumerable<Idea>> GetIdeasByUserIdAsync(string UserId);
    Task<IEnumerable<Idea>> GetIdeasByTopicIdAsync(Guid TopicId);

    Task<Idea?> GetIdeaByIdAsync(Guid Id);
    Task<Idea?> AddIdeaAsync(Idea idea);
    
    Task<Idea?> UpdateIdeaAsync(Idea idea);
    Task<bool> DeleteIdeaAsync(Guid Id);
    
    Task<bool> ExistsIdeaByIdAsync(Guid Id);
}
