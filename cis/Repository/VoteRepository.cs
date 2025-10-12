using cis.Data;
using cis.Models;
using cis.Models.Enums;
using cis.Repository;
using Microsoft.EntityFrameworkCore;

public class VoteRepository : IVoteRepository
{
    private readonly AppDbContext _context;
    public VoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Vote> GetVoteByIdAsync(Guid id)
    {
        return await _context.Votes.FindAsync(id);
    }
    
    public async Task<IEnumerable<Vote>> GetVotesByIdeaIdAsync(Guid ideaId)
    {
        return await _context.Votes
            .Where(v => v.IdeaId == ideaId)
            .OrderByDescending(v => v.VotedAt)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Vote>> GetVotesByUserIdAsync(Guid userId)
    {
        return await _context.Votes
            .Where(v => v.UserId == userId.ToString())
            .OrderByDescending(v => v.VotedAt)
            .ToListAsync();
    }

    public async Task<Vote> AddVoteAsync(Vote vote)
    {
        var idea = await _context.Ideas.FindAsync(vote.IdeaId);
        if (idea == null)
        {
            throw new ArgumentException("Idea not found.");
        }
        
        await _context.Votes.AddAsync(vote);
        await _context.SaveChangesAsync();
        return vote;
    }
    
    public async Task<Vote> UpdateVoteAsync(Vote vote)
    {
        var idea = await _context.Ideas.FindAsync(vote.IdeaId);
        if (idea == null)
        {
            throw new ArgumentException("Idea not found.");
        }
        
        var existingVote = idea.Votes.FirstOrDefault(v => v.Id == vote.Id);
        if (vote == null)
        {
            throw new ArgumentException("Vote not found.");
        }
        
        existingVote.Type = vote.Type;
        await _context.SaveChangesAsync();
        return existingVote;
    }

    public async Task<bool> DeleteVoteAsync(Guid voteId)
    {
        var vote = await _context.Votes.FindAsync(voteId);
        if (vote == null) return false;
        
        _context.Votes.Remove(vote);
        await _context.SaveChangesAsync();
        return true;
    }
}