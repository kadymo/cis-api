using System.Security.Claims;
using cis.Data;
using cis.DTOs;
using cis.Models;
using cis.Repository;

namespace cis.Services;

public class TopicService
{
    private readonly ITopicRepository _repository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TopicService(ITopicRepository repository, IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _httpContextAccessor = httpContextAccessor;
    }

    private String? GetUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.User == null) return null;

        var userId = httpContext.User.FindFirst("id")?.Value;
        
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
        {
            return null;
        }
        
        return userGuid.ToString();
    }
    
    public async Task<Topic> GetTopicById(String id)
    {
        if (Guid.TryParse(id, out Guid topicId))
        { 
            var topic = await _repository.GetTopicByIdAsync(topicId);
            if (topic == null)
                throw new KeyNotFoundException("Topic not found.");
                
            return topic;
        }
        
        throw new ArgumentException("Invalid topic id.");
    }

    public async Task<List<Topic>> GetAllTopics()
    {
        var topics = await _repository.GetAllTopicsAsync();
        return topics;
    }

    public async Task<Topic> CreateTopic(TopicDto topicDto)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        if (String.IsNullOrEmpty(topicDto.title) || String.IsNullOrEmpty(topicDto.description))
        {
            throw new ArgumentException("Topic title and description are required.");
        }

        if (await _repository.ExistsTopicByTitleAsync(topicDto.title))
        {
            throw new ArgumentException("Topic with this title already exists.");
        }
        
        var topic = new Topic
        {
            Id = Guid.NewGuid(),
            UserId = currentUserId,
            Title = topicDto.title.Trim(),
            Description = topicDto.description.Trim(),
        };
        
        var createdTopic = await _repository.AddTopicAsync(topic);
        return createdTopic;
    }
    
    public async Task<Topic> UpdateTopic(string id, TopicUpdateDto topicDto)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        if (!Guid.TryParse(id, out Guid topicId))
        {
            throw new ArgumentException("Invalid topic id.");
        }

        if (string.IsNullOrWhiteSpace(topicDto.title) || string.IsNullOrWhiteSpace(topicDto.description))
        {
            throw new ArgumentException("Topic title and description are required.");
        }

        var existingTopic = await _repository.GetTopicByIdAsync(topicId);
        if (existingTopic == null)
        {
            throw new KeyNotFoundException("Topic not found.");
        }

        if (existingTopic.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You can only update your own topics.");
        }

        if (await _repository.ExistsTopicByTitleAndIdAsync(topicDto.title.Trim(), topicId))
        {
            throw new ArgumentException("Another topic with this title already exists.");
        }

        existingTopic.Title = topicDto.title.Trim();
        existingTopic.Description = topicDto.description.Trim();
        existingTopic.UpdatedAt = DateTime.UtcNow;

        var updatedTopic = await _repository.UpdateTopicAsync(existingTopic);
        return updatedTopic;
    }
    
    public async Task<bool> DeleteTopic(string id)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        if (!Guid.TryParse(id, out Guid topicId))
        {
            throw new ArgumentException("Invalid topic id.");
        }

        var existingTopic = await _repository.GetTopicByIdAsync(topicId);
        if (existingTopic == null)
        {
            throw new KeyNotFoundException("Topic not found.");
        }

        if (existingTopic.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You can only delete your own topics.");
        }

        var result = await _repository.DeleteTopicAsync(topicId);
        return result;
    }
}