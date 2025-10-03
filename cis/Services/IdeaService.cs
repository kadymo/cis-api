using cis.DTOs;
using cis.Models;
using cis.Repository;

namespace cis.Services;

public class IdeaService
{
    private readonly IIdeaRepository _ideaRepository;
    private readonly ITopicRepository _topicRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public IdeaService(
        IIdeaRepository ideaRepository,
        ITopicRepository topicRepository,
        IHttpContextAccessor httpContextAccessor)
    {
        _ideaRepository = ideaRepository;
        _topicRepository = topicRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    private string? GetUserId()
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

    private IdeaResponseDto MapToResponseDto(Idea idea)
    {
        return new IdeaResponseDto(
            idea.Id,
            idea.TopicId,
            idea.UserId,
            idea.Title,
            idea.Description,
            idea.CreatedAt,
            idea.UpdatedAt
        );
    }

    // READ - Get all ideas
    public async Task<IEnumerable<IdeaResponseDto>> GetAllIdeas()
    {
        var ideas = await _ideaRepository.GetAllIdeasAsync();
        return ideas.Select(MapToResponseDto);
    }

    // READ - Get ideas by user
    public async Task<IEnumerable<IdeaResponseDto>> GetIdeasByUser(string userId)
    {
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out _))
        {
            throw new ArgumentException("Invalid user id.");
        }

        var ideas = await _ideaRepository.GetIdeasByUserIdAsync(userId);
        return ideas.Select(MapToResponseDto);
    }

    // READ - Get ideas by topic
    public async Task<IEnumerable<IdeaResponseDto>> GetIdeasByTopic(string topicId)
    {
        if (string.IsNullOrEmpty(topicId) || !Guid.TryParse(topicId, out Guid topicGuid))
        {
            throw new ArgumentException("Invalid topic id.");
        }

        var topicExists = await _topicRepository.GetTopicByIdAsync(topicGuid);

        var ideas = await _ideaRepository.GetIdeasByTopicIdAsync(topicId);
        return ideas.Select(MapToResponseDto);
    }

    // CREATE - Create new idea
    public async Task<IdeaResponseDto> CreateIdea(IdeaDto ideaDto)
    {
        // Validate user authentication
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        // Validate required fields
        if (string.IsNullOrWhiteSpace(ideaDto.Title))
        {
            throw new ArgumentException("Idea title is required.");
        }

        if (string.IsNullOrWhiteSpace(ideaDto.Description))
        {
            throw new ArgumentException("Idea description is required.");
        }

        if (string.IsNullOrWhiteSpace(ideaDto.TopicId))
        {
            throw new ArgumentException("Topic id is required.");
        }

        // Validate topic id format
        if (!Guid.TryParse(ideaDto.TopicId, out Guid topicGuid))
        {
            throw new ArgumentException("Invalid topic id format.");
        }

        // Verify if topic exists
        var topic = await _topicRepository.GetTopicByIdAsync(topicGuid);
        if (topic == null)
        {
            throw new KeyNotFoundException($"Topic with id {ideaDto.TopicId} does not exist.");
        }

        // Create new idea
        var idea = new Idea
        {
            Id = Guid.NewGuid(),
            TopicId = ideaDto.TopicId,
            UserId = currentUserId,
            Title = ideaDto.Title.Trim(),
            Description = ideaDto.Description.Trim(),
        };

        var createdIdea = await _ideaRepository.AddIdeaAsync(idea);

        var ideaWithRelations = await _ideaRepository.GetIdeaByIdAsync(createdIdea.Id);

        return MapToResponseDto(ideaWithRelations!);
    }
}