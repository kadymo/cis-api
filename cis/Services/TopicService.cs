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
            UserId = GetUserId(),
            Title = topicDto.title,
            Description = topicDto.description,
        };
        
        var createdTopic = await _repository.AddTopicAsync(topic);
        return createdTopic;
    }
    
    
}