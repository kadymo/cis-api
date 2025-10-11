using cis.Data;
using cis.Models;
using Microsoft.EntityFrameworkCore;

namespace cis.Repository;

public class IdeaRepository : IIdeaRepository
{
    private readonly AppDbContext _context;

    public IdeaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Idea>> GetAllIdeasAsync()
    {
        return await _context.Ideas
            .Include(i => i.Votes)
            .Include(i => i.Topic)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Idea>> GetIdeasByUserIdAsync(string userId)
    {
        return await _context.Ideas
            .Include(i => i.Votes)
            .Include(i => i.Topic)
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Idea>> GetIdeasByTopicIdAsync(Guid topicId)
    {
        return await _context.Ideas
            .Include(i => i.Votes)
            .Include(i => i.Topic)
            .Where(i => i.TopicId == topicId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<Idea?> GetIdeaByIdAsync(Guid id)
    {
        return await _context.Ideas
            .Include(i => i.Votes)
            .Include(i => i.Topic)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<Idea?> AddIdeaAsync(Idea idea)
    {
        await _context.Ideas.AddAsync(idea);
        await _context.SaveChangesAsync();
        return idea;
    }
    
    public async Task<Idea> UpdateIdeaAsync(Idea idea)
    {
        _context.Ideas.Update(idea);
        await _context.SaveChangesAsync();
        return idea;
    }

    public async Task<bool> DeleteIdeaAsync(Guid id)
    {
        var idea = await _context.Ideas.FindAsync(id);
        if (idea == null)
        {
            return false;
        }

        _context.Ideas.Remove(idea);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsIdeaByIdAsync(Guid id)
    {
        return await _context.Ideas.AnyAsync(i => i.Id == id);
    }
}