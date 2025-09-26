using System.Security.Claims;
using cis.Data;
using cis.DTOs;
using cis.Models;

namespace cis.Services;

public class TopicService
{
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TopicService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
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
            var topic = await _context.FindAsync<Topic>(topicId);
            return topic;
        }
        
        throw new ArgumentException("Invalid topic id.");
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
        
        var topic = new Topic
        {
            Id = Guid.NewGuid(),
            UserId = GetUserId(),
            Title = topicDto.title,
            Description = topicDto.description,
        };
        
        await _context.AddAsync(topic);
        await _context.SaveChangesAsync();
        
        return topic;
    }
}