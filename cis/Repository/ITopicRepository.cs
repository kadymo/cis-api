using cis.Models;

namespace cis.Repository;

public interface ITopicRepository
{
    Task<List<Topic>> GetAllTopicsAsync();
    Task<Topic> GetTopicByIdAsync(Guid id);
    Task<Topic> GetTopicByTitleAsync(string title);
    
    Task<bool> ExistsTopicByTitleAsync(string title);
    
    Task<Topic> AddTopicAsync(Topic topic);
    Task<Topic> UpdateTopicAsync(Topic topic);
    void DeleteTopicAsync(Topic topic);
}