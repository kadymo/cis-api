using cis.Models;

namespace cis.Repository;

public interface ITopicRepository
{
    Task<List<Topic>> GetAllTopicsAsync();
    Task<Topic?> GetTopicByIdAsync(Guid id);
    Task<Topic?> GetTopicByTitleAsync(string title);
    
    Task<bool> ExistsTopicByTitleAsync(string title);
    Task<bool> ExistsTopicByTitleAndIdAsync(string title, Guid id);
    
    Task<Topic> AddTopicAsync(Topic topic);
    Task<Topic> UpdateTopicAsync(Topic topic);
    Task<bool> DeleteTopicAsync(Guid id);
}