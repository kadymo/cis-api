using cis.DTOs;
using cis.Models;
using cis.Models.Enums;
using cis.Repository;

namespace cis.Services;

public class VoteService
{
    private readonly IVoteRepository _voteRepository;
    private readonly IIdeaRepository _ideaRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public VoteService(IVoteRepository voteRepository, IIdeaRepository ideaRepository, IHttpContextAccessor httpContextAccessor)
    {
        _voteRepository = voteRepository;
        _ideaRepository = ideaRepository;
        _httpContextAccessor = httpContextAccessor;
    }
    
    private VoteResponseDto MapToResponseDto(Vote vote)
    {
        return new VoteResponseDto(
            vote.Id.ToString(),
            vote.IdeaId.ToString(),
            vote.Type,
            vote.VotedAt
        );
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
    
    public async Task<Vote> GetVoteById(String id)
    {
        if (Guid.TryParse(id, out Guid voteId))
        { 
            var vote = await _voteRepository.GetVoteByIdAsync(voteId);
            if (vote == null)
                throw new KeyNotFoundException("Vote not found.");
                
            return vote;
        }
        
        throw new ArgumentException("Invalid vote id.");
    }
    
    public async Task<IEnumerable<VoteResponseDto>> GetVotesByUser(string userId)
    {
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
        {
            throw new ArgumentException("Invalid user id.");
        }

        var votes = await _voteRepository.GetVotesByUserIdAsync(userGuid);
        return votes.Select(MapToResponseDto);
    }
    
    public async Task<IEnumerable<VoteResponseDto>> GetVotesByIdea(string ideaId)
    {
        if (string.IsNullOrEmpty(ideaId) || !Guid.TryParse(ideaId, out Guid ideaGuid))
        {
            throw new ArgumentException("Invalid idea id.");
        }

        var votes = await _voteRepository.GetVotesByIdeaIdAsync(ideaGuid);
        return votes.Select(MapToResponseDto);
    }
    
    public async Task<VoteResponseDto> CreateVote(VoteDto voteDto)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }
        
        if (!Guid.TryParse(voteDto.IdeaId, out Guid ideaId))
        {
            throw new ArgumentException("Invalid idea id.");
        }
        
        var idea = await _ideaRepository.GetIdeaByIdAsync(ideaId);
        if (idea == null)
        {
            throw new KeyNotFoundException($"Idea with id {voteDto.IdeaId} does not exist.");
        }

        if (idea.Votes.Any(v => v.UserId == currentUserId))
        {
            throw new ArgumentException("You have already voted for this idea.");
        }

        if (idea.UserId == currentUserId)
        {
            throw new ArgumentException("You cannot vote for your own ideas.");
        }

        if (idea.Status != IdeaStatus.APPROVED)
        {
            throw new ArgumentException("You cannot vote for ideas that are not approved.");
        }
        
        var vote = new Vote
        {
            Id = Guid.NewGuid(),
            IdeaId = ideaId,
            UserId = currentUserId,
            Type = voteDto.Type == "UPVOTE" ? VoteType.UPVOTE : VoteType.DOWNVOTE
        };
        
        var createdVoted = await _voteRepository.AddVoteAsync(vote);
        return MapToResponseDto(createdVoted);
    }
    
    public async Task<VoteResponseDto> UpdateVote(string id, UpdateVoteDto voteDto)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        if (!Guid.TryParse(id, out Guid voteId))
        {
            throw new ArgumentException("Invalid topic id.");
        }

        var existingVote = await _voteRepository.GetVoteByIdAsync(voteId);
        if (existingVote == null)
        {
            throw new KeyNotFoundException("Vote not found.");
        }

        if (existingVote.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You can only update your own votes.");
        }
        
        existingVote.Type = voteDto.Type == "UPVOTE" ? VoteType.UPVOTE : VoteType.DOWNVOTE;
        
        var updatedVote = await _voteRepository.UpdateVoteAsync(existingVote);
        return MapToResponseDto(updatedVote);
    }
    
    public async Task<bool> DeleteVote(string id)
    {
        var currentUserId = GetUserId();
        if (currentUserId == null)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        if (!Guid.TryParse(id, out Guid topicId))
        {
            throw new ArgumentException("Invalid vote id.");
        }

        var existingTopic = await _voteRepository.GetVoteByIdAsync(topicId);
        if (existingTopic == null)
        {
            throw new KeyNotFoundException("Vote not found.");
        }

        if (existingTopic.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You can only delete your own votes.");
        }

        var result = await _voteRepository.DeleteVoteAsync(topicId);
        return result;
    }
}