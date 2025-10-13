using cis.DTOs;
using cis.Models;
using cis.Models.Enums;
using cis.Repository;

namespace cis.Services;

public class IdeaService
{
    private readonly IIdeaRepository _ideaRepository;
    private readonly ITopicRepository _topicRepository;
    private readonly IVoteRepository _voteRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public IdeaService(
        IIdeaRepository ideaRepository,
        ITopicRepository topicRepository,
        IVoteRepository voteRepository,
        IHttpContextAccessor httpContextAccessor)
    {
        _ideaRepository = ideaRepository;
        _topicRepository = topicRepository;
        _voteRepository = voteRepository;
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
            idea.Id.ToString(),
            idea.TopicId,
            idea.UserId,
            idea.Title,
            idea.Description,
            idea.Status.ToString(),
            idea.CreatedAt,
            idea.UpdatedAt,
            idea.Votes.Count
        );
    }

    public async Task<IEnumerable<IdeaResponseDto>> GetAllIdeas()
    {
        var ideas = await _ideaRepository.GetAllIdeasAsync();
        return ideas.Select(MapToResponseDto);
    }

    public async Task<IEnumerable<IdeaResponseDto>> GetIdeasByUser(string userId)
    {
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out _))
        {
            throw new ArgumentException("Invalid user id.");
        }

        var ideas = await _ideaRepository.GetIdeasByUserIdAsync(userId);
        
        return ideas.Select(MapToResponseDto);
    }
    
    public async Task<IEnumerable<IdeaResponseDto>> GetIdeasVotedByCurrentUser()
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        var currentUserIdeas = await _ideaRepository.GetAllIdeasAsync();
        var currentUserVotes = await _voteRepository.GetVotesByUserIdAsync(Guid.Parse(currentUserId));
        
        var ideas = currentUserIdeas.Where(idea => currentUserVotes.Any(vote => vote.IdeaId == idea.Id));
        return ideas.Select(MapToResponseDto);
    }

    public async Task<IEnumerable<IdeaResponseDto>> GetIdeasByTopic(string topicId)
    {
        if (string.IsNullOrEmpty(topicId) || !Guid.TryParse(topicId, out Guid topicGuid))
        {
            throw new ArgumentException("Invalid topic id.");
        }

        var ideas = await _ideaRepository.GetIdeasByTopicIdAsync(topicGuid);
        return ideas.Select(MapToResponseDto);
    }
    
    public async Task<IdeaResponseDto> CreateIdea(IdeaDto ideaDto)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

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

        if (!Guid.TryParse(ideaDto.TopicId, out Guid topicGuid))
        {
            throw new ArgumentException("Invalid topic id format.");
        }

        var topic = await _topicRepository.GetTopicByIdAsync(topicGuid);
        if (topic == null)
        {
            throw new KeyNotFoundException($"Topic with id {ideaDto.TopicId} does not exist.");
        }

        if (ideaDto.Title.Trim().Length > 200)
        {
            throw new ArgumentException("Title cannot exceed 200 characters.");
        }

        if (ideaDto.Description.Trim().Length > 2000)
        {
            throw new ArgumentException("Description cannot exceed 2000 characters.");
        }

        var idea = new Idea
        {
            Id = Guid.NewGuid(),
            TopicId = Guid.Parse(ideaDto.TopicId),
            UserId = currentUserId,
            Title = ideaDto.Title.Trim(),
            Description = ideaDto.Description.Trim(),
        };

        var createdIdea = await _ideaRepository.AddIdeaAsync(idea);

        var ideaWithRelations = await _ideaRepository.GetIdeaByIdAsync(createdIdea.Id);

        return MapToResponseDto(ideaWithRelations!);
    }
    
    public async Task<IdeaResponseDto> UpdateIdea(string id, UpdateIdeaDto ideaDto)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        if (!Guid.TryParse(id, out Guid ideaId))
        {
            throw new ArgumentException("Invalid idea id format.");
        }

        var existingIdea = await _ideaRepository.GetIdeaByIdAsync(ideaId);
        if (existingIdea == null)
        {
            throw new KeyNotFoundException("Idea not found.");
        }

        if (existingIdea.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You can only update your own ideas.");
        }

        if (string.IsNullOrWhiteSpace(ideaDto.Title) || string.IsNullOrWhiteSpace(ideaDto.Description))
        {
            throw new ArgumentException("Idea title and description are required.");
        }
        
        if (ideaDto.Title.Trim().Length > 200)
        {
            throw new ArgumentException("Title cannot exceed 200 characters.");
        }

        if (ideaDto.Description.Trim().Length > 2000)
        {
            throw new ArgumentException("Description cannot exceed 2000 characters.");
        }

        existingIdea.Title = ideaDto.Title.Trim();
        existingIdea.Description = ideaDto.Description.Trim();
        existingIdea.UpdatedAt = DateTime.UtcNow;

        var updatedIdea = await _ideaRepository.UpdateIdeaAsync(existingIdea);
        return MapToResponseDto(updatedIdea);
    }

    public async Task<bool> DeleteIdea(string id)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        if (!Guid.TryParse(id, out Guid ideaId))
        {
            throw new ArgumentException("Invalid idea id format.");
        }

        var existingIdea = await _ideaRepository.GetIdeaByIdAsync(ideaId);
        if (existingIdea == null)
        {
            throw new KeyNotFoundException("Idea not found.");
        }

        if (existingIdea.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You can only delete your own ideas.");
        }

        return await _ideaRepository.DeleteIdeaAsync(ideaId);
    }
    
    public async Task<IdeaResponseDto> ApproveIdea(string id)
    {
        if (!Guid.TryParse(id, out Guid ideaId))
        {
            throw new ArgumentException("Invalid idea id.");
        }

        var idea = await _ideaRepository.GetIdeaByIdAsync(ideaId);
        if (idea == null)
        {
            throw new KeyNotFoundException("Idea not found.");
        }

        idea.Status = IdeaStatus.APPROVED;
        idea.UpdatedAt = DateTime.UtcNow;

        var approvedIdea = await _ideaRepository.UpdateIdeaAsync(idea);
        return MapToResponseDto(approvedIdea);
    }
    
    public async Task<IdeaResponseDto> RejectIdea(string id)
    {
        if (!Guid.TryParse(id, out Guid ideaId))
        {
            throw new ArgumentException("Invalid idea id.");
        }

        var idea = await _ideaRepository.GetIdeaByIdAsync(ideaId);
        if (idea == null)
        {
            throw new KeyNotFoundException("Idea not found.");
        }

        idea.Status = IdeaStatus.REJECTED;
        idea.UpdatedAt = DateTime.UtcNow;

        var rejectedIdea = await _ideaRepository.UpdateIdeaAsync(idea);
        return MapToResponseDto(rejectedIdea);
    }
}